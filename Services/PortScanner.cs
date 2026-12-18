using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace NetworkMonitor
{
    /// <summary>Quét TCP bất đồng bộ, hỗ trợ hủy an toàn.</summary>
    public static class PortScanner
    {
        private static readonly Dictionary<int, string> CommonPorts = new()
        {
            { 20, "FTP Data" }, { 21, "FTP Control" }, { 22, "SSH" }, { 23, "Telnet" },
            { 25, "SMTP" }, { 53, "DNS" }, { 80, "HTTP" }, { 110, "POP3" },
            { 135, "RPC" }, { 139, "NetBIOS" }, { 143, "IMAP" }, { 443, "HTTPS" },
            { 445, "SMB" }, { 993, "IMAPS" }, { 995, "POP3S" }, { 1433, "MSSQL" }, { 1443, "MSSQL" },
            { 3001, "localhost" },
            { 1521, "Oracle" }, { 3306, "MySQL" }, { 3389, "RDP" }, { 5432, "PostgreSQL" },
            { 6379, "Redis" }, { 8080, "HTTP-Proxy" }, { 8443, "HTTPS-Alt" }, { 27017, "MongoDB" }
        };

        // Tắt SYN retransmission trên Windows để phát hiện cổng đóng nhanh hơn.
        private const int SIO_TCP_INITIAL_RTO = unchecked((int)0x98000011);
        private static readonly byte[] NoSynRetransmissions = { 0xFF, 0xFF, 0xFE, 0x00 };

        public static string GetServiceName(int port, IPAddress? target = null)
        {
            if (CommonPorts.TryGetValue(port, out var service))
                return service;

            // Cổng tùy chỉnh trên máy cục bộ được gắn nhãn localhost.
            return target != null && IPAddress.IsLoopback(target) ? "localhost" : "Dịch vụ tùy chỉnh";
        }

        public static async Task<IPAddress> ResolveAsync(string host, CancellationToken cancellationToken = default)
        {
            if (IPAddress.TryParse(host, out var ip))
                return ip;

            var addresses = await Dns.GetHostAddressesAsync(host, cancellationToken).ConfigureAwait(false);
            return addresses.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
                   ?? addresses.FirstOrDefault()
                   ?? throw new SocketException((int)SocketError.HostNotFound);
        }

        /// <summary>
        /// Quét một cổng bằng ConnectAsync thực sự bất đồng bộ.
        /// Hủy toàn bộ lượt quét sẽ kết thúc ngay các kết nối đang chờ;
        /// timeout riêng của từng cổng chỉ được phân loại là Filtered.
        /// </summary>
        public static async Task<PortScanItem> ScanPortAsync(
            IPAddress ip, int port, int timeoutMs, CancellationToken cancellationToken)
        {
            var result = new PortScanItem
            {
                Port = port,
                Service = GetServiceName(port, ip),
                Status = PortStatus.Filtered
            };

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(timeoutMs);
            var stopwatch = Stopwatch.StartNew();

            try
            {
                using var socket = new Socket(ip.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    socket.IOControl(SIO_TCP_INITIAL_RTO, NoSynRetransmissions, null);
                }
                catch (SocketException)
                {
                    // Một số phiên bản Windows không hỗ trợ IOControl này; vẫn tiếp tục quét.
                }
                catch (PlatformNotSupportedException)
                {
                    // Không hỗ trợ trên nền tảng hiện tại; vẫn tiếp tục quét.
                }

                await socket.ConnectAsync(new IPEndPoint(ip, port), timeoutCts.Token).ConfigureAwait(false);
                cancellationToken.ThrowIfCancellationRequested();
                result.Status = PortStatus.Open;
                result.LatencyMs = stopwatch.ElapsedMilliseconds;
            }
            catch (OperationCanceledException)
            {
                if (cancellationToken.IsCancellationRequested)
                    throw new OperationCanceledException(cancellationToken);
                result.Status = PortStatus.Filtered;
            }
            catch (SocketException ex)
            {
                if (cancellationToken.IsCancellationRequested)
                    throw new OperationCanceledException(cancellationToken);

                result.Status = ex.SocketErrorCode == SocketError.ConnectionRefused
                    ? PortStatus.Closed
                    : PortStatus.Filtered;
            }
            catch (ObjectDisposedException)
            {
                if (cancellationToken.IsCancellationRequested)
                    throw new OperationCanceledException(cancellationToken);
                result.Status = PortStatus.Filtered;
            }

            cancellationToken.ThrowIfCancellationRequested();
            return result;
        }

        public static async Task ScanAsync(
            IPAddress ip,
            int startPort,
            int endPort,
            int timeoutMs,
            int concurrency,
            Action<PortScanItem> onResult,
            CancellationToken cancellationToken,
            Action<int>? onProgress = null)
        {
            ArgumentNullException.ThrowIfNull(ip);
            ArgumentNullException.ThrowIfNull(onResult);
            if (startPort < 1 || endPort > 65535 || endPort < startPort)
                throw new ArgumentOutOfRangeException(nameof(startPort), "Khoảng cổng không hợp lệ.");
            if (timeoutMs < 50)
                throw new ArgumentOutOfRangeException(nameof(timeoutMs));

            // Với localhost, hỏi trực tiếp bảng TCP LISTEN của Windows để lấy
            // đúng các cổng đang mở trên máy hiện tại (kể cả cổng tùy chỉnh như
            // 3001). Không dò một dải cổng giả định rồi bỏ sót cổng đang nghe.
            if (IPAddress.IsLoopback(ip))
            {
                var localPorts = GetLocalListeningPorts(startPort, endPort);
                if (localPorts != null)
                {
                    int localCompleted = 0;
                    foreach (int port in localPorts)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        onResult(new PortScanItem
                        {
                            Port = port,
                            Service = GetServiceName(port, ip),
                            Status = PortStatus.Open,
                            LatencyMs = -1
                        });
                        onProgress?.Invoke(++localCompleted);
                    }
                    return;
                }
                // Nếu Windows không cho đọc bảng LISTEN, tiếp tục bằng TCP Connect scan.
            }

            var ports = Enumerable.Range(startPort, endPort - startPort + 1);
            int completed = 0;
            await Parallel.ForEachAsync(
                ports,
                new ParallelOptions
                {
                    MaxDegreeOfParallelism = Math.Clamp(concurrency, 1, 64),
                    CancellationToken = cancellationToken
                },
                async (port, token) =>
                {
                    token.ThrowIfCancellationRequested();
                    var result = await ScanPortAsync(ip, port, timeoutMs, token).ConfigureAwait(false);
                    token.ThrowIfCancellationRequested();
                    onResult(result);
                    onProgress?.Invoke(Interlocked.Increment(ref completed));
                }).ConfigureAwait(false);
        }

        /// <summary>
        /// Trả về các cổng TCP đang ở trạng thái LISTEN trên máy cục bộ.
        /// Windows cung cấp danh sách từ ngăn xếp TCP, không cần đoán tên tiến trình.
        /// </summary>
        public static IReadOnlyList<int>? GetLocalListeningPorts(int startPort, int endPort)
        {
            if (startPort < 1 || endPort > 65535 || endPort < startPort)
                throw new ArgumentOutOfRangeException(nameof(startPort), "Khoảng cổng không hợp lệ.");

            try
            {
                return IPGlobalProperties.GetIPGlobalProperties()
                    .GetActiveTcpListeners()
                    .Where(endpoint => endpoint.Port >= startPort && endpoint.Port <= endPort)
                    .Select(endpoint => endpoint.Port)
                    .Distinct()
                    .OrderBy(port => port)
                    .ToArray();
            }
            catch (NetworkInformationException)
            {
                // Null khác với danh sách rỗng: null nghĩa là không đọc được bảng
                // LISTEN và cần dùng TCP Connect scan dự phòng.
                return null;
            }
        }
    }
}

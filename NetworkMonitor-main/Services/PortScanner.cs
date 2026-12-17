using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace NetworkMonitor
{
    // Quet port TCP bang Socket + nhieu Thread (Tab Quet Port).
    // Moi port: mo Socket, gui ket noi (SYN) va phan loai ket qua:
    //   - ket noi thanh cong            -> Open
    //   - bi tu choi (RST)              -> Closed
    //   - het thoi gian cho / khong toi -> Filtered
    public static class PortScanner
    {
        private static readonly Dictionary<int, string> CommonPorts = new()
        {
            { 20, "FTP Data" }, { 21, "FTP Control" }, { 22, "SSH" }, { 23, "Telnet" },
            { 25, "SMTP" }, { 53, "DNS" }, { 80, "HTTP" }, { 110, "POP3" },
            { 135, "RPC" }, { 139, "NetBIOS" }, { 143, "IMAP" }, { 443, "HTTPS" },
            { 445, "SMB" }, { 993, "IMAPS" }, { 995, "POP3S" }, { 1433, "MSSQL" },
            { 1521, "Oracle" }, { 3306, "MySQL" }, { 3389, "RDP" }, { 5432, "PostgreSQL" },
            { 6379, "Redis" }, { 8080, "HTTP-Proxy" }, { 8443, "HTTPS-Alt" }, { 27017, "MongoDB" }
        };

        // SIO_TCP_INITIAL_RTO: mac dinh Windows gui lai SYN 2 lan khi nhan RST, nen 1 port dong
        // mat ~2 giay moi bao loi. Tat viec gui lai de port dong duoc bao ngay (~0 ms).
        private const int SIO_TCP_INITIAL_RTO = unchecked((int)0x98000011);
        private static readonly byte[] NoSynRetransmissions = { 0xFF, 0xFF, 0xFE, 0x00 }; // Rtt = mac dinh, MaxSynRetransmissions = khong gui lai

        public static string GetServiceName(int port)
        {
            return CommonPorts.TryGetValue(port, out var service) ? service : "Custom";
        }

        // Phan giai ten mien MOT lan truoc khi quet (de do tre khong bi cong thoi gian DNS).
        public static async Task<IPAddress> ResolveAsync(string host)
        {
            if (IPAddress.TryParse(host, out var ip))
                return ip;

            var addresses = await Dns.GetHostAddressesAsync(host);
            return addresses.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
                   ?? addresses.FirstOrDefault()
                   ?? throw new SocketException((int)SocketError.HostNotFound);
        }

        public static PortScanItem ScanPort(IPAddress ip, int port, int timeoutMs)
        {
            var result = new PortScanItem { Port = port, Service = GetServiceName(port), Status = PortStatus.Filtered };

            using var timeout = new CancellationTokenSource(timeoutMs);
            var sw = Stopwatch.StartNew();
            try
            {
                using var socket = new Socket(ip.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    socket.IOControl(SIO_TCP_INITIAL_RTO, NoSynRetransmissions, null);
                }
                catch (SocketException)
                {
                    // Windows qua cu khong ho tro: van quet duoc, chi cham hon voi port dong.
                }

                socket.ConnectAsync(new IPEndPoint(ip, port), timeout.Token).AsTask().GetAwaiter().GetResult();
                result.Status = PortStatus.Open;
                result.LatencyMs = sw.ElapsedMilliseconds;
            }
            catch (OperationCanceledException)
            {
                result.Status = PortStatus.Filtered;
            }
            catch (SocketException ex)
            {
                result.Status = ex.SocketErrorCode == SocketError.ConnectionRefused ? PortStatus.Closed : PortStatus.Filtered;
            }
            catch (ObjectDisposedException)
            {
                result.Status = PortStatus.Filtered;
            }

            return result;
        }

        // Quet dai port bang threadCount Thread chay song song.
        // Moi Thread lay port tu hang doi chung cho den khi het hoac bi huy.
        // Ham nay chan (block) cho den khi moi Thread xong, nen goi no tu Task.Run de khong treo giao dien.
        public static void Scan(IPAddress ip, int startPort, int endPort, int timeoutMs, int threadCount,
                                Action<PortScanItem> onResult, CancellationToken ct)
        {
            var queue = new ConcurrentQueue<int>(Enumerable.Range(startPort, endPort - startPort + 1));
            var threads = new List<Thread>();

            for (int i = 0; i < threadCount; i++)
            {
                var thread = new Thread(() =>
                {
                    while (!ct.IsCancellationRequested && queue.TryDequeue(out int port))
                    {
                        onResult(ScanPort(ip, port, timeoutMs));
                    }
                })
                {
                    IsBackground = true,
                    Name = $"PortScan-{i + 1}"
                };
                threads.Add(thread);
                thread.Start();
            }

            foreach (var thread in threads)
                thread.Join();

            ct.ThrowIfCancellationRequested();
        }
    }
}

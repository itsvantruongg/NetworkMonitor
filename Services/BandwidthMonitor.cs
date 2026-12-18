using System;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;

namespace NetworkMonitor
{
    // Do toc do va tong luu luong cua MOT card mang.
    // - Toc do: uu tien PerformanceCounter ("Network Interface" / "Bytes Received/sec", "Bytes Sent/sec").
    //   Neu card khong co instance PerformanceCounter tuong ung thi tinh tu chenh lech bo dem IPStatistics.
    // Tổng lưu lượng cộng chênh lệch bộ đếm byte giữa hai mẫu, kể cả khi timer trễ.
    public sealed class BandwidthMonitor : IDisposable
    {
        private const string CounterCategory = "Network Interface";

        private PerformanceCounter? _rxCounter;
        private PerformanceCounter? _txCounter;
        private NetworkInterface? _nic;

        private long _totalRx, _totalTx;
        private long _lastRx, _lastTx;
        private long _lastTick;

        public bool IsInitialized => _nic != null;

        // Mo ta nguon so lieu dang dung, hien len giao dien de nguoi dung biet dang do bang cach nao.
        public string Source { get; private set; } = "Chua chon card mang";

        public string? LastError { get; private set; }

        public bool Initialize(string adapterId)
        {
            DisposeCounters();
            LastError = null;

            var interfaces = NetworkInterface.GetAllNetworkInterfaces();
            _nic = interfaces.FirstOrDefault(n => n.Id == adapterId);
            if (_nic == null)
            {
                Source = "Khong tim thay card mang";
                return false;
            }

            try
            {
                var stats = _nic.GetIPStatistics();
                _totalRx = _totalTx = 0;
                _lastRx = stats.BytesReceived;
                _lastTx = stats.BytesSent;
                _lastTick = Environment.TickCount64;
            }
            catch (NetworkInformationException ex)
            {
                LastError = ex.Message;
                Source = "Card mạng tạm thời không khả dụng";
                _nic = null;
                return false;
            }

            string instance = ToCounterInstanceName(_nic.Description);
            try
            {
                // Hai card có cùng mô tả có thể trùng tên instance. Dùng bộ đếm theo ID khi đó.
                if (interfaces.Count(n => string.Equals(ToCounterInstanceName(n.Description), instance,
                        StringComparison.OrdinalIgnoreCase)) == 1 &&
                    PerformanceCounterCategory.InstanceExists(instance, CounterCategory))
                {
                    _rxCounter = new PerformanceCounter(CounterCategory, "Bytes Received/sec", instance, readOnly: true);
                    _txCounter = new PerformanceCounter(CounterCategory, "Bytes Sent/sec", instance, readOnly: true);
                    _rxCounter.NextValue(); // lan doc dau tien cua bo dem toc do luon = 0
                    _txCounter.NextValue();
                    Source = $"PerformanceCounter: {instance}";
                }
                else
                {
                    Source = "IPStatistics (không xác định được bộ đếm riêng)";
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            {
                DisposeCounters();
                LastError = ex.Message;
                Source = "IPStatistics (lỗi PerformanceCounter)";
            }

            return true;
        }

        public BandwidthReading Read()
        {
            var now = DateTime.UtcNow;
            if (_nic == null)
                return new BandwidthReading(now, 0, 0, 0, 0);

            var stats = _nic.GetIPStatistics();
            long rx = stats.BytesReceived;
            long tx = stats.BytesSent;

            long tick = Environment.TickCount64;
            if (rx < _lastRx || tx < _lastTx)
            {
                // Khi driver đặt lại một bộ đếm, giữ tổng cũ và bỏ qua phần chênh lệch âm.
                DisposeCounters();
                Source = "IPStatistics (card vừa đặt lại bộ đếm)";
            }
            double elapsed = (tick - _lastTick) / 1000d;
            long deltaRx = Math.Max(0, rx - _lastRx), deltaTx = Math.Max(0, tx - _lastTx);
            _totalRx += deltaRx;
            _totalTx += deltaTx;
            double down = elapsed > 0 ? deltaRx / elapsed : 0;
            double up = elapsed > 0 ? deltaTx / elapsed : 0;
            _lastRx = rx;
            _lastTx = tx;
            _lastTick = tick;

            if (_rxCounter != null && _txCounter != null)
            {
                try
                {
                    double received = _rxCounter.NextValue(), sent = _txCounter.NextValue();
                    if (!double.IsFinite(received) || !double.IsFinite(sent) || received < 0 || sent < 0)
                        throw new InvalidOperationException("Số đo không hợp lệ.");
                    down = received;
                    up = sent;
                }
                catch (Exception ex) when (ex is InvalidOperationException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
                {
                    // Bo dem bien mat (vd: card bi rut) -> chuyen han sang IPStatistics
                    DisposeCounters();
                    LastError = ex.Message;
                    Source = "IPStatistics (PerformanceCounter đã dừng)";
                }
            }

            return new BandwidthReading(now, down, up, _totalRx, _totalTx);
        }

        // Windows doi mot so ky tu trong ten card khi tao ten instance PerformanceCounter.
        public static string ToCounterInstanceName(string adapterDescription)
        {
            return adapterDescription
                .Replace('(', '[')
                .Replace(')', ']')
                .Replace('#', '_')
                .Replace('/', '_')
                .Replace('\\', '_');
        }

        private void DisposeCounters()
        {
            _rxCounter?.Dispose();
            _rxCounter = null;
            _txCounter?.Dispose();
            _txCounter = null;
        }

        public void Dispose()
        {
            DisposeCounters();
            _nic = null;
        }
    }
}

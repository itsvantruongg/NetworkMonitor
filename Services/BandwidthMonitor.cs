using System;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;

namespace NetworkMonitor
{
    // Do toc do va tong luu luong cua MOT card mang.
    // - Toc do: uu tien PerformanceCounter ("Network Interface" / "Bytes Received/sec", "Bytes Sent/sec").
    //   Neu card khong co instance PerformanceCounter tuong ung thi tinh tu chenh lech bo dem IPStatistics.
    // - Tong luu luong: lay bo dem byte tich luy cua he thong tru gia tri luc bat dau do,
    //   nen khong bi sai so do timer tre nhip.
    public sealed class BandwidthMonitor : IDisposable
    {
        private const string CounterCategory = "Network Interface";

        private PerformanceCounter? _rxCounter;
        private PerformanceCounter? _txCounter;
        private NetworkInterface? _nic;

        private long _baseRx, _baseTx;
        private long _lastRx, _lastTx;
        private DateTime _lastTime;

        public bool IsInitialized => _nic != null;

        // Mo ta nguon so lieu dang dung, hien len giao dien de nguoi dung biet dang do bang cach nao.
        public string Source { get; private set; } = "Chua chon card mang";

        public string? LastError { get; private set; }

        public bool Initialize(string adapterId)
        {
            DisposeCounters();
            LastError = null;

            _nic = NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault(n => n.Id == adapterId);
            if (_nic == null)
            {
                Source = "Khong tim thay card mang";
                return false;
            }

            try
            {
                var stats = _nic.GetIPStatistics();
                _baseRx = _lastRx = stats.BytesReceived;
                _baseTx = _lastTx = stats.BytesSent;
                _lastTime = DateTime.UtcNow;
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
                if (PerformanceCounterCategory.InstanceExists(instance, CounterCategory))
                {
                    _rxCounter = new PerformanceCounter(CounterCategory, "Bytes Received/sec", instance, readOnly: true);
                    _txCounter = new PerformanceCounter(CounterCategory, "Bytes Sent/sec", instance, readOnly: true);
                    _rxCounter.NextValue(); // lan doc dau tien cua bo dem toc do luon = 0
                    _txCounter.NextValue();
                    Source = $"PerformanceCounter: {instance}";
                }
                else
                {
                    Source = "IPStatistics (card nay khong co PerformanceCounter)";
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            {
                DisposeCounters();
                LastError = ex.Message;
                Source = "IPStatistics (PerformanceCounter loi)";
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

            double elapsed = (now - _lastTime).TotalSeconds;
            double down = elapsed > 0 ? Math.Max(0, (rx - _lastRx) / elapsed) : 0;
            double up = elapsed > 0 ? Math.Max(0, (tx - _lastTx) / elapsed) : 0;
            _lastRx = rx;
            _lastTx = tx;
            _lastTime = now;

            if (_rxCounter != null && _txCounter != null)
            {
                try
                {
                    down = _rxCounter.NextValue();
                    up = _txCounter.NextValue();
                }
                catch (InvalidOperationException ex)
                {
                    // Bo dem bien mat (vd: card bi rut) -> chuyen han sang IPStatistics
                    DisposeCounters();
                    LastError = ex.Message;
                    Source = "IPStatistics (PerformanceCounter ngung hoat dong)";
                }
            }

            return new BandwidthReading(now, down, up, Math.Max(0, rx - _baseRx), Math.Max(0, tx - _baseTx));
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

using System;
using System.Collections.Generic;
using System.Linq;

namespace NetworkMonitor
{
    // Luu lich su do trong phien lam viec va tinh cac chi so thong ke (Tab Thong ke).
    // Nguon du lieu: Tab Tong quan day vao moi giay (bang thong) va moi lan ping xong.
    public sealed class StatisticsService
    {
        public const int MaxSamples = 3600; // giu toi da 1 gio gan nhat (1 mau/giay)

        private readonly List<BandwidthReading> _bandwidth = new();
        private readonly List<long> _pings = new(); // -1 = mat goi (timeout)

        public DateTime? StartTime { get; private set; }
        public IReadOnlyList<BandwidthReading> Bandwidth => _bandwidth;
        public IReadOnlyList<long> Pings => _pings;

        public void AddBandwidth(BandwidthReading reading)
        {
            StartTime ??= reading.Time;
            _bandwidth.Add(reading);
            if (_bandwidth.Count > MaxSamples) _bandwidth.RemoveAt(0);
        }

        public void AddPing(long roundTripMs)
        {
            _pings.Add(roundTripMs);
            if (_pings.Count > MaxSamples) _pings.RemoveAt(0);
        }

        public void Reset()
        {
            _bandwidth.Clear();
            _pings.Clear();
            StartTime = null;
        }

        public StatisticsSummary GetSummary()
        {
            var s = new StatisticsSummary { SampleCount = _bandwidth.Count };

            if (_bandwidth.Count > 0)
            {
                s.Duration = _bandwidth[^1].Time - _bandwidth[0].Time;
                s.DownloadAvg = _bandwidth.Average(b => b.DownloadBps);
                s.DownloadMax = _bandwidth.Max(b => b.DownloadBps);
                s.UploadAvg = _bandwidth.Average(b => b.UploadBps);
                s.UploadMax = _bandwidth.Max(b => b.UploadBps);
                // Tong trong pham vi cac mau dang giu = chenh lech bo dem tich luy giua mau dau va mau cuoi
                s.TotalDownloaded = _bandwidth[^1].TotalDownloadedBytes - _bandwidth[0].TotalDownloadedBytes;
                s.TotalUploaded = _bandwidth[^1].TotalUploadedBytes - _bandwidth[0].TotalUploadedBytes;
            }

            s.PingSent = _pings.Count;
            var ok = _pings.Where(p => p >= 0).ToList();
            s.PingReceived = ok.Count;
            if (ok.Count > 0)
            {
                s.PingMin = ok.Min();
                s.PingMax = ok.Max();
                s.PingAvg = ok.Average();
            }
            // Jitter = trung binh do chenh lech giua 2 lan ping thanh cong lien tiep
            if (ok.Count > 1)
                s.Jitter = ok.Zip(ok.Skip(1), (a, b) => Math.Abs(b - a)).Average();

            return s;
        }
    }

    public class StatisticsSummary
    {
        public int SampleCount { get; set; }
        public TimeSpan Duration { get; set; }
        public double DownloadAvg { get; set; }
        public double DownloadMax { get; set; }
        public double UploadAvg { get; set; }
        public double UploadMax { get; set; }
        public long TotalDownloaded { get; set; }
        public long TotalUploaded { get; set; }

        public int PingSent { get; set; }
        public int PingReceived { get; set; }
        public double PacketLossPercent => PingSent == 0 ? 0 : 100.0 * (PingSent - PingReceived) / PingSent;
        public long? PingMin { get; set; }
        public long? PingMax { get; set; }
        public double? PingAvg { get; set; }
        public double? Jitter { get; set; }
    }
}

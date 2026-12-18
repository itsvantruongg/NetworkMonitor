using System;
using System.Collections.Generic;
using System.Linq;

namespace NetworkMonitor
{
    // Chỉ biểu đồ giới hạn số mẫu trong bộ nhớ. Các chỉ số tổng hợp tính từ đầu phiên.
    public sealed class StatisticsService
    {
        public const int MaxSamples = 3600; // giu toi da 1 gio gan nhat (1 mau/giay)

        private readonly int _capacity;
        public StatisticsService(int capacity = MaxSamples) => _capacity = Math.Clamp(capacity, 1, MaxSamples);

        private readonly List<BandwidthReading> _bandwidth = new();
        private readonly List<long> _pings = new(); // -1 = mat goi (timeout)

        public DateTime? StartTime { get; private set; }
        public IReadOnlyList<BandwidthReading> Bandwidth => _bandwidth;
        public IReadOnlyList<long> Pings => _pings;

        private StatisticsSummary _summary = new();
        private long _baseDownloaded, _baseUploaded;
        private long? _lastPing;
        private double _sumDownload, _sumUpload, _sumPing, _sumJitter;

        public void AddBandwidth(BandwidthReading reading)
        {
            if (!StartTime.HasValue)
            {
                StartTime = reading.Time;
                _baseDownloaded = reading.TotalDownloadedBytes;
                _baseUploaded = reading.TotalUploadedBytes;
            }
            _bandwidth.Add(reading);
            if (_bandwidth.Count > _capacity) _bandwidth.RemoveAt(0);

            var s = _summary;
            s.SampleCount++;
            s.Duration = reading.Time - StartTime.Value;
            _sumDownload += reading.DownloadBps;
            _sumUpload += reading.UploadBps;
            s.DownloadAvg = _sumDownload / s.SampleCount;
            s.UploadAvg = _sumUpload / s.SampleCount;
            s.DownloadMax = Math.Max(s.DownloadMax, reading.DownloadBps);
            s.UploadMax = Math.Max(s.UploadMax, reading.UploadBps);
            s.TotalDownloaded = reading.TotalDownloadedBytes - _baseDownloaded;
            s.TotalUploaded = reading.TotalUploadedBytes - _baseUploaded;
        }

        public void AddPing(long roundTripMs)
        {
            _pings.Add(roundTripMs);
            if (_pings.Count > _capacity) _pings.RemoveAt(0);
            var s = _summary;
            s.PingSent++;
            if (roundTripMs < 0) return;
            s.PingReceived++;
            _sumPing += roundTripMs;
            s.PingAvg = _sumPing / s.PingReceived;
            s.PingMin = Math.Min(s.PingMin ?? roundTripMs, roundTripMs);
            s.PingMax = Math.Max(s.PingMax ?? roundTripMs, roundTripMs);
            if (_lastPing is long previous)
            {
                _sumJitter += Math.Abs(roundTripMs - previous);
                s.Jitter = _sumJitter / (s.PingReceived - 1);
            }
            _lastPing = roundTripMs;
        }

        public void Reset()
        {
            _bandwidth.Clear();
            _pings.Clear();
            StartTime = null;
            _summary = new();
            _lastPing = null;
            _sumDownload = _sumUpload = _sumPing = _sumJitter = 0;
        }

        public StatisticsSummary GetSummary() => _summary with { };
    }

    public sealed record StatisticsSummary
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

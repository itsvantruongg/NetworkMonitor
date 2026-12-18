using System.Net.NetworkInformation;

namespace NetworkMonitor;

public sealed record AdapterSample(string Name, string Ip, string Mac, string Mask, string Dns,
    string Gateway, string Description, long Speed, BandwidthReading Reading)
{
    internal string Key => Name + "|" + Mac + "|" + Ip;

    internal bool Valid() => SecureChannel.TextOk(Name) && !string.IsNullOrWhiteSpace(Name)
        && SecureChannel.TextOk(Ip, 64) && SecureChannel.TextOk(Mac, 64) && SecureChannel.TextOk(Mask, 64)
        && SecureChannel.TextOk(Dns, 512) && SecureChannel.TextOk(Gateway, 64)
        && SecureChannel.TextOk(Description, 512) && Speed >= -1
        && Reading.Time != default && Reading.DownloadBps is >= 0 and <= 1e15
        && Reading.UploadBps is >= 0 and <= 1e15 && Reading.TotalDownloadedBytes >= 0 && Reading.TotalUploadedBytes >= 0;
}

// Một mốc riêng cho từng card, không cộng lưu lượng của VPN với card vật lý.
internal sealed class AdapterSampler
{
    internal const int Limit = 32;
    private sealed record Counter(long RX, long TX, long LastRX, long LastTX, long Tick);
    private Dictionary<string, Counter> _previous = new();

    public static NetworkAdapterItem? Preferred(IEnumerable<NetworkAdapterItem> adapters) =>
        Preferred(adapters, NetworkInfoService.GetDefaultRouteIp());

    internal static NetworkAdapterItem? Preferred(IEnumerable<NetworkAdapterItem> adapters, string? routeIp)
    {
        var up = adapters.Where(a => a.Status == OperationalStatus.Up).ToArray();
        return up.FirstOrDefault(a => a.IpAddress == routeIp)
            ?? up.FirstOrDefault(a => a.IpAddress != "N/A" && a.Gateway != "N/A")
            ?? up.FirstOrDefault(a => a.IpAddress != "N/A") ?? up.FirstOrDefault();
    }

    public static string DescribeSelection(string name, string ip, bool automatic, string? routeIp)
    {
        string mode = automatic ? "Tự động" : "Chọn tay";
        if (routeIp == null) return $"{mode} • {name} • Chưa xác định đường ra Internet, chỉ đo card này.";
        return routeIp == ip ? $"{mode} • {name} • Card đang dùng cho đường ra Internet ({ip})"
            : $"{mode} • {name} • Card khác đang dùng cho Internet ({routeIp}). Chỉ đo lưu lượng trên {name}.";
    }

    public AdapterSample[] Measure(IEnumerable<NetworkAdapterItem> adapters, string? exclude = null)
    {
        var available = adapters.Where(a => a.Id != exclude && a.Status == OperationalStatus.Up)
            .ToDictionary(a => a.Id);
        var next = new Dictionary<string, Counter>();
        var samples = new List<AdapterSample>();
        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (!available.TryGetValue(nic.Id, out var info) || nic.OperationalStatus != OperationalStatus.Up) continue;
            try
            {
                var counters = nic.GetIPStatistics();
                long tick = Environment.TickCount64, rx = counters.BytesReceived, tx = counters.BytesSent;
                if (!_previous.TryGetValue(nic.Id, out var previous) || rx < previous.LastRX || tx < previous.LastTX)
                    previous = new(rx, tx, rx, tx, tick);
                double seconds = Math.Max(1, tick - previous.Tick) / 1000d;
                var reading = new BandwidthReading(DateTime.Now, (rx - previous.LastRX) / seconds,
                    (tx - previous.LastTX) / seconds, rx - previous.RX, tx - previous.TX);
                next[nic.Id] = new(previous.RX, previous.TX, rx, tx, tick);
                var sample = new AdapterSample(info.Name, info.IpAddress, info.MacAddress, info.SubnetMask,
                    info.Dns, info.Gateway, info.Description, info.SpeedBits, reading);
                if (sample.Valid()) samples.Add(sample);
            }
            catch (NetworkInformationException) { /* Card vừa ngắt. Các card khác vẫn được lấy mẫu. */ }
            catch (NotSupportedException) { }
        }
        _previous = next;
        return samples.ToArray();
    }
}

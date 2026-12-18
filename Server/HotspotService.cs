using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using Windows.Networking;
using Windows.Networking.Connectivity;
using Windows.Networking.NetworkOperators;

namespace NetworkMonitor;

internal record WifiPeer(string Name, string Ip, string Mac, string Ipv6 = "—", string AdditionalIps = "—")
{
    public string Addresses => string.Join(", ", new[] { Ip, AdditionalIps, Ipv6 }.Where(s => s != "—"));
    public string[] Ipv4Addresses => new[] { Ip, AdditionalIps }.Where(s => s != "—")
        .SelectMany(s => s.Split(", ", StringSplitOptions.RemoveEmptyEntries)).ToArray();
}
internal record WifiRate(string Id, string Adapter, string Ip, BandwidthReading? Reading);
internal record WifiState(bool On, string Ssid, uint Limit, WifiPeer[] Peers,
    WifiRate? Rate = null, string Band = "—", string Upstream = "—", uint? ReportedCount = null)
{
    // Card phát gửi là thiết bị tải xuống. Đổi cả tốc độ và tổng byte một lần cho mọi màn hình.
    public BandwidthReading? DeviceTraffic => On && Rate?.Reading is { } ap
        ? new(ap.Time, ap.UploadBps, ap.DownloadBps, ap.TotalUploadedBytes, ap.TotalDownloadedBytes)
        : null;

    public string Traffic => !On ? "Hotspot đang tắt."
        : DeviceTraffic is { } r
            ? $"Toàn Hotspot   •   Tải xuống {FormatHelper.FormatSpeed(r.DownloadBps)}   •   Tải lên {FormatHelper.FormatSpeed(r.UploadBps)}"
                + Environment.NewLine
                + $"Tổng trong phiên đo   •   Đã tải xuống {FormatHelper.FormatSize(r.TotalDownloadedBytes)}   •   Đã tải lên {FormatHelper.FormatSize(r.TotalUploadedBytes)}"
        : Peers.Length == 0 ? "Chưa có thiết bị để xác định card phát."
        : Rate != null ? "Đang lấy mẫu từ card phát Wi-Fi…" : "Chưa xác định được một card phát Wi-Fi duy nhất.";
}
internal enum WifiCommand { Read, Enable, Disable, Configure }

internal sealed class HotspotService
{
    private (string Id, string Ip, long Sent, long Received, long Tick)? _last;
    private string? _ssid;
    private long _totalSent, _totalReceived;

    // WinRT chỉ được gọi từ luồng quản lý Hotspot, độc lập với dịch vụ TCP.
    public async Task<WifiState> ExecuteAsync(WifiCommand command, string ssid, string key)
    {
        var profile = NetworkInformation.GetInternetConnectionProfile()
            ?? throw new InvalidOperationException("Windows chưa có đường truyền Internet mặc định.");
        var capability = NetworkOperatorTetheringManager.GetTetheringCapabilityFromConnectionProfile(profile);
        if (capability != TetheringCapability.Enabled)
            throw new InvalidOperationException($"Windows chưa cho phép chia sẻ mạng ({capability}). Kiểm tra Mobile Hotspot trong Cài đặt.");
        var manager = NetworkOperatorTetheringManager.CreateFromConnectionProfile(profile);
        var config = manager.GetCurrentAccessPointConfiguration();
        var state = manager.TetheringOperationalState;
        if (command == WifiCommand.Configure)
        {
            if (state != TetheringOperationalState.Off)
                throw new InvalidOperationException("Tắt Hotspot trước khi thay đổi cấu hình.");
            if (string.IsNullOrWhiteSpace(ssid) || Encoding.UTF8.GetByteCount(ssid) > 32 ||
                ssid.Any(char.IsControl) || key.Length is < 8 or > 63 || key.Any(c => c < 32 || c > 126))
                throw new ArgumentException("Tên mạng cần 1–32 byte, mật khẩu cần 8–63 ký tự ASCII in được.");
            config.Ssid = ssid;
            config.Passphrase = key;
            await manager.ConfigureAccessPointAsync(config);
        }
        else if (command is WifiCommand.Enable or WifiCommand.Disable)
        {
            bool enable = command == WifiCommand.Enable;
            if (state != (enable ? TetheringOperationalState.Off : TetheringOperationalState.On))
                throw new InvalidOperationException("Trạng thái đã đổi. Hãy đọc lại trạng thái trước khi tiếp tục.");
            var result = enable ? await manager.StartTetheringAsync() : await manager.StopTetheringAsync();
            if (result.Status != TetheringOperationStatus.Success)
                throw new InvalidOperationException($"Windows không hoàn tất thao tác ({result.Status}).");
        }

        state = manager.TetheringOperationalState;
        if (state is not (TetheringOperationalState.On or TetheringOperationalState.Off))
            throw new InvalidOperationException("Windows đang chuyển trạng thái. Hãy thử lại.");
        bool on = state == TetheringOperationalState.On;
        var clients = on ? manager.GetTetheringClients().Select(c =>
        {
            var addresses = c.HostNames;
            string Join(IEnumerable<string> values) => string.Join(", ", values.Distinct()) is { Length: > 0 } result ? result : "—";
            var ipv4 = addresses.Where(h => h.Type == HostNameType.Ipv4).Select(h => h.CanonicalName).Distinct().ToArray();
            string names = Join(addresses.Where(h => h.Type == HostNameType.DomainName).Select(h => h.DisplayName));
            return new WifiPeer(names == "—" ? "Thiết bị Wi-Fi" : names, ipv4.FirstOrDefault() ?? "—",
                c.MacAddress.ToUpperInvariant().Replace('-', ':'),
                Join(addresses.Where(h => h.Type == HostNameType.Ipv6).Select(h => h.CanonicalName)),
                Join(ipv4.Skip(1)));
        }).ToArray() : Array.Empty<WifiPeer>();
        if (_ssid != config.Ssid || !on) _last = null;
        _ssid = config.Ssid;
        var rate = on ? NetworkRates(clients) : null;
        return new(on, config.Ssid, manager.MaxClientCount, clients, rate,
            config.Band.ToString(), profile.ProfileName, manager.ClientCount);
    }

    // Chỉ xuất bộ đếm khi ghép được duy nhất một card Wi-Fi Direct với mạng con của thiết bị.
    private WifiRate? NetworkRates(WifiPeer[] clients)
    {
        try
        {
            var ips = clients.SelectMany(c => c.Ipv4Addresses).Select(s => IPAddress.TryParse(s, out var ip) ? ip : null)
                .OfType<IPAddress>().Where(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).ToArray();
            if (ips.Length == 0) { _last = null; return null; }
            var matches = (from nic in NetworkInterface.GetAllNetworkInterfaces()
                where nic.OperationalStatus == OperationalStatus.Up &&
                    nic.Description.Contains("Wi-Fi Direct", StringComparison.OrdinalIgnoreCase)
                from a in nic.GetIPProperties().UnicastAddresses
                where a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork &&
                    a.PrefixLength is >= 16 and <= 30 && ips.Any(ip => SameSubnet(a.Address, ip, a.IPv4Mask))
                select (nic, a)).ToArray();
            if (matches.Length != 1) { _last = null; return null; }
            var (device, address) = matches[0];
            var counters = device.GetIPStatistics();
            return ObserveCounters(device.Id, device.Name, address.Address.ToString(),
                counters.BytesSent, counters.BytesReceived, Environment.TickCount64);
        }
        catch (Exception ex) when (ex is NetworkInformationException or NotSupportedException)
        {
            _last = null;
            return null;
        }
    }

    internal WifiRate ObserveCounters(string id, string name, string ip, long sent, long received, long tick)
    {
        var last = _last;
        _last = (id, ip, sent, received, tick);
        var rate = new WifiRate(id, name, ip, null);
        if (last is not { } prior || prior.Id != id || prior.Ip != ip || tick <= prior.Tick ||
            sent < prior.Sent || received < prior.Received)
        {
            _totalSent = _totalReceived = 0;
            return rate;
        }
        double seconds = (tick - prior.Tick) / 1000d;
        _totalSent += sent - prior.Sent;
        _totalReceived += received - prior.Received;
        return rate with { Reading = new BandwidthReading(DateTime.Now, (received - prior.Received) / seconds,
            (sent - prior.Sent) / seconds, _totalReceived, _totalSent) };
    }

    private static bool SameSubnet(IPAddress a, IPAddress b, IPAddress mask)
    {
        byte[] x = a.GetAddressBytes(), y = b.GetAddressBytes(), m = mask.GetAddressBytes();
        return y.Length == 4 && Enumerable.Range(0, 4).All(i => (x[i] & m[i]) == (y[i] & m[i]));
    }
}

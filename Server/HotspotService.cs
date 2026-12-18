using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using Windows.Networking;
using Windows.Networking.Connectivity;
using Windows.Networking.NetworkOperators;

namespace NetworkMonitor;

internal record WifiPeer(string Name, string Ip, string Mac);
internal record WifiState(bool On, string Ssid, uint Limit, WifiPeer[] Peers, string Traffic);
internal enum WifiCommand { Read, Enable, Disable, Configure }

internal sealed class HotspotService
{
    private (string Id, long Sent, long Received, long Tick)? _last;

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
            return new WifiPeer(
                addresses.FirstOrDefault(h => h.Type == HostNameType.DomainName)?.DisplayName ?? "Thiết bị Wi-Fi",
                addresses.FirstOrDefault(h => h.Type == HostNameType.Ipv4)?.CanonicalName ?? "—",
                c.MacAddress.ToUpperInvariant().Replace('-', ':'));
        }).ToArray() : Array.Empty<WifiPeer>();
        return new(on, config.Ssid, manager.MaxClientCount, clients, NetworkRates(clients));
    }

    // Chỉ báo tổng khi mạng con của thiết bị khớp đúng một card Wi-Fi Direct đang hoạt động.
    private string NetworkRates(WifiPeer[] clients)
    {
        const string unknown = "Chưa xác định được card phát. Không có số đo riêng cho thiết bị không cài Client.";
        try
        {
            var ips = clients.Select(c => IPAddress.TryParse(c.Ip, out var ip) ? ip : null)
                .OfType<IPAddress>().ToArray();
            var matches = NetworkInterface.GetAllNetworkInterfaces().Where(n =>
                n.OperationalStatus == OperationalStatus.Up &&
                n.Description.Contains("Wi-Fi Direct", StringComparison.OrdinalIgnoreCase) &&
                n.GetIPProperties().UnicastAddresses.Any(a => a.PrefixLength is >= 16 and <= 30 &&
                    a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork &&
                    ips.Any(ip => SameSubnet(a.Address, ip, a.IPv4Mask)))).ToArray();
            if (matches.Length != 1) { _last = null; return unknown; }
            var device = matches[0];
            var counters = device.GetIPStatistics();
            var now = Environment.TickCount64;
            var last = _last;
            _last = (device.Id, counters.BytesSent, counters.BytesReceived, now);
            if (last is not { } prior || prior.Id != device.Id || now <= prior.Tick ||
                counters.BytesSent < prior.Sent || counters.BytesReceived < prior.Received)
                return "Đang lấy mẫu từ card phát Wi-Fi…";
            double seconds = (now - prior.Tick) / 1000d;
            return $"Tổng trên card phát • Gửi {FormatHelper.FormatSpeed((counters.BytesSent - prior.Sent) / seconds)}    Nhận {FormatHelper.FormatSpeed((counters.BytesReceived - prior.Received) / seconds)}";
        }
        catch (NetworkInformationException) { _last = null; return unknown; }
    }

    private static bool SameSubnet(IPAddress a, IPAddress b, IPAddress mask)
    {
        byte[] x = a.GetAddressBytes(), y = b.GetAddressBytes(), m = mask.GetAddressBytes();
        return y.Length == 4 && Enumerable.Range(0, 4).All(i => (x[i] & m[i]) == (y[i] & m[i]));
    }
}

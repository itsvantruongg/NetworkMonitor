namespace NetworkMonitor;

// Liên kết chỉ dùng cho hiển thị. Chứng chỉ TLS vẫn là căn cứ cấp quyền duy nhất.
internal sealed record WifiLink(ClientSnapshot Client, AdapterSample? Secondary)
{
    private ClientTelemetry Main => Client.Telemetry!;
    public string Name => Secondary?.Name ?? Main.AdapterName;
    public double Download => Secondary?.Reading.DownloadBps ?? Main.DownloadBytesPerSecond;
    public double Upload => Secondary?.Reading.UploadBps ?? Main.UploadBytesPerSecond;

    private static string Normalize(string? value) =>
        (value ?? "").Replace("-", "").Replace(":", "").ToUpperInvariant();

    internal static WifiLink? Find(WifiPeer peer, IReadOnlyList<ClientSnapshot> clients)
    {
        var mac = Normalize(peer.Mac);
        if (mac.Length != 12 || !mac.All(char.IsAsciiHexDigit) || mac is "000000000000" or "FFFFFFFFFFFF")
            return null;
        var ips = peer.Ipv4Addresses;
        if (ips.Length == 0) return null;
        bool SameCard(string address, string ip) => Normalize(address) == mac && ips.Contains(ip);

        WifiLink? match = null;
        foreach (var client in clients)
        {
            if (client.Telemetry is not { } t) continue;
            if (SameCard(t.MacAddress, t.LocalIp))
            {
                if (match != null) return null;
                match = new(client, null);
            }
            foreach (var card in t.OtherAdapters ?? [])
            {
                if (!SameCard(card.Mac, card.Ip)) continue;
                if (match != null) return null;
                match = new(client, card);
            }
        }
        return match;
    }
}

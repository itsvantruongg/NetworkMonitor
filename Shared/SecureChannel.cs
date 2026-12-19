using System.Buffers.Binary;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace NetworkMonitor;

internal static class SecureChannel
{
    internal const int MaximumBytes = 512 * 1024;
    private const SslProtocols Versions = SslProtocols.Tls12 | SslProtocols.Tls13;

    internal static SslServerAuthenticationOptions ForServer(X509Certificate2 identity, Func<string, bool> allowed) => new()
    {
        ServerCertificate = identity,
        ClientCertificateRequired = true,
        EnabledSslProtocols = Versions,
        AllowRenegotiation = false,
        AllowTlsResume = false,
        RemoteCertificateValidationCallback = (_, cert, _, _) =>
            cert is X509Certificate2 peer && DeviceCertificate.ValidFor(peer, false, DateTime.Now)
            && allowed(DeviceCertificate.Pin(peer))
    };

    internal static SslClientAuthenticationOptions ForClient(X509Certificate2 identity, string expectedPin) =>
        ClientOptions(identity, pin => DeviceCertificate.IsPin(expectedPin) && pin == expectedPin);

    // Lần đầu chưa có mã đã lưu. Chỉ gửi Hello sau khi đã ghi nhận chứng chỉ của phiên TLS này.
    internal static SslClientAuthenticationOptions ForFirstContact(X509Certificate2 identity) =>
        ClientOptions(identity, _ => true);

    private static SslClientAuthenticationOptions ClientOptions(X509Certificate2 identity, Func<string, bool> validate) => new()
    {
        TargetHost = "NetworkMonitor.Server",
        EnabledSslProtocols = Versions,
        AllowRenegotiation = false,
        AllowTlsResume = false,
        ClientCertificates = new X509CertificateCollection { identity },
        LocalCertificateSelectionCallback = (_, _, _, _, _) => identity,
        RemoteCertificateValidationCallback = (_, cert, _, _) =>
            cert is X509Certificate2 peer && DeviceCertificate.ValidFor(peer, true, DateTime.Now)
            && validate(DeviceCertificate.Pin(peer))
    };

    // Một tác vụ đọc và một tác vụ ghi cho mỗi phiên. Kiểm tra độ dài trước khi cấp phát.
    public static async Task<NetworkPacket> ReadAsync(Stream stream, CancellationToken token, int seconds = 12, int limit = MaximumBytes)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        if (seconds != Timeout.Infinite) deadline.CancelAfter(TimeSpan.FromSeconds(seconds));
        byte[] header = new byte[4];
        await stream.ReadExactlyAsync(header, deadline.Token).ConfigureAwait(false);
        int size = BinaryPrimitives.ReadInt32BigEndian(header);
        if (size is <= 0 or > MaximumBytes || size > limit) throw new InvalidDataException("Độ dài bản tin ngoài giới hạn.");
        var bytes = new byte[size];
        await stream.ReadExactlyAsync(bytes, deadline.Token).ConfigureAwait(false);
        return JsonSerializer.Deserialize<NetworkPacket>(bytes, NetworkProtocol.JsonOptions)
            ?? throw new InvalidDataException("Bản tin rỗng.");
    }

    public static async Task WriteAsync(Stream stream, NetworkPacket packet, CancellationToken token)
    {
        var data = JsonSerializer.SerializeToUtf8Bytes(packet, NetworkProtocol.JsonOptions);
        // Gói có nhiều ký tự thoát có thể chạm trần 512 KiB. Giữ nguyên trang kết nối,
        // gửi bộ đếm phụ ở mẫu kế tiếp thay vì tăng giới hạn hoặc làm mất cả phiên.
        if (data.Length > MaximumBytes && packet.Telemetry?.OtherAdapters is { Length: > 0 })
        {
            packet.Telemetry = packet.Telemetry with { OtherAdapters = null };
            data = JsonSerializer.SerializeToUtf8Bytes(packet, NetworkProtocol.JsonOptions);
        }
        if (data.Length > MaximumBytes) throw new InvalidDataException("Bản tin quá lớn.");
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));
        var header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, data.Length);
        await stream.WriteAsync(header, deadline.Token).ConfigureAwait(false);
        await stream.WriteAsync(data, deadline.Token).ConfigureAwait(false);
    }

    internal static bool TextOk(string? value, int max = 128) =>
        value != null && value.Length <= max && !value.Any(char.IsControl);

    internal static bool Valid(ClientTelemetry t) =>
        (t.RouteIp == null || (t.RouteIp.Length <= 15 && System.Net.IPAddress.TryParse(t.RouteIp, out var route)
            && route.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && route.ToString() == t.RouteIp))
        && (t.CounterSource == null || TextOk(t.CounterSource, 600))
        && (t.OtherAdapters == null || t.OtherAdapters.Length <= AdapterSampler.Limit
            && t.OtherAdapters.All(a => a != null && a.Valid())
            && t.OtherAdapters.Select(a => a.Key).Distinct().Count() == t.OtherAdapters.Length)
        && TextOk(t.AdapterName) && TextOk(t.AdapterDescription, 512) && TextOk(t.LocalIp, 64)
        && TextOk(t.SubnetMask, 64) && TextOk(t.Dns, 512)
        && TextOk(t.MacAddress, 64) && TextOk(t.Gateway, 64) && t.LinkSpeedBits >= -1
        && t.DownloadBytesPerSecond is >= 0 and <= 1e15 && t.UploadBytesPerSecond is >= 0 and <= 1e15
        && t.TotalDownloadedBytes >= 0 && t.TotalUploadedBytes >= 0 && t.PingMs is >= -1 and <= 60000
        && t.Connections is { Count: <= NetworkProtocol.PageSize } && ValidPage(t) && t.Connections.All(c =>
            c != null && TextOk(c.Protocol, 12) && TextOk(c.ProcessName, 256) && TextOk(c.State, 32)
            && TextOk(c.LocalAddress, 64) && TextOk(c.RemoteAddress, 64)
            && c.LocalPort is >= 0 and <= 65535 && c.RemotePort is >= 0 and <= 65535 && c.ProcessId >= 0)
        && (t.TcpListeningPorts == null
            ? t.ListeningPortCount == null
            : t.ListeningPortCount is >= 0 and <= 65535
                && t.TcpListeningPorts.Count == Math.Min(t.ListeningPortCount.Value, NetworkProtocol.MaxPorts)
                && t.TcpListeningPorts.All(p => p is > 0 and <= 65535));

    private static bool ValidPage(ClientTelemetry t)
    {
        if (t.ConnectionCount < 0) return false;
        if (t.Page is not { } page) return t.Connections.Count == 0;
        if (t.ConnectionCount == null || page.Sequence <= 0 || page.Total < 0 ||
            page.Offset < 0 || page.CapturedAt == default) return false;
        int remaining = Math.Min(page.Total, NetworkProtocol.MaxConnections) - page.Offset;
        return (remaining > 0 || (page.Total == 0 && page.Offset == 0))
            && t.Connections.Count == Math.Min(remaining, NetworkProtocol.PageSize);
    }
}

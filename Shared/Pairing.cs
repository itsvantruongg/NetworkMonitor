using System.Buffers.Binary;
using System.Globalization;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace NetworkMonitor;

// Cam kết trước khi nhận số ngẫu nhiên của đầu kia. Cả hai đầu phải so mã qua kênh độc lập.
// Mỗi kết nối ghép chỉ dùng một lần, sau đó mở phiên mTLS mới với chứng chỉ đã kiểm tra.
internal static class Pairing
{
    internal const int TimeoutSeconds = 90;
    internal const int PacketLimit = 2048;

    private static string Digest(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(value)));

    internal static string Nonce() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    internal static string Commit(string host, string peer, string clientNonce) =>
        Digest($"NM-pair-v1|commit|{host}|{peer}|{clientNonce}");

    internal static string Code(string host, string peer, string clientNonce, string challenge)
    {
        var hash = Convert.FromHexString(Digest($"NM-pair-v1|code|{host}|{peer}|{clientNonce}|{challenge}"));
        uint value = BinaryPrimitives.ReadUInt32BigEndian(hash) % 100_000_000;
        return $"{value / 10000:0000} {value % 10000:0000}";
    }

    internal static async Task<string> ReadAsync(SslStream tls, string type, CancellationToken token, int seconds = 8)
    {
        var message = await SecureChannel.ReadAsync(tls, token, seconds, PacketLimit);
        if (message.Type != type || message.Telemetry != null ||
            message.UserName != "" || message.MachineName != "")
            throw new InvalidDataException("Ghép nối bị từ chối hoặc không hợp lệ.");
        return message.PairData ?? "";
    }

    internal static Task SendAsync(SslStream tls, string type, string? value, CancellationToken token) =>
        SecureChannel.WriteAsync(tls, new() { Type = type, PairData = value }, token);
}

// Tệp do quản trị viên chuyển qua kênh riêng. Thời hạn do Server tính bằng đồng hồ đơn điệu.
// Không dùng record để tránh vô tình đưa bí mật vào nhật ký qua ToString().
internal sealed class PairingInvite
{
    public const string Filter = "Lời mời Network Monitor (*.nminvite)|*.nminvite";
    public string Host { get; }
    public int Port { get; }
    public string Pin { get; }
    public string Secret { get; }

    internal PairingInvite(string host, int port, string pin, string secret)
    {
        if (!IPAddress.TryParse(host, out var ip) || ip.AddressFamily != AddressFamily.InterNetwork ||
            ip.ToString() != host || ip.Equals(IPAddress.Any) || ip.GetAddressBytes()[0] >= 224 ||
            port is < 1024 or > 65535 || !DeviceCertificate.IsPin(pin) || !DeviceCertificate.IsPin(secret))
            throw new InvalidDataException("Lời mời không hợp lệ.");
        Host = host;
        Port = port;
        Pin = pin.ToUpperInvariant();
        Secret = secret;
    }

    public string Encode() => $"NM1|{Host}|{Port.ToString(CultureInfo.InvariantCulture)}|{Pin}|{Secret}";

    public static PairingInvite Read(Stream input)
    {
        if (input.Length is <= 0 or > 256) throw new InvalidDataException();
        var bytes = new byte[(int)input.Length];
        input.ReadExactly(bytes);
        var fields = Encoding.ASCII.GetString(bytes).Split('|');
        if (fields.Length != 5 || fields[0] != "NM1" ||
            !int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int port))
            throw new InvalidDataException();
        return new(fields[1], port, fields[3], fields[4]);
    }
}

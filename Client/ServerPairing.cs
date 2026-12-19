using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;

namespace NetworkMonitor;

internal static class ServerPairing
{
    internal static async Task<string> RedeemAsync(PairingInvite invite, string name, X509Certificate2 identity,
        CancellationToken token)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(TimeSpan.FromSeconds(12));
        using var tcp = new TcpClient();
        await tcp.ConnectAsync(invite.Host, invite.Port, deadline.Token);
        using var tls = new SslStream(tcp.GetStream());
        await tls.AuthenticateAsClientAsync(SecureChannel.ForClient(identity, invite.Pin), deadline.Token);
        if (!tls.IsMutuallyAuthenticated) throw new AuthenticationException();
        await SecureChannel.WriteAsync(tls, new()
        {
            Type = "Invite", MachineName = name, PairData = invite.Secret
        }, deadline.Token);
        await Pairing.ReadAsync(tls, "Paired", deadline.Token);
        return invite.Pin;
    }

    internal static async Task<string> RequestAsync(string server, int port, string name, X509Certificate2 identity,
        Func<string, CancellationToken, Task<bool>> confirm, CancellationToken token)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(TimeSpan.FromSeconds(12));
        using var tcp = new TcpClient();
        await tcp.ConnectAsync(server, port, deadline.Token);
        using var tls = new SslStream(tcp.GetStream());
        await tls.AuthenticateAsClientAsync(SecureChannel.ForFirstContact(identity), deadline.Token);
        if (!tls.IsMutuallyAuthenticated || tls.RemoteCertificate == null) throw new AuthenticationException();
        string host = DeviceCertificate.Pin(tls.RemoteCertificate), peer = DeviceCertificate.Pin(identity);
        string nonce = Pairing.Nonce();
        await SecureChannel.WriteAsync(tls, new()
        {
            Type = "Pair", MachineName = name, PairData = Pairing.Commit(host, peer, nonce)
        }, deadline.Token);
        string challenge = await Pairing.ReadAsync(tls, "PairChallenge", deadline.Token);
        if (!DeviceCertificate.IsPin(challenge)) throw new AuthenticationException();
        await Pairing.SendAsync(tls, "PairReveal", nonce, deadline.Token);
        deadline.CancelAfter(TimeSpan.FromSeconds(Pairing.TimeoutSeconds));
        var reply = Pairing.ReadAsync(tls, "Paired", deadline.Token, Pairing.TimeoutSeconds);
        try
        {
            var check = confirm(Pairing.Code(host, peer, nonce, challenge), deadline.Token);
            if (await Task.WhenAny(check, reply) == reply || !await check)
                throw new AuthenticationException("Ghép nối đã bị hủy.");
            await Pairing.SendAsync(tls, "PairConfirm", null, deadline.Token);
            await reply;
            return host;
        }
        finally
        {
            deadline.Cancel();
            try { await reply; } catch (Exception) when (deadline.IsCancellationRequested) { }
        }
    }
}

// Mỗi IP/tên máy và cổng có một mã Server riêng. Không thay mã khi kết nối TLS thất bại.
internal sealed class KnownServers
{
    private readonly string _file;
    internal sealed record Entry(string Host, int Port, string Pin);
    private readonly List<Entry> _entries;
    public static KnownServers OpenDefault() => new(Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData), "NetworkMonitor", "Client"));

    public KnownServers(string folder)
    {
        _file = Path.Combine(folder, "servers.dat");
        _entries = File.Exists(_file)
            ? JsonSerializer.Deserialize<List<Entry>>(ProtectedData.Unprotect(File.ReadAllBytes(_file),
                "NetworkMonitor.Client.servers.v1"u8.ToArray(), DataProtectionScope.CurrentUser)) ?? throw new InvalidDataException()
            : [];
        if (_entries.Count > 64 || _entries.Any(e => !DeviceCertificate.IsPin(e.Pin) ||
            !SecureChannel.TextOk(e.Host, 255) || e.Port is < 1024 or > 65535)) throw new InvalidDataException();
    }

    public Entry? Last => _entries.FirstOrDefault();
    public Entry? Find(string host, int port) => _entries.FirstOrDefault(e =>
        e.Port == port && string.Equals(e.Host, host, StringComparison.OrdinalIgnoreCase));

    public void Remember(string host, int port, string pin)
    {
        if (!DeviceCertificate.IsPin(pin)) throw new ArgumentException("Mã không hợp lệ.");
        _entries.RemoveAll(e => e.Port == port && string.Equals(e.Host, host, StringComparison.OrdinalIgnoreCase));
        _entries.Insert(0, new(host, port, pin));
        if (_entries.Count > 64) _entries.RemoveAt(_entries.Count - 1);
        Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
        var data = ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(_entries),
            "NetworkMonitor.Client.servers.v1"u8.ToArray(), DataProtectionScope.CurrentUser);
        string tmp = _file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try { File.WriteAllBytes(tmp, data); File.Move(tmp, _file, true); }
        finally { if (File.Exists(tmp)) File.Delete(tmp); }
    }
}

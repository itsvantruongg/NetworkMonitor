using System.Net;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography;

namespace NetworkMonitor;

// Chỉ nhận một yêu cầu tại một thời điểm. Xác nhận cũ không thể áp dụng cho yêu cầu khác.
internal sealed class PairingWindow
{
    internal sealed record Request(string Pin, string Name, IPAddress Address, string Code)
    {
        internal readonly TaskCompletionSource<string> Accepted = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private readonly object _gate = new();
    private long _expires;
    private byte[]? _inviteHash;
    private readonly Func<long> _now;
    public PairingWindow(Func<long>? clock = null) => _now = clock ?? (() => Environment.TickCount64);
    internal bool HasInvite { get { lock (_gate) return _inviteHash != null && IsOpen; } }
    private CancellationTokenSource? _pending;
    private Request? _request;
    internal Request? Current { get { lock (_gate) return _request; } }
    internal int SecondsLeft { get { lock (_gate) return (int)Math.Max(0, (_expires - _now() + 999) / 1000); } }
    internal bool IsOpen => SecondsLeft > 0;
    internal void Open()
    {
        lock (_gate)
        {
            if (_pending != null) throw new InvalidOperationException("Đang xử lý yêu cầu trước.");
            _inviteHash = null;
            _expires = _now() + 120000;
        }
    }

    internal PairingInvite Issue(IPAddress address, int port, string pin)
    {
        var invite = new PairingInvite(address.ToString(), port, pin, Pairing.Nonce());
        lock (_gate)
        {
            Open();
            _inviteHash = SHA256.HashData(Convert.FromHexString(invite.Secret));
            return invite;
        }
    }

    internal void Close()
    {
        lock (_gate)
        {
            _expires = 0;
            _inviteHash = null;
            _request = null;
            _pending?.Cancel();
        }
    }

    // Dùng chứng chỉ từ phiên TLS, duyệt và vô hiệu hóa lời mời dưới cùng một khóa.
    private void Redeem(string secret, string peer, string name, TrustedClients trust, CancellationToken token)
    {
        var hash = SHA256.HashData(Convert.FromHexString(secret));
        lock (_gate)
        {
            token.ThrowIfCancellationRequested();
            if (!IsOpen || _inviteHash == null || !CryptographicOperations.FixedTimeEquals(hash, _inviteHash))
                throw new AuthenticationException();
            if (trust.Find(peer) == null) trust.Save(peer, name);
            Close();
        }
    }

    internal bool Decide(Request displayed, bool accept, string label)
    {
        lock (_gate)
        {
            if (!ReferenceEquals(displayed, _request) || !IsOpen || _pending?.IsCancellationRequested != false) return false;
            if (!accept) { Close(); return true; }
            return displayed.Accepted.TrySetResult(string.IsNullOrWhiteSpace(label) ? displayed.Name : label.Trim());
        }
    }

    internal async Task ExchangeAsync(SslStream tls, NetworkPacket hello, string host, string peer, IPAddress ip,
        TrustedClients trust, CancellationToken token)
    {
        if (!DeviceCertificate.IsPin(hello.PairData) || !SecureChannel.TextOk(hello.MachineName, 48)
            || string.IsNullOrWhiteSpace(hello.MachineName) || hello.UserName != "" || hello.Telemetry != null || host == peer)
            throw new InvalidDataException("Yêu cầu ghép nối không hợp lệ.");
        if (hello.Type == "Invite")
        {
            Redeem(hello.PairData!, peer, hello.MachineName, trust, token);
            await Pairing.SendAsync(tls, "Paired", null, token);
            return;
        }
        using var lease = CancellationTokenSource.CreateLinkedTokenSource(token);
        lock (_gate)
        {
            if (_pending != null || !IsOpen || _inviteHash != null) throw new AuthenticationException("Cửa sổ ghép nối đã đóng hoặc đang bận.");
            lease.CancelAfter(TimeSpan.FromSeconds(Math.Min(Pairing.TimeoutSeconds, SecondsLeft)));
            _pending = lease;
        }
        try
        {
            var challenge = Pairing.Nonce();
            await Pairing.SendAsync(tls, "PairChallenge", challenge, lease.Token);
            var nonce = await Pairing.ReadAsync(tls, "PairReveal", lease.Token);
            if (!DeviceCertificate.IsPin(nonce) || Pairing.Commit(host, peer, nonce) != hello.PairData)
                throw new AuthenticationException("Không khớp phiên ghép nối.");
            var prompt = new Request(peer, hello.MachineName, ip, Pairing.Code(host, peer, nonce, challenge));
            lock (_gate)
            {
                lease.Token.ThrowIfCancellationRequested();
                _request = prompt;
            }
            await Pairing.ReadAsync(tls, "PairConfirm", lease.Token, Pairing.TimeoutSeconds);
            string name = await prompt.Accepted.Task.WaitAsync(lease.Token);
            lock (_gate)
            {
                lease.Token.ThrowIfCancellationRequested();
                if (!IsOpen || !ReferenceEquals(_request, prompt)) throw new AuthenticationException();
                if (trust.Find(peer) == null) trust.Save(peer, name);
                _expires = 0;
            }
            await Pairing.SendAsync(tls, "Paired", null, lease.Token);
        }
        finally
        {
            lock (_gate)
            {
                _request = null;
                _pending = null;
            }
        }
    }
}

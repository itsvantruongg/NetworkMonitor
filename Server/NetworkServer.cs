using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace NetworkMonitor;

internal enum AuditKind { Client = 1, Access, Wifi, Server }
internal sealed record AuditEntry(DateTime Time, AuditKind Kind, string Message)
{
    public override string ToString() => $"{Time:dd/MM HH:mm:ss}   {Message}";
}

// Chỉ giao diện quản trị cục bộ được gọi các thao tác thay đổi trạng thái.
internal sealed class NetworkServer : IAsyncDisposable
{
    private readonly object _gate = new();
    private readonly Dictionary<string, Session> _sessions = new();
    private readonly Channel<AuditEntry> _events = Channel.CreateBounded<AuditEntry>(new BoundedChannelOptions(256)
    {
        FullMode = BoundedChannelFullMode.DropOldest
    });
    private CancellationTokenSource? _stop;
    private Task? _acceptLoop;
    private TrustedClients? _trust;
    internal PairingWindow PairingWindow { get; } = new();
    public bool IsRunning => _acceptLoop is { IsCompleted: false } && _stop is { IsCancellationRequested: false };
    public bool HasListener => _stop != null;
    public void Log(string message, AuditKind kind = AuditKind.Server) => _events.Writer.TryWrite(new(DateTime.Now, kind, message));
    public bool TryReadLog(out AuditEntry? line) => _events.Reader.TryRead(out line);

    public IReadOnlyList<ClientSnapshot> GetClients()
    {
        lock (_gate) return _sessions.Values.Where(s => !s.Ending)
            .Select(s => s.Snapshot()).OrderBy(c => c.MachineName).ToArray();
    }

    public void Start(IPAddress local, int port, IPNetwork source, X509Certificate2 identity, TrustedClients trust,
        bool automatic = false)
    {
        if (HasListener) throw new InvalidOperationException("Hãy dừng phiên trước.");
        if (local.AddressFamily != AddressFamily.InterNetwork || local.Equals(IPAddress.Any)
            || local.Equals(IPAddress.Broadcast) || source.BaseAddress.AddressFamily != AddressFamily.InterNetwork
            || source.PrefixLength < 8 || port is < 1024 or > 65535
            || !identity.HasPrivateKey || !DeviceCertificate.ValidFor(identity, true, DateTime.Now))
            throw new ArgumentException("Kiểm tra IPv4, mạng nguồn, cổng và chứng chỉ.");
        var listener = new TcpListener(local, port) { ExclusiveAddressUse = true };
        listener.Start(32);
        _stop = new CancellationTokenSource();
        _trust = trust;
        var token = _stop.Token;
        _acceptLoop = Task.Run(() => AcceptAsync(listener, source, identity, trust, automatic, token));
        Log($"Đã bật TLS tại {local}:{port} • Nguồn {source}");
    }

    private async Task AcceptAsync(TcpListener listener, IPNetwork source, X509Certificate2 identity,
        TrustedClients trust, bool automatic, CancellationToken token)
    {
        // Chỉ vòng lặp này ghi danh sách tác vụ và bộ đếm. Giới hạn cả phiên chưa xác thực.
        var workers = new List<Task>();
        var attempts = new Dictionary<IPAddress, int>();
        long nextWindow = Environment.TickCount64 + 10000;
        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(token);
        try
        {
            while (!token.IsCancellationRequested)
            {
                var tcp = await listener.AcceptTcpClientAsync(token);
                var ip = ((IPEndPoint)tcp.Client.RemoteEndPoint!).Address;
                workers.RemoveAll(t => t.IsCompleted);
                if (Environment.TickCount64 >= nextWindow)
                {
                    attempts.Clear();
                    nextWindow = Environment.TickCount64 + 10000;
                }
                if (!source.Contains(ip) || workers.Count >= 32 ||
                    (!attempts.ContainsKey(ip) && attempts.Count >= 128) || attempts.GetValueOrDefault(ip) >= 8)
                {
                    tcp.Dispose();
                    Log($"Từ chối {ip} • ngoài phạm vi hoặc vượt giới hạn", AuditKind.Access);
                    continue;
                }
                attempts[ip] = attempts.GetValueOrDefault(ip) + 1;
                workers.Add(HandleAsync(tcp, ip, identity, trust, automatic, lifetime.Token));
            }
        }
        catch (Exception ex) when (ex is SocketException or OperationCanceledException or ObjectDisposedException)
        {
            if (!token.IsCancellationRequested) Log($"Dừng nhận kết nối • {ex.Message}");
        }
        finally
        {
            listener.Stop();
            lifetime.Cancel();
            await Task.WhenAll(workers);
        }
    }

    private async Task HandleAsync(TcpClient tcp, IPAddress ip, X509Certificate2 identity,
        TrustedClients trust, bool automatic, CancellationToken token)
    {
        Session? session = null;
        using var connection = tcp;
        try
        {
            tcp.NoDelay = true;
            using var tls = new SslStream(tcp.GetStream());
            using var auth = CancellationTokenSource.CreateLinkedTokenSource(token);
            auth.CancelAfter(TimeSpan.FromSeconds(8));
            await tls.AuthenticateAsServerAsync(SecureChannel.ForServer(identity, pin =>
                automatic || trust.Get(pin) != null || PairingWindow.IsOpen), auth.Token);
            if (!tls.IsMutuallyAuthenticated || tls.RemoteCertificate == null) throw new AuthenticationException();
            string id = DeviceCertificate.Pin(tls.RemoteCertificate);
            var expires = ((X509Certificate2)tls.RemoteCertificate).NotAfter;
            var hello = await SecureChannel.ReadAsync(tls, auth.Token, limit: Pairing.PacketLimit);
            if (trust.Get(id)?.Blocked == true)
            {
                await Pairing.SendAsync(tls, "Blocked", null, auth.Token);
                return;
            }
            if (hello.Type is "Pair" or "Invite")
            {
                await PairingWindow.ExchangeAsync(tls, hello, DeviceCertificate.Pin(identity), id, ip, trust, token);
                Log($"Đã ghép nối {ip}", AuditKind.Access);
                return;
            }
            // Lần đầu chỉ trao đổi tín hiệu sẵn sàng. Client lưu chứng chỉ trước khi gửi tên máy.
            if (hello.Type == "Connect")
            {
                if (hello.MachineName != "" || hello.UserName != "" || hello.PairData != null || hello.Telemetry != null)
                    throw new InvalidDataException();
                bool ready = automatic || trust.Find(id) != null;
                await Pairing.SendAsync(tls, ready ? "Ready" : "ManualRequired", null, auth.Token);
                if (!ready) return;
                hello = await SecureChannel.ReadAsync(tls, auth.Token, limit: Pairing.PacketLimit);
            }
            if (hello.Type != "Hello" || hello.PairData != null || hello.Telemetry != null || !SecureChannel.TextOk(hello.UserName)
                || !SecureChannel.TextOk(hello.MachineName, 64)) throw new InvalidDataException();

            string rejection = "Rejected";
            lock (_gate)
            {
                // Chặn và mở phiên dùng chung khóa để không lọt phiên đang xác thực.
                if (!_sessions.ContainsKey(id) && trust.Admit(id, hello.MachineName, automatic, out rejection) is { } name)
                {
                    session = new Session(id, name, hello.MachineName, hello.UserName, ip.ToString());
                    _sessions.Add(id, session);
                }
            }
            if (session == null)
            {
                await Pairing.SendAsync(tls, rejection, null, auth.Token);
                return;
            }
            Log($"Đã kết nối {session.Name} • {ip}", AuditKind.Client);
            await SecureChannel.WriteAsync(tls, new() { Type = "Welcome" }, token);
            using var receive = CancellationTokenSource.CreateLinkedTokenSource(token, session.End.Token);
            try
            {
                long nextWindow = Environment.TickCount64 + 1000;
                int samples = 0;
                var connections = new ConnectionAssembler();
                while (!receive.IsCancellationRequested)
                {
                    var packet = await SecureChannel.ReadAsync(tls, receive.Token);
                    if (packet.Type == "Goodbye") return;
                    if (DateTime.Now >= expires || DateTime.Now >= identity.NotAfter)
                        throw new AuthenticationException();
                    if (Environment.TickCount64 >= nextWindow)
                    {
                        samples = 0;
                        nextWindow = Environment.TickCount64 + 1000;
                    }
                    if (++samples > 4 || packet.Type != "Telemetry" || packet.PairData != null || packet.Telemetry is not { } data
                        || !SecureChannel.Valid(data)) throw new InvalidDataException();
                    var snapshot = connections.Accept(data);
                    lock (_gate)
                    {
                        if (!session.Ending) session.Update(snapshot);
                    }
                }
            }
            catch (OperationCanceledException) when (session.Ending && !token.IsCancellationRequested) { }
            if (session.Ending && !token.IsCancellationRequested)
                await SecureChannel.WriteAsync(tls, new() { Type = session.Revoked ? "Revoked" : "Disconnect" }, token);
        }
        catch (Exception ex)
        {
            if (!token.IsCancellationRequested && session?.Ending != true)
                Log($"Đóng kết nối {ip} • {ex.GetType().Name}", AuditKind.Client);
        }
        finally
        {
            if (session != null)
            {
                lock (_gate)
                {
                    if (_sessions.GetValueOrDefault(session.Id) == session) _sessions.Remove(session.Id);
                    session.End.Dispose();
                }
                session.Done.TrySetResult();
                Log($"Đã đóng phiên {session.Name} • {ip}", AuditKind.Client);
            }
        }
    }

    public Task DisconnectAsync(string id, Guid sessionId)
    {
        lock (_gate)
        {
            if (!_sessions.TryGetValue(id, out var current) || current.SessionId != sessionId)
                return Task.CompletedTask;
            current.End.Cancel();
            return current.Done.Task;
        }
    }

    public Task RevokeAsync(TrustedClients trust, string pin)
    {
        lock (_gate)
        {
            if (_trust != null && _trust != trust) throw new InvalidOperationException();
            PairingWindow.Close();
            trust.SetBlocked(pin, true);
            if (!_sessions.TryGetValue(pin, out var session)) return Task.CompletedTask;
            session.Revoked = true;
            session.End.Cancel();
            return session.Done.Task;
        }
    }

    public async Task StopAsync()
    {
        var stop = _stop;
        if (stop == null) return;
        PairingWindow.Close();
        stop.Cancel();
        try { await _acceptLoop!; }
        finally
        {
            if (ReferenceEquals(stop, _stop))
            {
                _stop = null;
                _acceptLoop = null;
                _trust = null;
                stop.Dispose();
                Log("Đã dừng máy chủ TLS");
            }
        }
    }

    public ValueTask DisposeAsync() => new(StopAsync());

    private sealed class Session(string id, string name, string reportedName, string user, string ip)
    {
        public readonly string Id = id;
        public readonly string Name = name;
        public readonly Guid SessionId = Guid.NewGuid();
        public readonly CancellationTokenSource End = new();
        public volatile bool Revoked;
        public bool Ending => End.IsCancellationRequested;
        public readonly TaskCompletionSource Done = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly DateTime _connected = DateTime.Now;
        private ClientTelemetry? _latest;
        private DateTime _seen = DateTime.Now;

        public void Update(ClientTelemetry data)
        {
            _latest = data;
            _seen = DateTime.Now;
        }

        public ClientSnapshot Snapshot() => new()
        {
            ClientId = Id, SessionId = SessionId, MachineName = Name, ReportedName = reportedName, UserName = user, IpAddress = ip,
            ConnectedAt = _connected, LastSeen = _seen, Telemetry = _latest
        };
    }
}

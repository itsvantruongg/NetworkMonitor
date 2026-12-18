using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NetworkMonitor;

/// <summary>TCP server nhận telemetry của Client và quản lý các phiên đang kết nối.</summary>
public sealed class NetworkServer : IAsyncDisposable
{
    private readonly ConcurrentDictionary<string, ClientSession> _sessions = new();
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _acceptTask;

    public bool IsRunning { get; private set; }
    public int ConnectedCount => _sessions.Count;

    public void Start()
    {
        if (IsRunning) return;
        _cts = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Any, NetworkProtocol.TcpPort);
        _listener.Start(100);
        IsRunning = true;
        _acceptTask = Task.Run(() => AcceptLoopAsync(_cts.Token));
    }

    public IReadOnlyList<ClientSnapshot> GetClients() => _sessions.Values
        .Select(s => s.CreateSnapshot())
        .OrderBy(s => s.MachineName, StringComparer.OrdinalIgnoreCase)
        .ToList();

    public async Task DisconnectClientAsync(string clientId, string reason = "Phiên giám sát đã bị ngắt bởi quản trị viên Server.")
    {
        if (!_sessions.TryGetValue(clientId, out var session)) return;

        try
        {
            // Gửi lệnh ngắt và chờ Client xác nhận đã nhận lệnh trước khi đóng TCP.
            // Cách này tránh đóng socket quá sớm khiến Client chưa kịp xử lý lệnh.
            await session.SendAsync(new NetworkPacket
            {
                Type = "Disconnect",
                Message = reason,
                ClientId = clientId
            });
            await session.WaitForDisconnectAckAsync(TimeSpan.FromSeconds(3));
        }
        catch (IOException) { /* Client có thể đã tự mất kết nối. */ }
        catch (SocketException) { /* Socket có thể đã đóng ở phía Client. */ }
        catch (ObjectDisposedException) { /* Phiên đã được dọn bởi luồng nhận. */ }

        if (_sessions.TryGetValue(clientId, out var current) && ReferenceEquals(current, session))
            _sessions.TryRemove(clientId, out _);

        session.Close();
    }

    private async Task AcceptLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && _listener != null)
        {
            TcpClient tcp;
            try { tcp = await _listener.AcceptTcpClientAsync(cancellationToken); }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException) when (cancellationToken.IsCancellationRequested) { break; }

            _ = Task.Run(() => HandleClientAsync(tcp, cancellationToken), CancellationToken.None);
        }
    }

    private async Task HandleClientAsync(TcpClient tcp, CancellationToken serverToken)
    {
        string? clientId = null;
        ClientSession? session = null;
        try
        {
            tcp.NoDelay = true;
            using (tcp)
            using (var stream = tcp.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8, false, 16 * 1024, leaveOpen: true))
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false), 16 * 1024, leaveOpen: true) { AutoFlush = true })
            {
                string? helloLine = await reader.ReadLineAsync(serverToken);
                NetworkPacket? hello = helloLine == null ? null : NetworkProtocol.Deserialize(helloLine);
                if (hello?.Type != "Hello" || string.IsNullOrWhiteSpace(hello.ClientId)) return;
                clientId = hello.ClientId;

                session = new ClientSession(
                    clientId,
                    string.IsNullOrWhiteSpace(hello.MachineName) ? "Unknown" : hello.MachineName,
                    string.IsNullOrWhiteSpace(hello.UserName) ? "Unknown" : hello.UserName,
                    tcp.Client.RemoteEndPoint as IPEndPoint,
                    tcp,
                    writer);

                if (!_sessions.TryAdd(clientId, session))
                {
                    await writer.WriteLineAsync(NetworkProtocol.Serialize(new NetworkPacket
                    {
                        Type = "Rejected",
                        Message = "Máy Client này đã có một phiên kết nối khác."
                    }));
                    session = null;
                    return;
                }

                await writer.WriteLineAsync(NetworkProtocol.Serialize(new NetworkPacket { Type = "Welcome", Message = "Đã kết nối tới Server." }));

                while (!serverToken.IsCancellationRequested)
                {
                    string? line = await reader.ReadLineAsync(serverToken);
                    if (line == null) break;
                    NetworkPacket? packet = NetworkProtocol.Deserialize(line);
                    if (packet?.Type == "Telemetry" && packet.Telemetry != null)
                        session.UpdateTelemetry(packet.Telemetry);
                    else if (packet?.Type == "DisconnectAck")
                    {
                        session.ConfirmDisconnectAcknowledged();
                        break;
                    }
                    else if (packet?.Type == "Goodbye")
                        break;
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }
        catch (SocketException) { }
        catch (ObjectDisposedException) { }
        catch (Exception) { /* Một Client lỗi định dạng không được làm dừng Server. */ }
        finally
        {
            if (clientId != null && session != null &&
                _sessions.TryGetValue(clientId, out var current) && ReferenceEquals(current, session))
                _sessions.TryRemove(clientId, out _);
            session?.Close();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (!IsRunning) return;
        IsRunning = false;
        _cts?.Cancel();
        _listener?.Stop();
        foreach (var pair in _sessions.ToArray())
        {
            _sessions.TryRemove(pair.Key, out _);
            pair.Value.Close();
        }

        try
        {
            if (_acceptTask != null) await _acceptTask;
        }
        catch { }
        _cts?.Dispose();
        _cts = null;
        _listener = null;
    }

    private sealed class ClientSession
    {
        private readonly object _sync = new();
        private readonly StreamWriter _writer;
        private readonly SemaphoreSlim _writeLock = new(1, 1);
        private readonly TaskCompletionSource<bool> _disconnectAcknowledged =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        private ClientTelemetry? _telemetry;
        private DateTime _lastSeen = DateTime.Now;
        private readonly TcpClient _tcp;
        private int _closed;

        public string ClientId { get; }
        public string MachineName { get; }
        public string UserName { get; }
        public string IpAddress { get; }
        public DateTime ConnectedAt { get; } = DateTime.Now;

        public ClientSession(string clientId, string machineName, string userName, IPEndPoint? remote, TcpClient tcp, StreamWriter writer)
        {
            ClientId = clientId;
            MachineName = machineName;
            UserName = userName;
            IpAddress = (remote?.Address ?? IPAddress.None).MapToIPv4().ToString();
            _tcp = tcp;
            _writer = writer;
        }

        public void UpdateTelemetry(ClientTelemetry telemetry)
        {
            lock (_sync)
            {
                _telemetry = telemetry;
                _lastSeen = DateTime.Now;
            }
        }

        public ClientSnapshot CreateSnapshot()
        {
            lock (_sync)
            {
                return new ClientSnapshot
                {
                    ClientId = ClientId,
                    MachineName = MachineName,
                    UserName = UserName,
                    IpAddress = IpAddress,
                    ConnectedAt = ConnectedAt,
                    LastSeen = _lastSeen,
                    Telemetry = _telemetry
                };
            }
        }

        public async Task SendAsync(NetworkPacket packet)
        {
            await _writeLock.WaitAsync();
            try { await _writer.WriteLineAsync(NetworkProtocol.Serialize(packet)); }
            finally { _writeLock.Release(); }
        }

        public void ConfirmDisconnectAcknowledged() => _disconnectAcknowledged.TrySetResult(true);

        public async Task<bool> WaitForDisconnectAckAsync(TimeSpan timeout)
        {
            try
            {
                return await _disconnectAcknowledged.Task.WaitAsync(timeout);
            }
            catch (TimeoutException)
            {
                return false;
            }
        }

        public void Close()
        {
            if (Interlocked.Exchange(ref _closed, 1) != 0)
                return;

            // Đánh thức thao tác chờ nếu Client tự mất kết nối trước khi xác nhận.
            _disconnectAcknowledged.TrySetResult(false);
            try { _tcp.Close(); } catch { }
            // Không Dispose semaphore ở đây: luồng nhận và luồng gửi có thể vừa
            // đồng thời kết thúc khi Client gửi DisconnectAck.
        }
    }
}

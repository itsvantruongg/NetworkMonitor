using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Security.Cryptography;
using NetworkMonitor.Server.Data;
using NetworkMonitor.Shared;

namespace NetworkMonitor.Server.Services;

/// <summary>TCP listener: authenticates registered agents, receives telemetry and persists it to MSSQL.</summary>
public sealed class NetworkServer : IDisposable
{
    private readonly SqlRepository _repository;
    private readonly int _port;
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private readonly ConcurrentDictionary<string, DateTime> _lastAlertUtc = new();
    private readonly ConcurrentDictionary<string, DateTime> _lastNetworkAlertUtc = new();
    private readonly ConcurrentDictionary<string, ConcurrentQueue<bool>> _pingWindows = new();
    private readonly ConcurrentDictionary<string, string> _lastPortSets = new();
    private readonly ConcurrentDictionary<string, TcpClient> _sessions = new();
    private MonitorSettings _settings = new();

    public event Action? Updated;
    public bool IsRunning => _listener != null;
    public int Port => _port;

    public NetworkServer(SqlRepository repository, int port)
    {
        _repository = repository;
        _port = port;
        try { _settings = repository.GetSettings(); } catch { }
    }

    public void Start()
    {
        if (_listener != null) return;
        _cts = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Any, _port);
        _listener.Start(100);
        _ = AcceptLoopAsync(_cts.Token);
    }

    public void UpdateSettings(MonitorSettings settings) => _settings = settings;

    private async Task AcceptLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && _listener != null)
        {
            try
            {
                var client = await _listener.AcceptTcpClientAsync(cancellationToken);
                client.NoDelay = true;
                _ = Task.Run(() => HandleClientAsync(client, cancellationToken), CancellationToken.None);
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException) when (cancellationToken.IsCancellationRequested) { break; }
            catch (Exception ex) { SafeLog("SERVER", $"Accept error: {ex.Message}"); }
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken serverToken)
    {
        string? authenticatedDeviceId = null;
        string? username = null;
        string remoteIp = (client.Client.RemoteEndPoint as IPEndPoint)?.Address.ToString() ?? "Unknown";
        using var authTimeout = CancellationTokenSource.CreateLinkedTokenSource(serverToken);
        authTimeout.CancelAfter(TimeSpan.FromSeconds(20));
        try
        {
            using (client)
            using (var stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8, false, 8192, leaveOpen: true))
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false), 8192, leaveOpen: true) { AutoFlush = true })
            {
                string? firstLine = await reader.ReadLineAsync(authTimeout.Token);
                if (string.IsNullOrWhiteSpace(firstLine)) return;
                AgentMessage? request;
                try { request = ProtocolJson.Deserialize<AgentMessage>(firstLine); }
                catch { await SendAuthResultAsync(writer, false, "Invalid protocol message"); return; }
                if (request == null || (request.Type != "register" && request.Type != "login"))
                {
                    await SendAuthResultAsync(writer, false, "Authentication request is required");
                    return;
                }

                username = (request.Username ?? "").Trim();
                string deviceId = (request.DeviceId ?? "").Trim();
                if (deviceId.Length < 8 || deviceId.Length > 64 || string.IsNullOrWhiteSpace(username))
                {
                    await SendAuthResultAsync(writer, false, "Invalid username or device identifier");
                    return;
                }

                if (request.Type == "register")
                {
                    string email = (request.Email ?? "").Trim();
                    if (username.Length < 4 || username.Length > 80 || email.Length < 5 || email.Length > 200 || !email.Contains('@'))
                    {
                        await SendAuthResultAsync(writer, false, "Username must have 4+ characters and email must be valid");
                        return;
                    }
                    try
                    {
                        byte[] salt = Convert.FromBase64String(request.AuthSalt ?? "");
                        byte[] verifier = Convert.FromBase64String(request.AuthVerifier ?? "");
                        if (salt.Length != 16 || verifier.Length != 32) throw new FormatException("Invalid credential payload");
                        _repository.CreateUser(username, email, verifier, salt);
                    }
                    catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is 2601 or 2627)
                    {
                        await SendAuthResultAsync(writer, false, "This username is already registered");
                        return;
                    }
                    catch (FormatException)
                    {
                        await SendAuthResultAsync(writer, false, "Invalid registration credential payload");
                        return;
                    }
                }
                else
                {
                    var user = _repository.FindUser(username);
                    if (user == null)
                    {
                        await SendAuthResultAsync(writer, false, "Incorrect username or password");
                        return;
                    }
                    byte[] nonce = RandomNumberGenerator.GetBytes(32);
                    await writer.WriteLineAsync(ProtocolJson.Serialize(new AgentMessage
                    {
                        Type = "auth-challenge", Success = true, AuthSalt = Convert.ToBase64String(user.PasswordSalt),
                        AuthNonce = Convert.ToBase64String(nonce), Message = "Complete authentication challenge"
                    }));
                    string? proofLine = await reader.ReadLineAsync(authTimeout.Token);
                    AgentMessage? proofMessage = string.IsNullOrWhiteSpace(proofLine) ? null : ProtocolJson.Deserialize<AgentMessage>(proofLine);
                    byte[] proof;
                    try { proof = Convert.FromBase64String(proofMessage?.AuthProof ?? ""); }
                    catch { proof = Array.Empty<byte>(); }
                    if (proofMessage?.Type != "auth-proof" || !CredentialCrypto.VerifyProof(user.PasswordHash, nonce, proof))
                    {
                        await SendAuthResultAsync(writer, false, "Incorrect username or password");
                        return;
                    }
                }

                if (_repository.IsDeviceOwnedByAnotherUser(deviceId, username))
                {
                    await SendAuthResultAsync(writer, false, "This Device ID is already linked to another account");
                    return;
                }

                authenticatedDeviceId = deviceId;
                if (_sessions.TryGetValue(deviceId, out var previousSession) && !ReferenceEquals(previousSession, client))
                {
                    try { previousSession.Close(); } catch { }
                }
                _sessions[deviceId] = client;
                _repository.UpsertDevice(deviceId, username, request.DeviceName ?? request.MachineName ?? deviceId,
                    request.MachineName ?? "Unknown", remoteIp, request.MacAddress ?? "N/A", request.OsVersion, "Online");
                _repository.AddLog("AUTH", $"Client '{username}' connected from {remoteIp}", deviceId);
                _repository.AddEvent("DEVICE_ONLINE", "Info", $"{request.DeviceName ?? request.MachineName} connected from {remoteIp}", deviceId);
                await SendAuthResultAsync(writer, true, "Connected to Network Monitor Server");
                Updated?.Invoke();

                while (!serverToken.IsCancellationRequested && client.Connected)
                {
                    string? line = await reader.ReadLineAsync(serverToken);
                    if (line == null) break;
                    AgentMessage? message;
                    try { message = ProtocolJson.Deserialize<AgentMessage>(line); }
                    catch { continue; }
                    if (message?.Type != "metric" || message.Metrics == null || message.DeviceId != authenticatedDeviceId)
                        continue;

                    // IP is always taken from the TCP peer endpoint, not the value claimed by the Agent.
                    message.Metrics.IpAddress = remoteIp;
                    _repository.SaveMetric(authenticatedDeviceId, message.Metrics);
                    string currentDeviceName = request.DeviceName ?? request.MachineName ?? deviceId;
                    EvaluateThresholds(authenticatedDeviceId, currentDeviceName, message.Metrics);
                    EvaluateGatewayProbeLoss(authenticatedDeviceId, currentDeviceName, message.Metrics.PingMs);
                    EvaluateListeningPortChanges(authenticatedDeviceId, currentDeviceName, message.Metrics.ListeningPorts);
                    Updated?.Invoke();
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }
        catch (SocketException) { }
        catch (Exception ex)
        {
            SafeLog("AGENT", $"Connection {remoteIp} error: {ex.Message}", authenticatedDeviceId);
        }
        finally
        {
            if (authenticatedDeviceId != null && _sessions.TryGetValue(authenticatedDeviceId, out var currentSession) && ReferenceEquals(currentSession, client))
            {
                _sessions.TryRemove(authenticatedDeviceId, out _);
                try
                {
                    _repository.SetDeviceStatus(authenticatedDeviceId, "Offline");
                    _repository.AddLog("CONNECTION", $"Client disconnected ({remoteIp})", authenticatedDeviceId);
                    _repository.AddEvent("DEVICE_OFFLINE", "Warning", $"Agent connection closed: {remoteIp}", authenticatedDeviceId);
                }
                catch { }
                Updated?.Invoke();
            }
        }
    }

    private static Task SendAuthResultAsync(StreamWriter writer, bool success, string message) =>
        writer.WriteLineAsync(ProtocolJson.Serialize(new AgentMessage { Type = "auth-result", Success = success, Message = message }));


    private void EvaluateListeningPortChanges(string deviceId, string deviceName, List<int> listeningPorts)
    {
        string current = string.Join(",", listeningPorts.Distinct().OrderBy(port => port));
        if (!_lastPortSets.TryGetValue(deviceId, out var previous))
        {
            _lastPortSets[deviceId] = current;
            return;
        }
        if (string.Equals(previous, current, StringComparison.Ordinal)) return;
        _lastPortSets[deviceId] = current;
        var oldPorts = previous.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(p => int.TryParse(p, out int n) ? n : -1).Where(p => p > 0).ToHashSet();
        var newPorts = current.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(p => int.TryParse(p, out int n) ? n : -1).Where(p => p > 0).ToHashSet();
        int[] opened = newPorts.Except(oldPorts).OrderBy(p => p).ToArray();
        int[] closed = oldPorts.Except(newPorts).OrderBy(p => p).ToArray();
        try
        {
            if (opened.Length > 0)
            {
                string message = $"{deviceName}: newly listening TCP ports detected: {string.Join(", ", opened)}";
                _repository.AddEvent("NEW_LISTENING_PORT", "Warning", message, deviceId);
                _repository.AddLog("PORT_CHANGE", message, deviceId);
            }
            if (closed.Length > 0)
            {
                string message = $"{deviceName}: listening ports no longer present: {string.Join(", ", closed)}";
                _repository.AddEvent("LISTENING_PORT_CLOSED", "Info", message, deviceId);
                _repository.AddLog("PORT_CHANGE", message, deviceId);
            }
        }
        catch { }
    }

    private void EvaluateGatewayProbeLoss(string deviceId, string deviceName, double pingMs)
    {
        var window = _pingWindows.GetOrAdd(deviceId, _ => new ConcurrentQueue<bool>());
        window.Enqueue(pingMs >= 0);
        while (window.Count > 10) window.TryDequeue(out _);
        int count = window.Count;
        if (count < 5) return;
        int failed = window.Count(success => !success);
        double lossPercent = failed * 100.0 / count;
        if (lossPercent < 30) return;
        DateTime now = DateTime.UtcNow;
        if (_lastNetworkAlertUtc.TryGetValue(deviceId, out var last) && now - last < TimeSpan.FromMinutes(5)) return;
        _lastNetworkAlertUtc[deviceId] = now;
        string description = $"{deviceName}: {failed}/{count} gateway ICMP probes failed ({lossPercent:F0}% estimated probe loss in the rolling window).";
        try
        {
            _repository.AddEvent("GATEWAY_PROBE_LOSS", "Warning", description, deviceId);
            _repository.AddLog("NETWORK_HEALTH", description, deviceId);
            Updated?.Invoke();
        }
        catch { }
    }

    private void EvaluateThresholds(string deviceId, string deviceName, AgentMetrics metric)
    {
        var exceeded = new List<string>();
        if (metric.CpuPercent >= _settings.CpuWarningPercent) exceeded.Add($"CPU {metric.CpuPercent:F0}%");
        if (metric.MemoryPercent >= _settings.MemoryWarningPercent) exceeded.Add($"RAM {metric.MemoryPercent:F0}%");
        double bandwidthMbps = (metric.DownloadBps + metric.UploadBps) * 8 / 1_000_000;
        if (bandwidthMbps >= _settings.BandwidthWarningMbps) exceeded.Add($"Bandwidth {bandwidthMbps:F1} Mbps");
        if (exceeded.Count == 0) return;

        DateTime now = DateTime.UtcNow;
        if (_lastAlertUtc.TryGetValue(deviceId, out var last) && now - last < TimeSpan.FromMinutes(5)) return;
        _lastAlertUtc[deviceId] = now;
        string description = $"{deviceName}: threshold exceeded ({string.Join(", ", exceeded)})";
        try
        {
            _repository.AddEvent("THRESHOLD_EXCEEDED", "Warning", description, deviceId);
            _repository.AddLog("ALERT", description, deviceId);
            Updated?.Invoke();
        }
        catch { }
    }

    private void SafeLog(string category, string message, string? deviceId = null)
    {
        try { _repository.AddLog(category, message, deviceId); } catch { }
    }

    public void Dispose()
    {
        try { _cts?.Cancel(); _listener?.Stop(); } catch { }
        foreach (var session in _sessions.Values) try { session.Close(); } catch { }
        _listener = null;
        _cts?.Dispose();
    }
}

using System.Net.Sockets;
using System.Text;
using NetworkMonitor.Shared;

namespace NetworkMonitor.Client.Services;

public sealed class AgentConnection : IDisposable
{
    private readonly TcpClient _client;
    private readonly StreamWriter _writer;
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    public bool IsConnected => _client.Connected;

    private AgentConnection(TcpClient client, StreamWriter writer) { _client = client; _writer = writer; }

    public static async Task<AgentConnection> AuthenticateAsync(ClientConnectionSettings settings, string type,
        string username, string password, string? email, string deviceId, string deviceName, CancellationToken cancellationToken = default)
    {
        var client = new TcpClient { NoDelay = true };
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(8));
            await client.ConnectAsync(settings.ServerHost, settings.ServerPort, timeout.Token);
            var stream = client.GetStream();
            var writer = new StreamWriter(stream, new UTF8Encoding(false), 8192, leaveOpen: true) { AutoFlush = true };
            using var reader = new StreamReader(stream, Encoding.UTF8, false, 8192, leaveOpen: true);
            var request = new AgentMessage
            {
                Type = type, Username = username, Email = email,
                DeviceId = deviceId, DeviceName = deviceName, MachineName = Environment.MachineName,
                IpAddress = AgentMetricsCollector.GetLocalIp(), MacAddress = AgentMetricsCollector.GetPrimaryMac(),
                OsVersion = Environment.OSVersion.ToString()
            };
            if (type == "register")
            {
                var (verifier, salt) = CredentialCrypto.CreateVerifier(password);
                request.AuthSalt = Convert.ToBase64String(salt);
                request.AuthVerifier = Convert.ToBase64String(verifier);
            }
            await writer.WriteLineAsync(ProtocolJson.Serialize(request));
            string? responseLine = await reader.ReadLineAsync(timeout.Token);
            if (string.IsNullOrWhiteSpace(responseLine)) throw new IOException("Server closed the connection before responding.");
            var response = ProtocolJson.Deserialize<AgentMessage>(responseLine);
            if (response?.Type == "auth-challenge" && type == "login")
            {
                byte[] salt = Convert.FromBase64String(response.AuthSalt ?? "");
                byte[] nonce = Convert.FromBase64String(response.AuthNonce ?? "");
                byte[] verifier = CredentialCrypto.DeriveVerifier(password, salt);
                byte[] proof = CredentialCrypto.CreateProof(verifier, nonce);
                await writer.WriteLineAsync(ProtocolJson.Serialize(new AgentMessage { Type = "auth-proof", AuthProof = Convert.ToBase64String(proof) }));
                responseLine = await reader.ReadLineAsync(timeout.Token);
                response = string.IsNullOrWhiteSpace(responseLine) ? null : ProtocolJson.Deserialize<AgentMessage>(responseLine);
            }
            if (response == null || response.Type != "auth-result" || !response.Success)
                throw new InvalidOperationException(response?.Message ?? "Authentication failed.");
            return new AgentConnection(client, writer);
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    public async Task SendMetricsAsync(string deviceId, AgentMetrics metrics, CancellationToken cancellationToken = default)
    {
        if (!_client.Connected) throw new IOException("The connection to the monitoring server is closed.");
        var message = new AgentMessage { Type = "metric", DeviceId = deviceId, Metrics = metrics, TimestampUtc = DateTime.UtcNow };
        await _writeLock.WaitAsync(cancellationToken);
        try { await _writer.WriteLineAsync(ProtocolJson.Serialize(message)); }
        finally { _writeLock.Release(); }
    }

    public void Dispose()
    {
        try { _writer.Dispose(); } catch { }
        try { _client.Close(); } catch { }
        _writeLock.Dispose();
    }
}

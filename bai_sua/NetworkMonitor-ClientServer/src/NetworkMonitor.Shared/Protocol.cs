using System.Text.Json;
using System.Text.Json.Serialization;

namespace NetworkMonitor.Shared;

/// <summary>JSON line protocol used between the Agent Client and the Monitoring Server.</summary>
public sealed class AgentMessage
{
    public string Type { get; set; } = string.Empty; // register | login | auth-result | metric
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? AuthSalt { get; set; }
    public string? AuthVerifier { get; set; }
    public string? AuthNonce { get; set; }
    public string? AuthProof { get; set; }
    public string? DeviceId { get; set; }
    public string? DeviceName { get; set; }
    public string? MachineName { get; set; }
    public string? IpAddress { get; set; }
    public string? MacAddress { get; set; }
    public string? OsVersion { get; set; }
    public bool Success { get; set; }
    public string? Message { get; set; }
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public AgentMetrics? Metrics { get; set; }
}

public sealed class AgentMetrics
{
    public DateTime SampleTimeUtc { get; set; } = DateTime.UtcNow;
    public string HostName { get; set; } = Environment.MachineName;
    public string IpAddress { get; set; } = "N/A";
    public string Gateway { get; set; } = "N/A";
    public string MacAddress { get; set; } = "N/A";
    public double CpuPercent { get; set; }
    public double MemoryPercent { get; set; }
    public double DownloadBps { get; set; }
    public double UploadBps { get; set; }
    public long TotalReceivedBytes { get; set; }
    public long TotalSentBytes { get; set; }
    public double PingMs { get; set; } = -1;
    public List<int> ListeningPorts { get; set; } = new();
    public List<AgentConnectionSnapshot> Connections { get; set; } = new();
}

public sealed class AgentConnectionSnapshot
{
    public string Protocol { get; set; } = "TCP";
    public string LocalAddress { get; set; } = "";
    public int LocalPort { get; set; }
    public string RemoteAddress { get; set; } = "-";
    public int RemotePort { get; set; }
    public string State { get; set; } = "";
}

public static class ProtocolJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options);
    public static T? Deserialize<T>(string value) => JsonSerializer.Deserialize<T>(value, Options);
}

public sealed class ClientConnectionSettings
{
    public string ServerHost { get; set; } = "127.0.0.1";
    public int ServerPort { get; set; } = 5055;
    public string DeviceName { get; set; } = Environment.MachineName;
}

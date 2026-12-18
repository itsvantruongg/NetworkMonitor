using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NetworkMonitor;

/// <summary>DTO dùng chung cho giao thức TCP giữa Client và Server.</summary>
public sealed class NetworkPacket
{
    public string Type { get; set; } = string.Empty; // Hello, Welcome, Telemetry, Disconnect, DisconnectAck, Rejected
    public string ClientId { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ClientTelemetry? Telemetry { get; set; }
}

public sealed class ClientTelemetry
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string AdapterName { get; set; } = "N/A";
    public string AdapterDescription { get; set; } = "N/A";
    public string LocalIp { get; set; } = "N/A";
    public string Gateway { get; set; } = "N/A";
    public string MacAddress { get; set; } = "N/A";
    public long LinkSpeedBits { get; set; }
    public double DownloadBytesPerSecond { get; set; }
    public double UploadBytesPerSecond { get; set; }
    public long TotalDownloadedBytes { get; set; }
    public long TotalUploadedBytes { get; set; }
    public long PingMs { get; set; } = -1;
    public DateTime PingTimestamp { get; set; } = DateTime.MinValue;
    public List<NetworkConnectionItem> Connections { get; set; } = new();
    // Cổng TCP LISTEN được đọc trực tiếp trên máy Client.
    // Null: chưa có dữ liệu; danh sách rỗng: đã đọc và không có cổng LISTEN.
    public List<int>? TcpListeningPorts { get; set; }
}

public sealed record DiscoveredServer(IPEndPoint Endpoint, string ServerInstanceId);

public sealed class ClientSnapshot
{
    public string ClientId { get; init; } = string.Empty;
    public string MachineName { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string IpAddress { get; init; } = string.Empty;
    public DateTime ConnectedAt { get; init; }
    public DateTime LastSeen { get; init; }
    public ClientTelemetry? Telemetry { get; init; }
}

public static class NetworkProtocol
{
    public const int TcpPort = 45888;

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string Serialize(NetworkPacket packet) => JsonSerializer.Serialize(packet, JsonOptions);

    public static NetworkPacket? Deserialize(string json)
    {
        try { return JsonSerializer.Deserialize<NetworkPacket>(json, JsonOptions); }
        catch (JsonException) { return null; }
    }
}

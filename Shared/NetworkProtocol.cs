using System.Text.Json;
using System.Text.Json.Serialization;

namespace NetworkMonitor;

/// <summary>DTO dùng chung cho giao thức TCP giữa Client và Server.</summary>
public sealed class NetworkPacket
{
    public string Type { get; set; } = string.Empty; // Hello, Welcome, Telemetry, Disconnect, Rejected, Goodbye
    public string MachineName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? PairData { get; set; }
    public ClientTelemetry? Telemetry { get; set; }
}

public sealed record ConnectionPage(long Sequence, int Offset, int Total, DateTime CapturedAt);

public sealed record ClientTelemetry
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    // Card chính dùng cho Tổng quan. Các card bổ sung chỉ hiển thị riêng, không cộng trùng.
    public AdapterSample[]? OtherAdapters { get; init; }
    public bool? Automatic { get; init; }
    public string? RouteIp { get; init; }
    public string? CounterSource { get; init; }
    public string AdapterName { get; set; } = "N/A";
    public string AdapterDescription { get; set; } = "N/A";
    public string LocalIp { get; set; } = "N/A";
    public string Dns { get; set; } = "N/A";
    public string SubnetMask { get; set; } = "N/A";
    public string Gateway { get; set; } = "N/A";
    public string MacAddress { get; set; } = "N/A";
    public long LinkSpeedBits { get; set; }
    public double DownloadBytesPerSecond { get; set; }
    public double UploadBytesPerSecond { get; set; }
    public long TotalDownloadedBytes { get; set; }
    public long TotalUploadedBytes { get; set; }
    public long PingMs { get; set; } = -1;
    public DateTime PingTimestamp { get; set; } = DateTime.MinValue;
    // Page mô tả phần đang truyền. Published chỉ dùng cho bảng hoàn chỉnh cục bộ.
    public ConnectionPage? Page { get; init; }
    [JsonIgnore] public ConnectionPage? Published { get; init; }
    public int? ConnectionCount { get; init; }
    public int? ListeningPortCount { get; init; }
    public List<NetworkConnectionItem> Connections { get; set; } = new();
    // Cổng TCP LISTEN được đọc trực tiếp trên máy Client.
    // Null: chưa có dữ liệu; danh sách rỗng: đã đọc và không có cổng LISTEN.
    public List<int>? TcpListeningPorts { get; set; }
}

public sealed class ClientSnapshot
{
    // MachineName là tên đã duyệt trên Server. ReportedName do Client gửi ở phiên này.
    public string DisplayName => string.IsNullOrWhiteSpace(ReportedName) ||
        string.Equals(MachineName, ReportedName, StringComparison.OrdinalIgnoreCase)
        ? MachineName : $"{MachineName} ({ReportedName})";
    public string ReportedName { get; init; } = string.Empty;
    public Guid SessionId { get; init; }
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
    // Chừa chỗ cho chuỗi Unicode được escape và danh sách cổng trong khung 512 KiB.
    public const int PageSize = 160;
    public const int MaxConnections = 8192;
    public const int MaxPorts = 4096;

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        MaxDepth = 10,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}

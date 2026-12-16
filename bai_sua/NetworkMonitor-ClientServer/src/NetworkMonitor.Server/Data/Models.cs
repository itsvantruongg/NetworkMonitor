using NetworkMonitor.Shared;

namespace NetworkMonitor.Server.Data;

public sealed record UserRecord(int UserId, string Username, string Email, byte[] PasswordHash, byte[] PasswordSalt);

public sealed class DeviceRow
{
    public string DeviceId { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public string MachineName { get; set; } = "";
    public string IpAddress { get; set; } = "";
    public string MacAddress { get; set; } = "";
    public string Owner { get; set; } = "";
    public string Status { get; set; } = "Offline";
    public DateTime? LastSeen { get; set; }
    public double CpuPercent { get; set; }
    public double MemoryPercent { get; set; }
    public double DownloadBps { get; set; }
    public double UploadBps { get; set; }
    public DateTime? SampleTime { get; set; }
}

public sealed class LogRow
{
    public DateTime CreatedAt { get; set; }
    public string Category { get; set; } = "";
    public string DeviceId { get; set; } = "";
    public string Message { get; set; } = "";
}

public sealed class EventRow
{
    public DateTime CreatedAt { get; set; }
    public string Severity { get; set; } = "Info";
    public string EventType { get; set; } = "";
    public string DeviceId { get; set; } = "";
    public string Description { get; set; } = "";
}

public sealed class PortScanRow
{
    public DateTime ScannedAt { get; set; }
    public string DeviceId { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public string TargetIp { get; set; } = "";
    public int Port { get; set; }
    public string State { get; set; } = "";
    public long LatencyMs { get; set; }
}

public sealed class MetricRow
{
    public DateTime SampleTime { get; set; }
    public double CpuPercent { get; set; }
    public double MemoryPercent { get; set; }
    public double DownloadBps { get; set; }
    public double UploadBps { get; set; }
    public double PingMs { get; set; }
}

public sealed class MonitorSettings
{
    public double CpuWarningPercent { get; set; } = 85;
    public double MemoryWarningPercent { get; set; } = 90;
    public double BandwidthWarningMbps { get; set; } = 800;
}

public sealed record DashboardSummary(int OnlineDevices, int TotalDevices, int EventsLast24Hours,
    double AverageDownloadBps, double AverageUploadBps);

public sealed class ConnectionRow
{
    public string Protocol { get; set; } = "";
    public string LocalAddress { get; set; } = "";
    public int LocalPort { get; set; }
    public string RemoteAddress { get; set; } = "";
    public int RemotePort { get; set; }
    public string State { get; set; } = "";
    public DateTime ObservedAt { get; set; }
}

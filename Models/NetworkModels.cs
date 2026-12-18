using System.Net.NetworkInformation;

namespace NetworkMonitor;

public sealed class NetworkAdapterItem
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public NetworkInterfaceType NetworkType { get; set; }
    public OperationalStatus Status { get; set; }
    public string IpAddress { get; set; } = "N/A";
    public string SubnetMask { get; set; } = "N/A";
    public string Gateway { get; set; } = "N/A";
    public string Dns { get; set; } = "N/A";
    public string MacAddress { get; set; } = "N/A";
    public long SpeedBits { get; set; }

    public override string ToString() => $"{Name} ({IpAddress})";
}

public readonly record struct BandwidthReading(
    DateTime Time,
    double DownloadBps,
    double UploadBps,
    long TotalDownloadedBytes,
    long TotalUploadedBytes);

public sealed class NetworkConnectionItem
{
    public string Protocol { get; set; } = "TCP";
    public string ProcessName { get; set; } = "Unknown";
    public int ProcessId { get; set; }
    public string LocalAddress { get; set; } = string.Empty;
    public int LocalPort { get; set; }
    public string RemoteAddress { get; set; } = string.Empty;
    public int RemotePort { get; set; }
    public string State { get; set; } = string.Empty;
}

public enum PortStatus { Open, Closed, Filtered }

public sealed class PortScanItem
{
    public int Port { get; set; }
    public string? LocalAddress { get; init; }
    public string? ProcessName { get; init; }
    public int? ProcessId { get; init; }
    public string Service { get; set; } = string.Empty;
    public PortStatus Status { get; set; }
    public long LatencyMs { get; set; } = -1;
}

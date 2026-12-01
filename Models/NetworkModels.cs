using System;
using System.Net.NetworkInformation;

namespace NetworkMonitor
{
    // Thong tin mot card mang (Tab Tong quan)
    public class NetworkAdapterItem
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

        public override string ToString()
        {
            return $"{Name} ({Status})";
        }
    }

    // Mot lan doc toc do cua card mang (Tab Tong quan -> Tab Thong ke)
    public readonly record struct BandwidthReading(
        DateTime Time,
        double DownloadBps,
        double UploadBps,
        long TotalDownloadedBytes,
        long TotalUploadedBytes);

    // Mot dong trong bang ket noi (Tab Ket noi)
    public class NetworkConnectionItem
    {
        public string Protocol { get; set; } = "TCP";   // TCP, TCPv6, UDP, UDPv6
        public string ProcessName { get; set; } = "Unknown";
        public int ProcessId { get; set; }
        public string LocalAddress { get; set; } = string.Empty;
        public int LocalPort { get; set; }
        public string RemoteAddress { get; set; } = string.Empty;
        public int RemotePort { get; set; }
        public string State { get; set; } = string.Empty;
    }

    public enum PortStatus
    {
        Open,       // May dich tra loi SYN-ACK: co dich vu dang nghe
        Closed,     // May dich tra loi RST: khong co dich vu nhung may dich co phan hoi
        Filtered    // Khong co phan hoi trong thoi gian cho (tuong lua chan / host khong ton tai)
    }

    // Ket qua quet mot port (Tab Quet Port)
    public class PortScanItem
    {
        public int Port { get; set; }
        public string Service { get; set; } = string.Empty;
        public PortStatus Status { get; set; }
        public long LatencyMs { get; set; } = -1;
    }
}

using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using NetworkMonitor.Shared;

namespace NetworkMonitor.Client.Services;

/// <summary>Reads telemetry from the local Windows machine. Does not enumerate other users' processes or screen content.</summary>
public sealed class AgentMetricsCollector : IDisposable
{
    private NetworkInterface? _adapter;
    private PerformanceCounter? _cpu;
    private PerformanceCounter? _memory;
    private PerformanceCounter? _rx;
    private PerformanceCounter? _tx;
    private long _lastRx;
    private long _lastTx;
    private DateTime _lastSample = DateTime.UtcNow;
    private long _baseRx;
    private long _baseTx;
    private double _lastPingMs = -1;

    public AgentMetricsCollector() => Initialize();

    private void Initialize()
    {
        var all = NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .ToList();
        string? routeIp = GetDefaultRouteIp();
        _adapter = all.FirstOrDefault(n => n.GetIPProperties().UnicastAddresses.Any(u => u.Address.ToString() == routeIp))
            ?? all.FirstOrDefault(n => n.GetIPProperties().GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork))
            ?? all.FirstOrDefault();
        if (_adapter != null)
        {
            var stats = _adapter.GetIPStatistics();
            _baseRx = _lastRx = stats.BytesReceived;
            _baseTx = _lastTx = stats.BytesSent;
            string instance = ToCounterInstanceName(_adapter.Description);
            try
            {
                if (PerformanceCounterCategory.InstanceExists(instance, "Network Interface"))
                {
                    _rx = new PerformanceCounter("Network Interface", "Bytes Received/sec", instance, true);
                    _tx = new PerformanceCounter("Network Interface", "Bytes Sent/sec", instance, true);
                    _rx.NextValue(); _tx.NextValue();
                }
            }
            catch { DisposeNetworkCounters(); }
        }
        try { _cpu = new PerformanceCounter("Processor", "% Processor Time", "_Total", true); _cpu.NextValue(); } catch { _cpu?.Dispose(); _cpu = null; }
        try { _memory = new PerformanceCounter("Memory", "% Committed Bytes In Use", true); _memory.NextValue(); } catch { _memory?.Dispose(); _memory = null; }
        _lastSample = DateTime.UtcNow;
    }

    public async Task<AgentMetrics> ReadAsync()
    {
        DateTime now = DateTime.UtcNow;
        double elapsed = Math.Max(0.1, (now - _lastSample).TotalSeconds);
        _lastSample = now;
        long received = 0, sent = 0;
        double download = 0, upload = 0;
        string ip = "N/A", gateway = "N/A", mac = "N/A";
        if (_adapter != null)
        {
            var stats = _adapter.GetIPStatistics();
            received = stats.BytesReceived;
            sent = stats.BytesSent;
            download = Math.Max(0, (received - _lastRx) / elapsed);
            upload = Math.Max(0, (sent - _lastTx) / elapsed);
            _lastRx = received; _lastTx = sent;
            if (_rx != null && _tx != null)
            {
                try { download = Math.Max(0, _rx.NextValue()); upload = Math.Max(0, _tx.NextValue()); }
                catch { DisposeNetworkCounters(); }
            }
            ip = _adapter.GetIPProperties().UnicastAddresses.FirstOrDefault(u => u.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString() ?? "N/A";
            gateway = _adapter.GetIPProperties().GatewayAddresses.FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString() ?? "N/A";
            mac = GetMac(_adapter);
        }
        double cpu = 0, memory = 0;
        try { if (_cpu != null) cpu = Math.Clamp(_cpu.NextValue(), 0, 100); } catch { }
        memory = ReadPhysicalMemoryLoad();
        if (memory < 0)
        {
            try { if (_memory != null) memory = Math.Clamp(_memory.NextValue(), 0, 100); } catch { memory = 0; }
        }

        if (gateway != "N/A")
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(gateway, 800);
                _lastPingMs = reply.Status == IPStatus.Success ? reply.RoundtripTime : -1;
            }
            catch { _lastPingMs = -1; }
        }
        else _lastPingMs = -1;

        var ipProperties = IPGlobalProperties.GetIPGlobalProperties();
        var listeningPorts = ipProperties.GetActiveTcpListeners()
            .Select(endpoint => endpoint.Port).Distinct().OrderBy(port => port).Take(100).ToList();
        var connections = new List<AgentConnectionSnapshot>();
        foreach (var endpoint in ipProperties.GetActiveTcpListeners().Take(80))
            connections.Add(new AgentConnectionSnapshot { Protocol = "TCP", LocalAddress = endpoint.Address.ToString(), LocalPort = endpoint.Port, RemoteAddress = "-", RemotePort = 0, State = "LISTEN" });
        foreach (var connection in ipProperties.GetActiveTcpConnections().Take(Math.Max(0, 100 - connections.Count)))
            connections.Add(new AgentConnectionSnapshot { Protocol = "TCP", LocalAddress = connection.LocalEndPoint.Address.ToString(), LocalPort = connection.LocalEndPoint.Port,
                RemoteAddress = connection.RemoteEndPoint.Address.ToString(), RemotePort = connection.RemoteEndPoint.Port, State = connection.State.ToString().ToUpperInvariant() });
        foreach (var endpoint in ipProperties.GetActiveUdpListeners().Take(Math.Max(0, 100 - connections.Count)))
            connections.Add(new AgentConnectionSnapshot { Protocol = "UDP", LocalAddress = endpoint.Address.ToString(), LocalPort = endpoint.Port, RemoteAddress = "-", RemotePort = 0, State = "LISTENING" });
        return new AgentMetrics
        {
            SampleTimeUtc = now, HostName = Environment.MachineName, IpAddress = ip, Gateway = gateway, MacAddress = mac,
            CpuPercent = cpu, MemoryPercent = memory, DownloadBps = download, UploadBps = upload,
            TotalReceivedBytes = Math.Max(0, received - _baseRx), TotalSentBytes = Math.Max(0, sent - _baseTx),
            PingMs = _lastPingMs, ListeningPorts = listeningPorts, Connections = connections
        };
    }

    public static string GetLocalIp()
    {
        try
        {
            using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.Connect("8.8.8.8", 53);
            return (socket.LocalEndPoint as IPEndPoint)?.Address.ToString() ?? "N/A";
        }
        catch { return "N/A"; }
    }

    public static string GetPrimaryMac()
    {
        var adapter = NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback && n.GetPhysicalAddress().GetAddressBytes().Length > 0);
        return adapter == null ? "N/A" : GetMac(adapter);
    }

    private static string GetMac(NetworkInterface adapter) => string.Join(":", adapter.GetPhysicalAddress().GetAddressBytes().Select(b => b.ToString("X2")));

    private static double ReadPhysicalMemoryLoad()
    {
        try
        {
            var status = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
            return GlobalMemoryStatusEx(ref status) ? Math.Clamp(status.MemoryLoad, 0, 100) : -1;
        }
        catch { return -1; }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhys;
        public ulong AvailPhys;
        public ulong TotalPageFile;
        public ulong AvailPageFile;
        public ulong TotalVirtual;
        public ulong AvailVirtual;
        public ulong AvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

    private static string? GetDefaultRouteIp()
    {
        try
        {
            using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.Connect("8.8.8.8", 53);
            return (socket.LocalEndPoint as IPEndPoint)?.Address.ToString();
        }
        catch { return null; }
    }

    private static string ToCounterInstanceName(string value) => value.Replace('(', '[').Replace(')', ']').Replace('#', '_').Replace('/', '_').Replace('\\', '_');

    private void DisposeNetworkCounters()
    {
        _rx?.Dispose(); _rx = null;
        _tx?.Dispose(); _tx = null;
    }

    public void Dispose()
    {
        DisposeNetworkCounters();
        _cpu?.Dispose(); _cpu = null;
        _memory?.Dispose(); _memory = null;
    }
}

using System.ComponentModel;
using System.Diagnostics;
using System.Net;

namespace NetworkMonitor;

// Danh sách tiến trình chỉ hiển thị trên máy đang đọc, không thuộc ClientTelemetry.
internal sealed record LocalActivity(DateTime CapturedAt, List<NetworkConnectionItem>? Connections,
    List<(int Pid, string Name)>? Processes)
{
    public static LocalActivity Read(bool withProcesses)
    {
        List<NetworkConnectionItem>? connections = null;
        List<(int Pid, string Name)>? processes = null;
        try { connections = ConnectionTracker.GetAllConnections(); }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException) { }

        if (withProcesses)
        {
            try
            {
                var running = Process.GetProcesses();
                processes = new(running.Length);
                foreach (var process in running)
                {
                    using (process)
                    {
                        try { processes.Add((process.Id, process.ProcessName)); }
                        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or NotSupportedException)
                        {
                            // Tiến trình có thể vừa kết thúc hoặc bị Windows hạn chế truy cập.
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is Win32Exception or InvalidOperationException) { processes = null; }
        }

        return new(DateTime.Now, connections, processes);
    }

    public static bool IsListener(NetworkConnectionItem row) =>
        row.Protocol.StartsWith("TCP", StringComparison.Ordinal) && row.State == "LISTEN" && row.LocalPort > 0;

    public static bool IsUdp(NetworkConnectionItem row) => row.Protocol.StartsWith("UDP", StringComparison.Ordinal);

    private static bool IsLocalhost(string address) =>
        IPAddress.TryParse(address, out var ip) && IPAddress.IsLoopback(ip);

    public static bool IsLoopback(NetworkConnectionItem row) =>
        IsLocalhost(row.LocalAddress) || (row.RemotePort > 0 && IsLocalhost(row.RemoteAddress));

    public static bool Matches(NetworkConnectionItem row, string term)
    {
        if (term.Length == 0) return true;
        if (term.StartsWith("pid:", StringComparison.OrdinalIgnoreCase))
            return int.TryParse(term.AsSpan(4), out int pid) && pid == row.ProcessId;
        if (term.Equals("localhost", StringComparison.OrdinalIgnoreCase))
            return IsLoopback(row);
        return $"{row.ProcessName} {row.ProcessId} {row.Protocol} {row.LocalAddress}:{row.LocalPort} {Remote(row)} {row.State}"
            .Contains(term, StringComparison.OrdinalIgnoreCase);
    }

    public static string Remote(NetworkConnectionItem row) => row.RemotePort <= 0 ? "—"
        : row.RemoteAddress.Contains(':') ? $"[{row.RemoteAddress}]:{row.RemotePort}"
        : $"{row.RemoteAddress}:{row.RemotePort}";
}

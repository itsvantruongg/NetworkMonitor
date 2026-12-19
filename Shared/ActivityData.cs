using System.ComponentModel;
using System.Diagnostics;
using System.Net;

namespace NetworkMonitor;

internal sealed record ProcessSummary(int Pid, string Name, int Tcp, int Udp, int Listening)
{
    public string Status => Listening > 0 ? "Đang lắng nghe"
        : Tcp > 0 && Udp > 0 ? "Có TCP và UDP"
        : Tcp > 0 ? "Có TCP" : Udp > 0 ? "Đã gắn cổng UDP" : "Không có TCP/UDP";
}

// Dữ liệu chỉ phục vụ giao diện. Không đưa danh sách tiến trình cục bộ vào gói ClientTelemetry.
internal static class ActivityData
{
    // Áp dụng cùng giới hạn cho bảng, bộ đếm, xuất CSV và phép ghép PID.
    public static IReadOnlyList<NetworkConnectionItem> Reported(ClientTelemetry? sample)
    {
        if (sample?.Connections is not { } rows) return [];
        if (rows.Count <= 300 && !rows.Contains(null!)) return rows;
        return rows.Take(300).Where(c => c != null).ToArray();
    }

    public static Dictionary<int, string> ReadLocalProcesses()
    {
        var results = new Dictionary<int, string>();
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try { results[process.Id] = process.ProcessName; }
                catch (Win32Exception) { results[process.Id] = "Không đủ quyền"; }
                catch (InvalidOperationException) { } // Tiến trình vừa kết thúc.
            }
        }
        return results;
    }

    public static ProcessSummary[] Summarize(IReadOnlyList<NetworkConnectionItem> connections,
        IReadOnlyDictionary<int, string>? localProcesses)
    {
        var byPid = connections.ToLookup(c => c.ProcessId);
        // Với Client từ xa chỉ biết các PID có trong mẫu TCP/UDP do máy đó gửi.
        var names = localProcesses ?? byPid.ToDictionary(g => g.Key, g => g.First().ProcessName ?? "—");
        return names.Select(pair =>
        {
            var items = byPid[pair.Key];
            return new ProcessSummary(pair.Key, pair.Value,
                items.Count(c => c.Protocol is "TCP" or "TCPv6"),
                items.Count(c => c.Protocol is "UDP" or "UDPv6"),
                items.Where(IsListener).Select(c => c.LocalPort).Distinct().Count());
        }).OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(p => p.Pid).ToArray();
    }

    public static bool IsListener(NetworkConnectionItem c) =>
        c.Protocol is "TCP" or "TCPv6" && c.State == "LISTEN" && c.LocalPort is > 0 and <= 65535;

    public static bool IsLocalhost(NetworkConnectionItem c) => Loopback(c.LocalAddress) || Loopback(c.RemoteAddress);

    private static bool Loopback(string ip) => IPAddress.TryParse(ip, out var address)
        && IPAddress.IsLoopback(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address);

    public static string Endpoint(string address, int port)
    {
        if (string.IsNullOrEmpty(address) || address == "*" || port <= 0) return "—";
        return address.Contains(':') ? $"[{address}]:{port}" : $"{address}:{port}";
    }

    public static object[] ConnectionCells(NetworkConnectionItem c) =>
        [c.ProcessName, c.ProcessId, c.Protocol, Endpoint(c.LocalAddress, c.LocalPort),
         Endpoint(c.RemoteAddress, c.RemotePort), c.State];

    // Một PID có thể sở hữu nhiều kết nối. Giữ đúng dòng ngay cả khi trạng thái TCP đổi.
    public static object ConnectionKey(object[] row) => (row[1], row[2], row[3], row[4]);
}

using System.ComponentModel;
using System.Net;
using System.Net.NetworkInformation;

namespace NetworkMonitor;

// Chỉ đo máy đang chạy Server. Lịch sử này độc lập với danh sách phiên Client.
internal sealed class ServerStatistics : IDisposable
{
    private readonly BandwidthMonitor _monitor = new();
    private int _ticksUntilRefresh;
    private bool _counting;
    private long _countDue;
    private bool _disposed;
    private int _generation;

    public StatisticsService History { get; } = new();
    public IReadOnlyList<NetworkAdapterItem> Adapters { get; private set; } = [];
    public NetworkAdapterItem? Current { get; private set; }
    public string? PreferredId { get; private set; }
    public int? Connections { get; private set; }
    public string? Message { get; private set; }

    public void Tick()
    {
        if (_disposed) return;
        if (_ticksUntilRefresh-- <= 0)
        {
            _ticksUntilRefresh = 4;
            try
            {
                Adapters = NetworkInfoService.GetAllAdapters()
                    .Where(a => a.Status == OperationalStatus.Up).ToArray();
                SelectAdapter(PreferredId);
            }
            catch (NetworkInformationException)
            {
                // Lỗi đọc danh sách tạm thời không làm mất mẫu của card đang đo.
                if (Current == null) Message = "Chưa đọc được danh sách card mạng.";
            }
            if (Current != null && _monitor.IsInitialized && IPAddress.TryParse(Current.Gateway, out _))
                _ = MeasurePingAsync(Current.Gateway, _generation);
        }

        if (!_monitor.IsInitialized || Current == null) return;
        try
        {
            History.AddBandwidth(_monitor.Read());
            Message = null;
        }
        catch (Exception ex) when (ex is NetworkInformationException or InvalidOperationException or Win32Exception)
        {
            _monitor.Dispose();
            Message = "Tạm thời không đọc được lưu lượng của card.";
        }
    }

    public void SelectAdapter(string? id)
    {
        PreferredId = id;
        NetworkAdapterItem? next;
        if (id == null)
        {
            string? route = NetworkInfoService.GetDefaultRouteIp();
            next = Adapters.FirstOrDefault(a => a.IpAddress == route)
                ?? Adapters.FirstOrDefault(a => a.IpAddress != "N/A" && a.Gateway != "N/A")
                ?? Adapters.FirstOrDefault(a => a.IpAddress != "N/A")
                ?? Adapters.FirstOrDefault();
        }
        else next = Adapters.FirstOrDefault(a => a.Id == id);

        bool same = Current?.Id == next?.Id && Current?.Gateway == next?.Gateway;
        Current = next;
        if (same && _monitor.IsInitialized) return;

        // Chỉ bắt đầu phiên mới khi đổi nguồn đo, không phụ thuộc tab đang mở.
        _generation++;
        _monitor.Dispose();
        History.Reset();
        if (next == null)
        {
            Message = id == null ? "Chưa có card mạng hoạt động." : "Card đã chọn đang ngắt kết nối.";
            return;
        }
        try
        {
            Message = _monitor.Initialize(next.Id) ? null : "Chưa đọc được bộ đếm mạng.";
        }
        catch (Exception ex) when (ex is NetworkInformationException or InvalidOperationException or Win32Exception)
        {
            _monitor.Dispose();
            Message = "Chưa đọc được bộ đếm mạng.";
        }
    }

    private async Task MeasurePingAsync(string gateway, int generation)
    {
        long ping = await NetworkInfoService.PingHostAsync(gateway);
        if (!_disposed && generation == _generation) History.AddPing(ping);
    }

    // Tổng quan và Thống kê dùng chung số kết nối toàn máy, kể cả khi chưa có Client.
    public async Task RefreshConnectionCountAsync()
    {
        if (_disposed || _counting || Environment.TickCount64 < _countDue) return;
        _counting = true;
        try
        {
            int count = await Task.Run(() => ConnectionTracker.GetAllConnections().Count);
            if (!_disposed) Connections = count;
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or UnauthorizedAccessException)
        {
            Connections = null;
        }
        finally
        {
            _countDue = Environment.TickCount64 + 4500;
            _counting = false;
        }
    }

    public void Dispose()
    {
        _disposed = true;
        _monitor.Dispose();
    }
}

using System.ComponentModel;
using System.Net;

namespace NetworkMonitor;

public sealed partial class ActivityView : UserControl
{
    private ClientSnapshot? _remote;
    private string _device = Environment.MachineName;
    private IReadOnlyList<NetworkConnectionItem> _connections = [];
    private ProcessSummary[] _processes = [];
    private readonly List<object[]> _ports = [];
    private int? _exactPid;
    private int _generation;
    private string _scope = "";
    private CancellationTokenSource? _scan;
    private bool _ready;
    private bool _localBusy;

    public ActivityView()
    {
        InitializeComponent();
    }

    // Chỉ gọi từ Shown của form, tránh khởi chạy công việc nền trong Designer.
    internal void Start(string localName)
    {
        _device = localName;
        _processFilter.SelectedIndex = _protocol.SelectedIndex = _state.SelectedIndex = _scanFilter.SelectedIndex = 0;
        _ready = true;
        Disposed += (_, _) => Stop();
        UpdateScanOptions();
        RenderActivity();
    }

    internal void Stop()
    {
        _generation++;
        _scan?.Cancel();
        _ready = false;
    }

    internal void SetServerSource(ClientSnapshot? client, string localName, bool force)
    {
        bool changed = _remote?.ClientId != client?.ClientId || _remote?.ConnectedAt != client?.ConnectedAt;
        var oldSample = _remote?.Telemetry;
        _remote = client;
        _device = client == null ? localName : $"{client.MachineName} ({client.IpAddress})";
        if (changed)
        {
            _generation++;
            _scan?.Cancel();
            _ports.Clear();
            _scanStatus.Text = "Chọn khoảng cổng TCP rồi bấm Bắt đầu quét.";
            _scanProgress.Value = 0;
            _connections = [];
            _processes = [];
            _scope = "";
            ClearConnections_Click(this, EventArgs.Empty);
            ClearProcess_Click(this, EventArgs.Empty);
            ClearScan_Click(this, EventArgs.Empty);
            RenderActivity();
        }
        UpdateScanOptions();
        if (client == null)
        {
            if (force || changed) _ = RefreshLocalAsync();
            return;
        }
        if (!force && !changed && oldSample?.Timestamp == client.Telemetry?.Timestamp) return;
        _connections = ActivityData.Reported(client.Telemetry);
        _processes = ActivityData.Summarize(_connections, null);
        _scope = client.Telemetry == null ? "Chờ Client gửi mẫu."
            : $"Client lúc {client.Telemetry.Timestamp:HH:mm:ss} · Chỉ các PID trong tối đa 300 dòng TCP/UDP.";
        RenderActivity();
    }

    internal async Task RefreshLocalAsync(IReadOnlyList<NetworkConnectionItem>? existing = null)
    {
        if (!_ready || _remote != null || _localBusy) return;
        _localBusy = true;
        int generation = _generation;
        try
        {
            var result = await Task.Run(() =>
            {
                var connections = existing ?? ConnectionTracker.GetAllConnections();
                return (connections, processes: ActivityData.Summarize(connections, ActivityData.ReadLocalProcesses()));
            });
            if (_generation != generation || IsDisposed) return;
            _connections = result.connections;
            _processes = result.processes;
            _scope = $"Máy này · Tất cả card mạng · Cập nhật {DateTime.Now:HH:mm:ss}.";
            RenderActivity();
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or UnauthorizedAccessException)
        {
            if (_generation != generation || IsDisposed) return;
            _scope = $"Không thể đọc mẫu mới. {ex.Message}";
            RenderActivity();
        }
        finally
        {
            _localBusy = false;
            if (_ready && generation != _generation && _remote == null)
                _ = RefreshLocalAsync();
        }
    }

    private void RenderActivity()
    {
        ProcessFilter_Changed(this, EventArgs.Empty);
        ConnectionFilter_Changed(this, EventArgs.Empty);
    }

    private void ProcessFilter_Changed(object? sender, EventArgs e)
    {
        if (!_ready) return;
        string query = _processSearch.Text.Trim();
        var matches = _processes.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || p.Pid.ToString().Contains(query));
        matches = _processFilter.SelectedIndex switch
        {
            1 => matches.Where(p => p.Tcp + p.Udp > 0),
            2 => matches.Where(p => p.Listening > 0),
            3 => matches.Where(p => p.Tcp + p.Udp == 0),
            _ => matches
        };
        MonitorTable.Fill(_processGrid, matches.Select(p => new object[] { p.Name, p.Pid, p.Tcp, p.Udp, p.Listening, p.Status }));
        _processInfo.Text = $"{_processGrid.RowCount}/{_processes.Length} tiến trình · {_scope}";
        _processCsv.Enabled = _processGrid.RowCount > 0;
        ProcessSelection_Changed(this, EventArgs.Empty);
    }

    private void ProcessSelection_Changed(object? sender, EventArgs e)
    {
        _showConnections.Enabled = SelectedPid() is int pid && _connections.Any(c => c.ProcessId == pid);
    }

    private int? SelectedPid() => _processGrid.CurrentRow?.Cells[processGridPid.Index].Value as int?;

    private void ClearProcess_Click(object? sender, EventArgs e)
    {
        _processSearch.Clear();
        _processFilter.SelectedIndex = 0;
    }

    private void Process_DoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && _showConnections.Enabled) ViewConnections_Click(sender, e);
    }

    private void ViewConnections_Click(object? sender, EventArgs e)
    {
        if (SelectedPid() is not int pid) return;
        ClearConnections_Click(sender, e);
        _exactPid = pid;
        _connectionSearch.Text = $"PID {pid}";
        activityTabs.SelectedTab = connectionPage;
    }

    private void ConnectionFilter_Changed(object? sender, EventArgs e)
    {
        if (!_ready) return;
        string query = _connectionSearch.Text.Trim();
        if (query != $"PID {_exactPid}") _exactPid = null;
        var matches = _connections.AsEnumerable();
        if (_exactPid is int pid) matches = matches.Where(c => c.ProcessId == pid);
        else if (query.Length > 0)
            matches = query.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                ? matches.Where(ActivityData.IsLocalhost)
                : matches.Where(c => ActivityData.ConnectionCells(c).Any(v =>
                    v?.ToString()?.Contains(query, StringComparison.OrdinalIgnoreCase) == true));

        if (_protocol.SelectedIndex > 0)
            matches = _protocol.Text == "Localhost" ? matches.Where(ActivityData.IsLocalhost)
                : matches.Where(c => c.Protocol == _protocol.Text);
        if (_state.SelectedIndex > 0)
            matches = _state.Text == "UDP" ? matches.Where(c => c.Protocol is "UDP" or "UDPv6")
                : matches.Where(c => c.State == _state.Text);
        MonitorTable.Fill(_connectionGrid, matches.Select(ActivityData.ConnectionCells), ActivityData.ConnectionKey);
        _connectionInfo.Text = $"{_connectionGrid.RowCount}/{_connections.Count} dòng TCP/UDP · {_scope}";
        _connectionCsv.Enabled = _connectionGrid.RowCount > 0;
    }

    private void ClearConnections_Click(object? sender, EventArgs e)
    {
        _exactPid = null;
        _connectionSearch.Clear();
        _protocol.SelectedIndex = _state.SelectedIndex = 0;
    }

    private void ExportProcess_Click(object? sender, EventArgs e) =>
        CsvExporter.ExportWithDialog(_processGrid, $"tien-trinh-{CsvExporter.FilePart(_device)}.csv");

    private void ExportConnections_Click(object? sender, EventArgs e) =>
        CsvExporter.ExportWithDialog(_connectionGrid, $"ket-noi-{CsvExporter.FilePart(_device)}.csv");

    private void ExportScan_Click(object? sender, EventArgs e) =>
        CsvExporter.ExportWithDialog(_scanGrid, $"cong-tcp-{CsvExporter.FilePart(_device)}.csv");

    private void ScanFilter_Changed(object? sender, EventArgs e)
    {
        if (!_ready) return;
        string query = _scanSearch.Text.Trim();
        var matches = _ports.Where(row => (_scanFilter.SelectedIndex <= 0 || Equals(row[6], _scanFilter.Text))
            && (query.Length == 0 || row.Any(v => v?.ToString()?.Contains(query, StringComparison.OrdinalIgnoreCase) == true)));
        MonitorTable.Fill(_scanGrid, matches, row => (row[1], row[2], row[4]));
        _scanCsv.Enabled = _scanGrid.RowCount > 0;
    }

    private void ClearScan_Click(object? sender, EventArgs e)
    {
        _scanSearch.Clear();
        _scanFilter.SelectedIndex = 0;
        ScanFilter_Changed(sender, e);
    }

    private void StopScan_Click(object? sender, EventArgs e) => _scan?.Cancel();

    private void UpdateScanOptions()
    {
        bool running = _scan != null;
        _numStartPort.Enabled = _numEndPort.Enabled = _btnStartScan.Enabled = !running;
        _btnStopScan.Enabled = running;
        _timeoutLabel.Visible = _numTimeout.Visible = _remote != null && _remote.Telemetry?.TcpListeningPorts == null;
        _numTimeout.Enabled = !running;
    }

    private async void StartScan_Click(object? sender, EventArgs e)
    {
        if (!_ready || _scan != null) return;
        int start = (int)_numStartPort.Value, end = (int)_numEndPort.Value;
        if (end < start)
        {
            _scanStatus.Text = "Cổng kết thúc phải lớn hơn hoặc bằng cổng bắt đầu.";
            return;
        }

        var client = _remote;
        if (client != null && client.Telemetry == null)
        {
            _scanStatus.Text = "Đang chờ Client gửi mẫu đầu tiên.";
            return;
        }

        int generation = _generation;
        using var scan = new CancellationTokenSource();
        _scan = scan;
        var token = scan.Token;
        UpdateScanOptions();
        _ports.Clear();
        _scanProgress.Value = 0;
        ClearScan_Click(sender, e);
        _scanStatus.Text = $"Đang đọc cổng TCP trên {_device}…";
        try
        {
            IReadOnlyList<NetworkConnectionItem> connections;
            IReadOnlyList<int>? inventory;
            if (client == null)
            {
                // Đọc bảng Windows cục bộ, kể cả cổng chỉ lắng nghe trên loopback.
                var local = await Task.Run(() =>
                {
                    var ports = PortScanner.GetLocalListeningPorts(start, end);
                    try { return (ports, rows: ConnectionTracker.GetAllConnections()); }
                    catch (Exception ex) when (ports != null && ex is Win32Exception or InvalidOperationException)
                    {
                        return (ports, rows: new List<NetworkConnectionItem>());
                    }
                }, token);
                connections = local.rows;
                inventory = local.ports ?? connections.Where(ActivityData.IsListener).Select(c => c.LocalPort).ToArray();
            }
            else
            {
                // Xác định máy theo phiên, kể cả khi Client có IP 127.0.0.1.
                connections = ActivityData.Reported(client.Telemetry);
                inventory = client.Telemetry!.TcpListeningPorts;
            }

            token.ThrowIfCancellationRequested();
            if (inventory == null)
            {
                if (!IPAddress.TryParse(client!.IpAddress, out var ip) || IPAddress.IsLoopback(ip))
                {
                    _scanStatus.Text = "Client chưa cung cấp danh sách cổng. Hãy thử lại sau khi nhận mẫu mới.";
                    return;
                }
                await ReadLegacyClientAsync(ip, start, end, scan);
            }
            else
            {
                var owners = connections.Where(ActivityData.IsListener).ToLookup(c => c.LocalPort);
                var ports = inventory.Where(p => p >= start && p <= end).Distinct().Order().ToArray();
                _scanProgress.Maximum = Math.Max(1, ports.Length);
                int count = 0;
                foreach (int port in ports)
                {
                    token.ThrowIfCancellationRequested();
                    foreach (var owner in owners[port].DefaultIfEmpty())
                    {
                        _ports.Add([_device, port, owner?.LocalAddress ?? "—", owner?.ProcessName ?? "—",
                            owner?.ProcessId.ToString() ?? "—", ServiceHint(port), "Đang mở", "—"]);
                    }
                    _scanProgress.Value = ++count;
                    if (count % 100 == 0) await Task.Yield();
                }
                token.ThrowIfCancellationRequested();
                _scanStatus.Text = $"{count} cổng TCP LISTEN trong khoảng {start}–{end} · {DateTime.Now:HH:mm:ss}"
                    + (client == null ? "" : " · Dấu — khi Client chưa báo tiến trình.");
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            if (_ready && generation == _generation) _scanStatus.Text = "Đã dừng quét.";
        }
        catch (Exception ex)
        {
            if (_ready && generation == _generation) _scanStatus.Text = $"Không đọc được cổng. {ex.Message}";
        }
        finally
        {
            _scan = null;
            if (_ready && !IsDisposed)
            {
                UpdateScanOptions();
                ScanFilter_Changed(this, EventArgs.Empty);
            }
        }
    }

    private static string ServiceHint(int port)
    {
        var name = PortScanner.GetServiceName(port);
        return name is "localhost" or "Dịch vụ tùy chỉnh" ? "—" : name;
    }

    // Tương thích với Client cũ chưa gửi bảng LISTEN. Chỉ Server có mục chọn Client.
    private async Task ReadLegacyClientAsync(IPAddress ip, int start, int end, CancellationTokenSource scan)
    {
        if (end - start > 20000)
        {
            _scanStatus.Text = "Client chưa báo cổng LISTEN. Khoảng kiểm tra trực tiếp tối đa 20.001 cổng.";
            return;
        }
        var results = new System.Collections.Concurrent.ConcurrentBag<PortScanItem>();
        _scanProgress.Maximum = end - start + 1;
        _scanStatus.Text = "Client chưa báo cổng LISTEN. Đang kiểm tra TCP trực tiếp.";
        IProgress<int> progress = new Progress<int>(n =>
        {
            if (_ready && _scan == scan && !scan.IsCancellationRequested)
                _scanProgress.Value = Math.Min(n, _scanProgress.Maximum);
        });
        int generation = _generation;
        try
        {
            await PortScanner.ScanAsync(ip, start, end, (int)_numTimeout.Value, 32, results.Add,
                scan.Token, n => { if (n % 10 == 0) progress.Report(n); });
            scan.Token.ThrowIfCancellationRequested();
            _scanProgress.Value = _scanProgress.Maximum;
            _scanStatus.Text = $"Đã kiểm tra {results.Count} cổng · {results.Count(p => p.Status == PortStatus.Open)} đang mở.";
        }
        finally
        {
            if (_ready && generation == _generation)
                foreach (var result in results.OrderBy(r => r.Port))
                {
                    string status = result.Status switch
                    {
                        PortStatus.Open => "Đang mở",
                        PortStatus.Closed => "Đã đóng",
                        _ => "Bị lọc"
                    };
                    _ports.Add([_device, result.Port, "—", "—", "—", ServiceHint(result.Port), status,
                        result.LatencyMs < 0 ? "—" : result.LatencyMs.ToString()]);
                }
        }
    }
}

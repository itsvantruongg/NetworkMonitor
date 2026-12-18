namespace NetworkMonitor;

public partial class ServerForm
{
    // Guid.Empty là máy chủ, null là tất cả phiên Client.
    private sealed record ActivityTarget(Guid? Session, string Name, string Address)
    {
        public override string ToString() => Session == Guid.Empty ? "Máy chủ (máy này)" :
            Session == null ? Name : $"{Name} ({Address})";
    }

    private sealed record ActivitySource(Guid Session, string Device, DateTime Time,
        List<NetworkConnectionItem>? Connections, int? Total, List<(int Pid, string Name)>? Processes = null);

    private readonly record struct ProcessKey(Guid Session, int Pid);
    private readonly MonitorTable _processTable, _socketTable;
    private LocalActivity? _localActivity;
    private ActivitySource[] _activitySources = [];
    private Task _activityWork = Task.CompletedTask;
    private long _nextActivityRead;
    private bool _changingTargets;
    private ActivityTarget? ActivitySelection => _cmbScanDevice.SelectedItem as ActivityTarget;
    private bool ViewingProcesses => _tabs.SelectedTab == _activityTab &&
        _activityTabs.SelectedTab == _processPage && ActivitySelection?.Session == Guid.Empty;

    private void ConfigureActivity()
    {
        Options(_processMode, "Tất cả tiến trình", "Có TCP/UDP", "Đang mở cổng", "Localhost", "Không có TCP/UDP");
        Options(_socketMode, "Tất cả", "TCP", "UDP", "TCPv6", "UDPv6", "Localhost");
        _socketMode.AccessibleName = "Lọc giao thức hoặc localhost";
        Filter(_processSearch, _processClear, ShowProcesses, _processMode);
        Filter(_socketSearch, _socketClear, ShowSockets, _socketMode, _socketState);
        foreach (var column in new[] { _processGrid_tcp, _processGrid_udp, _processGrid_listen })
            _processTable.SortBy(column, row => row.Cells[column.Index] is int count ? count : -1);
        _processGrid.CurrentCellChanged += (_, _) => UpdateProcessAction();
        _processGrid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) OpenProcessSockets(); };
        _showSockets.Click += (_, _) => OpenProcessSockets();
        _processExport.Click += (_, _) => SaveCsv("TienTrinh", OverviewRows(_processGrid));
        _socketExport.Click += (_, _) => SaveCsv("KetNoi", OverviewRows(_socketGrid));
        _reloadScan.Click += (_, _) =>
        {
            RefreshDashboard();
            if (ActivitySelection?.Session == Guid.Empty) _ = RequestActivityAsync(force: true);
        };
        _cmbScanDevice.SelectedIndexChanged += (_, _) =>
        {
            if (_changingTargets) return;
            ClearPortResults();
            // Bộ lọc PID khi đi từ một tiến trình chỉ có nghĩa trên máy đã chọn.
            if (_socketSearch.Text.StartsWith("pid:", StringComparison.OrdinalIgnoreCase)) _socketSearch.Clear();
            if (ActivitySelection?.Session == Guid.Empty)
            {
                if (_processMode.Items.Count == 4) _processMode.Items.Add("Không có TCP/UDP");
            }
            else if (_processMode.Items.Count == 5)
            {
                if (_processMode.SelectedIndex == 4) _processMode.SelectedIndex = 0;
                _processMode.Items.RemoveAt(4);
            }
            RefreshActivity(force: true);
        };
        _activityTabs.SelectedIndexChanged += (_, _) =>
        {
            _reloadScan.Text = _activityTabs.SelectedTab == _scanTab ? "Làm mới thiết bị" : "Làm mới";
            RefreshActivity(force: true);
        };
        RefreshActivityTargets();
    }

    private void RefreshActivityTargets()
    {
        if (_scanCts == null)
        {
            var targets = new List<ActivityTarget>
            {
                new(Guid.Empty, "Máy chủ", "127.0.0.1"),
                new(null, "Tất cả Client", "")
            };
            targets.AddRange(_clients.Select(c => new ActivityTarget(c.SessionId, c.DisplayName, c.IpAddress)));
            if (!targets.SequenceEqual(_cmbScanDevice.Items.Cast<ActivityTarget>()))
            {
                var selected = ActivitySelection;
                bool firstLoad = _cmbScanDevice.Items.Count == 0;
                _changingTargets = true;
                _cmbScanDevice.BeginUpdate();
                try
                {
                    _cmbScanDevice.Items.Clear();
                    _cmbScanDevice.Items.AddRange(targets.ToArray());
                    // Mất phiên thì bỏ chọn, không tự đổi sang Server hoặc Client khác.
                    _cmbScanDevice.SelectedIndex = firstLoad ? 0 : selected == null ? -1 :
                        targets.FindIndex(t => t.Session == selected.Session);
                }
                finally
                {
                    _cmbScanDevice.EndUpdate();
                    _changingTargets = false;
                }
                if (selected != null && ActivitySelection == null) ClearPortResults();
            }
        }
        RefreshActivity();
    }

    private Task RequestActivityAsync(bool force = false)
    {
        if (_closing || IsDisposed || !_activityWork.IsCompleted) return _activityWork;
        if (!force && Environment.TickCount64 < _nextActivityRead) return Task.CompletedTask;
        _nextActivityRead = Environment.TickCount64 + 5000;
        return _activityWork = ReadActivityAsync(ViewingProcesses);
    }

    private async Task ReadActivityAsync(bool includeProcesses)
    {
        LocalActivity sample;
        try { sample = await Task.Run(() => LocalActivity.Read(includeProcesses)); }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            sample = new(DateTime.Now, null, null);
        }
        if (_closing || IsDisposed) return;
        ShowLocalActivity(sample);
        if (!includeProcesses && ViewingProcesses) _nextActivityRead = 0;
    }

    internal void ShowLocalActivity(LocalActivity sample)
    {
        _localActivity = sample;
        ShowServerConnections(sample.Connections);
        if (ActivitySelection?.Session == Guid.Empty) RefreshActivity();
    }

    private void RefreshActivity(bool force = false)
    {
        var target = ActivitySelection;
        if (_scanCts == null)
        {
            _btnStartScan.Enabled = target?.Session != null;
            _lblScanTarget.Text = target?.Session == null
                ? "Chọn Máy chủ hoặc một Client để xem cổng TCP LISTEN."
                : target.Session == Guid.Empty
                    ? "Đọc TCP LISTEN trên tất cả địa chỉ của máy chủ, gồm cả localhost."
                    : $"Đọc TCP LISTEN từ {target}. Tên tiến trình và PID do Client báo.";
        }
        if (_tabs.SelectedTab != _activityTab || _activityTabs.SelectedTab == _scanTab) return;
        if (ViewingProcesses && _refreshTimer.Enabled && (force || _localActivity == null))
            _ = RequestActivityAsync(force: true);
        ActivitySource[] sources;
        if (target == null) sources = [];
        else if (target.Session == Guid.Empty)
        {
            var local = _localActivity;
            sources = [new(Guid.Empty, "Máy chủ", local?.CapturedAt ?? default,
                local?.Connections, local?.Connections?.Count, local?.Processes)];
        }
        else
        {
            sources = _clients.Where(c => target.Session == null || c.SessionId == target.Session)
                .Select(c => new ActivitySource(c.SessionId, $"{c.DisplayName} ({c.IpAddress})",
                    c.Telemetry?.Published?.CapturedAt ?? default,
                    c.Telemetry?.Published == null ? null : c.Telemetry.Connections, c.Telemetry?.Published?.Total))
                .ToArray();
        }
        if (!force && sources.SequenceEqual(_activitySources)) return;
        _activitySources = sources;
        if (_activityTabs.SelectedTab == _processPage) ShowProcesses();
        else ShowSockets();
    }

    private string ActivitySummary(bool processes)
    {
        if (ActivitySelection == null) return "Phiên đã kết thúc. Chọn lại thiết bị.";
        if (_activitySources.Length == 0) return "Chưa có Client kết nối.";
        if (ActivitySelection.Session == Guid.Empty)
        {
            var local = _localActivity;
            if (local == null) return "Đang đọc dữ liệu máy chủ…";
            if (processes && local.Processes == null) return "Chưa có danh sách tiến trình của máy chủ.";
            return local.Connections == null ? "Chưa đọc được TCP/UDP." : $"Máy chủ   •   Mẫu lúc {local.CapturedAt:HH:mm:ss}";
        }
        int ready = _activitySources.Count(s => s.Connections != null);
        int limited = _activitySources.Count(s => s.Total > s.Connections?.Count);
        string info = ready == 1 && _activitySources.Length == 1
            ? $"Mẫu Client lúc {_activitySources[0].Time:HH:mm:ss}"
            : $"{ready}/{_activitySources.Length} Client có dữ liệu";
        if (limited > 0) info += $"   •   {limited} bảng bị giới hạn";
        return processes ? info + "   •   Chỉ tiến trình có TCP/UDP do Client báo" : info;
    }

    private void ShowProcesses()
    {
        string term = _processSearch.Text.Trim();
        var rows = new List<MonitorRow>();
        int total = 0;
        foreach (var source in _activitySources)
        {
            var network = source.Connections?.Where(c => c.ProcessId > 0).ToLookup(c => c.ProcessId);
            IEnumerable<(int Pid, string Name)> processes = source.Session == Guid.Empty
                ? source.Processes ?? []
                : network?.Select(group => (group.Key, group.First().ProcessName)) ?? [];
            foreach (var (pid, name) in processes)
            {
                total++;
                var owned = network?[pid] ?? [];
                int tcp = owned.Count(c => c.Protocol.StartsWith("TCP", StringComparison.Ordinal));
                int udp = owned.Count(LocalActivity.IsUdp);
                int listen = owned.Where(LocalActivity.IsListener).Select(c => c.LocalPort).Distinct().Count();
                bool active = tcp + udp > 0;
                bool include = _processMode.SelectedIndex switch
                {
                    1 => active,
                    2 => listen > 0 || udp > 0,
                    3 => owned.Any(LocalActivity.IsLoopback),
                    4 => network != null && !active,
                    _ => true
                };
                if (!include) continue;
                if (term.StartsWith("pid:", StringComparison.OrdinalIgnoreCase))
                {
                    if (!int.TryParse(term.AsSpan(4), out int filter) || filter != pid) continue;
                }
                else if (!Matches(term, name, pid.ToString(), source.Device) && !owned.Any(c => LocalActivity.Matches(c, term))) continue;
                string state = network == null ? "Chưa có dữ liệu" : !active ? "Không có TCP/UDP" :
                    listen > 0 ? "Đang lắng nghe" : tcp > 0 ? "Có TCP" : "Đã gắn cổng UDP";
                rows.Add(new(new ProcessKey(source.Session, pid), source.Device, name, pid,
                    network == null ? "—" : tcp, network == null ? "—" : udp, network == null ? "—" : listen, state));
            }
        }
        _processTable.Show(rows.OrderBy(r => (string)r.Cells[1], StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => (int)r.Cells[2]).ToList());
        _processSummary.Text = $"{rows.Count}/{total} tiến trình   •   {ActivitySummary(true)}";
        _processExport.Enabled = rows.Count > 0;
        UpdateProcessAction();
    }

    private void UpdateProcessAction() =>
        _showSockets.Enabled = _processTable.SelectedKey is ProcessKey { Pid: > 0 } key &&
            _activitySources.Any(s => s.Session == key.Session && s.Connections?.Any(c => c.ProcessId == key.Pid) == true);

    private void OpenProcessSockets()
    {
        if (!_showSockets.Enabled || _processTable.SelectedKey is not ProcessKey key) return;
        var target = _cmbScanDevice.Items.Cast<ActivityTarget>().FirstOrDefault(t => t.Session == key.Session);
        if (target == null) return;
        _cmbScanDevice.SelectedItem = target;
        _socketMode.SelectedIndex = _socketState.SelectedIndex = 0;
        _socketSearch.Text = $"pid:{key.Pid}";
        _activityTabs.SelectedTab = _socketPage;
    }

    private void ShowSockets()
    {
        var rows = new List<MonitorRow>();
        string term = _socketSearch.Text.Trim();
        string state = _socketState.SelectedIndex == _socketState.Items.Count - 1 ? "-" : _socketState.Text;
        int total = 0;
        foreach (var source in _activitySources)
        {
            if (source.Connections == null) continue;
            total += source.Connections.Count;
            bool deviceMatch = term.Length == 0 || (!term.StartsWith("pid:", StringComparison.OrdinalIgnoreCase)
                && !term.Equals("localhost", StringComparison.OrdinalIgnoreCase) && Contains(source.Device, term));
            foreach (var c in source.Connections)
            {
                if (_socketMode.SelectedIndex == 5 && !LocalActivity.IsLoopback(c)) continue;
                if (_socketMode.SelectedIndex is > 0 and < 5 && !c.Protocol.StartsWith(_socketMode.Text, StringComparison.Ordinal)) continue;
                if (_socketState.SelectedIndex > 0 && c.State != state) continue;
                if (!deviceMatch && !LocalActivity.Matches(c, term)) continue;
                string local = FormatEndpoint(c.LocalAddress, c.LocalPort);
                string remote = LocalActivity.Remote(c);
                var key = (source.Session, c.ProcessId, c.Protocol, local, remote);
                rows.Add(new(key, source.Device, c.ProcessId == 0 ? "—" : c.ProcessName, c.ProcessId, c.Protocol,
                    local, remote, LocalActivity.IsUdp(c) ? "Đã gắn cổng" : c.State));
            }
        }
        _socketTable.Show(rows);
        _socketExport.Enabled = rows.Count > 0;
        _socketSummary.Text = $"{rows.Count}/{total} dòng TCP/UDP   •   {ActivitySummary(false)}";
    }
}

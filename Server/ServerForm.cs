namespace NetworkMonitor;

public sealed partial class ServerForm : Form
{
    private readonly NetworkServer _server = new();
    private readonly ServerStatistics _localStats = new();
    private readonly System.Windows.Forms.Timer _timer;
    private readonly Dictionary<string, ClientHistory> _history = new();
    private IReadOnlyList<ClientSnapshot> _clients = [];
    private bool _refreshing;
    private bool _closing;
    private bool _started;
    private int _activityTicks;
    private const string LocalName = "Máy chủ (máy này)";

    public ServerForm()
    {
        InitializeComponent();
        // Designer có thể bỏ khởi tạo container khi không có component trên khay thiết kế.
        components ??= new System.ComponentModel.Container();
        _timer = new System.Windows.Forms.Timer(components) { Interval = 1000 };
        _timer.Tick += Timer_Tick;
        overviewLayout.SizeChanged += OverviewLayout_SizeChanged;
        FormClosing += Form_Closing;
        Disposed += (_, _) => _localStats.Dispose();
    }

    private void OverviewLayout_SizeChanged(object? sender, EventArgs e)
    {
        // Dock.Fill không tự thêm thanh cuộn khi nội dung cao hơn tab.
        // MinimumSize trong Designer đã được WinForms co giãn theo DPI.
        overviewPage.AutoScrollMinSize = new Size(0, overviewLayout.MinimumSize.Height + overviewPage.Padding.Vertical);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (DesignMode) return;
        _activity.Start(LocalName);
        try
        {
            _server.Start();
            string ips = string.Join(", ", NetworkInfoService.GetAllAdapters()
                .Where(a => a.Status == System.Net.NetworkInformation.OperationalStatus.Up
                    && a.IpAddress is not ("N/A" or "127.0.0.1"))
                .Select(a => a.IpAddress).Distinct());
            if (ips.Length == 0) ips = "127.0.0.1 (máy hiện tại)";
            _lblServerStatus.Text = $"Máy chủ đang chạy · IP {ips} · TCP {NetworkProtocol.TcpPort}";
        }
        catch (Exception ex)
        {
            _lblServerStatus.Text = $"Không thể khởi động máy chủ. {ex.Message}";
        }
        _started = true;
        _localStats.Tick();
        RefreshDashboard();
        _timer.Start();
    }

    private sealed class ClientHistory(DateTime connectedAt)
    {
        public DateTime ConnectedAt { get; } = connectedAt;
        public StatisticsService Statistics { get; } = new();
        private DateTime _lastSample, _lastPing;
        private string? _adapter;

        public void Record(ClientTelemetry? t)
        {
            if (t == null || t.Timestamp <= _lastSample) return;
            if (_adapter != t.AdapterName)
            {
                Statistics.Reset();
                _lastPing = default;
                _adapter = t.AdapterName;
            }
            Statistics.AddBandwidth(new BandwidthReading(t.Timestamp, t.DownloadBytesPerSecond,
                t.UploadBytesPerSecond, t.TotalDownloadedBytes, t.TotalUploadedBytes));
            _lastSample = t.Timestamp;
            if (t.PingTimestamp > _lastPing)
            {
                Statistics.AddPing(t.PingMs);
                _lastPing = t.PingTimestamp;
            }
        }
    }

    private sealed record DeviceChoice(string? Id, string Caption)
    {
        public override string ToString() => Caption;
    }

    private static string? SelectedId(ComboBox combo) => (combo.SelectedItem as DeviceChoice)?.Id;
    private ClientSnapshot? FindClient(string? id) => _clients.FirstOrDefault(c => c.ClientId == id);
    private ClientSnapshot? SelectedClient => FindClient(_devicesGrid.CurrentRow?.Tag as string);

    private void Timer_Tick(object? sender, EventArgs e)
    {
        _activityTicks++;
        _localStats.Tick();
        RefreshDashboard();
    }

    private void RefreshDashboard()
    {
        if (!_started || _refreshing || _closing) return;
        DisplayClients(_server.GetClients());
    }

    private void DisplayClients(IReadOnlyList<ClientSnapshot> clients)
    {
        _refreshing = true;
        try
        {
            _clients = clients;
            UpdateHistory(_clients);
            UpdateTotals();
            UpdateDeviceRows();
            var choices = _clients.Select(c => new DeviceChoice(c.ClientId, $"{c.MachineName} ({c.IpAddress})")).ToList();
            choices.Insert(0, new DeviceChoice(null, LocalName));
            SetChoices(_statsClients, choices);
            SetChoices(_activityDevice, choices);
            _allCsv.Enabled = _clients.Any(c => ActivityData.Reported(c.Telemetry).Count > 0);
        }
        finally { _refreshing = false; }
        UpdateCurrentPage(force: false);
    }

    private void UpdateHistory(IReadOnlyList<ClientSnapshot> clients)
    {
        var ids = clients.Select(c => c.ClientId).ToHashSet();
        foreach (var id in _history.Keys.Where(k => !ids.Contains(k)).ToArray())
            _history.Remove(id);
        foreach (var client in clients)
        {
            if (!_history.TryGetValue(client.ClientId, out var history) || history.ConnectedAt != client.ConnectedAt)
                history = _history[client.ClientId] = new ClientHistory(client.ConnectedAt);
            history.Record(client.Telemetry);
        }
    }

    private void UpdateTotals()
    {
        _lblDeviceCount.Text = _clients.Count.ToString();
        _lblTotalDownload.Text = FormatHelper.FormatSpeed(_clients.Sum(c => c.Telemetry?.DownloadBytesPerSecond ?? 0));
        _lblTotalUpload.Text = FormatHelper.FormatSpeed(_clients.Sum(c => c.Telemetry?.UploadBytesPerSecond ?? 0));
        _lblTotalConnections.Text = _clients.Sum(c => ActivityData.Reported(c.Telemetry).Count).ToString("N0");
    }

    private static void SetChoices(ComboBox combo, List<DeviceChoice> choices)
    {
        if (combo.Items.Cast<DeviceChoice>().SequenceEqual(choices)) return;
        string? id = SelectedId(combo);
        combo.BeginUpdate();
        try
        {
            combo.Items.Clear();
            combo.Items.AddRange(choices.ToArray());
            if (choices.Count > 0) combo.SelectedIndex = Math.Max(0, choices.FindIndex(c => c.Id == id));
        }
        finally { combo.EndUpdate(); }
    }

    private void UpdateDeviceRows()
    {
        string query = _clientSearch.Text.Trim();
        var matches = _clients.Where(c => query.Length == 0 || new[] { c.MachineName, c.UserName, c.IpAddress }
            .Any(value => value?.Contains(query, StringComparison.OrdinalIgnoreCase) == true)).ToList();
        var ids = matches.Select(c => c.ClientId).ToHashSet();
        string? keep = _devicesGrid.CurrentRow?.Tag as string;
        for (int i = _devicesGrid.RowCount - 1; i >= 0; i--)
            if (_devicesGrid.Rows[i].Tag is not string id || !ids.Contains(id))
                _devicesGrid.Rows.RemoveAt(i);
        var rows = _devicesGrid.Rows.Cast<DataGridViewRow>().ToDictionary(row => (string)row.Tag!);
        foreach (var client in matches)
        {
            if (!rows.TryGetValue(client.ClientId, out var row))
            {
                row = _devicesGrid.Rows[_devicesGrid.Rows.Add()];
                row.Tag = client.ClientId;
            }
            var t = client.Telemetry;
            row.Cells[devicesGridMachine.Index].Value = client.MachineName;
            row.Cells[devicesGridUser.Index].Value = client.UserName;
            row.Cells[devicesGridIp.Index].Value = client.IpAddress;
            row.Cells[devicesGridAdapter.Index].Value = t?.AdapterName ?? "Chờ dữ liệu";
            row.Cells[devicesGridDownload.Index].Value = t == null ? "—" : FormatHelper.FormatSpeed(t.DownloadBytesPerSecond);
            row.Cells[devicesGridUpload.Index].Value = t == null ? "—" : FormatHelper.FormatSpeed(t.UploadBytesPerSecond);
            row.Cells[devicesGridPing.Index].Value = t == null || t.PingTimestamp == default
                ? "—" : t.PingMs < 0 ? "Hết giờ" : $"{t.PingMs} ms";
            row.Cells[devicesGridConnections.Index].Value = t == null ? "—" : ActivityData.Reported(t).Count.ToString();
            row.Cells[devicesGridSeen.Index].Value = client.LastSeen.ToString("HH:mm:ss");
            if (keep == client.ClientId && _devicesGrid.CurrentRow != row) _devicesGrid.CurrentCell = row.Cells[0];
        }
        if (_devicesGrid.CurrentRow == null && _devicesGrid.RowCount > 0)
            _devicesGrid.CurrentCell = _devicesGrid.Rows[0].Cells[0];
        _disconnect.Enabled = SelectedClient != null;
    }

    private void UpdateCurrentPage(bool force)
    {
        if (_tabs.SelectedTab == overviewPage)
        {
            DisplayServerOverview();
            UpdateSelected();
        }
        else if (_tabs.SelectedTab == statisticsPage)
        {
            DisplayStatistics();
        }
        else if (_tabs.SelectedTab == activityPage)
        {
            bool refresh = force || _activityTicks >= 5;
            if (refresh) _activityTicks = 0;
            _activity.SetServerSource(FindClient(SelectedId(_activityDevice)), LocalName, refresh);
        }
    }

    private void DisplayServerOverview()
    {
        var card = _localStats.Current;
        var history = _localStats.History;
        _serverInfo.Text = _localStats.Message ??
            (card == null ? "Đang tìm card mạng…" : $"{card.Name}  ·  IP {card.IpAddress}  ·  {Environment.MachineName}");

        // Dùng lại mẫu của tab Thống kê. Không đọc thêm bộ đếm hoặc gửi thêm ping.
        BandwidthReading? sample = history.Bandwidth.Count > 0 && _localStats.Message == null
            ? history.Bandwidth[^1] : null;
        _serverDownload.Text = sample.HasValue ? FormatHelper.FormatSpeed(sample.Value.DownloadBps) : "—";
        _serverUpload.Text = sample.HasValue ? FormatHelper.FormatSpeed(sample.Value.UploadBps) : "—";
        _serverDownloaded.Text = sample.HasValue ? $"Tổng {FormatHelper.FormatSize(sample.Value.TotalDownloadedBytes)}" : "Tổng —";
        _serverUploaded.Text = sample.HasValue ? $"Tổng {FormatHelper.FormatSize(sample.Value.TotalUploadedBytes)}" : "Tổng —";
        _serverGateway.Text = card?.Gateway is null or "" or "N/A" ? "—" : card.Gateway;
        _serverPing.Text = history.Pings.Count == 0 ? "—"
            : history.Pings[^1] < 0 ? "Hết thời gian" : $"{history.Pings[^1]} ms";
        _ = _localStats.RefreshConnectionCountAsync();
        _serverTcp.Text = _localStats.Connections?.ToString("N0") ?? "—";
    }

    private void ServerStats_Click(object? sender, EventArgs e)
    {
        _statsClients.SelectedItem = _statsClients.Items.Cast<DeviceChoice>().FirstOrDefault(c => c.Id == null);
        _tabs.SelectedTab = statisticsPage;
    }

    private void DisplayStatistics()
    {
        var client = FindClient(SelectedId(_statsClients));
        _statsAdapter.Enabled = client == null;
        if (client != null)
        {
            var t = client.Telemetry;
            string name = t == null ? "Chờ Client gửi dữ liệu" : $"{t.AdapterName} ({t.LocalIp})";
            SetChoices(_statsAdapter, [new DeviceChoice(null, name)]);
            _stats.Display(_history.GetValueOrDefault(client.ClientId)?.Statistics,
                ActivityData.Reported(t).Count, t?.Gateway, true);
            return;
        }

        var current = _localStats.Current;
        var cards = new List<DeviceChoice>
        {
            new(null, current != null && _localStats.PreferredId == null ? $"Tự động · {current}" : "Tự động")
        };
        cards.AddRange(_localStats.Adapters.Select(a => new DeviceChoice(a.Id, a.ToString())));
        if (_localStats.PreferredId != null && current == null)
            cards.Add(new DeviceChoice(_localStats.PreferredId, "Card đã chọn đang ngắt kết nối"));
        SetChoices(_statsAdapter, cards);
        _statsAdapter.SelectedIndex = cards.FindIndex(a => a.Id == _localStats.PreferredId);
        _ = _localStats.RefreshConnectionCountAsync();
        _stats.Display(_localStats.History, _localStats.Connections, current?.Gateway, false, _localStats.Message);
    }

    private void StatsAdapter_Changed(object? sender, EventArgs e)
    {
        if (!_started || _closing || SelectedId(_statsClients) != null) return;
        _localStats.SelectAdapter(SelectedId(_statsAdapter));
        DisplayStatistics();
    }

    private void UpdateSelected()
    {
        var client = SelectedClient;
        var t = client?.Telemetry;
        _disconnect.Enabled = client != null;
        var connections = ActivityData.Reported(t);
        _selectedCsv.Enabled = connections.Count > 0;
        _lblSelectedInfo.Text = client == null ? "Chưa chọn Client." : $"{client.MachineName} ({client.IpAddress})";
        _detailInfo.Text = t == null ? "Tối đa 300 dòng kết nối mỗi Client."
            : $"Gateway {t.Gateway} · MAC {t.MacAddress} · {connections.Count}/300 dòng";
        MonitorTable.Fill(_connectionsGrid, connections.Select(ActivityData.ConnectionCells), ActivityData.ConnectionKey);
        var samples = client == null ? null : _history.GetValueOrDefault(client.ClientId)?.Statistics.Bandwidth;
        StatisticsView.DrawBandwidth(_plot, samples?.TakeLast(60) ?? []);
    }

    private void Device_Changed(object? sender, EventArgs e)
    {
        if (_refreshing || !_started) return;
        UpdateSelected();
        if (SelectedClient is { } selected)
            _statsClients.SelectedItem = _statsClients.Items.Cast<DeviceChoice>().FirstOrDefault(c => c.Id == selected.ClientId);
    }

    private void StatsClient_Changed(object? sender, EventArgs e)
    {
        if (!_refreshing && _started && _tabs.SelectedTab == statisticsPage) UpdateCurrentPage(true);
    }

    private void ActivityDevice_Changed(object? sender, EventArgs e)
    {
        if (!_refreshing && _started && _tabs.SelectedTab == activityPage) UpdateCurrentPage(true);
    }

    private void Tab_Changed(object? sender, EventArgs e)
    {
        if (_started && !_closing) UpdateCurrentPage(true);
    }

    private void Refresh_Click(object? sender, EventArgs e) => RefreshDashboard();
    private void Search_Changed(object? sender, EventArgs e)
    {
        if (!_started || _refreshing) return;
        _refreshing = true;
        try { UpdateDeviceRows(); }
        finally { _refreshing = false; }
        Device_Changed(sender, e);
    }
    private void ClearClients_Click(object? sender, EventArgs e) => _clientSearch.Clear();

    private void RefreshActivity_Click(object? sender, EventArgs e)
    {
        _activityTicks = 5;
        RefreshDashboard();
    }

    private async void Disconnect_Click(object? sender, EventArgs e)
    {
        var client = SelectedClient;
        if (client == null) return;
        if (MessageBox.Show(this,
            $"Ngắt theo dõi {client.MachineName} ({client.IpAddress})? Client vẫn có thể giám sát cục bộ.",
            "Xác nhận ngắt theo dõi", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        if (FindClient(client.ClientId)?.ConnectedAt != client.ConnectedAt) return;
        await _server.DisconnectClientAsync(client.ClientId);
        if (!_closing) RefreshDashboard();
    }

    private void SelectedCsv_Click(object? sender, EventArgs e)
    {
        if (SelectedClient is { } client)
            CsvExporter.ExportWithDialog(_connectionsGrid, $"ket-noi-{CsvExporter.FilePart(client.MachineName)}-{CsvExporter.FilePart(client.IpAddress)}.csv");
    }

    private void AllCsv_Click(object? sender, EventArgs e)
    {
        var clients = _clients.Where(c => c.Telemetry?.Connections != null).ToList();
        if (clients.Count == 0) return;
        using var dialog = new FolderBrowserDialog { Description = "Chọn thư mục lưu CSV của tất cả Client" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            foreach (var client in clients)
            {
                string name = $"ket-noi-{CsvExporter.FilePart(client.MachineName)}-{CsvExporter.FilePart(client.IpAddress)}";
                string path = Path.Combine(dialog.SelectedPath, name + ".csv");
                for (int n = 2; File.Exists(path); n++)
                    path = Path.Combine(dialog.SelectedPath, $"{name}-{n}.csv");
                using var writer = new StreamWriter(path, false, System.Text.Encoding.UTF8);
                writer.WriteLine(CsvExporter.Line("Tên máy", "IP", "Tiến trình", "PID", "Giao thức",
                    "IP và cổng cục bộ", "IP và cổng đích", "Trạng thái"));
                foreach (var c in ActivityData.Reported(client.Telemetry))
                    writer.WriteLine(CsvExporter.Line(client.MachineName, client.IpAddress, c.ProcessName,
                        c.ProcessId.ToString(), c.Protocol, ActivityData.Endpoint(c.LocalAddress, c.LocalPort),
                        ActivityData.Endpoint(c.RemoteAddress, c.RemotePort), c.State));
            }
            MessageBox.Show(this, $"Đã xuất {clients.Count} file CSV.", "Xuất CSV");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void Form_Closing(object? sender, FormClosingEventArgs e)
    {
        if (_closing || !_started) return;
        e.Cancel = true;
        _closing = true;
        _timer.Stop();
        _activity.Stop();
        try { await _server.DisposeAsync(); }
        finally
        {
            if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Close));
        }
    }

    private void _activity_Load(object sender, EventArgs e)
    {

    }
}

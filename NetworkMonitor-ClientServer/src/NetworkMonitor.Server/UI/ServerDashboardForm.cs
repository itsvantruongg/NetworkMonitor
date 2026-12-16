using NetworkMonitor.Server.Data;
using NetworkMonitor.Server.Services;
using System.Text.Json;
using System.Drawing.Drawing2D;

namespace NetworkMonitor.Server;

public sealed class ServerDashboardForm : Form
{
    private readonly string _connectionString;
    private readonly int _listenPort;
    private readonly SqlRepository _repository;
    private readonly NetworkServer _server;
    private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 3500 };
    private bool _dbReady;
    private bool _refreshing;
    private List<DeviceRow> _devices = new();
    private readonly Label _serverState = new() { AutoSize = true, ForeColor = Color.FromArgb(68, 216, 174), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
    private readonly Label _databaseState = new() { AutoSize = true, ForeColor = Color.FromArgb(250, 183, 93), Font = new Font("Segoe UI", 8, FontStyle.Bold) };
    private readonly Label _onlineValue = KpiValue();
    private readonly Label _deviceValue = KpiValue();
    private readonly Label _eventValue = KpiValue();
    private readonly Label _bandwidthValue = KpiValue();
    private readonly DataGridView _deviceGrid = new();
    private readonly DataGridView _logsGrid = new();
    private readonly TextBox _logFilter = new();
    private List<LogRow> _cachedLogs = new();
    private readonly DataGridView _eventsGrid = new();
    private readonly DataGridView _portScanGrid = new();
    private readonly DataGridView _metricGrid = new();
    private readonly ComboBox _metricDevice = new();
    private readonly DataGridView _connectionGrid = new();
    private readonly ComboBox _connectionDevice = new();
    private readonly TrendPanel _trend = new() { Dock = DockStyle.Fill };
    private readonly NumericUpDown _cpuThreshold = new() { Minimum = 1, Maximum = 100, DecimalPlaces = 0, Value = 85 };
    private readonly NumericUpDown _memoryThreshold = new() { Minimum = 1, Maximum = 100, DecimalPlaces = 0, Value = 90 };
    private readonly NumericUpDown _bandwidthThreshold = new() { Minimum = 1, Maximum = 100000, DecimalPlaces = 0, Value = 800 };
    private readonly Label _footerStatus = new() { AutoSize = true, ForeColor = Color.FromArgb(130, 153, 180) };
    private readonly TabControl _tabs = new();

    public ServerDashboardForm()
    {
        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var json = JsonDocument.Parse(File.Exists(settingsPath) ? File.ReadAllText(settingsPath) : "{}");
        _connectionString = json.RootElement.TryGetProperty("ConnectionStrings", out var cs) && cs.TryGetProperty("NetworkMonitor", out var connection)
            ? connection.GetString() ?? "" : "";
        _listenPort = json.RootElement.TryGetProperty("Server", out var server) && server.TryGetProperty("Port", out var port) ? port.GetInt32() : 5055;
        _repository = new SqlRepository(_connectionString);
        _server = new NetworkServer(_repository, _listenPort);
        _server.Updated += ServerUpdated;
        Text = "Network Monitor Control Center | Server Admin";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1180, 760);
        Size = new Size(1500, 960);
        BackColor = Color.FromArgb(11, 18, 31);
        Font = new Font("Segoe UI", 9.5f);
        BuildUi();
        Load += ServerDashboardForm_Load;
        FormClosing += (_, _) => Cleanup();
        _refreshTimer.Tick += async (_, _) => await RefreshDataAsync();
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Color.FromArgb(18, 31, 52) };
        header.Controls.Add(new Label { Text = "◉  NETWORK MONITOR", Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(28, 17) });
        header.Controls.Add(new Label { Text = "CONTROL CENTER  /  SERVER ADMIN", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.FromArgb(124, 151, 180), AutoSize = true, Location = new Point(31, 53) });
        _serverState.Text = $"● LISTENING  :  {_listenPort}"; _serverState.Location = new Point(1120, 25); _serverState.Anchor = AnchorStyles.Top | AnchorStyles.Right; header.Controls.Add(_serverState);
        _databaseState.Text = "● MSSQL CHECKING"; _databaseState.Location = new Point(1120, 51); _databaseState.Anchor = AnchorStyles.Top | AnchorStyles.Right; header.Controls.Add(_databaseState);
        var retryDb = MakeButton("RETRY DB", Color.FromArgb(42, 63, 87), Color.White);
        retryDb.Size = new Size(100, 32); retryDb.Location = new Point(1340, 26); retryDb.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        retryDb.Click += (_, _) => InitializeDatabase(); header.Controls.Add(retryDb);
        Controls.Add(header);

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 20, 24, 15), BackColor = Color.FromArgb(11, 18, 31) };
        Controls.Add(content);
        Controls.SetChildIndex(header, 0);
        content.Controls.Add(new Label { Text = "Network operations overview", Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(24, 16) });
        content.Controls.Add(new Label { Text = "Centralized device telemetry, traffic metrics, logs and network events.", ForeColor = Color.FromArgb(130, 153, 180), AutoSize = true, Location = new Point(26, 54) });
        var kpis = new FlowLayoutPanel { Location = new Point(24, 91), Size = new Size(1360, 108), WrapContents = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        kpis.Controls.Add(CreateKpi("ONLINE AGENTS", _onlineValue, "Connected TCP sessions"));
        kpis.Controls.Add(CreateKpi("REGISTERED DEVICES", _deviceValue, "Agent and discovered devices"));
        kpis.Controls.Add(CreateKpi("EVENTS · 24H", _eventValue, "Warnings and state changes"));
        kpis.Controls.Add(CreateKpi("AVG BANDWIDTH", _bandwidthValue, "Last 100 telemetry samples"));
        content.Controls.Add(kpis);

        _tabs.Location = new Point(24, 219); _tabs.Size = new Size(1360, 620); _tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _tabs.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        var devicesTab = new TabPage("DEVICES & DISCOVERY") { BackColor = Color.FromArgb(15, 25, 41), Padding = new Padding(12) };
        var metricsTab = new TabPage("METRICS") { BackColor = Color.FromArgb(15, 25, 41), Padding = new Padding(12) };
        var connectionsTab = new TabPage("AGENT CONNECTIONS") { BackColor = Color.FromArgb(15, 25, 41), Padding = new Padding(12) };
        var logsTab = new TabPage("SYSTEM LOGS") { BackColor = Color.FromArgb(15, 25, 41), Padding = new Padding(12) };
        var eventsTab = new TabPage("SECURITY & EVENTS") { BackColor = Color.FromArgb(15, 25, 41), Padding = new Padding(12) };
        var scansTab = new TabPage("PORT SCAN HISTORY") { BackColor = Color.FromArgb(15, 25, 41), Padding = new Padding(12) };
        var configTab = new TabPage("CONFIGURATION") { BackColor = Color.FromArgb(15, 25, 41), Padding = new Padding(12) };
        _tabs.TabPages.AddRange(new[] { devicesTab, metricsTab, connectionsTab, logsTab, eventsTab, scansTab, configTab });
        content.Controls.Add(_tabs);
        _footerStatus.Location = new Point(27, 850); _footerStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; content.Controls.Add(_footerStatus);

        BuildDevicesTab(devicesTab);
        BuildMetricsTab(metricsTab);
        BuildConnectionsTab(connectionsTab);
        BuildLogsTab(logsTab);
        BuildEventsTab(eventsTab);
        BuildPortScanTab(scansTab);
        BuildConfigurationTab(configTab);
    }

    private void BuildDevicesTab(TabPage page)
    {
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.Transparent };
        var refresh = MakeButton("REFRESH", Color.FromArgb(38, 59, 83), Color.White);
        refresh.Location = new Point(0, 8); refresh.Size = new Size(105, 36); refresh.Click += async (_, _) => await RefreshDataAsync(); toolbar.Controls.Add(refresh);
        var discover = MakeButton("SCAN LAN /24", Color.FromArgb(38, 59, 83), Color.White);
        discover.Location = new Point(116, 8); discover.Size = new Size(135, 36); discover.Click += DiscoverLanClicked; toolbar.Controls.Add(discover);
        var scan = MakeButton("SCAN SELECTED DEVICE", Color.FromArgb(36, 179, 143), Color.FromArgb(7, 27, 28));
        scan.Location = new Point(262, 8); scan.Size = new Size(205, 36); scan.Click += ScanSelectedClicked; toolbar.Controls.Add(scan);
        var description = new Label { Text = "Select a device to inspect its IP, Device ID, status and latest metrics.", ForeColor = Color.FromArgb(131, 155, 183), AutoSize = true, Location = new Point(485, 18) }; toolbar.Controls.Add(description);
        page.Controls.Add(_deviceGrid); page.Controls.Add(toolbar);
        _deviceGrid.Dock = DockStyle.Fill;
        StyleGrid(_deviceGrid);
        AddColumn(_deviceGrid, "DeviceId", "DEVICE ID", 190);
        AddColumn(_deviceGrid, "DeviceName", "DEVICE / HOST", 180);
        AddColumn(_deviceGrid, "IpAddress", "IP ADDRESS", 115);
        AddColumn(_deviceGrid, "Owner", "CLIENT ACCOUNT", 130);
        AddColumn(_deviceGrid, "Status", "STATUS", 80);
        AddColumn(_deviceGrid, "Cpu", "CPU", 65);
        AddColumn(_deviceGrid, "Memory", "RAM", 65);
        AddColumn(_deviceGrid, "Download", "DOWNLOAD", 100);
        AddColumn(_deviceGrid, "Upload", "UPLOAD", 100);
        AddColumn(_deviceGrid, "LastSeen", "LAST SEEN", 145);
    }

    private void BuildMetricsTab(TabPage page)
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 54 };
        top.Controls.Add(new Label { Text = "DEVICE", ForeColor = Color.FromArgb(160, 181, 205), AutoSize = true, Location = new Point(8, 16) });
        _metricDevice.Location = new Point(70, 9); _metricDevice.Size = new Size(360, 32); _metricDevice.DropDownStyle = ComboBoxStyle.DropDownList;
        _metricDevice.BackColor = Color.FromArgb(24, 39, 59); _metricDevice.ForeColor = Color.White; _metricDevice.SelectedIndexChanged += async (_, _) => await LoadSelectedMetricsAsync();
        top.Controls.Add(_metricDevice);
        top.Controls.Add(new Label { Text = "CPU, RAM, Download, Upload and gateway latency history (MSSQL).", ForeColor = Color.FromArgb(128, 151, 179), AutoSize = true, Location = new Point(455, 16) });
        page.Controls.Add(_metricGrid); page.Controls.Add(_trend); page.Controls.Add(top);
        _trend.Dock = DockStyle.Top; _trend.Height = 310; _trend.Margin = new Padding(0, 8, 0, 8);
        _metricGrid.Dock = DockStyle.Fill; StyleGrid(_metricGrid);
        AddColumn(_metricGrid, "Time", "SAMPLE TIME", 180);
        AddColumn(_metricGrid, "Cpu", "CPU %", 90);
        AddColumn(_metricGrid, "Memory", "RAM %", 90);
        AddColumn(_metricGrid, "Download", "DOWNLOAD", 140);
        AddColumn(_metricGrid, "Upload", "UPLOAD", 140);
        AddColumn(_metricGrid, "Ping", "PING", 100);
    }

    private void BuildConnectionsTab(TabPage page)
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 58 };
        top.Controls.Add(new Label { Text = "DEVICE ID", ForeColor = Color.FromArgb(160, 181, 205), AutoSize = true, Location = new Point(8, 17) });
        _connectionDevice.Location = new Point(100, 9); _connectionDevice.Size = new Size(420, 32);
        _connectionDevice.DropDownStyle = ComboBoxStyle.DropDownList;
        _connectionDevice.BackColor = Color.FromArgb(24, 39, 59); _connectionDevice.ForeColor = Color.White;
        _connectionDevice.SelectedIndexChanged += async (_, _) => await LoadSelectedConnectionsAsync();
        top.Controls.Add(_connectionDevice);
        top.Controls.Add(new Label { Text = "Latest TCP / UDP endpoints reported by the selected Agent (refreshed every 2 seconds).", ForeColor = Color.FromArgb(128, 151, 179), AutoSize = true, Location = new Point(540, 17) });
        _connectionGrid.Dock = DockStyle.Fill; StyleGrid(_connectionGrid);
        AddColumn(_connectionGrid, "Protocol", "PROTOCOL", 90);
        AddColumn(_connectionGrid, "Local", "LOCAL ENDPOINT", 240);
        AddColumn(_connectionGrid, "Remote", "REMOTE ENDPOINT", 240);
        AddColumn(_connectionGrid, "State", "STATE", 130);
        AddColumn(_connectionGrid, "Observed", "LAST OBSERVED (LOCAL)", 190);
        page.Controls.Add(_connectionGrid); page.Controls.Add(top);
    }

    private void BuildLogsTab(TabPage page)
    {
        var filterBar = new Panel { Dock = DockStyle.Top, Height = 48 };
        filterBar.Controls.Add(new Label { Text = "FILTER LOGS", ForeColor = Color.FromArgb(160, 181, 205), AutoSize = true, Location = new Point(8, 15) });
        _logFilter.Location = new Point(105, 8); _logFilter.Size = new Size(390, 30);
        _logFilter.BackColor = Color.FromArgb(24, 39, 59); _logFilter.ForeColor = Color.White; _logFilter.BorderStyle = BorderStyle.FixedSingle;
        _logFilter.TextChanged += (_, _) => ApplyLogFilter(); filterBar.Controls.Add(_logFilter);
        _logsGrid.Dock = DockStyle.Fill; StyleGrid(_logsGrid);
        AddColumn(_logsGrid, "Time", "TIME (UTC)", 180); AddColumn(_logsGrid, "Category", "CATEGORY", 140);
        AddColumn(_logsGrid, "Device", "DEVICE ID", 210); AddColumn(_logsGrid, "Message", "MESSAGE", 600);
        page.Controls.Add(_logsGrid); page.Controls.Add(filterBar);
    }

    private void BuildEventsTab(TabPage page)
    {
        _eventsGrid.Dock = DockStyle.Fill; StyleGrid(_eventsGrid);
        AddColumn(_eventsGrid, "Time", "TIME (UTC)", 180); AddColumn(_eventsGrid, "Severity", "SEVERITY", 100);
        AddColumn(_eventsGrid, "EventType", "EVENT", 170); AddColumn(_eventsGrid, "Device", "DEVICE ID", 210);
        AddColumn(_eventsGrid, "Description", "DESCRIPTION", 650);
        page.Controls.Add(_eventsGrid);
    }

    private void BuildPortScanTab(TabPage page)
    {
        _portScanGrid.Dock = DockStyle.Fill; StyleGrid(_portScanGrid);
        AddColumn(_portScanGrid, "Time", "SCAN TIME (UTC)", 180);
        AddColumn(_portScanGrid, "Device", "DEVICE ID", 210);
        AddColumn(_portScanGrid, "Name", "DEVICE", 170);
        AddColumn(_portScanGrid, "IP", "TARGET IP", 130);
        AddColumn(_portScanGrid, "Port", "PORT", 80);
        AddColumn(_portScanGrid, "State", "STATE", 100);
        AddColumn(_portScanGrid, "Latency", "LATENCY", 100);
        page.Controls.Add(_portScanGrid);
    }

    private void BuildConfigurationTab(TabPage page)
    {
        var panel = new Panel { Location = new Point(25, 25), Size = new Size(740, 390), BackColor = Color.FromArgb(21, 34, 53), Padding = new Padding(25) };
        panel.Controls.Add(new Label { Text = "Alert thresholds", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(25, 20) });
        panel.Controls.Add(new Label { Text = "When a device exceeds a threshold, the server records an event and a log entry.\nTo avoid flooding, a device produces at most one threshold alert every five minutes.", ForeColor = Color.FromArgb(144, 167, 193), AutoSize = true, Location = new Point(27, 58) });
        AddNumericSetting(panel, "CPU warning (%)", _cpuThreshold, 27, 135, 120);
        AddNumericSetting(panel, "Memory warning (%)", _memoryThreshold, 27, 205, 120);
        AddNumericSetting(panel, "Total bandwidth warning (Mbps)", _bandwidthThreshold, 27, 275, 160);
        var save = MakeButton("SAVE CONFIGURATION", Color.FromArgb(36, 179, 143), Color.FromArgb(7, 27, 28));
        save.Size = new Size(210, 42); save.Location = new Point(430, 315); save.Click += SaveConfigurationClicked; panel.Controls.Add(save);
        page.Controls.Add(panel);
        page.Controls.Add(new Label { Text = "Server listener port is configured in appsettings.json. Restart Server after changing the port.", ForeColor = Color.FromArgb(131, 155, 183), AutoSize = true, Location = new Point(28, 440) });
    }

    private static void AddNumericSetting(Panel parent, string caption, NumericUpDown input, int x, int y, int width)
    {
        parent.Controls.Add(new Label { Text = caption, ForeColor = Color.FromArgb(169, 190, 214), AutoSize = true, Location = new Point(x, y + 5) });
        input.Location = new Point(x + 270, y); input.Size = new Size(width, 30); input.BackColor = Color.FromArgb(10, 18, 31); input.ForeColor = Color.White; parent.Controls.Add(input);
    }

    private static Label KpiValue() => new() { AutoSize = true, ForeColor = Color.FromArgb(67, 220, 176), Font = new Font("Segoe UI", 22, FontStyle.Bold) };
    private static Panel CreateKpi(string title, Label value, string hint)
    {
        var panel = new Panel { Size = new Size(315, 96), BackColor = Color.FromArgb(20, 33, 52), Margin = new Padding(0, 0, 18, 0) };
        panel.Controls.Add(new Label { Text = title, ForeColor = Color.FromArgb(143, 166, 192), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(16, 10) });
        value.Location = new Point(15, 31); panel.Controls.Add(value);
        panel.Controls.Add(new Label { Text = hint, ForeColor = Color.FromArgb(110, 137, 166), Font = new Font("Segoe UI", 8), AutoSize = true, Location = new Point(17, 73) });
        return panel;
    }

    private static Button MakeButton(string text, Color back, Color fore) => new()
    {
        Text = text, FlatStyle = FlatStyle.Flat, BackColor = back, ForeColor = fore,
        Font = new Font("Segoe UI", 8, FontStyle.Bold), Cursor = Cursors.Hand
    };

    private static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.FromArgb(15, 25, 41); grid.BorderStyle = BorderStyle.None; grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 44, 66); grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(173, 194, 216);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold); grid.DefaultCellStyle.BackColor = Color.FromArgb(17, 29, 47);
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(225, 234, 244); grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(38, 70, 92);
        grid.DefaultCellStyle.SelectionForeColor = Color.White; grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(20, 34, 53);
        grid.RowHeadersVisible = false; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false; grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None; grid.RowTemplate.Height = 30;
    }

    private static void AddColumn(DataGridView grid, string name, string title, int width)
    {
        var column = new DataGridViewTextBoxColumn { Name = name, HeaderText = title, Width = width, SortMode = DataGridViewColumnSortMode.Automatic };
        grid.Columns.Add(column);
    }

    private void ServerDashboardForm_Load(object? sender, EventArgs e)
    {
        try
        {
            _server.Start();
            _serverState.Text = $"● LISTENING  :  {_listenPort}";
            InitializeDatabase();
            _refreshTimer.Start();
        }
        catch (Exception ex)
        {
            _serverState.Text = "● LISTENER ERROR"; _serverState.ForeColor = Color.OrangeRed;
            MessageBox.Show($"Cannot start TCP listener on port {_listenPort}.\n{ex.Message}", "Network Monitor Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void InitializeDatabase()
    {
        try
        {
            _repository.Initialize();
            _dbReady = true;
            _databaseState.Text = "● MSSQL CONNECTED"; _databaseState.ForeColor = Color.FromArgb(68, 216, 174);
            _footerStatus.Text = "MSSQL persistence active · telemetry and events are being stored centrally.";
            _server.UpdateSettings(_repository.GetSettings());
            LoadSettingsToUi();
            try { _repository.AddLog("SERVER", "Network Monitor Server started"); } catch { }
            _ = RefreshDataAsync();
        }
        catch (Exception ex)
        {
            _dbReady = false;
            _databaseState.Text = "● MSSQL OFFLINE"; _databaseState.ForeColor = Color.Orange;
            _footerStatus.Text = "Database unavailable. Edit appsettings.json, execute database/01_create_database.sql, then click RETRY DB.";
            MessageBox.Show("Cannot connect to MSSQL.\n\n" + ex.Message + "\n\nCheck appsettings.json and run database/01_create_database.sql.",
                "MSSQL connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LoadSettingsToUi()
    {
        var settings = _repository.GetSettings();
        _cpuThreshold.Value = (decimal)Math.Clamp(settings.CpuWarningPercent, 1, 100);
        _memoryThreshold.Value = (decimal)Math.Clamp(settings.MemoryWarningPercent, 1, 100);
        _bandwidthThreshold.Value = (decimal)Math.Clamp(settings.BandwidthWarningMbps, 1, 100000);
    }

    private async Task RefreshDataAsync()
    {
        if (!_dbReady || _refreshing || IsDisposed) return;
        _refreshing = true;
        try
        {
            var data = await Task.Run(() => new
            {
                Summary = _repository.GetSummary(), Devices = _repository.GetDevices(),
                Logs = _repository.GetLogs(200), Events = _repository.GetEvents(200), PortScans = _repository.GetPortScanResults(500)
            });
            _devices = data.Devices;
            _onlineValue.Text = data.Summary.OnlineDevices.ToString();
            _deviceValue.Text = data.Summary.TotalDevices.ToString();
            _eventValue.Text = data.Summary.EventsLast24Hours.ToString();
            _bandwidthValue.Text = FormatCombined(data.Summary.AverageDownloadBps + data.Summary.AverageUploadBps);
            PopulateDevices(); PopulateLogs(data.Logs); PopulateEvents(data.Events); PopulatePortScans(data.PortScans); PopulateMetricDeviceList(); PopulateConnectionDeviceList();
            _footerStatus.Text = $"Last refresh: {DateTime.Now:HH:mm:ss}  ·  Port {_listenPort}  ·  {_devices.Count} device records";
        }
        catch (Exception ex)
        {
            _databaseState.Text = "● MSSQL ERROR"; _databaseState.ForeColor = Color.Orange;
            _footerStatus.Text = "Database read error: " + ex.Message;
        }
        finally { _refreshing = false; }
    }

    private void PopulateDevices()
    {
        string? selectedId = SelectedDevice()?.DeviceId;
        _deviceGrid.Rows.Clear();
        foreach (var device in _devices)
        {
            int row = _deviceGrid.Rows.Add(device.DeviceId, device.DeviceName, device.IpAddress, device.Owner, device.Status,
                $"{device.CpuPercent:F0}%", $"{device.MemoryPercent:F0}%", FormatSpeed(device.DownloadBps), FormatSpeed(device.UploadBps),
                device.LastSeen?.ToLocalTime().ToString("dd/MM HH:mm:ss") ?? "-");
            _deviceGrid.Rows[row].Tag = device;
            if (device.DeviceId == selectedId) _deviceGrid.Rows[row].Selected = true;
            if (device.Status == "Online") _deviceGrid.Rows[row].Cells[4].Style.ForeColor = Color.FromArgb(70, 218, 165);
            else _deviceGrid.Rows[row].Cells[4].Style.ForeColor = Color.FromArgb(237, 170, 91);
        }
        if (_deviceGrid.Rows.Count > 0 && _deviceGrid.SelectedRows.Count == 0) _deviceGrid.Rows[0].Selected = true;
    }

    private void PopulateLogs(List<LogRow> logs)
    {
        _cachedLogs = logs;
        ApplyLogFilter();
    }

    private void ApplyLogFilter()
    {
        string filter = _logFilter.Text.Trim();
        var selected = string.IsNullOrEmpty(filter) ? _cachedLogs : _cachedLogs.Where(log =>
            log.Category.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
            log.DeviceId.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
            log.Message.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
        _logsGrid.Rows.Clear();
        foreach (var log in selected) _logsGrid.Rows.Add(log.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss"), log.Category, log.DeviceId, log.Message);
    }

    private void PopulateEvents(List<EventRow> events)
    {
        _eventsGrid.Rows.Clear();
        foreach (var item in events)
        {
            int row = _eventsGrid.Rows.Add(item.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss"), item.Severity, item.EventType, item.DeviceId, item.Description);
            if (item.Severity.Equals("Warning", StringComparison.OrdinalIgnoreCase)) _eventsGrid.Rows[row].Cells[1].Style.ForeColor = Color.FromArgb(255, 177, 99);
            if (item.Severity.Equals("Critical", StringComparison.OrdinalIgnoreCase)) _eventsGrid.Rows[row].Cells[1].Style.ForeColor = Color.FromArgb(255, 104, 115);
        }
    }

    private void PopulatePortScans(List<PortScanRow> scans)
    {
        _portScanGrid.Rows.Clear();
        foreach (var scan in scans)
        {
            int row = _portScanGrid.Rows.Add(scan.ScannedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss"), scan.DeviceId,
                scan.DeviceName, scan.TargetIp, scan.Port, scan.State, $"{scan.LatencyMs} ms");
            _portScanGrid.Rows[row].Cells[5].Style.ForeColor = scan.State == "Open" ? Color.FromArgb(67, 220, 176) : Color.FromArgb(164, 183, 205);
        }
    }

    private void PopulateMetricDeviceList()
    {
        string? selected = (_metricDevice.SelectedItem as DeviceChoice)?.Id;
        _metricDevice.BeginUpdate(); _metricDevice.Items.Clear();
        foreach (var device in _devices) _metricDevice.Items.Add(new DeviceChoice(device.DeviceId, $"{device.DeviceName}  |  {device.IpAddress}  |  {device.DeviceId[..Math.Min(8, device.DeviceId.Length)]}"));
        int index = _metricDevice.Items.Cast<DeviceChoice>().ToList().FindIndex(d => d.Id == selected);
        if (index < 0 && _metricDevice.Items.Count > 0) index = 0;
        if (index >= 0) _metricDevice.SelectedIndex = index;
        _metricDevice.EndUpdate();
    }

    private void PopulateConnectionDeviceList()
    {
        string? selected = (_connectionDevice.SelectedItem as DeviceChoice)?.Id;
        _connectionDevice.BeginUpdate(); _connectionDevice.Items.Clear();
        foreach (var device in _devices)
            _connectionDevice.Items.Add(new DeviceChoice(device.DeviceId, $"{device.DeviceName}  |  {device.IpAddress}  |  {device.DeviceId[..Math.Min(8, device.DeviceId.Length)]}"));
        int index = _connectionDevice.Items.Cast<DeviceChoice>().ToList().FindIndex(d => d.Id == selected);
        if (index < 0 && _connectionDevice.Items.Count > 0) index = 0;
        if (index >= 0) _connectionDevice.SelectedIndex = index;
        _connectionDevice.EndUpdate();
        if (index < 0) _connectionGrid.Rows.Clear();
    }

    private async Task LoadSelectedConnectionsAsync()
    {
        if (!_dbReady || _connectionDevice.SelectedItem is not DeviceChoice choice) return;
        try
        {
            var connections = await Task.Run(() => _repository.GetConnections(choice.Id));
            _connectionGrid.Rows.Clear();
            foreach (var item in connections)
                _connectionGrid.Rows.Add(item.Protocol, $"{item.LocalAddress}:{item.LocalPort}",
                    item.RemotePort > 0 ? $"{item.RemoteAddress}:{item.RemotePort}" : "-", item.State, item.ObservedAt.ToLocalTime().ToString("dd/MM HH:mm:ss"));
        }
        catch (Exception ex) { _footerStatus.Text = "Connection load error: " + ex.Message; }
    }

    private async Task LoadSelectedMetricsAsync()
    {
        if (!_dbReady || _metricDevice.SelectedItem is not DeviceChoice choice) return;
        try
        {
            var metrics = await Task.Run(() => _repository.GetMetrics(choice.Id, 120));
            _trend.SetMetrics(metrics);
            _metricGrid.Rows.Clear();
            foreach (var metric in metrics.AsEnumerable().Reverse().Take(80))
                _metricGrid.Rows.Add(metric.SampleTime.ToLocalTime().ToString("dd/MM HH:mm:ss"), $"{metric.CpuPercent:F1}", $"{metric.MemoryPercent:F1}",
                    FormatSpeed(metric.DownloadBps), FormatSpeed(metric.UploadBps), metric.PingMs >= 0 ? $"{metric.PingMs:F0} ms" : "Timeout");
        }
        catch (Exception ex) { _footerStatus.Text = "Metric load error: " + ex.Message; }
    }

    private async void DiscoverLanClicked(object? sender, EventArgs e)
    {
        if (!_dbReady) return;
        try
        {
            UseWaitCursor = true;
            var addresses = await NetworkScanService.DiscoverLanAsync();
            var existing = _devices.Select(d => d.IpAddress).ToHashSet(StringComparer.OrdinalIgnoreCase);
            int added = 0;
            foreach (var ip in addresses.Where(ip => !existing.Contains(ip)))
            {
                string id = "LAN-" + ip.Replace('.', '-');
                _repository.UpsertDevice(id, null, "LAN discovered host", "Unknown", ip, "N/A", "Unknown", "Discovered");
                _repository.AddLog("DISCOVERY", $"Host responded to LAN ping: {ip}", id);
                _repository.AddEvent("LAN_HOST_DISCOVERED", "Info", $"Host discovered by LAN scan: {ip}", id);
                added++;
            }
            MessageBox.Show($"LAN discovery completed.\nResponsive hosts: {addresses.Count}\nNew records: {added}", "LAN Discovery", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await RefreshDataAsync();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "LAN Discovery", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        finally { UseWaitCursor = false; }
    }

    private async void ScanSelectedClicked(object? sender, EventArgs e)
    {
        var device = SelectedDevice();
        if (device == null) { MessageBox.Show("Select a device first."); return; }
        if (device.IpAddress == "N/A" || string.IsNullOrWhiteSpace(device.IpAddress)) { MessageBox.Show("The selected device has no IP address."); return; }
        try
        {
            UseWaitCursor = true;
            _footerStatus.Text = $"Scanning common TCP ports on {device.IpAddress} ({device.DeviceId})...";
            var results = await NetworkScanService.ScanCommonPortsAsync(device.IpAddress);
            _repository.SavePortScanResults(device.DeviceId, device.IpAddress, results);
            var open = results.Where(r => r.State == "Open").ToList();
            string summary = open.Count == 0 ? "No open common TCP ports were detected." : "Open ports: " + string.Join(", ", open.Select(p => $"{p.Port} ({p.LatencyMs} ms)"));
            _repository.AddLog("PORT_SCAN", $"Scan {device.IpAddress}: {summary}", device.DeviceId);
            _repository.AddEvent("DEVICE_PORT_SCAN", "Info", $"TCP scan completed for {device.IpAddress}. {summary}", device.DeviceId);
            string details = string.Join(Environment.NewLine, results.Select(r => $"{r.Port,5}   {r.State,-9}   {r.LatencyMs} ms"));
            MessageBox.Show($"Device: {device.DeviceName}\nIP: {device.IpAddress}\nID: {device.DeviceId}\n\n{summary}\n\nPORT     STATE      LATENCY\n{details}",
                "Per-device TCP scan", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await RefreshDataAsync();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Port scan", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        finally { UseWaitCursor = false; }
    }

    private void SaveConfigurationClicked(object? sender, EventArgs e)
    {
        if (!_dbReady) return;
        try
        {
            var settings = new MonitorSettings { CpuWarningPercent = (double)_cpuThreshold.Value, MemoryWarningPercent = (double)_memoryThreshold.Value, BandwidthWarningMbps = (double)_bandwidthThreshold.Value };
            _repository.SaveSettings(settings); _server.UpdateSettings(settings);
            _repository.AddLog("CONFIG", $"Alert thresholds updated: CPU {settings.CpuWarningPercent}%, RAM {settings.MemoryWarningPercent}%, Bandwidth {settings.BandwidthWarningMbps} Mbps");
            MessageBox.Show("Configuration saved to MSSQL and applied to the running Server.", "Configuration", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Save configuration", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private DeviceRow? SelectedDevice() => _deviceGrid.SelectedRows.Count > 0 ? _deviceGrid.SelectedRows[0].Tag as DeviceRow : null;

    private void ServerUpdated()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { try { BeginInvoke(new Action(() => _footerStatus.Text = "Telemetry received · refreshing on next cycle")); } catch { } }
        else _footerStatus.Text = "Telemetry received · refreshing on next cycle";
    }

    private static string FormatSpeed(double bytesPerSecond) => bytesPerSecond switch
    {
        >= 1024 * 1024 => $"{bytesPerSecond / 1024 / 1024:F2} MB/s",
        >= 1024 => $"{bytesPerSecond / 1024:F1} KB/s",
        _ => $"{bytesPerSecond:F0} B/s"
    };

    private static string FormatCombined(double bytesPerSecond) => FormatSpeed(bytesPerSecond);

    private void Cleanup()
    {
        _refreshTimer.Stop(); _server.Updated -= ServerUpdated; _server.Dispose(); _refreshTimer.Dispose();
        if (_dbReady) try { _repository.AddLog("SERVER", "Network Monitor Server stopped"); } catch { }
    }

    private sealed record DeviceChoice(string Id, string Display)
    {
        public override string ToString() => Display;
    }
}

internal sealed class TrendPanel : Panel
{
    private List<MetricRow> _metrics = new();
    public TrendPanel() { BackColor = Color.FromArgb(18, 30, 49); DoubleBuffered = true; }
    public void SetMetrics(List<MetricRow> metrics) { _metrics = metrics; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var titleBrush = new SolidBrush(Color.White);
        using var labelBrush = new SolidBrush(Color.FromArgb(130, 153, 180));
        using var gridPen = new Pen(Color.FromArgb(42, 61, 82), 1);
        e.Graphics.DrawString("TELEMETRY HISTORY  ·  120 SAMPLES", new Font("Segoe UI", 9, FontStyle.Bold), titleBrush, 14, 10);
        int left = 55, right = Width - 20, top = 42, bottom = Height - 30;
        for (int i = 0; i < 4; i++) { int y = top + (bottom - top) * i / 3; e.Graphics.DrawLine(gridPen, left, y, right, y); }
        if (_metrics.Count < 2) { e.Graphics.DrawString("Select a device and wait for metrics to arrive.", Font, labelBrush, left + 12, top + 24); return; }
        var down = _metrics.Select(m => m.DownloadBps / 1024).ToList();
        var up = _metrics.Select(m => m.UploadBps / 1024).ToList();
        double max = Math.Max(100, Math.Max(down.Max(), up.Max()) * 1.15);
        DrawLine(e.Graphics, down, Color.FromArgb(59, 205, 170), left, right, top, bottom, max);
        DrawLine(e.Graphics, up, Color.FromArgb(91, 153, 244), left, right, top, bottom, max);
        e.Graphics.DrawString("Download KB/s · Upload KB/s", Font, labelBrush, left, bottom + 7);
    }

    private static void DrawLine(Graphics graphics, List<double> values, Color color, int left, int right, int top, int bottom, double max)
    {
        if (values.Count < 2) return;
        var points = values.Select((v, i) => new PointF(left + (right - left) * i / (values.Count - 1), bottom - (float)(Math.Max(0, v) / max) * (bottom - top))).ToArray();
        using var pen = new Pen(color, 2); graphics.DrawLines(pen, points);
    }
}

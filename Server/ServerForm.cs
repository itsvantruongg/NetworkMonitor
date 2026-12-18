using System.Net;

namespace NetworkMonitor;

/// <summary>Giao diện Server: quản lý Client, thống kê, xem kết nối và quét port máy được chọn.</summary>
public partial class ServerForm : Form
{
    private readonly NetworkServer _server = new();
    private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 1000 };
    private string _activeScanTargetName = "localhost";
    private string _activeScanTargetAddress = "127.0.0.1";
    private string? _scanDeviceListSignature;
    private bool _scanDeviceUserSelected;
    private readonly Dictionary<string, Queue<(double Down, double Up)>> _history = new();
    private readonly Dictionary<string, StatisticsService> _statisticsByClient = new();
    private readonly Dictionary<string, DateTime> _lastTelemetryTimestamps = new();
    private readonly Dictionary<string, DateTime> _lastPingTimestamps = new();
    private readonly object _historyLock = new();
    private ClientSnapshot? _selectedClient;
    private CancellationTokenSource? _scanCts;
    private readonly List<PortScanItem> _lastScanResults = new();
    private bool _refreshing;
    private bool _closing;
    private bool _readyToClose;
    private readonly MonitorTable _overview, _devices, _connections, _network, _wireless, _stats, _scan, _trusted;
    private IReadOnlyList<ClientSnapshot> _clients = Array.Empty<ClientSnapshot>();
    private Guid? _preferredSession;
    private ClientTelemetry? _shownSample;

    public ServerForm()
    {
        InitializeComponent();
        _overview = new(_overviewGrid);
        _devices = new(_devicesGrid);
        _connections = new(_connectionsGrid);
        _network = new(_networkGrid);
        _wireless = new(_wifiGrid);
        _stats = new(_statsGrid);
        _scan = new(_scanGrid);
        _trusted = new(_trustGrid);
        ConfigureFilters();
        _refreshOverview.Click += (_, _) =>
        {
            if (_watchWifi) WifiAction(WifiCommand.Read);
            RefreshDashboard();
        };
        _exportOverview.Click += (_, _) => ExportOverview();
        _openClients.Click += (_, _) => _tabs.SelectedTab = _clientTab;
        _openWifi.Click += (_, _) => _tabs.SelectedTab = _hotspotTab;
        _bind.SelectedIndexChanged += (_, _) => SelectSource();
        _reloadIps.Click += (_, _) => ReloadEndpoints();
        _start.Click += async (_, _) => await ToggleServerAsync();
        _disconnect.Click += async (_, _) => await DisconnectSelectedClientAsync();
        _exportConnections.Click += (_, _) => ExportSelectedConnections();
        _exportAllConnections.Click += (_, _) => ExportAllClientConnections();
        _exportScan.Click += (_, _) => ExportPortResults(false);
        _exportAllScan.Click += (_, _) => ExportPortResults(true);
        _reloadScan.Click += (_, _) => RefreshScanDeviceChoices(forceRefresh: true);
        _cmbScanDevice.SelectionChangeCommitted += (_, _) =>
        {
            _scanDeviceUserSelected = true;
            UpdateScanTargetLabel();
        };
        _btnStartScan.Click += async (_, _) => await StartPortScanAsync();
        _btnStopScan.Click += (_, _) => RequestStopPortScan();
        _approve.Click += (_, _) => AuthorizeClient();
        _revoke.Click += async (_, _) => await RevokeClientAsync();
        _copyPin.Click += (_, _) =>
        {
            try { Clipboard.SetText(_serverPin.Text); _securityStatus.Text = "Đã sao chép mã máy chủ."; }
            catch (System.Runtime.InteropServices.ExternalException) { _serverPin.SelectAll(); _serverPin.Focus(); }
        };
        _refreshWifi.Click += (_, _) => WifiAction(WifiCommand.Read);
        _toggleWifi.Click += (_, _) => WifiAction(_wifi?.On == true ? WifiCommand.Disable : WifiCommand.Enable);
        _saveWifi.Click += (_, _) => WifiAction(WifiCommand.Configure);
        _tabs.SelectedIndexChanged += (_, _) =>
        {
            if (_refreshTimer.Enabled && _tabs.SelectedTab == _hotspotTab) WifiAction(WifiCommand.Read);
            RefreshDashboard();
        };
        _btnStopScan.Enabled = false;
        _refreshTimer.Tick += (_, _) =>
        {
            if (++_ticks % 4 == 0)
            {
                CheckEndpoint();
                if (_watchWifi) WifiAction(WifiCommand.Read);
            }
            RefreshDashboard();
        };
        Shown += (_, _) =>
        {
            if (Width > Screen.FromControl(this).WorkingArea.Width || Height > Screen.FromControl(this).WorkingArea.Height)
                WindowState = FormWindowState.Maximized;
            ConfigureChart();
            LoadSecurity();
            UpdateWifiControls();
            RefreshDashboard();
            _refreshTimer.Start();
        };
        FormClosing += Form_Closing;
    }

    private void ConfigureChart()
    {
        _plot.Plot.Clear();
        _plot.Plot.ShowLegend(ScottPlot.Alignment.UpperRight);
        _plot.Plot.XLabel("Thời gian (giây)");
        _plot.Plot.YLabel("KB/s");
        _plot.Plot.Axes.SetLimits(0, 60, 0, 100);
        _plot.Refresh();
    }

    private void RefreshDashboard() => UpdateDashboard(_server.GetClients());

    internal void UpdateDashboard(IReadOnlyList<ClientSnapshot> clients)
    {
        if (_refreshing || IsDisposed || _closing) return;
        _refreshing = true;
        try
        {
            foreach (var old in _clients)
            {
                // Không cộng số đo của hai card hoặc hai phiên khác nhau vào cùng biểu đồ.
                var current = clients.FirstOrDefault(c => c.SessionId == old.SessionId);
                if (current != null && current.Telemetry?.AdapterName == old.Telemetry?.AdapterName
                    && current.Telemetry?.MacAddress == old.Telemetry?.MacAddress) continue;
                _history.Remove(old.ClientId);
                _statisticsByClient.Remove(old.ClientId);
                _lastTelemetryTimestamps.Remove(old.ClientId);
                _lastPingTimestamps.Remove(old.ClientId);
            }
            _clients = clients;
            ShowTrust();
            PumpAudit();
            RefreshOverview(clients);
            double totalDown = 0, totalUp = 0;
            long totalConnections = 0;
            int measured = 0;
            foreach (var client in clients)
            {
                var t = client.Telemetry;
                if (t == null) continue;
                totalDown += t.DownloadBytesPerSecond;
                totalUp += t.UploadBytesPerSecond;
                if (t.ConnectionCount is int count) { totalConnections += count; measured++; }
                if (!_statisticsByClient.TryGetValue(client.ClientId, out var statistics))
                {
                    statistics = new StatisticsService();
                    _statisticsByClient[client.ClientId] = statistics;
                }
                var previous = statistics.Bandwidth.LastOrDefault();
                if (t.TotalDownloadedBytes < previous.TotalDownloadedBytes || t.TotalUploadedBytes < previous.TotalUploadedBytes)
                {
                    statistics.Reset();
                    _history.Remove(client.ClientId);
                    _lastTelemetryTimestamps.Remove(client.ClientId);
                    _lastPingTimestamps.Remove(client.ClientId);
                }
                bool hasNewSample = !_lastTelemetryTimestamps.TryGetValue(client.ClientId, out var lastTelemetry) || t.Timestamp > lastTelemetry;
                if (hasNewSample)
                {
                    statistics.AddBandwidth(new BandwidthReading(t.Timestamp, t.DownloadBytesPerSecond, t.UploadBytesPerSecond, t.TotalDownloadedBytes, t.TotalUploadedBytes));
                    _lastTelemetryTimestamps[client.ClientId] = t.Timestamp;
                    lock (_historyLock)
                    {
                        if (!_history.TryGetValue(client.ClientId, out var queue))
                        {
                            queue = new Queue<(double Down, double Up)>();
                            _history[client.ClientId] = queue;
                        }
                        queue.Enqueue((t.DownloadBytesPerSecond / 1024.0, t.UploadBytesPerSecond / 1024.0));
                        while (queue.Count > 60) queue.Dequeue();
                    }
                }
                if (t.PingTimestamp != DateTime.MinValue &&
                    (!_lastPingTimestamps.TryGetValue(client.ClientId, out var lastPing) || t.PingTimestamp > lastPing))
                {
                    statistics.AddPing(t.PingMs);
                    _lastPingTimestamps[client.ClientId] = t.PingTimestamp;
                }
            }
            _lblTotalDownload.Text = FormatHelper.FormatSpeed(totalDown);
            _lblTotalUpload.Text = FormatHelper.FormatSpeed(totalUp);
            _lblTotalConnections.Text = measured == clients.Count ? totalConnections.ToString("N0")
                : $"{totalConnections:N0} ({measured}/{clients.Count} Client có dữ liệu)";
            RefreshDevices();
            RefreshScanDeviceChoices(clients);
        }
        finally { _refreshing = false; }
    }

    private void RefreshStatisticsTab()
    {
        var rows = new List<MonitorRow>();
        void Metric(string key, object value) => rows.Add(new(key, key, value));
        if (_selectedClient == null || !_statisticsByClient.TryGetValue(_selectedClient.ClientId, out var statistics))
        {
            _stats.Show(rows);
            _lblStatsClient.Text = "Chọn Client đang kết nối để xem thống kê.";
            _statsBandwidthPlot.Plot.Clear();
            _statsPingPlot.Plot.Clear();
            _statsBandwidthPlot.Refresh();
            _statsPingPlot.Refresh();
            return;
        }
        var summary = statistics.GetSummary();
        var telemetry = _selectedClient.Telemetry;
        _lblStatsClient.Text = $"Card đo  {telemetry?.AdapterName}    •    IP nội bộ  {telemetry?.LocalIp}";
        Metric("Khoảng thời gian đo", Duration(summary.Duration));
        Metric("Số mẫu băng thông", summary.SampleCount);
        Metric("Tốc độ tải xuống trung bình", FormatHelper.FormatSpeed(summary.DownloadAvg));
        Metric("Tốc độ tải xuống cao nhất", FormatHelper.FormatSpeed(summary.DownloadMax));
        Metric("Tốc độ tải lên trung bình", FormatHelper.FormatSpeed(summary.UploadAvg));
        Metric("Tốc độ tải lên cao nhất", FormatHelper.FormatSpeed(summary.UploadMax));
        Metric("Tổng dữ liệu tải xuống", FormatHelper.FormatSize(summary.TotalDownloaded));
        Metric("Tổng dữ liệu tải lên", FormatHelper.FormatSize(summary.TotalUploaded));
        Metric("Số lần Ping gửi / nhận phản hồi", $"{summary.PingSent} / {summary.PingReceived}");
        Metric("Tỷ lệ mất gói", summary.PingSent > 0 ? $"{summary.PacketLossPercent:F1}%" : "—");
        Metric("Ping thấp nhất / trung bình / cao nhất", summary.PingAvg.HasValue ? $"{summary.PingMin} / {summary.PingAvg:F1} / {summary.PingMax} ms" : "-");
        Metric("Độ dao động độ trễ (Jitter)", summary.Jitter.HasValue ? $"{summary.Jitter:F1} ms" : "-");
        Metric("Kết nối TCP/UDP hiện tại", telemetry?.ConnectionCount?.ToString() ?? "—");
        Metric("Cổng TCP LISTEN", telemetry?.ListeningPortCount?.ToString() ?? "—");
        _stats.Show(rows);
        _statsBandwidthPlot.Plot.Clear();
        if (statistics.Bandwidth.Count > 0)
        {
            var down = _statsBandwidthPlot.Plot.Add.Signal(statistics.Bandwidth.Select(b => b.DownloadBps / 1024.0).ToArray());
            down.LegendText = "Tải xuống";
            down.Color = ScottPlot.Color.FromHex("#0078D7");
            var up = _statsBandwidthPlot.Plot.Add.Signal(statistics.Bandwidth.Select(b => b.UploadBps / 1024.0).ToArray());
            up.LegendText = "Tải lên";
            up.Color = ScottPlot.Color.FromHex("#107C41");
            _statsBandwidthPlot.Plot.ShowLegend(ScottPlot.Alignment.UpperRight);
            _statsBandwidthPlot.Plot.XLabel("Mẫu đo");
            _statsBandwidthPlot.Plot.YLabel("KB/s");
            _statsBandwidthPlot.Plot.Axes.AutoScale();
        }
        _statsBandwidthPlot.Refresh();
        _statsPingPlot.Plot.Clear();
        var goodPings = statistics.Pings.Where(p => p >= 0).Select(p => (double)p).ToArray();
        if (goodPings.Length > 0)
        {
            var pingLine = _statsPingPlot.Plot.Add.Signal(goodPings);
            pingLine.LegendText = "Ping (ms)";
            _statsPingPlot.Plot.YLabel("ms");
            _statsPingPlot.Plot.XLabel("Lần ping thành công");
            _statsPingPlot.Plot.Axes.AutoScale();
        }
        _statsPingPlot.Refresh();
    }

    private void DrawSelectedChart(string? clientId)
    {
        double[] down = Array.Empty<double>();
        double[] up = Array.Empty<double>();
        if (clientId != null)
        {
            lock (_historyLock)
            {
                if (_history.TryGetValue(clientId, out var queue))
                {
                    var values = queue.ToArray();
                    down = values.Select(v => v.Down).ToArray();
                    up = values.Select(v => v.Up).ToArray();
                }
            }
        }
        _plot.Plot.Clear();
        if (down.Length > 0)
        {
            var downPlot = _plot.Plot.Add.Signal(down);
            downPlot.LegendText = "Tải xuống (KB/s)";
            downPlot.Color = ScottPlot.Color.FromHex("#0078D7");
            downPlot.LineWidth = 2;
            var upPlot = _plot.Plot.Add.Signal(up);
            upPlot.LegendText = "Tải lên (KB/s)";
            upPlot.Color = ScottPlot.Color.FromHex("#107C41");
            upPlot.LineWidth = 2;
            double max = Math.Max(100, Math.Max(down.Max(), up.Max()) * 1.2);
            _plot.Plot.Axes.SetLimits(0, Math.Max(60, down.Length), 0, max);
        }
        _plot.Plot.ShowLegend(ScottPlot.Alignment.UpperRight);
        _plot.Plot.XLabel("Mẫu đo");
        _plot.Plot.YLabel("KB/s");
        _plot.Refresh();
    }

    private static string FormatEndpoint(string address, int port)
    {
        if (string.IsNullOrWhiteSpace(address)) return "-";
        if (port <= 0) return address;
        return address.Contains(':') ? $"[{address}]:{port}" : $"{address}:{port}";
    }

    private async Task DisconnectSelectedClientAsync()
    {
        var client = _selectedClient;
        if (client == null || _devices.SelectedKey is not Guid id || id != client.SessionId) return;
        var answer = MessageBox.Show(this,
            $"Ngắt phiên giám sát của {client.MachineName} ({client.IpAddress})? Máy này vẫn có thể kết nối lại.",
            "Ngắt phiên Client", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;
        await _server.DisconnectAsync(client.ClientId, client.SessionId);
        RefreshDashboard();
    }

    private sealed class ScanTargetOption
    {
        public string Name { get; init; } = "";
        public string Address { get; init; } = "";
        public string? ClientId { get; init; }
        public string Key => ClientId ?? "localhost";
        public override string ToString() => $"{Name} ({Address})";
    }

    private void RefreshScanDeviceChoices(IReadOnlyList<ClientSnapshot>? supplied = null, bool forceRefresh = false)
    {
        if (_cmbScanDevice.IsDisposed || _scanCts != null) return;
        var clients = supplied ?? _server.GetClients();
        var options = new List<ScanTargetOption>
        {
            new() { Name = "localhost", Address = "127.0.0.1" }
        };
        options.AddRange(clients
            .Where(c => IPAddress.TryParse(c.IpAddress, out _))
            .Select(c => new ScanTargetOption
            {
                Name = c.MachineName,
                Address = c.IpAddress,
                ClientId = c.ClientId
            }));
        // Timer làm mới chạy mỗi giây. Chỉ nạp lại ComboBox khi danh sách thật sự đổi,
        // nếu không dropdown sẽ liên tục đóng và người dùng khó chọn được thiết bị.
        string signature = string.Join("|", options.Select(o => $"{o.Key}:{o.Name}:{o.Address}"));
        if (!forceRefresh && string.Equals(signature, _scanDeviceListSignature, StringComparison.Ordinal))
        {
            // Trước khi người dùng tự chọn trong tab Quét cổng, đồng bộ mặc định
            // với máy khách đang được chọn ở tab Tổng quan.
            if (!_scanDeviceUserSelected && _selectedClient != null)
            {
                int preferredIndex = options.FindIndex(o => o.ClientId == _selectedClient.ClientId);
                if (preferredIndex >= 0 && _cmbScanDevice.SelectedIndex != preferredIndex)
                    _cmbScanDevice.SelectedIndex = preferredIndex;
            }
            UpdateScanTargetLabel();
            return;
        }
        string? selectedKey = (_cmbScanDevice.SelectedItem as ScanTargetOption)?.Key;
        _scanDeviceListSignature = signature;
        _cmbScanDevice.BeginUpdate();
        try
        {
            _cmbScanDevice.Items.Clear();
            foreach (var option in options)
                _cmbScanDevice.Items.Add(option);
            int index = selectedKey == null ? -1 : options.FindIndex(o => o.Key == selectedKey);
            if (!_scanDeviceUserSelected && _selectedClient != null)
            {
                int preferredIndex = options.FindIndex(o => o.ClientId == _selectedClient.ClientId);
                if (preferredIndex >= 0) index = preferredIndex;
            }
            if (index < 0 && _selectedClient != null)
                index = options.FindIndex(o => o.ClientId == _selectedClient.ClientId);
            _cmbScanDevice.SelectedIndex = index >= 0 ? index : 0;
        }
        finally
        {
            _cmbScanDevice.EndUpdate();
        }
        UpdateScanTargetLabel();
    }

    private void UpdateScanTargetLabel()
    {
        if (_cmbScanDevice.SelectedItem is ScanTargetOption target)
            _lblScanTarget.Text = target.ClientId == null
                ? $"Thiết bị đích: {target.Name} ({target.Address}) | đọc cổng TCP LISTEN tại máy Server"
                : $"Thiết bị đích: {target.Name} ({target.Address}) | đọc cổng TCP LISTEN từ Client";
        else
            _lblScanTarget.Text = "Chưa có thiết bị được chọn";
    }

    private static string ScanStatus(PortScanItem result) => result.Status switch
    {
        PortStatus.Open => "Đang mở",
        PortStatus.Closed => "Đã đóng",
        _ => "Bị lọc"
    };

    private void ApplyScanFilters()
    {
        string search = _txtScanFilter.Text.Trim();
        var rows = new List<MonitorRow>();
        foreach (var result in _lastScanResults)
        {
            string status = ScanStatus(result);
            if (_cmbScanStatus.SelectedIndex > 0 && status != _cmbScanStatus.Text) continue;
            if (!Matches(search, result.Port.ToString(), result.Service, _activeScanTargetName, _activeScanTargetAddress)) continue;
            rows.Add(new(result, _activeScanTargetName, result.Port, result.Service, status,
                result.LatencyMs >= 0 ? result.LatencyMs.ToString() : "—"));
        }
        _scan.Show(rows);
        _scanCount.Text = $"{rows.Count}/{_lastScanResults.Count} cổng";
        _exportScan.Enabled = rows.Count > 0;
        _exportAllScan.Enabled = _lastScanResults.Count > 0;
    }

    private async Task StartPortScanAsync()
    {
        if (_scanCts != null)
            return;
        if (_cmbScanDevice.SelectedItem is not ScanTargetOption target)
        {
            MessageBox.Show("Vui lòng chọn thiết bị cần quét.", "Chưa chọn thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!IPAddress.TryParse(target.Address, out var targetIp))
        {
            MessageBox.Show("Địa chỉ IP của thiết bị không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        int start = (int)_numStartPort.Value;
        int end = (int)_numEndPort.Value;
        int timeout = (int)_numTimeout.Value;
        if (end < start)
        {
            MessageBox.Show("Cổng kết thúc phải lớn hơn hoặc bằng cổng bắt đầu.", "Khoảng cổng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        bool isLocalTarget = target.ClientId == null;
        // localhost được đọc trực tiếp từ bảng TCP LISTEN của máy Server.
        // Máy Client được chọn sẽ gửi danh sách TCP LISTEN thật từ chính máy đó
        // qua telemetry, tránh bỏ sót cổng chỉ mở nội bộ hoặc bị firewall chặn.
        ClientSnapshot? selectedClientSnapshot = target.ClientId == null
            ? null
            : _server.GetClients().FirstOrDefault(c => c.ClientId == target.ClientId);
        IReadOnlyList<int>? inventoryPorts;
        if (isLocalTarget)
        {
            inventoryPorts = PortScanner.GetLocalListeningPorts(start, end);
        }
        else if (selectedClientSnapshot?.Telemetry?.TcpListeningPorts is { } reportedPorts)
        {
            inventoryPorts = reportedPorts
                .Where(port => port >= start && port <= end)
                .Distinct()
                .OrderBy(port => port)
                .ToArray();
        }
        else
        {
            inventoryPorts = null;
        }
        bool hasDeviceInventory = inventoryPorts != null;
        // Dò TCP trực tiếp với hàng chục nghìn cổng có thể mất nhiều thời gian.
        // Khi đã có bảng LISTEN thật từ hệ điều hành/Client thì không cần giới hạn này.
        if (!isLocalTarget && !hasDeviceInventory)
        {
            _lblScanStatus.Text = "Chưa nhận được bảng cổng từ Client. Chờ lần cập nhật tiếp theo.";
            return;
        }
        if (!hasDeviceInventory && end - start > 20000)
        {
            MessageBox.Show("Quét TCP trực tiếp giới hạn tối đa 20.001 cổng mỗi lượt. Thiết bị có dữ liệu LISTEN sẽ được liệt kê trực tiếp, không bị giới hạn này.",
                "Phạm vi quét quá lớn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var scanCts = new CancellationTokenSource();
        _scanCts = scanCts;
        CancellationToken token = scanCts.Token;
        _activeScanTargetName = target.Name;
        _activeScanTargetAddress = target.Address;
        _lastScanResults.Clear();
        ApplyScanFilters();
        _scanProgress.Value = 0;
        int total = hasDeviceInventory ? inventoryPorts!.Count : end - start + 1;
        _scanProgress.Maximum = Math.Max(1, total);
        _btnStartScan.Enabled = false;
        _btnStopScan.Enabled = true;
        _reloadScan.Enabled = _cmbScanDevice.Enabled = false;
        _lblScanStatus.Text = hasDeviceInventory
            ? isLocalTarget
                ? $"Đang đọc cổng TCP LISTEN trên máy Server ({target.Address})..."
                : $"Đang lấy cổng TCP LISTEN thực tế từ Client {target.Name} ({target.Address})..."
            : $"Không đọc được bảng LISTEN. Đang kiểm tra TCP trực tiếp trên localhost, cổng {start}-{end}...";
        int completed = 0;
        var scanResults = new System.Collections.Concurrent.ConcurrentBag<PortScanItem>();
        IProgress<int> progress = new Progress<int>(value =>
        {
            if (IsDisposed || Disposing || !ReferenceEquals(_scanCts, scanCts))
                return;
            _scanProgress.Value = Math.Min(_scanProgress.Maximum, value);
            _lblScanStatus.Text = $"Đã kiểm tra {value}/{total} cổng...";
        });
        try
        {
            if (hasDeviceInventory)
            {
                int current = 0;
                foreach (int port in inventoryPorts!)
                {
                    token.ThrowIfCancellationRequested();
                    scanResults.Add(new PortScanItem
                    {
                        Port = port,
                        Service = PortScanner.GetServiceName(port, targetIp),
                        Status = PortStatus.Open,
                        LatencyMs = -1
                    });
                    current++;
                    Interlocked.Exchange(ref completed, current);
                    if (current % 10 == 0 || current == total)
                        progress.Report(current);
                    if (current % 100 == 0)
                        await Task.Yield();
                }
            }
            else
            {
                await PortScanner.ScanAsync(
                    targetIp, start, end, timeout, 32,
                    result => scanResults.Add(result),
                    token,
                    current =>
                    {
                        Interlocked.Exchange(ref completed, current);
                        if (current % 10 == 0 || current == total)
                            progress.Report(Math.Min(current, total));
                    });
            }
            if (!IsDisposed && !Disposing)
            {
                _lastScanResults.AddRange(scanResults.OrderBy(r => r.Port));
                _scanProgress.Value = Math.Min(_scanProgress.Maximum, completed);
                int openCount = _lastScanResults.Count(r => r.Status == PortStatus.Open);
                int closedCount = _lastScanResults.Count(r => r.Status == PortStatus.Closed);
                int filteredCount = _lastScanResults.Count(r => r.Status == PortStatus.Filtered);
                _lblScanStatus.Text = hasDeviceInventory
                    ? $"Hoàn tất | Phát hiện {openCount} cổng TCP đang LISTEN trên {target.Name} trong khoảng {start}-{end}."
                    : $"Hoàn tất {completed}/{total} | Mở: {openCount} | Đóng: {closedCount} | Bị lọc: {filteredCount}.";
                if (selectedClientSnapshot?.Telemetry?.ListeningPortCount is int count && count > NetworkProtocol.MaxPorts)
                    _lblScanStatus.Text += $" Chỉ nhận {NetworkProtocol.MaxPorts}/{count} cổng LISTEN.";
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            if (!IsDisposed && !Disposing)
            {
                _lastScanResults.AddRange(scanResults.OrderBy(r => r.Port));
                _scanProgress.Value = Math.Min(_scanProgress.Maximum, completed);
                _lblScanStatus.Text = $"Đã dừng quét tại {completed}/{total} cổng. Có thể xuất CSV các kết quả đã thu được.";
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                _lastScanResults.AddRange(scanResults.OrderBy(r => r.Port));
                _scanProgress.Value = Math.Min(_scanProgress.Maximum, completed);
                _lblScanStatus.Text = "Quét cổng thất bại.";
                MessageBox.Show(ex.Message, "Lỗi quét cổng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (ReferenceEquals(_scanCts, scanCts))
                _scanCts = null;
            scanCts.Dispose();
            if (!IsDisposed && !Disposing)
            {
                _btnStartScan.Enabled = true;
                _btnStopScan.Enabled = false;
                _reloadScan.Enabled = _cmbScanDevice.Enabled = true;
                ApplyScanFilters();
            }
        }
    }

    private void RequestStopPortScan()
    {
        var scanCts = _scanCts;
        if (scanCts == null || !_btnStopScan.Enabled)
            return;
        _btnStopScan.Enabled = false;
        _lblScanStatus.Text = "Đang dừng quét...";
        try
        {
            scanCts.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // Lượt quét vừa kết thúc; bỏ qua yêu cầu hủy đến muộn.
        }
        catch (AggregateException ex)
        {
            // Không để exception từ callback hủy socket thoát ra khỏi sự kiện WinForms.
            System.Diagnostics.Debug.WriteLine(ex);
        }
        catch (Exception ex)
        {
            // Giữ giao diện hoạt động; lỗi được ghi lại thay vì làm sập Server.
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    internal static string[] OverviewRows(DataGridView grid)
    {
        var headers = grid.Columns.Cast<DataGridViewColumn>().OrderBy(c => c.DisplayIndex).ToArray();
        var title = string.Join(",", headers.Select(c => Csv(c.HeaderText)));
        var rows = grid.Rows.Cast<DataGridViewRow>().Where(row => !row.IsNewRow)
            .Select(row => string.Join(",", headers.Select(c =>
                Csv(Convert.ToString(row.Cells[c.Index].Value) ?? string.Empty))));
        return rows.Prepend(title).ToArray();
    }

    private void ExportOverview() => SaveCsv("ThietBi", OverviewRows(_overviewGrid));

    private void SaveCsv(string name, string[] lines)
    {
        if (lines.Length < 2) return;
        using var dialog = new SaveFileDialog
        {
            Title = $"Xuất {lines.Length - 1} dòng",
            Filter = "CSV UTF-8 (*.csv)|*.csv",
            DefaultExt = "csv",
            FileName = $"{MakeSafeFilePart(name)}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { File.WriteAllLines(dialog.FileName, lines, new System.Text.UTF8Encoding(true)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Lỗi xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string CsvLine(params object[] values) =>
        string.Join(",", values.Select(v => Csv(v.ToString() ?? "")));

    private static string ConnectionHeader => CsvLine("Tên máy", "IP phiên", "Tiến trình", "PID",
        "Giao thức", "IP:Cổng cục bộ", "IP:Cổng đích", "Trạng thái");

    internal string[] SelectedConnectionRows()
    {
        if (_selectedClient is not { } client) return Array.Empty<string>();
        return _connections.Rows.Select(row => CsvLine([client.MachineName, client.IpAddress, .. row.Cells]))
            .Prepend(ConnectionHeader).ToArray();
    }

    private void ExportSelectedConnections()
    {
        if (_selectedClient is { } client)
            SaveCsv($"KetNoi_{client.MachineName}", SelectedConnectionRows());
    }

    private void ExportAllClientConnections()
    {
        // Chụp danh sách trước khi hiển thị hộp thoại. Mỗi bảng đã công bố là bất biến.
        var clients = _clients.Where(c => c.Telemetry?.Published != null).ToArray();
        if (clients.Length == 0) return;
        int limited = clients.Count(c => c.Telemetry!.Published!.Total > c.Telemetry.Connections.Count);
        using var dialog = new FolderBrowserDialog
        {
            UseDescriptionForTitle = true,
            Description = $"Xuất {clients.Length}/{_clients.Count} Client có bảng kết nối, bỏ qua bộ lọc. "
                + (limited > 0 ? $"{limited} bảng vượt giới hạn {NetworkProtocol.MaxConnections} dòng." : "Mỗi máy một tệp.")
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            foreach (var client in clients)
            {
                string safeName = MakeSafeFilePart(client.MachineName);
                string file = $"{safeName}_{client.IpAddress}_{client.ClientId[..10]}_{DateTime.Now:yyyyMMdd_HHmmss}_connections.csv";
                using var stream = new FileStream(Path.Combine(dialog.SelectedPath, file), FileMode.CreateNew);
                using var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(true));
                writer.WriteLine(ConnectionHeader);
                foreach (var c in client.Telemetry!.Connections)
                    writer.WriteLine(CsvLine(client.MachineName, client.IpAddress, c.ProcessName, c.ProcessId, c.Protocol,
                        FormatEndpoint(c.LocalAddress, c.LocalPort), FormatEndpoint(c.RemoteAddress, c.RemotePort), c.State));
            }
            MessageBox.Show($"Đã xuất {clients.Length} tệp CSV.", "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    internal string[] PortRows(bool all)
    {
        IEnumerable<PortScanItem> results = all ? _lastScanResults : _scan.Rows.Select(row => (PortScanItem)row.Key);
        var header = CsvLine("Tên thiết bị", "Địa chỉ IP", "Cổng", "Tên dịch vụ", "Trạng thái", "Độ trễ (ms)");
        return results.Select(result => CsvLine(_activeScanTargetName, _activeScanTargetAddress, result.Port,
            result.Service, ScanStatus(result), result.LatencyMs >= 0 ? result.LatencyMs.ToString() : ""))
            .Prepend(header).ToArray();
    }

    private void ExportPortResults(bool all) =>
        SaveCsv($"Cong_{_activeScanTargetName}_{_activeScanTargetAddress}", PortRows(all));

    private static string MakeSafeFilePart(string value)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(value.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
        return string.IsNullOrWhiteSpace(safe) ? "device" : safe;
    }

    private static string Csv(string value)
    {
        // Giữ dữ liệu do Client cung cấp dưới dạng văn bản khi mở CSV.
        if (value.TrimStart() is [ '=' or '+' or '-' or '@', .. ]) value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private async void Form_Closing(object? sender, FormClosingEventArgs e)
    {
        if (_readyToClose) return;
        e.Cancel = true;
        if (_closing) return;
        _closing = true;
        Enabled = false;
        _refreshTimer.Stop();
        RequestStopPortScan();
        try
        {
            await _server.StopAsync();
            await _wifiWork;
            while (_scanCts != null || _switching) await Task.Delay(25);
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        finally
        {
            _identity?.Dispose();
            _refreshTimer.Dispose();
            _readyToClose = true;
            BeginInvoke(new Action(Close));
        }
    }
}

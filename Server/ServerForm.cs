using System.Net;

namespace NetworkMonitor;

/// <summary>Giao diện Server: quản lý Client, thống kê, xem kết nối và quét port máy được chọn.</summary>
public partial class ServerForm : Form
{
    private readonly NetworkServer _server = new();
    private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 1000 };
    private string _activeScanTargetName = "localhost";
    private string _activeScanTargetAddress = "127.0.0.1";
    private readonly Dictionary<string, StatisticsService> _statisticsByClient = new();
    private readonly Dictionary<string, DateTime> _lastPingTimestamps = new();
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
        if (SystemInformation.HighContrast)
        {
            _appCount.ForeColor = _serverConnectionCount.ForeColor =
                _serverDownload.ForeColor = _serverUpload.ForeColor = SystemColors.ControlText;
            _wifiStateValue.ForeColor = _hotspotCount.ForeColor =
                _hotspotDownload.ForeColor = _hotspotUpload.ForeColor = SystemColors.ControlText;
            _overviewGrid_down.DefaultCellStyle.ForeColor = _overviewGrid_up.DefaultCellStyle.ForeColor = SystemColors.WindowText;
        }
        _overview = new(_overviewGrid);
        _devices = new(_devicesGrid);
        _connections = new(_connectionsGrid);
        _network = new(_networkGrid);
        _wireless = new(_wifiGrid);
        _stats = new(_statsGrid);
        _scan = new(_scanGrid);
        _trusted = new(_trustGrid);
        _processTable = new(_processGrid);
        _socketTable = new(_socketGrid);
        ConfigureFilters();
        ConfigureSources();
        ConfigureActivity();
        ConfigurePairing();
        _refreshOverview.Click += (_, _) =>
        {
            StartLocalMeasurement();
            WifiAction(WifiCommand.Read);
            RefreshDashboard();
        };
        _exportOverview.Click += (_, _) => ExportOverview();
        _openClients.Click += (_, _) => _tabs.SelectedTab = _clientTab;
        _openWifi.Click += (_, _) => _tabs.SelectedTab = _hotspotTab;
        _bind.SelectedIndexChanged += (_, _) => SelectSource();
        _reloadIps.Click += (_, _) =>
        {
            if (_activeEndpoint == null) { ReloadEndpoints(); return; }
            try { Clipboard.SetText(_activeEndpoint.Ip.ToString()); }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, $"IP Server  {_activeEndpoint.Ip}", "Địa chỉ kết nối");
            }
        };
        _start.Click += async (_, _) => await ToggleServerAsync();
        _disconnect.Click += async (_, _) => await DisconnectSelectedClientAsync();
        _exportConnections.Click += (_, _) => ExportSelectedConnections();
        _exportAllConnections.Click += (_, _) => ExportAllClientConnections();
        _exportScan.Click += (_, _) => ExportPortResults(false);
        _exportAllScan.Click += (_, _) => ExportPortResults(true);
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
            if (_tabs.SelectedTab == _activityTab) RefreshActivity(force: true);
            if (_refreshTimer.Enabled && (_tabs.SelectedTab == _hotspotTab || _tabs.SelectedTab == _statsTab)) WifiAction(WifiCommand.Read);
            RefreshDashboard();
        };
        _btnStopScan.Enabled = false;
        _refreshTimer.Tick += (_, _) =>
        {
            StartLocalMeasurement();
            RefreshPairing();
            if (++_ticks % 4 == 0)
            {
                CheckEndpoint();
                if (_watchWifi || _ticks % 12 == 0) WifiAction(WifiCommand.Read);
            }
            RefreshDashboard();
        };
        Shown += async (_, _) =>
        {
            if (Width > Screen.FromControl(this).WorkingArea.Width || Height > Screen.FromControl(this).WorkingArea.Height)
                WindowState = FormWindowState.Maximized;
            BandwidthChart.Draw(_plot, []);
            LoadSecurity();
            if (_trust != null && _identity != null) await RestoreListenerAsync();
            if (_closing) return;
            UpdateWifiControls();
            RefreshDashboard();
            _refreshTimer.Start();
            StartLocalMeasurement();
            WifiAction(WifiCommand.Read);
        };
        FormClosing += Form_Closing;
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
                    && current.Telemetry?.MacAddress == old.Telemetry?.MacAddress
                    && current.Telemetry?.LocalIp == old.Telemetry?.LocalIp) continue;
                _statisticsByClient.Remove(old.ClientId);
                _lastPingTimestamps.Remove(old.ClientId);
            }
            _clients = clients;
            UpdateAdapterHistories(clients);
            ShowTrust();
            PumpAudit();
            RefreshOverview(clients);
            foreach (var client in clients)
            {
                var t = client.Telemetry;
                if (t == null || t.Timestamp == default) continue;
                if (!_statisticsByClient.TryGetValue(client.ClientId, out var statistics))
                {
                    statistics = new StatisticsService();
                    _statisticsByClient[client.ClientId] = statistics;
                }
                var previous = statistics.Bandwidth.LastOrDefault();
                if (t.Timestamp > previous.Time)
                {
                    if (t.TotalDownloadedBytes < previous.TotalDownloadedBytes || t.TotalUploadedBytes < previous.TotalUploadedBytes)
                    {
                        statistics.Reset();
                        _lastPingTimestamps.Remove(client.ClientId);
                    }
                    statistics.AddBandwidth(new BandwidthReading(t.Timestamp, t.DownloadBytesPerSecond,
                        t.UploadBytesPerSecond, t.TotalDownloadedBytes, t.TotalUploadedBytes));
                }
                if (t.PingTimestamp != DateTime.MinValue &&
                    (!_lastPingTimestamps.TryGetValue(client.ClientId, out var lastPing) || t.PingTimestamp > lastPing))
                {
                    statistics.AddPing(t.PingMs);
                    _lastPingTimestamps[client.ClientId] = t.PingTimestamp;
                }
            }
            RefreshDevices();
            RefreshActivityTargets();
        }
        finally { _refreshing = false; }
    }

    private void DrawSelectedChart(string? clientId)
    {
        var history = clientId == null ? null : _statisticsByClient.GetValueOrDefault(clientId);
        BandwidthChart.Draw(_plot, history?.Bandwidth ?? []);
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
            $"Ngắt phiên giám sát của {client.DisplayName} ({client.IpAddress})? Máy này vẫn có thể kết nối lại.",
            "Ngắt phiên Client", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;
        await _server.DisconnectAsync(client.ClientId, client.SessionId);
        RefreshDashboard();
    }

    private void ClearPortResults()
    {
        if (_scanCts != null) return;
        _lastScanResults.Clear();
        _scanProgress.Value = 0;
        _lblScanStatus.Text = ActivitySelection == null ? "Phiên đã kết thúc. Chọn lại thiết bị." : "Sẵn sàng";
        ApplyScanFilters();
    }

    // Giữ riêng từng địa chỉ / PID cùng lắng nghe một cổng trong cùng một lần đo.
    internal static List<PortScanItem> ListeningRows(IEnumerable<NetworkConnectionItem> connections,
        IEnumerable<int>? additionalPorts, int start, int end)
    {
        var rows = connections.Where(c => LocalActivity.IsListener(c) && c.LocalPort >= start && c.LocalPort <= end)
            .DistinctBy(c => (c.Protocol, c.LocalAddress, c.LocalPort, c.ProcessId))
            .Select(c => new PortScanItem
            {
                Port = c.LocalPort, LocalAddress = c.LocalAddress,
                ProcessName = c.ProcessId > 0 && c.ProcessName != "Unknown" ? c.ProcessName : null,
                ProcessId = c.ProcessId > 0 ? c.ProcessId : null,
                Service = PortScanner.GetServiceHint(c.LocalPort), Status = PortStatus.Open
            }).ToList();
        if (additionalPorts != null)
        {
            // Bảng kết nối bị giới hạn có thể thiếu PID của một số cổng đã báo.
            var seen = rows.Select(r => r.Port).ToHashSet();
            foreach (int port in additionalPorts)
                if (port >= start && port <= end && seen.Add(port))
                    rows.Add(new() { Port = port, Service = PortScanner.GetServiceHint(port), Status = PortStatus.Open });
        }
        return rows;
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
            if (!Matches(search, result.Port.ToString(), result.Service, result.ProcessName, result.ProcessId?.ToString(),
                result.LocalAddress, _activeScanTargetName, _activeScanTargetAddress)) continue;
            rows.Add(new(result, _activeScanTargetName, result.Port, result.ProcessName ?? "—",
                result.ProcessId?.ToString() ?? "—", result.LocalAddress ?? "—", result.Service, status,
                result.LatencyMs >= 0 ? result.LatencyMs.ToString() : "—"));
        }
        _scan.Show(rows);
        _scanCount.Text = $"{rows.Count}/{_lastScanResults.Count} dòng";
        _exportScan.Enabled = rows.Count > 0;
        _exportAllScan.Enabled = _lastScanResults.Count > 0;
    }

    internal async Task StartPortScanAsync()
    {
        if (_scanCts != null)
            return;
        var target = ActivitySelection;
        if (target?.Session == null || !IPAddress.TryParse(target.Address, out var targetIp))
        {
            _lblScanStatus.Text = "Chọn máy chủ hoặc một Client hợp lệ.";
            return;
        }
        int start = (int)_numStartPort.Value;
        int end = (int)_numEndPort.Value;
        int timeout = (int)_numTimeout.Value;
        ClearPortResults();
        if (end < start)
        {
            _lblScanStatus.Text = "Cổng kết thúc phải lớn hơn hoặc bằng cổng bắt đầu.";
            return;
        }
        bool isLocalTarget = target.Session == Guid.Empty;
        var selectedClientSnapshot = _clients.FirstOrDefault(c => c.SessionId == target.Session);
        var sample = selectedClientSnapshot?.Telemetry;
        if (!isLocalTarget && sample?.Published == null && sample?.TcpListeningPorts == null)
        {
            _lblScanStatus.Text = "Chưa nhận được bảng cổng từ Client. Chờ lần cập nhật tiếp theo.";
            return;
        }
        var scanCts = new CancellationTokenSource();
        _scanCts = scanCts;
        CancellationToken token = scanCts.Token;
        _activeScanTargetName = target.Name;
        _activeScanTargetAddress = target.Address;
        int total = 0;
        _btnStartScan.Enabled = false;
        _btnStopScan.Enabled = true;
        _reloadScan.Enabled = _cmbScanDevice.Enabled = false;
        _lblScanStatus.Text = $"Đang đọc TCP LISTEN trên {target.Name}…";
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
            List<PortScanItem>? inventory;
            if (isLocalTarget)
            {
                var local = await Task.Run(() => LocalActivity.Read(false), token);
                token.ThrowIfCancellationRequested();
                var ports = local.Connections == null ? PortScanner.GetLocalListeningPorts(start, end) : null;
                inventory = local.Connections == null && ports == null ? null
                    : ListeningRows(local.Connections ?? [], ports, start, end);
            }
            else
            {
                // Chỉ dùng PID từ cùng một bảng đã nhận đủ trang.
                bool published = sample!.Published != null;
                bool limited = sample.Published?.Total > sample.Connections.Count;
                inventory = ListeningRows(published ? sample.Connections : [],
                    !published || (limited && sample.Page == null) ? sample.TcpListeningPorts : null, start, end);
            }
            bool hasDeviceInventory = inventory != null;
            total = inventory?.Count ?? end - start + 1;
            _scanProgress.Maximum = Math.Max(1, total);
            if (inventory != null)
            {
                foreach (var row in inventory)
                {
                    token.ThrowIfCancellationRequested();
                    scanResults.Add(row);
                    completed++;
                    if (completed % 100 == 0)
                    {
                        progress.Report(completed);
                        await Task.Yield();
                    }
                }
            }
            else
            {
                // Chỉ dự phòng trên chính máy chủ nếu cả hai API đọc LISTEN đều lỗi.
                if (!isLocalTarget || total > 20001)
                {
                    _lblScanStatus.Text = "Không đọc được bảng LISTEN. Chọn tối đa 20.001 cổng trên localhost.";
                    return;
                }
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
                _lastScanResults.AddRange(scanResults.OrderBy(r => r.Port).ThenBy(r => r.LocalAddress).ThenBy(r => r.ProcessId));
                _scanProgress.Value = Math.Min(_scanProgress.Maximum, completed);
                int openCount = _lastScanResults.Where(r => r.Status == PortStatus.Open).Select(r => r.Port).Distinct().Count();
                int closedCount = _lastScanResults.Count(r => r.Status == PortStatus.Closed);
                int filteredCount = _lastScanResults.Count(r => r.Status == PortStatus.Filtered);
                _lblScanStatus.Text = hasDeviceInventory
                    ? $"{openCount} cổng TCP LISTEN trên {target.Name} trong khoảng {start}–{end}   •   {_lastScanResults.Count} dòng"
                    : $"Hoàn tất {completed}/{total} | Mở: {openCount} | Đóng: {closedCount} | Bị lọc: {filteredCount}.";
                if (sample?.Published is { } published)
                    _lblScanStatus.Text += $"   •   Mẫu lúc {published.CapturedAt:HH:mm:ss}";
                if (_lastScanResults.Any(r => r.Status == PortStatus.Open && r.ProcessId == null))
                    _lblScanStatus.Text += "   •   Dấu — ở PID khi chưa có dữ liệu.";
                if (sample?.Published is { } table && table.Total > sample.Connections.Count)
                    _lblScanStatus.Text += "   •   Bảng kết nối Client bị giới hạn.";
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
                _lblScanStatus.Text = $"Quét cổng thất bại • {ex.Message}";
            }
        }
        finally
        {
            if (ReferenceEquals(_scanCts, scanCts))
                _scanCts = null;
            scanCts.Dispose();
            if (!IsDisposed && !Disposing)
            {
                _btnStopScan.Enabled = false;
                _reloadScan.Enabled = _cmbScanDevice.Enabled = true;
                RefreshActivityTargets();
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
        return _connections.Rows.Select(row => CsvLine([client.DisplayName, client.IpAddress, .. row.Cells]))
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
                    writer.WriteLine(CsvLine(client.DisplayName, client.IpAddress, c.ProcessName, c.ProcessId, c.Protocol,
                        FormatEndpoint(c.LocalAddress, c.LocalPort), FormatEndpoint(c.RemoteAddress, c.RemotePort), c.State));
            }
            MessageBox.Show($"Đã xuất {clients.Length} tệp CSV.", "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    internal string[] PortRows(bool all)
    {
        IEnumerable<PortScanItem> results = all ? _lastScanResults : _scan.Rows.Select(row => (PortScanItem)row.Key);
        var header = CsvLine("Tên thiết bị", "Địa chỉ IP", "Cổng", "Tiến trình", "PID", "Địa chỉ lắng nghe",
            "Dịch vụ gợi ý", "Trạng thái", "Độ trễ (ms)");
        return results.Select(result => CsvLine(_activeScanTargetName, _activeScanTargetAddress, result.Port,
            result.ProcessName ?? "", result.ProcessId?.ToString() ?? "", result.LocalAddress ?? "",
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
            await Task.WhenAll(_wifiWork, _localWork, _activityWork);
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

using System.Net.NetworkInformation;

namespace NetworkMonitor;

/// <summary>Hiển thị lưu lượng, tiến trình và cổng trên chính máy Client.</summary>
public partial class ClientForm : Form
{
    private readonly AdapterSampler _additional = new();
    private readonly BandwidthMonitor _bandwidth = new();
    private readonly ClientConnectionService _connectionService = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private readonly List<BandwidthReading> _recent = new(BandwidthChart.WindowSize);
    private readonly CancellationTokenSource _connectionCts = new();
    private Task _connection = Task.CompletedTask;
    private Task _measurement = Task.CompletedTask;
    private bool _closing, _readyToClose;
    public bool ShouldReturnToLogin { get; private set; }
    private readonly object _telemetryLock = new();
    private NetworkAdapterItem? _adapter;
    private List<NetworkAdapterItem> _availableAdapters = new();
    private bool _updatingAdapterChoices;
    private bool _autoSelectAdapter = true;
    private string? _routeIp;
    private bool _adapterStateInitialized;
    private int _adapterRefreshCountdown;
    private ClientTelemetry _latestTelemetry = new();
    private List<NetworkConnectionItem> _connections = new();
    private ConnectionPage? _capture;
    private long _sequence;
    private List<int>? _listeningPorts;
    private long _pingMs = -1;
    private DateTime _pingTimestamp = DateTime.MinValue;
    private int _pingCountdown;
    private int _connectionCountdown;
    private bool _tickBusy;
    private bool _refreshRequested;
    private readonly MonitorTable _processRows;
    private readonly MonitorTable _portRows;
    private LocalActivity? _activity;

    public ClientForm()
    {
        InitializeComponent();
        if (SystemInformation.HighContrast)
            _lblDownload.ForeColor = _lblUpload.ForeColor = _lblPing.ForeColor = SystemColors.ControlText;
        _processRows = new(_processGrid);
        _portRows = new(_portGrid);
        _portMode.SelectedIndex = 0;
        _viewProcessPorts.Enabled = false;
        _processSearch.TextChanged += (_, _) => ShowProcesses();
        _clearProcesses.Click += (_, _) => _processSearch.Clear();
        _processGrid.CurrentCellChanged += (_, _) => _viewProcessPorts.Enabled = _processRows.SelectedKey != null;
        _processGrid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ViewProcessPorts(); };
        _viewProcessPorts.Click += (_, _) => ViewProcessPorts();
        _portSearch.TextChanged += (_, _) => ShowPorts();
        _portMode.SelectedIndexChanged += (_, _) => ShowPorts();
        _portFrom.ValueChanged += (_, _) => ShowPorts();
        _portTo.ValueChanged += (_, _) => ShowPorts();
        _clearPorts.Click += (_, _) => ResetPorts();
        _refreshProcesses.Click += (_, _) => RequestActivity();
        _refreshPorts.Click += (_, _) => RequestActivity();
        _tabs.SelectedIndexChanged += (_, _) =>
        {
            if (_tabs.SelectedTab == _portPage) ShowPorts();
            if (_tabs.SelectedTab == _processPage) ShowProcesses();
            if (_timer.Enabled && _tabs.SelectedTab != _usagePage) RequestActivity();
        };
        _cmbAdapters.SelectedIndexChanged += AdapterSelectionChanged;
        _btnLogout.Click += (_, _) => { ShouldReturnToLogin = true; Close(); };
        _timer.Tick += (_, _) => { if (!_tickBusy && !_closing) _measurement = MeasureAsync(); };
        FormClosing += CloseClient;
    }

    internal ClientForm(LoginInfo login, System.Security.Cryptography.X509Certificates.X509Certificate2 identity) : this()
    {
        _identity.Text = Environment.MachineName;
        Shown += (_, _) =>
        {
            LoadAdapter();
            _timer.Start();
            _measurement = MeasureAsync();
            _connection = Task.Run(() => _connectionService.RunAsync(login, identity, GetTelemetrySnapshot,
                SetConnectionStatus, _connectionCts.Token));
        };
    }

    private async void CloseClient(object? sender, FormClosingEventArgs e)
    {
        if (_readyToClose) return;
        e.Cancel = true;
        if (_closing) return;
        _closing = true;
        _timer.Stop();
        _connectionCts.Cancel();
        try { await Task.WhenAll(_measurement, _connection); }
        catch (OperationCanceledException) { }
        finally
        {
            _connectionCts.Dispose();
            _bandwidth.Dispose();
            _timer.Dispose();
            _readyToClose = true;
            BeginInvoke(new Action(Close));
        }
    }

    private void LoadAdapter()
    {
        _autoSelectAdapter = true;
        RefreshAdapterChoices();
        _adapterRefreshCountdown = 5;
    }

    private void AdapterSelectionChanged(object? sender, EventArgs e)
    {
        if (_updatingAdapterChoices || _cmbAdapters.SelectedItem is not AdapterChoice choice)
            return;

        _autoSelectAdapter = choice.IsAutomatic;
        if (choice.IsAutomatic)
        {
            _routeIp = NetworkInfoService.GetDefaultRouteIp();
            ApplyAdapter(AdapterSampler.Preferred(_availableAdapters, _routeIp));
        }
        else
        {
            if (choice.Adapter?.Status != OperationalStatus.Up)
            {
                _cmbAdapters.SelectedIndex = 0;
                _adapterStatus.Text = $"Card đã ngắt • Tự động chọn {_adapter?.Name ?? "khi có mạng"}.";
                return;
            }
            ApplyAdapter(choice.Adapter);
        }
    }

    /// <summary>
    /// Cập nhật danh sách card mạng định kỳ. Chế độ Tự động bám theo card có default route;
    /// người dùng cũng có thể chọn cố định một card cụ thể từ ComboBox.
    /// </summary>
    private void RefreshAdapterChoices()
    {
        List<NetworkAdapterItem> latest;
        try
        {
            latest = NetworkInfoService.GetAllAdapters();
        }
        catch (NetworkInformationException)
        {
            _adapterStatus.Text = "Chưa đọc được danh sách card mạng. Sẽ tự thử lại.";
            return;
        }

        string? previousId = _adapter?.Id;
        string? manualId = _autoSelectAdapter ? null : previousId;
        bool listChanged = !AdapterListsEquivalent(_availableAdapters, latest);
        _availableAdapters = latest;

        if (listChanged || _cmbAdapters.Items.Count == 0)
        {
            _updatingAdapterChoices = true;
            try
            {
                _cmbAdapters.BeginUpdate();
                _cmbAdapters.Items.Clear();
                _cmbAdapters.Items.Add(AdapterChoice.Automatic());
                foreach (NetworkAdapterItem adapter in _availableAdapters)
                    _cmbAdapters.Items.Add(AdapterChoice.ForAdapter(adapter));

                if (_autoSelectAdapter)
                {
                    _cmbAdapters.SelectedIndex = 0;
                }
                else
                {
                    int selectedIndex = -1;
                    for (int i = 1; i < _cmbAdapters.Items.Count; i++)
                    {
                        if (_cmbAdapters.Items[i] is AdapterChoice item && item.Adapter?.Id == manualId)
                        {
                            selectedIndex = i;
                            break;
                        }
                    }

                    if (selectedIndex >= 0)
                    {
                        _cmbAdapters.SelectedIndex = selectedIndex;
                    }
                    else
                    {
                        // Card đã bị tháo/gỡ khỏi Windows: quay về chế độ tự động.
                        _autoSelectAdapter = true;
                        _cmbAdapters.SelectedIndex = 0;
                    }
                }
            }
            finally
            {
                _cmbAdapters.EndUpdate();
                _updatingAdapterChoices = false;
            }
        }

        _routeIp = NetworkInfoService.GetDefaultRouteIp();
        NetworkAdapterItem? target = _autoSelectAdapter
            ? AdapterSampler.Preferred(_availableAdapters, _routeIp)
            : _availableAdapters.FirstOrDefault(a => a.Id == manualId);

        if (target?.Status != OperationalStatus.Up && !_autoSelectAdapter)
        {
            _autoSelectAdapter = true;
            _updatingAdapterChoices = true;
            try { _cmbAdapters.SelectedIndex = 0; }
            finally { _updatingAdapterChoices = false; }
            target = AdapterSampler.Preferred(_availableAdapters, _routeIp);
        }

        if (target == null)
        {
            if (!_adapterStateInitialized || _adapter != null)
                ApplyAdapter(null);
            return;
        }

        // Tuyến Internet có thể đổi trong lúc IP của card đang đo vẫn giữ nguyên.
        ApplyAdapter(target);
    }

    private static bool AdapterListsEquivalent(IReadOnlyList<NetworkAdapterItem> left, IReadOnlyList<NetworkAdapterItem> right)
    {
        if (left.Count != right.Count) return false;
        for (int i = 0; i < left.Count; i++)
        {
            if (left[i].Id != right[i].Id || !AdapterDetailsEqual(left[i], right[i]))
                return false;
        }
        return true;
    }

    private static bool AdapterDetailsEqual(NetworkAdapterItem left, NetworkAdapterItem right) =>
        left.Name == right.Name &&
        left.Description == right.Description &&
        left.Status == right.Status &&
        left.IpAddress == right.IpAddress &&
        left.Gateway == right.Gateway &&
        left.Dns == right.Dns && left.SubnetMask == right.SubnetMask &&
        left.MacAddress == right.MacAddress &&
        left.SpeedBits == right.SpeedBits;

    internal void ApplyAdapter(NetworkAdapterItem? adapter)
    {
        // Tốc độ liên kết Wi-Fi và DNS có thể thay đổi nhiều lần trong một phiên.
        bool changed = !_adapterStateInitialized || _adapter?.Id != adapter?.Id ||
            _adapter?.IpAddress != adapter?.IpAddress || _adapter?.MacAddress != adapter?.MacAddress;
        if (changed || _adapter?.Gateway != adapter?.Gateway) ResetPing();
        _adapter = adapter;
        _adapterStateInitialized = true;
        _lblDns.Text = adapter?.Dns ?? "N/A";
        _lblMask.Text = adapter?.SubnetMask ?? "N/A";

        if (adapter == null)
        {
            _bandwidth.Initialize(string.Empty);
            _lblIp.Text = "N/A";
            _lblGateway.Text = "N/A";
            _lblMac.Text = "N/A";
            _lblSpeed.Text = "N/A";
            _lblSource.Text = "Chưa có card mạng khả dụng";
            _adapterStatus.Text = "Không tìm thấy card mạng đang hoạt động.";
        }
        else
        {
            if (changed || !_bandwidth.IsInitialized)
                _bandwidth.Initialize(adapter.Id);

            _lblIp.Text = adapter.IpAddress;
            _lblGateway.Text = adapter.Gateway;
            _lblMac.Text = adapter.MacAddress;
            _lblSpeed.Text = adapter.SpeedBits > 0 ? FormatHelper.FormatBits(adapter.SpeedBits) : "—";
            _lblSource.Text = _bandwidth.Source;

            if (adapter.Status != OperationalStatus.Up)
            {
                _adapterStatus.Text = $"Card {adapter.Name} hiện không hoạt động.";
            }
            else if (!_bandwidth.IsInitialized)
            {
                _adapterStatus.Text = $"Không thể đọc thống kê của card {adapter.Name}: {_bandwidth.Source}.";
            }
            else
            {
                _adapterStatus.Text = AdapterSampler.DescribeSelection(adapter.Name, adapter.IpAddress, _autoSelectAdapter, _routeIp);
            }
        }

        if (changed)
        {
            lock (_telemetryLock)
            {
                _latestTelemetry = new ClientTelemetry
                {
                    Timestamp = default,
                    AdapterName = adapter?.Name ?? "N/A",
                    AdapterDescription = adapter?.Description ?? "N/A",
                    LocalIp = adapter?.IpAddress ?? "N/A",
                    Dns = adapter?.Dns ?? "N/A",
                    SubnetMask = adapter?.SubnetMask ?? "N/A",
                    Gateway = adapter?.Gateway ?? "N/A",
                    MacAddress = adapter?.MacAddress ?? "N/A",
                    LinkSpeedBits = adapter?.SpeedBits ?? 0
                };
            }

            _recent.Clear();
            ClearRates();
            _lblTotalDownload.Text = _lblTotalUpload.Text = "Tổng phiên  —";
            _lblLastUpdated.Text = "—";
            _connectionCountdown = 0;
            _connections = new();
            _capture = null;
            _listeningPorts = null;
            BandwidthChart.Draw(_plot, _recent);
        }
    }

    private sealed class AdapterChoice
    {
        public bool IsAutomatic { get; }
        public NetworkAdapterItem? Adapter { get; }

        private AdapterChoice(bool isAutomatic, NetworkAdapterItem? adapter)
        {
            IsAutomatic = isAutomatic;
            Adapter = adapter;
        }

        public static AdapterChoice Automatic() => new(true, null);
        public static AdapterChoice ForAdapter(NetworkAdapterItem adapter) => new(false, adapter);

        public override string ToString() => IsAutomatic
            ? "Tự động (card đang dùng Internet)"
            : $"{Adapter!.Name}  |  {Adapter.IpAddress}  |  {(Adapter.Status == OperationalStatus.Up ? "Đang hoạt động" : "Ngắt kết nối")}";
    }

    private async Task MeasureAsync()
    {
        if (_tickBusy || IsDisposed) return;
        _tickBusy = true;
        try
        {
            if (_adapterRefreshCountdown <= 0)
            {
                RefreshAdapterChoices();
                _adapterRefreshCountdown = 5;
            }
            else
            {
                _adapterRefreshCountdown--;
            }

            // Bảng cổng thuộc toàn máy, kể cả khi không có card đo lưu lượng.
            bool publish = _connectionCountdown <= 0;
            if (publish || _refreshRequested)
            {
                bool withProcesses = _tabs.SelectedTab == _processPage;
                _refreshRequested = false;
                var activity = await Task.Run(() => LocalActivity.Read(withProcesses));
                if (_closing || IsDisposed) return;
                ShowActivity(activity);
                // Làm mới tại máy không thay đổi nhịp gửi bảng kết nối về Server.
                if (publish)
                {
                    _connectionCountdown = 5;
                    _connections = activity.Connections ?? [];
                    _capture = activity.Connections == null ? null : new(++_sequence, 0, _connections.Count, activity.CapturedAt);
                    _listeningPorts = activity.Connections?.Where(LocalActivity.IsListener)
                        .Select(c => c.LocalPort).Distinct().Order().ToList();
                }
            }
            _connectionCountdown--;

            if (_adapter == null || !_bandwidth.IsInitialized) return;

            var sampled = _adapter;
            BandwidthReading reading;
            try { reading = _bandwidth.Read(); }
            catch (NetworkInformationException)
            {
                ClearRates();
                ResetPing();
                _adapterStatus.Text = "Card mạng không khả dụng.";
                return;
            }

            DisplayReading(reading);

            if (_pingCountdown <= 0)
            {
                _pingCountdown = 4;
                string pingTarget = _adapter.Gateway != "N/A" ? _adapter.Gateway : "8.8.8.8";
                long ping = await NetworkInfoService.PingHostAsync(pingTarget, 1000);
                if (_closing || _adapter != sampled) return;
                DisplayPing(pingTarget, ping, DateTime.Now);
            }
            else _pingCountdown--;

            var adapters = _availableAdapters;
            var others = await Task.Run(() =>
            {
                try { return _additional.Measure(adapters, sampled.Id); }
                catch (NetworkInformationException) { return Array.Empty<AdapterSample>(); }
            });
            if (_closing || _adapter != sampled) return;
            var telemetry = new ClientTelemetry
            {
                Automatic = _autoSelectAdapter,
                RouteIp = _routeIp,
                CounterSource = _bandwidth.Source,
                OtherAdapters = others.Take(AdapterSampler.Limit).ToArray(),
                Timestamp = DateTime.Now,
                AdapterName = _adapter.Name,
                AdapterDescription = _adapter.Description,
                LocalIp = _adapter.IpAddress,
                Gateway = _adapter.Gateway,
                Dns = _adapter.Dns,
                SubnetMask = _adapter.SubnetMask,
                MacAddress = _adapter.MacAddress,
                LinkSpeedBits = _adapter.SpeedBits,
                DownloadBytesPerSecond = reading.DownloadBps,
                UploadBytesPerSecond = reading.UploadBps,
                TotalDownloadedBytes = reading.TotalDownloadedBytes,
                TotalUploadedBytes = reading.TotalUploadedBytes,
                PingMs = _pingMs,
                PingTimestamp = _pingTimestamp,
                Published = _capture,
                ConnectionCount = _capture?.Total,
                Connections = _connections,
                ListeningPortCount = _listeningPorts?.Count,
                TcpListeningPorts = _listeningPorts?.Take(NetworkProtocol.MaxPorts).ToList()
            };
            lock (_telemetryLock) _latestTelemetry = telemetry;
        }
        catch (Exception ex) { _adapterStatus.Text = $"Không thể cập nhật • {ex.Message}"; }
        finally { _tickBusy = false; }
    }

    private void RequestActivity()
    {
        _refreshRequested = true;
        _refreshProcesses.Enabled = _refreshPorts.Enabled = false;
        if (_tabs.SelectedTab == _processPage) _processCount.Text = "Đang đọc tiến trình…";
        else _portCount.Text = "Đang đọc bảng cổng trên máy này…";
    }

    internal void ShowActivity(LocalActivity activity)
    {
        _activity = activity;
        _refreshProcesses.Enabled = _refreshPorts.Enabled = !_refreshRequested;
        if (_tabs.SelectedTab == _processPage) ShowProcesses();
        if (_tabs.SelectedTab == _portPage) ShowPorts();
    }

    private void ShowProcesses()
    {
        string term = _processSearch.Text.Trim();
        _clearProcesses.Enabled = _processSearch.TextLength > 0;
        var processes = _activity?.Processes;
        var connections = _activity?.Connections?.ToLookup(c => c.ProcessId);
        var rows = new List<MonitorRow>();
        foreach (var process in (processes ?? []).OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ThenBy(p => p.Pid))
        {
            if (term.Length > 0 && !process.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                && !process.Pid.ToString().Contains(term)) continue;
            // PID 0 có thể là socket đã đóng, không gán cho System Idle.
            var owned = process.Pid == 0 ? [] : connections?[process.Pid] ?? [];
            rows.Add(new(process.Pid, process.Name, process.Pid,
                connections == null ? "—" : owned.Where(LocalActivity.IsListener).Select(c => c.LocalPort).Distinct().Count(),
                connections == null ? "—" : owned.Count(c => c.State == "ESTABLISHED"),
                connections == null ? "—" : owned.Where(LocalActivity.IsUdp).Select(c => c.LocalPort).Distinct().Count()));
        }
        _processRows.Show(rows);
        _viewProcessPorts.Enabled = _processRows.SelectedKey != null;
        _processCount.Text = processes == null ? "Chưa đọc được tiến trình. Bấm Làm mới để thử lại."
            : $"{rows.Count}/{processes.Count} tiến trình   •   {_activity!.CapturedAt:HH:mm:ss}   •   " +
              (connections == null ? "Chưa đọc được bảng cổng." : "Tự cập nhật khoảng 5 giây một lần.");
    }

    private void ViewProcessPorts()
    {
        if (_processRows.SelectedKey is not int pid) return;
        ResetPorts($"pid:{pid}", 2);
        _tabs.SelectedTab = _portPage;
    }

    private void ResetPorts(string term = "", int mode = 0)
    {
        _portFrom.Value = 1;
        _portTo.Value = 65535;
        _portMode.SelectedIndex = mode;
        _portSearch.Text = term;
    }

    private void ShowPorts()
    {
        int start = (int)_portFrom.Value, end = (int)_portTo.Value;
        string term = _portSearch.Text.Trim();
        int mode = _portMode.SelectedIndex;
        _clearPorts.Enabled = _portSearch.TextLength > 0 || mode != 0 || start != 1 || end != 65535;
        if (start > end || _activity?.Connections == null)
        {
            _portRows.Show([]);
            _portCount.Text = start > end ? "Cổng bắt đầu phải nhỏ hơn hoặc bằng cổng kết thúc."
                : "Chưa đọc được bảng cổng. Bấm Quét lại để thử lại.";
            return;
        }

        var rows = new List<MonitorRow>();
        foreach (var c in _activity.Connections.OrderBy(c => c.LocalPort))
        {
            if (c.LocalPort < start || c.LocalPort > end) continue;
            if (mode == 0 && !LocalActivity.IsListener(c) || mode == 1 && !LocalActivity.IsUdp(c)) continue;
            if (!LocalActivity.Matches(c, term)) continue;
            string remote = LocalActivity.Remote(c);
            rows.Add(new((c.ProcessId, c.Protocol, c.LocalAddress, c.LocalPort, remote), c.ProcessName, c.ProcessId,
                c.Protocol, c.LocalAddress, c.LocalPort, remote, LocalActivity.IsUdp(c) ? "Đã gắn cổng" : c.State));
        }
        _portRows.Show(rows);
        int ports = rows.Select(r => (int)r.Cells[4]).Distinct().Count();
        _portCount.Text = $"{ports} cổng   •   {rows.Count} dòng   •   {_activity.CapturedAt:HH:mm:ss}   •   " +
            (rows.Count == 0 ? "Không có dòng khớp bộ lọc." : "Tự cập nhật khoảng 5 giây một lần.");
    }

    private void ClearRates()
    {
        _lblDownload.Text = _lblUpload.Text = _downloadBits.Text = _uploadBits.Text = "—";
    }

    private void ResetPing()
    {
        _pingCountdown = 0;
        _pingMs = -1;
        _pingTimestamp = DateTime.MinValue;
        _lblPing.Text = "—";
        _pingTarget.Text = "Đích  —";
        _pingTime.Text = "Lần đo  —";
    }

    internal void DisplayPing(string target, long ms, DateTime measuredAt)
    {
        _pingMs = ms;
        _pingTimestamp = measuredAt;
        _lblPing.Text = ms < 0 ? "Không phản hồi" : $"{ms} ms";
        _pingTarget.Text = $"Đích  {target}";
        _pingTime.Text = $"Lần đo  {measuredAt:HH:mm:ss}";
    }

    internal void DisplayReading(BandwidthReading reading)
    {
        _lblDownload.Text = FormatHelper.FormatSpeed(reading.DownloadBps);
        _lblUpload.Text = FormatHelper.FormatSpeed(reading.UploadBps);
        _downloadBits.Text = FormatHelper.FormatBits(reading.DownloadBps * 8);
        _uploadBits.Text = FormatHelper.FormatBits(reading.UploadBps * 8);
        _lblTotalDownload.Text = $"Tổng phiên  {FormatHelper.FormatSize(reading.TotalDownloadedBytes)}";
        _lblTotalUpload.Text = $"Tổng phiên  {FormatHelper.FormatSize(reading.TotalUploadedBytes)}";
        _lblLastUpdated.Text = reading.Time.ToLocalTime().ToString("HH:mm:ss");
        _lblSource.Text = _bandwidth.Source;
        if (_recent.Count == BandwidthChart.WindowSize) _recent.RemoveAt(0);
        _recent.Add(reading);
        BandwidthChart.Draw(_plot, _recent);
    }

    private ClientTelemetry GetTelemetrySnapshot()
    {
        // Các lần đo tạo đối tượng mới, không sửa dữ liệu đã công bố.
        lock (_telemetryLock) return _latestTelemetry;
    }

    private void SetConnectionStatus(string message)
    {
        if (IsDisposed || !IsHandleCreated) return;
        try
        {
            BeginInvoke(new Action(() =>
            {
                _lblStatus.Text = message;
            }));
        }
        catch (InvalidOperationException) { }
    }
}

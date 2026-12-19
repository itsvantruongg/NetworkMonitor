using System.Net.NetworkInformation;

namespace NetworkMonitor;

public sealed partial class ClientForm : Form
{
    private readonly StatisticsService _statistics = new();
    private readonly BandwidthMonitor _bandwidth = new();
    private readonly System.Windows.Forms.Timer _timer;
    private readonly LoginInfo? _loginInfo;
    private readonly CancellationTokenSource _connectionCts = new();
    private int _adapterVersion;
    public bool ShouldReturnToLogin { get; private set; }
    private readonly object _telemetryLock = new();
    private NetworkAdapterItem? _adapter;
    private List<NetworkAdapterItem> _availableAdapters = new();
    private bool _updatingAdapterChoices;
    private bool _autoSelectAdapter = true;
    private bool _adapterStateInitialized;
    private int _adapterRefreshCountdown;
    private ClientTelemetry _latestTelemetry = new();
    private List<NetworkConnectionItem> _connections = new();
    private bool _connectionsInitialized;
    private long _pingMs = -1;
    private DateTime _pingTimestamp = DateTime.MinValue;
    private int _pingCountdown;
    private int _connectionCountdown;
    private bool _tickBusy;


    public ClientForm()
    {
        InitializeComponent();
        // Designer có thể bỏ khởi tạo container khi không có component trên khay thiết kế.
        components ??= new System.ComponentModel.Container();
        _timer = new System.Windows.Forms.Timer(components) { Interval = 1000 };
        _timer.Tick += Timer_Tick;
    }

    public ClientForm(LoginInfo loginInfo) : this()
    {
        _loginInfo = loginInfo;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (DesignMode || _loginInfo == null) return;
        _activity.Start(Environment.MachineName);
        _localDevice.Text = $"{Environment.MachineName} · TCP/UDP trên tất cả card mạng";
        LoadAdapter();
        _timer.Start();
        // Dịch vụ tạo định danh trên đĩa, chỉ khởi tạo khi thật sự chạy Client.
        var service = new ClientConnectionService();
        _ = service.RunAsync(_loginInfo.ServerAddress, _loginInfo.DisplayName, GetTelemetrySnapshot,
            SetConnectionStatus, _ => { }, HandleServerDisconnect, _connectionCts.Token);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _activity.Stop();
        _connectionCts.Cancel();
        _connectionCts.Dispose();
        _bandwidth.Dispose();
        base.OnFormClosed(e);
    }

    private void Tab_Changed(object? sender, EventArgs e)
    {
        if (_loginInfo == null) return;
        if (_tabs.SelectedTab == activityPage) _ = _activity.RefreshLocalAsync();
        else DisplayReadings();
    }

    private void RefreshActivity_Click(object? sender, EventArgs e) => _ = _activity.RefreshLocalAsync();

    private void DisplayReadings()
    {
        if (_tabs.SelectedTab == statisticsPage)
        {
            _statsCard.Text = _adapter == null ? "Chưa có card mạng" :
                $"{_adapter.Name} ({_adapter.IpAddress}) · Băng thông theo card · TCP/UDP toàn máy";
            _stats.Display(_statistics, _connectionsInitialized ? _connections.Count : null, _adapter?.Gateway, false);
        }
        else if (_tabs.SelectedTab == overviewPage)
            StatisticsView.DrawBandwidth(_plot, _statistics.Bandwidth.TakeLast(60));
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
            ApplyAdapter(FindPreferredAdapter(_availableAdapters));
        }
        else
        {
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
            latest = new List<NetworkAdapterItem>();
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

        NetworkAdapterItem? target = _autoSelectAdapter
            ? FindPreferredAdapter(_availableAdapters)
            : _availableAdapters.FirstOrDefault(a => a.Id == manualId);

        if (target == null && !_autoSelectAdapter)
        {
            _autoSelectAdapter = true;
            _updatingAdapterChoices = true;
            try { _cmbAdapters.SelectedIndex = 0; }
            finally { _updatingAdapterChoices = false; }
            target = FindPreferredAdapter(_availableAdapters);
        }

        if (target == null)
        {
            if (!_adapterStateInitialized || _adapter != null)
                ApplyAdapter(null);
            return;
        }

        bool adapterIdentityChanged = !string.Equals(previousId, target.Id, StringComparison.Ordinal);
        bool adapterDetailsChanged = _adapter == null || !AdapterDetailsEqual(_adapter, target);
        if (adapterIdentityChanged || adapterDetailsChanged)
            ApplyAdapter(target);
    }

    private static NetworkAdapterItem? FindPreferredAdapter(IEnumerable<NetworkAdapterItem> adapters)
    {
        List<NetworkAdapterItem> list = adapters.ToList();
        string? defaultRouteIp = NetworkInfoService.GetDefaultRouteIp();

        return list.FirstOrDefault(a => a.Status == OperationalStatus.Up && a.IpAddress == defaultRouteIp)
            ?? list.FirstOrDefault(a => a.Status == OperationalStatus.Up && a.IpAddress != "N/A" && a.Gateway != "N/A")
            ?? list.FirstOrDefault(a => a.Status == OperationalStatus.Up && a.IpAddress != "N/A")
            ?? list.FirstOrDefault(a => a.Status == OperationalStatus.Up);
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
        left.MacAddress == right.MacAddress &&
        left.SpeedBits == right.SpeedBits;

    private void ApplyAdapter(NetworkAdapterItem? adapter)
    {
        bool changed = !_adapterStateInitialized || _adapter?.Id != adapter?.Id;
        bool resumed = adapter?.Status == OperationalStatus.Up && _adapter?.Status != OperationalStatus.Up;
        _adapter = adapter;
        _adapterStateInitialized = true;
        // Một thay đổi tốc độ liên kết trên cùng card không bắt đầu phiên đo mới.
        if (changed || (adapter != null && !_bandwidth.IsInitialized && resumed))
        {
            _adapterVersion++;
            _bandwidth.Initialize(adapter?.Id ?? string.Empty);
            _statistics.Reset();
            _pingMs = -1;
            _pingTimestamp = DateTime.MinValue;
            _pingCountdown = 0;
            _lblPing.Text = _lblLastUpdated.Text = "—";
            _lblDownload.Text = _lblUpload.Text = _totalDown.Text = _totalUp.Text = "—";
            lock (_telemetryLock)
            {
                _latestTelemetry = new ClientTelemetry
                {
                    AdapterName = adapter?.Name ?? "N/A",
                    AdapterDescription = adapter?.Description ?? "N/A",
                    LocalIp = adapter?.IpAddress ?? "N/A",
                    Gateway = adapter?.Gateway ?? "N/A",
                    MacAddress = adapter?.MacAddress ?? "N/A",
                    LinkSpeedBits = adapter?.SpeedBits ?? 0
                };
            }
            DisplayReadings();
        }

        _lblIp.Text = adapter?.IpAddress ?? "—";
        _lblGateway.Text = adapter?.Gateway ?? "—";
        _lblMac.Text = adapter?.MacAddress ?? "—";
        _lblSpeed.Text = adapter == null ? "—" : FormatHelper.FormatBits(adapter.SpeedBits);
        _adapterStatus.Text = adapter == null ? "Chưa tìm thấy card" :
            adapter.Status != OperationalStatus.Up ? $"{adapter.Name} (ngắt kết nối)" : adapter.Name;
        _lblSource.Text = adapter == null ? "Chưa có card mạng khả dụng" : _bandwidth.Source;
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

    private async void Timer_Tick(object? sender, EventArgs e)
    {
        if (_tickBusy || IsDisposed) return;
        _tickBusy = true;
        try
        {
            if (--_adapterRefreshCountdown <= 0)
            {
                RefreshAdapterChoices();
                _adapterRefreshCountdown = 5;
            }

            // TCP/UDP thuộc toàn máy. Cập nhật kể cả khi chưa có card đang hoạt động.
            if (--_connectionCountdown <= 0)
            {
                _connectionCountdown = 5;
                try
                {
                    _connections = await Task.Run(ConnectionTracker.GetAllConnections);
                    _connectionsInitialized = true;
                }
                catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
                {
                    _connections = [];
                    _connectionsInitialized = false;
                }
                if (IsDisposed || Disposing) return;
                if (_tabs.SelectedTab == activityPage)
                    _ = _activity.RefreshLocalAsync(_connectionsInitialized ? _connections : null);
            }
            if (_adapter == null || !_bandwidth.IsInitialized) return;
            int version = _adapterVersion;
            BandwidthReading reading;
            try { reading = _bandwidth.Read(); }
            catch (NetworkInformationException)
            {
                _lblSource.Text = "Card mạng không khả dụng.";
                return;
            }

            _lblDownload.Text = $"{FormatHelper.FormatSpeed(reading.DownloadBps)}  ({FormatHelper.FormatBits(reading.DownloadBps * 8)})";
            _lblUpload.Text = $"{FormatHelper.FormatSpeed(reading.UploadBps)}  ({FormatHelper.FormatBits(reading.UploadBps * 8)})";
            _totalDown.Text = FormatHelper.FormatSize(reading.TotalDownloadedBytes);
            _totalUp.Text = FormatHelper.FormatSize(reading.TotalUploadedBytes);
            _lblSource.Text = _bandwidth.Source;
            _statistics.AddBandwidth(reading);

            if (--_pingCountdown <= 0)
            {
                _pingCountdown = 5;
                string target = _adapter.Gateway != "N/A" ? _adapter.Gateway : "8.8.8.8";
                long ping = await NetworkInfoService.PingHostAsync(target, 1000);
                if (IsDisposed || Disposing || version != _adapterVersion || _adapter == null) return;
                _pingMs = ping;
                _pingTimestamp = DateTime.Now;
                _statistics.AddPing(ping);
                _lblPing.Text = ping >= 0 ? $"{ping} ms" : "Hết thời gian";
            }
            DisplayReadings();

            var telemetry = new ClientTelemetry
            {
                Timestamp = DateTime.Now,
                AdapterName = _adapter.Name,
                AdapterDescription = _adapter.Description,
                LocalIp = _adapter.IpAddress,
                Gateway = _adapter.Gateway,
                MacAddress = _adapter.MacAddress,
                LinkSpeedBits = _adapter.SpeedBits,
                DownloadBytesPerSecond = reading.DownloadBps,
                UploadBytesPerSecond = reading.UploadBps,
                TotalDownloadedBytes = reading.TotalDownloadedBytes,
                TotalUploadedBytes = reading.TotalUploadedBytes,
                PingMs = _pingMs,
                PingTimestamp = _pingTimestamp,
                // Chỉ gửi metadata kết nối; giới hạn số dòng để tránh gói TCP quá lớn.
                Connections = _connections.Take(300).ToList(),
                // Gửi riêng danh sách cổng TCP LISTEN, không phụ thuộc giới hạn
                // 300 dòng Connections, để Server xem được cổng thật của máy này.
                TcpListeningPorts = _connectionsInitialized
                    ? _connections
                        .Where(c => c.Protocol.StartsWith("TCP", StringComparison.OrdinalIgnoreCase)
                                    && string.Equals(c.State, "LISTEN", StringComparison.OrdinalIgnoreCase)
                                    && c.LocalPort > 0)
                        .Select(c => c.LocalPort)
                        .Distinct()
                        .OrderBy(port => port)
                        .ToList()
                    : null
            };
            lock (_telemetryLock) _latestTelemetry = telemetry;
            _lblLastUpdated.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        finally { _tickBusy = false; }
    }

    private ClientTelemetry GetTelemetrySnapshot()
    {
        lock (_telemetryLock)
        {
            return new ClientTelemetry
            {
                Timestamp = _latestTelemetry.Timestamp,
                AdapterName = _latestTelemetry.AdapterName,
                AdapterDescription = _latestTelemetry.AdapterDescription,
                LocalIp = _latestTelemetry.LocalIp,
                Gateway = _latestTelemetry.Gateway,
                MacAddress = _latestTelemetry.MacAddress,
                LinkSpeedBits = _latestTelemetry.LinkSpeedBits,
                DownloadBytesPerSecond = _latestTelemetry.DownloadBytesPerSecond,
                UploadBytesPerSecond = _latestTelemetry.UploadBytesPerSecond,
                TotalDownloadedBytes = _latestTelemetry.TotalDownloadedBytes,
                TotalUploadedBytes = _latestTelemetry.TotalUploadedBytes,
                PingMs = _latestTelemetry.PingMs,
                PingTimestamp = _latestTelemetry.PingTimestamp,
                Connections = _latestTelemetry.Connections.ToList(),
                TcpListeningPorts = _latestTelemetry.TcpListeningPorts?.ToList()
            };
        }
    }

    private void Exit_Click(object? sender, EventArgs e)
    {
        ShouldReturnToLogin = false;
        Close();
    }

    private void HandleServerDisconnect(string message)
    {
        if (IsDisposed || !IsHandleCreated) return;
        try
        {
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed) return;
                // Chỉ ngắt kênh gửi dữ liệu tới Server; không đóng Client.
                // Timer và BandwidthMonitor vẫn chạy độc lập để tiếp tục đo
                // băng thông cục bộ sau khi Server ngắt theo dõi.
                string reason = string.IsNullOrWhiteSpace(message)
                    ? "Server đã ngắt phiên theo dõi."
                    : message;
                _lblStatus.Text = $"Đã ngắt kết nối Server. {reason} Băng thông vẫn đang được đo cục bộ.";
                _lblLastUpdated.Text = DateTime.Now.ToString("HH:mm:ss");
            }));
        }
        catch (InvalidOperationException) { }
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

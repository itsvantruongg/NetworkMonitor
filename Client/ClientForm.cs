using System.Net.NetworkInformation;

namespace NetworkMonitor;

/// <summary>Giao diện Client: chỉ xem thông tin đường truyền và biểu đồ của chính máy này.</summary>
public partial class ClientForm : Form
{
    private const int HistoryLength = 60;
    private readonly BandwidthMonitor _bandwidth = new();
    private readonly ClientConnectionService _connectionService = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private readonly double[] _downloadHistory = new double[HistoryLength];
    private readonly double[] _uploadHistory = new double[HistoryLength];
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

    public ClientForm()
    {
        InitializeComponent();
        _cmbAdapters.SelectedIndexChanged += AdapterSelectionChanged;
        _btnLogout.Click += (_, _) => { ShouldReturnToLogin = true; Close(); };
        _timer.Tick += (_, _) => { if (!_tickBusy && !_closing) _measurement = MeasureAsync(); };
        FormClosing += CloseClient;
    }

    internal ClientForm(LoginInfo login, System.Security.Cryptography.X509Certificates.X509Certificate2 identity) : this()
    {
        _identity.Text = login.DisplayName;
        Shown += (_, _) =>
        {
            LoadAdapter();
            ConfigureChart();
            _timer.Start();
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

    private void ConfigureChart()
    {
        _plot.Plot.Clear();
        var down = _plot.Plot.Add.Signal(_downloadHistory);
        down.LegendText = "Download (KB/s)";
        down.Color = ScottPlot.Color.FromHex("#0078D7");
        down.LineWidth = 2;
        var up = _plot.Plot.Add.Signal(_uploadHistory);
        up.LegendText = "Upload (KB/s)";
        up.Color = ScottPlot.Color.FromHex("#107C41");
        up.LineWidth = 2;
        _plot.Plot.ShowLegend(ScottPlot.Alignment.UpperRight);
        _plot.Plot.XLabel("Mẫu đo");
        _plot.Plot.YLabel("KB/s");
        _plot.Plot.Axes.SetLimits(0, HistoryLength, 0, 100);
        _plot.Refresh();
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
        left.Dns == right.Dns && left.SubnetMask == right.SubnetMask &&
        left.MacAddress == right.MacAddress &&
        left.SpeedBits == right.SpeedBits;

    private void ApplyAdapter(NetworkAdapterItem? adapter)
    {
        string? oldId = _adapter?.Id;
        bool changed = !string.Equals(oldId, adapter?.Id, StringComparison.Ordinal);
        bool detailsChanged = adapter == null
            ? _adapter != null
            : _adapter == null || !AdapterDetailsEqual(_adapter, adapter);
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
            _lblDownload.Text = "0 B/s";
            _lblUpload.Text = "0 B/s";
            _lblTotalDownload.Text = "0 B";
            _lblTotalUpload.Text = "0 B";
            _adapterStatus.Text = "Không tìm thấy card mạng đang hoạt động.";
        }
        else
        {
            if (changed || detailsChanged)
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
                _adapterStatus.Text = _autoSelectAdapter
                    ? $"Đang tự động giám sát: {adapter.Name}"
                    : $"Đang giám sát card đã chọn: {adapter.Name}";
            }
        }

        if (changed || detailsChanged)
        {
            lock (_telemetryLock)
            {
                _latestTelemetry = new ClientTelemetry
                {
                    Timestamp = DateTime.Now,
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

            Array.Clear(_downloadHistory, 0, _downloadHistory.Length);
            Array.Clear(_uploadHistory, 0, _uploadHistory.Length);
            _pingMs = -1;
            _pingTimestamp = DateTime.MinValue;
            _pingCountdown = 0;
            _connectionCountdown = 0;
            _connections = new();
            _capture = null;
            _listeningPorts = null;
            _lblPing.Text = "—";
            ConfigureChart();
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

            if (_adapter == null)
            {
                _lblLastUpdated.Text = DateTime.Now.ToString("HH:mm:ss");
                return;
            }

            var sampled = _adapter;
            BandwidthReading reading;
            try { reading = _bandwidth.Read(); }
            catch (NetworkInformationException)
            {
                _adapterStatus.Text = "Card mạng không khả dụng.";
                return;
            }

            _lblDownload.Text = $"{FormatHelper.FormatSpeed(reading.DownloadBps)} ({FormatHelper.FormatBits(reading.DownloadBps * 8)})";
            _lblUpload.Text = $"{FormatHelper.FormatSpeed(reading.UploadBps)} ({FormatHelper.FormatBits(reading.UploadBps * 8)})";
            _lblTotalDownload.Text = FormatHelper.FormatSize(reading.TotalDownloadedBytes);
            _lblTotalUpload.Text = FormatHelper.FormatSize(reading.TotalUploadedBytes);
            _lblSource.Text = _bandwidth.Source;

            Array.Copy(_downloadHistory, 1, _downloadHistory, 0, HistoryLength - 1);
            Array.Copy(_uploadHistory, 1, _uploadHistory, 0, HistoryLength - 1);
            _downloadHistory[^1] = reading.DownloadBps / 1024.0;
            _uploadHistory[^1] = reading.UploadBps / 1024.0;
            double max = Math.Max(100, Math.Max(_downloadHistory.Max(), _uploadHistory.Max()) * 1.2);
            _plot.Plot.Axes.SetLimits(0, HistoryLength, 0, max);
            _plot.Refresh();

            if (_pingCountdown <= 0)
            {
                _pingCountdown = 4;
                string pingTarget = _adapter.Gateway != "N/A" ? _adapter.Gateway : "8.8.8.8";
                long ping = await NetworkInfoService.PingHostAsync(pingTarget, 1000);
                if (_closing || _adapter != sampled) return;
                _pingMs = ping;
                _pingTimestamp = DateTime.Now;
            }
            else _pingCountdown--;
            _lblPing.Text = _pingMs >= 0 ? $"{_pingMs} ms" : "Timeout";

            if (_connectionCountdown <= 0)
            {
                _connectionCountdown = 4;
                try
                {
                    var connections = await Task.Run(ConnectionTracker.GetAllConnections);
                    if (_closing || _adapter != sampled) return;
                    _connections = connections;
                    _capture = new(++_sequence, 0, connections.Count, DateTime.Now);
                    _listeningPorts = connections
                        .Where(c => c.Protocol.StartsWith("TCP", StringComparison.OrdinalIgnoreCase)
                                    && string.Equals(c.State, "LISTEN", StringComparison.OrdinalIgnoreCase)
                                    && c.LocalPort > 0)
                        .Select(c => c.LocalPort).Distinct().Order().ToList();
                }
                catch
                {
                    if (_closing || _adapter != sampled) return;
                    _connections = new();
                    _capture = null;
                    _listeningPorts = null;
                }
            }
            else _connectionCountdown--;

            var telemetry = new ClientTelemetry
            {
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
            _lblLastUpdated.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception ex) { _adapterStatus.Text = $"Không thể cập nhật • {ex.Message}"; }
        finally { _tickBusy = false; }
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

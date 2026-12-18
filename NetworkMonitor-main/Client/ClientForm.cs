using System.Drawing;
using System.Net.NetworkInformation;

namespace NetworkMonitor;

/// <summary>Giao diện Client: chỉ xem thông tin đường truyền và biểu đồ của chính máy này.</summary>
public sealed class ClientForm : Form
{
    private const int HistoryLength = 60;
    private readonly BandwidthMonitor _bandwidth = new();
    private readonly ClientConnectionService _connectionService = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private readonly double[] _downloadHistory = new double[HistoryLength];
    private readonly double[] _uploadHistory = new double[HistoryLength];
    private readonly ScottPlot.WinForms.FormsPlot _plot = new() { Dock = DockStyle.Fill };
    private readonly Label _lblStatus = new();
    private readonly Label _lblDownload = new();
    private readonly Label _lblUpload = new();
    private readonly Label _lblPing = new();
    private readonly Label _lblTotal = new();
    private readonly ComboBox _cmbAdapters = new() { DropDownStyle = ComboBoxStyle.DropDownList, IntegralHeight = false };
    private readonly Label _lblIp = new();
    private readonly Label _lblGateway = new();
    private readonly Label _lblMac = new();
    private readonly Label _lblSpeed = new();
    private readonly Label _lblSource = new();
    private readonly Label _lblLastUpdated = new();
    private readonly CancellationTokenSource _connectionCts = new();
    private readonly LoginInfo _loginInfo;
    private readonly Button _btnLogout = new();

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

    public ClientForm(LoginInfo loginInfo)
    {
        _loginInfo = loginInfo;
        Text = "Network Monitor Tool – Client";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 540);
        Size = new Size(1180, 760);
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.FromArgb(245, 247, 250);
        BuildUi();
        LoadAdapter();
        ConfigureChart();
        _timer.Tick += Timer_Tick;
        _timer.Start();
        Shown += (_, _) =>
        {
            _ = _connectionService.RunAsync(
                _loginInfo.ServerAddress,
                _loginInfo.DisplayName,
                GetTelemetrySnapshot,
                SetConnectionStatus,
                _ => { },
                HandleServerDisconnect,
                _connectionCts.Token);
        };
        Resize += (_, _) => ResizeResponsiveControls(this);
        FormClosing += (_, _) =>
        {
            _timer.Stop();
            _connectionCts.Cancel();
            _connectionCts.Dispose();
            _bandwidth.Dispose();
        };
    }

    private void BuildUi()
    {
        // Các hàng cố định có chiều cao xác định; hàng biểu đồ nhận toàn bộ phần còn lại.
        // Tránh khai báo tổng tỷ lệ Percent > 100% khiến nội dung bị đẩy khỏi cửa sổ.
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(12),
            BackColor = BackColor,
            Margin = new Padding(0)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        // Bỏ tiêu đề lớn của Client; hàng đầu chỉ giữ trạng thái kết nối và nút Thoát.
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        // Không hiển thị tiêu đề trong nội dung Client; giữ trạng thái kết nối
        // ở bên trái và nút Thoát ở bên phải trên cùng một hàng.
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 78));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _lblStatus.Text = "Đang khởi tạo...";
        _lblStatus.Dock = DockStyle.Fill;
        _lblStatus.AutoEllipsis = true;
        _lblStatus.ForeColor = Color.DarkOrange;
        _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblStatus.Margin = new Padding(2, 0, 0, 0);
        header.Controls.Add(_lblStatus, 0, 0);

        _btnLogout.Text = "Thoát";
        _btnLogout.AccessibleName = "Thoát";
        _btnLogout.AccessibleDescription = "Đóng ứng dụng Client.";
        _btnLogout.Dock = DockStyle.Fill;
        _btnLogout.MinimumSize = new Size(90, 30);
        _btnLogout.Margin = new Padding(8, 5, 0, 5);
        _btnLogout.BackColor = Color.FromArgb(0, 120, 215);
        _btnLogout.ForeColor = Color.White;
        _btnLogout.FlatStyle = FlatStyle.Flat;
        _btnLogout.FlatAppearance.BorderSize = 0;
        _btnLogout.TextAlign = ContentAlignment.MiddleCenter;
        _btnLogout.AutoEllipsis = true;
        _btnLogout.SizeChanged += (_, _) => FitClientButtonText(_btnLogout);
        _btnLogout.TextChanged += (_, _) => FitClientButtonText(_btnLogout);
        _btnLogout.Click += (_, _) => ExitClient();
        FitClientButtonText(_btnLogout);
        header.Controls.Add(_btnLogout, 1, 0);
        root.Controls.Add(header, 0, 0);

        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 4, 0, 6),
            Padding = new Padding(0)
        };
        for (int i = 0; i < 4; i++)
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        cards.Controls.Add(CreateMetricCard("TẢI XUỐNG", _lblDownload, Color.FromArgb(0, 120, 215)), 0, 0);
        cards.Controls.Add(CreateMetricCard("TẢI LÊN", _lblUpload, Color.FromArgb(16, 124, 65)), 1, 0);
        cards.Controls.Add(CreateMetricCard("PING", _lblPing, Color.FromArgb(124, 58, 237)), 2, 0);
        cards.Controls.Add(CreateMetricCard("TỔNG DỮ LIỆU", _lblTotal, Color.FromArgb(217, 119, 6)), 3, 0);
        root.Controls.Add(cards, 0, 1);

        var info = new GroupBox
        {
            Text = "Thông tin đường truyền hiện tại",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            ForeColor = Color.FromArgb(51, 65, 85),
            Margin = new Padding(0, 2, 0, 6)
        };
        var infoGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
            Margin = new Padding(0)
        };
        infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21));
        infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29));
        infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21));
        infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29));
        for (int i = 0; i < 3; i++)
            infoGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333f));

        _cmbAdapters.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbAdapters.Font = new Font("Segoe UI", 9F);
        _cmbAdapters.IntegralHeight = false;
        _cmbAdapters.MaxDropDownItems = 15;
        _cmbAdapters.DropDownWidth = 420;
        _cmbAdapters.SelectedIndexChanged += AdapterSelectionChanged;
        AddInfo(infoGrid, "Bộ điều hợp mạng", _cmbAdapters, 0, 0);
        AddInfo(infoGrid, "Địa chỉ IP", _lblIp, 2, 0);
        AddInfo(infoGrid, "Gateway", _lblGateway, 0, 1);
        AddInfo(infoGrid, "Địa chỉ MAC", _lblMac, 2, 1);
        AddInfo(infoGrid, "Tốc độ liên kết", _lblSpeed, 0, 2);
        AddInfo(infoGrid, "Nguồn đo", _lblSource, 2, 2);
        info.Controls.Add(infoGrid);
        root.Controls.Add(info, 0, 2);

        var chartGroup = new GroupBox
        {
            Text = "Biểu đồ tốc độ truyền dữ liệu (60 giây gần nhất)",
            Dock = DockStyle.Fill,
            Padding = new Padding(8),
            ForeColor = Color.FromArgb(51, 65, 85),
            Margin = new Padding(0)
        };
        chartGroup.Controls.Add(_plot);
        root.Controls.Add(chartGroup, 0, 3);

        var footer = new StatusStrip { Dock = DockStyle.Bottom, SizingGrip = false };
        _lblLastUpdated.Text = "Đang chờ dữ liệu...";
        var footerMessage = new ToolStripStatusLabel("Client chỉ giám sát máy này và gửi dữ liệu kết nối về Server.")
        {
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft,
            Overflow = ToolStripItemOverflow.AsNeeded
        };
        footer.Items.Add(footerMessage);
        footer.Items.Add(new ToolStripStatusLabel("Cập nhật:"));
        footer.Items.Add(new ToolStripControlHost(_lblLastUpdated));
        Controls.Add(footer);
    }

    // Tự giảm cỡ chữ theo kích thước thực của nút, kể cả khi layout cha thay đổi.
    private static void ResizeResponsiveControls(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is Button button)
                FitClientButtonText(button);
            if (control.HasChildren)
                ResizeResponsiveControls(control);
        }
    }

    private static void FitClientButtonText(Button button)
    {
        if (button.IsDisposed || button.ClientSize.Width <= 0 || button.ClientSize.Height <= 0)
            return;

        int availableWidth = Math.Max(24, button.ClientSize.Width - button.Padding.Horizontal - 10);
        int availableHeight = Math.Max(16, button.ClientSize.Height - button.Padding.Vertical - 4);
        float fontSize = 10f;
        while (fontSize > 7f)
        {
            using var candidate = new Font("Segoe UI", fontSize, FontStyle.Bold);
            Size measured = TextRenderer.MeasureText(
                button.Text,
                candidate,
                Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            if (measured.Width <= availableWidth && measured.Height <= availableHeight)
                break;
            fontSize -= 0.25f;
        }

        var previousFont = button.Tag as Font;
        var fittedFont = new Font("Segoe UI", Math.Max(7f, fontSize), FontStyle.Bold);
        button.Font = fittedFont;
        button.Tag = fittedFont;
        previousFont?.Dispose();
        button.AutoEllipsis = true;
        button.TextAlign = ContentAlignment.MiddleCenter;
    }

    private static Control CreateMetricCard(string heading, Label value, Color accent)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 7, 0),
            Padding = new Padding(9, 5, 7, 5),
            MinimumSize = new Size(0, 0)
        };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(accent, 4);
            e.Graphics.DrawLine(pen, 0, 0, 0, panel.Height);
        };

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            Padding = new Padding(5, 0, 0, 0)
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        var title = new Label
        {
            Text = heading,
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = new Padding(0)
        };
        value.Text = "Đang đo...";
        value.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        value.ForeColor = accent;
        value.Dock = DockStyle.Fill;
        value.TextAlign = ContentAlignment.MiddleLeft;
        value.AutoEllipsis = true;
        value.Margin = new Padding(0);
        content.Controls.Add(title, 0, 0);
        content.Controls.Add(value, 0, 1);
        panel.Controls.Add(content);
        return panel;
    }

    private static void AddInfo(TableLayoutPanel grid, string title, Control value, int column, int row)
    {
        var label = new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(100, 116, 139)
        };

        value.Dock = DockStyle.Fill;
        value.Margin = new Padding(0, 2, 8, 2);
        if (value is Label textValue)
        {
            textValue.TextAlign = ContentAlignment.MiddleLeft;
            textValue.AutoEllipsis = true;
            textValue.ForeColor = Color.FromArgb(30, 41, 59);
        }
        else if (value is ComboBox combo)
        {
            combo.ForeColor = Color.FromArgb(30, 41, 59);
            combo.BackColor = Color.White;
        }

        grid.Controls.Add(label, column, row);
        grid.Controls.Add(value, column + 1, row);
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
        _plot.Plot.XLabel("Thời gian (giây)");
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
            _lblTotal.Text = "↓ 0 B  |  ↑ 0 B";
            _lblStatus.Text = "Không tìm thấy card mạng đang hoạt động.";
            _lblStatus.ForeColor = Color.DarkOrange;
        }
        else
        {
            if (changed || detailsChanged)
                _bandwidth.Initialize(adapter.Id);

            _lblIp.Text = adapter.IpAddress;
            _lblGateway.Text = adapter.Gateway;
            _lblMac.Text = adapter.MacAddress;
            _lblSpeed.Text = FormatHelper.FormatBits(adapter.SpeedBits);
            _lblSource.Text = _bandwidth.Source;

            if (adapter.Status != OperationalStatus.Up)
            {
                _lblStatus.Text = $"Card {adapter.Name} hiện không hoạt động.";
                _lblStatus.ForeColor = Color.DarkOrange;
            }
            else if (!_bandwidth.IsInitialized)
            {
                _lblStatus.Text = $"Không thể đọc thống kê của card {adapter.Name}: {_bandwidth.Source}.";
                _lblStatus.ForeColor = Color.DarkOrange;
            }
            else
            {
                _lblStatus.Text = _autoSelectAdapter
                    ? $"Đang tự động giám sát: {adapter.Name}"
                    : $"Đang giám sát card đã chọn: {adapter.Name}";
                _lblStatus.ForeColor = Color.SeaGreen;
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
            _connections.Clear();
            _connectionsInitialized = false;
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

    private async void Timer_Tick(object? sender, EventArgs e)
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

            BandwidthReading reading;
            try { reading = _bandwidth.Read(); }
            catch (NetworkInformationException)
            {
                _lblStatus.Text = "Card mạng không khả dụng.";
                return;
            }

            _lblDownload.Text = $"{FormatHelper.FormatSpeed(reading.DownloadBps)}  ({FormatHelper.FormatBits(reading.DownloadBps * 8)})";
            _lblUpload.Text = $"{FormatHelper.FormatSpeed(reading.UploadBps)}  ({FormatHelper.FormatBits(reading.UploadBps * 8)})";
            _lblTotal.Text = $"↓ {FormatHelper.FormatSize(reading.TotalDownloadedBytes)}  |  ↑ {FormatHelper.FormatSize(reading.TotalUploadedBytes)}";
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
                _pingMs = await NetworkInfoService.PingHostAsync(pingTarget, 1000);
                _pingTimestamp = DateTime.Now;
            }
            else _pingCountdown--;
            _lblPing.Text = _pingMs >= 0 ? $"{_pingMs} ms" : "Timeout";
            _lblPing.ForeColor = _pingMs < 0 ? Color.IndianRed : _pingMs <= 50 ? Color.SeaGreen : Color.DarkOrange;

            if (_connectionCountdown <= 0)
            {
                _connectionCountdown = 4;
                try
                {
                    _connections = await Task.Run(ConnectionTracker.GetAllConnections);
                    _connectionsInitialized = true;
                }
                catch
                {
                    _connections = new List<NetworkConnectionItem>();
                    _connectionsInitialized = false;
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

    private void ExitClient()
    {
        // Nút Thoát đóng hẳn ứng dụng Client. Server ngắt phiên chỉ dừng gửi
        // telemetry, không đóng màn hình giám sát cục bộ.
        ShouldReturnToLogin = false;
        _connectionCts.Cancel();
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
                _lblStatus.ForeColor = Color.DarkOrange;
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
                _lblStatus.ForeColor = message.StartsWith("Đã kết nối", StringComparison.OrdinalIgnoreCase)
                    ? Color.SeaGreen : Color.DarkOrange;
            }));
        }
        catch (InvalidOperationException) { }
    }
}

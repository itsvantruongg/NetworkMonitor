using System.Drawing;
using System.Net;

namespace NetworkMonitor;

/// <summary>Giao diện Server: quản lý Client, thống kê, xem kết nối và quét port máy được chọn.</summary>
public sealed class ServerForm : Form
{
    private readonly NetworkServer _server = new();
    private readonly System.Windows.Forms.Timer _refreshTimer = new() { Interval = 1000 };
    private readonly ToolTip _toolTip = new() { AutoPopDelay = 8000, InitialDelay = 400, ReshowDelay = 100 };
    private readonly DataGridView _devicesGrid = new();
    private readonly DataGridView _connectionsGrid = new();
    private readonly DataGridView _scanGrid = new();
    private readonly DataGridView _statsGrid = new();
    private readonly ScottPlot.WinForms.FormsPlot _statsBandwidthPlot = new() { Dock = DockStyle.Fill };
    private readonly ScottPlot.WinForms.FormsPlot _statsPingPlot = new() { Dock = DockStyle.Fill };
    private readonly Label _lblStatsClient = new();
    private readonly ScottPlot.WinForms.FormsPlot _plot = new() { Dock = DockStyle.Fill };
    private readonly Label _lblServerStatus = new();
    private readonly Label _lblDeviceCount = new();
    private readonly Label _lblTotalDownload = new();
    private readonly Label _lblTotalUpload = new();
    private readonly Label _lblTotalConnections = new();
    private readonly Label _lblSelectedInfo = new();
    private readonly Label _lblScanTarget = new();
    private readonly Label _lblScanStatus = new();
    private readonly ProgressBar _scanProgress = new();
    private readonly Button _btnStartScan = new();
    private readonly Button _btnStopScan = new();
    private readonly NumericUpDown _numStartPort = new();
    private readonly NumericUpDown _numEndPort = new();
    private readonly NumericUpDown _numTimeout = new();
    private readonly TabControl _tabs = new();
    private readonly Dictionary<string, Queue<(double Down, double Up)>> _history = new();
    private readonly Dictionary<string, StatisticsService> _statisticsByClient = new();
    private readonly Dictionary<string, DateTime> _lastTelemetryTimestamps = new();
    private readonly Dictionary<string, DateTime> _lastPingTimestamps = new();
    private readonly object _historyLock = new();
    private ClientSnapshot? _selectedClient;
    private CancellationTokenSource? _scanCts;
    private bool _refreshing;
    private bool _closing;
    public ServerForm()
    {
        Text = "Hệ thống giám sát mạng – Máy chủ";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(700, 500);
        Size = new Size(1450, 900);
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.FromArgb(245, 247, 250);
        BuildUi();
        ConfigureChart();
        _devicesGrid.SelectionChanged += DevicesGrid_SelectionChanged;
        // CellClick đảm bảo chọn được dòng khi click vào bất kỳ ô nào;
        // SelectionChanged vẫn hỗ trợ điều hướng bằng bàn phím.
        _devicesGrid.CellClick += (_, e) => SelectDeviceRow(e.RowIndex);
        _refreshTimer.Tick += RefreshTimer_Tick;
        Shown += (_, _) =>
        {
            ApplyResponsiveGridColumns(_devicesGrid);
            ApplyResponsiveGridColumns(_connectionsGrid);
            ApplyResponsiveGridColumns(_scanGrid);
            ApplyResponsiveGridColumns(_statsGrid);
            StartServer();
        };
        FormClosing += Form_Closing;
        Resize += (_, _) =>
        {
            ResizeActionButtons(this);
            ApplyResponsiveGridColumns(_devicesGrid);
            ApplyResponsiveGridColumns(_connectionsGrid);
            ApplyResponsiveGridColumns(_scanGrid);
            ApplyResponsiveGridColumns(_statsGrid);
        };
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(8),
            BackColor = BackColor
        };
        // Header và thẻ chỉ số được làm gọn để dành nhiều diện tích hơn cho các tab.
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        header.Controls.Add(new Label
        {
            Text = "HỆ THỐNG GIÁM SÁT MẠNG  /  MÁY CHỦ",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = new Padding(0)
        }, 0, 0);
        _lblServerStatus.Text = "Đang khởi động máy chủ...";
        _lblServerStatus.Dock = DockStyle.Fill;
        _lblServerStatus.AutoEllipsis = true;
        _lblServerStatus.ForeColor = Color.DarkOrange;
        _lblServerStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblServerStatus.Margin = new Padding(2, 0, 0, 0);
        header.Controls.Add(_lblServerStatus, 0, 1);
        root.Controls.Add(header, 0, 0);

        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 3, 0, 5), Padding = new Padding(0) };
        for (int i = 0; i < 4; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        cards.Controls.Add(CreateMetricCard("MÁY KHÁCH", _lblDeviceCount, Color.FromArgb(0, 120, 215)), 0, 0);
        cards.Controls.Add(CreateMetricCard("TẢI XUỐNG", _lblTotalDownload, Color.FromArgb(16, 124, 65)), 1, 0);
        cards.Controls.Add(CreateMetricCard("TẢI LÊN", _lblTotalUpload, Color.FromArgb(124, 58, 237)), 2, 0);
        var connectionMetric = CreateMetricCard("KẾT NỐI TCP/UDP", _lblTotalConnections, Color.FromArgb(217, 119, 6));
        connectionMetric.Margin = Padding.Empty;
        cards.Controls.Add(connectionMetric, 3, 0);
        root.Controls.Add(cards, 0, 1);

        _tabs.Dock = DockStyle.Fill;
        var devicesTab = new TabPage("Thiết bị & Thống kê") { BackColor = BackColor, Padding = new Padding(8) };
        BuildDevicesTab(devicesTab);
        var statsTab = new TabPage("Thống kê") { BackColor = BackColor, Padding = new Padding(8) };
        BuildStatisticsTab(statsTab);
        var scanTab = new TabPage("Quét cổng") { BackColor = BackColor, Padding = new Padding(8) };
        BuildScanTab(scanTab);
        _tabs.TabPages.Add(devicesTab);
        _tabs.TabPages.Add(statsTab);
        _tabs.TabPages.Add(scanTab);
        root.Controls.Add(_tabs, 0, 2);
    }

    private static Control CreateMetricCard(string heading, Label value, Color accent)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 4, 0),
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
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        content.Controls.Add(new Label
        {
            Text = heading,
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = new Padding(0)
        }, 0, 0);
        value.Text = "0";
        value.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        value.ForeColor = accent;
        value.Dock = DockStyle.Fill;
        value.TextAlign = ContentAlignment.MiddleLeft;
        value.AutoEllipsis = true;
        value.Margin = new Padding(0);
        content.Controls.Add(value, 0, 1);
        panel.Controls.Add(content);
        return panel;
    }

    /// <summary>
    /// Tạo nội dung tab có thể cuộn theo chiều dọc. Khi cửa sổ nhỏ, bố cục
    /// không ép các bảng/nút chồng lên nhau; người dùng cuộn tab để truy cập
    /// các khu vực phía dưới. Khi cửa sổ lớn, nội dung giãn theo chiều cao.
    /// </summary>
    private static TableLayoutPanel CreateScrollablePageLayout(TabPage page, int minimumContentHeight, int rowCount)
    {
        page.AutoScroll = true;
        page.AutoScrollMinSize = new Size(0, minimumContentHeight);

        var layout = new TableLayoutPanel
        {
            Location = Point.Empty,
            Size = new Size(Math.Max(160, page.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 6),
                Math.Max(minimumContentHeight, page.ClientSize.Height - 4)),
            Anchor = AnchorStyles.Top | AnchorStyles.Left,
            ColumnCount = 1,
            RowCount = rowCount,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        page.Controls.Add(layout);

        void ResizeContent()
        {
            if (layout.IsDisposed || page.IsDisposed) return;
            // Chừa sẵn chỗ cho thanh cuộn dọc để cạnh phải của bảng không bị che.
            int width = Math.Max(160, page.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 6);
            int height = Math.Max(minimumContentHeight, page.ClientSize.Height - 4);
            layout.Size = new Size(width, height);
            page.AutoScrollMinSize = new Size(0, height);
        }

        page.Resize += (_, _) => ResizeContent();
        ResizeContent();
        return layout;
    }

    private void BuildDevicesTab(TabPage page)
    {
        // Nút thao tác đặt ở đầu tab để luôn xuất hiện ngay cả khi cửa sổ nhỏ.
        // Bảng và phần chi tiết nằm bên dưới; tab tự cuộn để xem hết nội dung.
        var layout = CreateScrollablePageLayout(page, minimumContentHeight: 570, rowCount: 3);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 52));

        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            Padding = new Padding(0, 2, 0, 2),
            Margin = new Padding(0)
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        actions.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        actions.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));

        var btnDisconnect = CreateButton("Ngắt kết nối", Color.FromArgb(185, 28, 28));
        btnDisconnect.Click += async (_, _) => await DisconnectSelectedClientAsync();
        var btnRefresh = CreateButton("Làm mới", Color.FromArgb(51, 65, 85));
        btnRefresh.Click += (_, _) => RefreshDashboard();
        var btnExport = CreateButton("Xuất CSV", Color.FromArgb(2, 132, 199));
        btnExport.Click += (_, _) => ExportSelectedConnections();
        var btnScanSelected = CreateButton("Quét cổng", Color.FromArgb(124, 58, 237));
        _toolTip.SetToolTip(btnDisconnect, "Ngắt phiên giám sát của máy khách đang chọn");
        _toolTip.SetToolTip(btnRefresh, "Làm mới dữ liệu thiết bị và thống kê");
        _toolTip.SetToolTip(btnExport, "Xuất danh sách kết nối của máy khách đang chọn ra tệp CSV");
        _toolTip.SetToolTip(btnScanSelected, "Chuyển sang tab Quét cổng và quét máy khách đang chọn");
        btnScanSelected.Click += async (_, _) =>
        {
            if (_selectedClient == null)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trước khi quét cổng.", "Chưa chọn thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _tabs.SelectedIndex = 2;
            await StartPortScanAsync();
        };

        foreach (var button in new[] { btnDisconnect, btnRefresh, btnExport, btnScanSelected })
        {
            button.Dock = DockStyle.Fill;
            button.AutoSize = false;
            button.Margin = new Padding(3, 2, 3, 2);
            button.MinimumSize = Size.Empty;
        }

        _lblSelectedInfo.Text = "Chưa chọn thiết bị.";
        _lblSelectedInfo.Dock = DockStyle.Fill;
        _lblSelectedInfo.AutoEllipsis = true;
        _lblSelectedInfo.TextAlign = ContentAlignment.MiddleLeft;
        _lblSelectedInfo.Padding = new Padding(6, 0, 3, 0);
        actions.Controls.Add(btnDisconnect, 0, 0);
        actions.Controls.Add(btnRefresh, 1, 0);
        actions.Controls.Add(btnExport, 0, 1);
        actions.Controls.Add(btnScanSelected, 1, 1);
        actions.Controls.Add(_lblSelectedInfo, 0, 2);
        actions.SetColumnSpan(_lblSelectedInfo, 2);
        layout.Controls.Add(actions, 0, 0);

        var deviceGroup = new GroupBox
        {
            Text = "Danh sách máy khách (cuộn trong bảng để xem thêm thiết bị/cột)",
            Dock = DockStyle.Fill,
            Padding = new Padding(8),
            Margin = new Padding(2)
        };
        ConfigureGrid(_devicesGrid);
        AddTextColumn(_devicesGrid, "machine", "Tên máy", 140);
        AddTextColumn(_devicesGrid, "user", "Tài khoản", 110);
        AddTextColumn(_devicesGrid, "ip", "Địa chỉ IP", 120);
        AddTextColumn(_devicesGrid, "seen", "Cập nhật\nlúc", 105);
        AddTextColumn(_devicesGrid, "adapter", "Bộ điều hợp mạng", 150);
        AddTextColumn(_devicesGrid, "download", "Tải xuống", 100);
        AddTextColumn(_devicesGrid, "upload", "Tải lên", 100);
        AddTextColumn(_devicesGrid, "connections", "Số kết nối", 75);
        AddTextColumn(_devicesGrid, "ping", "Ping (ms)", 75);
        ApplyResponsiveGridColumns(_devicesGrid);
        deviceGroup.Controls.Add(_devicesGrid);
        layout.Controls.Add(deviceGroup, 0, 1);

        var detailSplit = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            Size = new Size(900, 260),
            Panel1MinSize = 120,
            Panel2MinSize = 140,
            SplitterDistance = 310,
            Margin = new Padding(2)
        };
        var chartGroup = new GroupBox
        {
            Text = "Biểu đồ băng thông (KB/s)",
            Dock = DockStyle.Fill,
            Padding = new Padding(6)
        };
        chartGroup.Controls.Add(_plot);
        detailSplit.Panel1.Controls.Add(chartGroup);

        var connectionGroup = new GroupBox
        {
            Text = "Kết nối TCP/UDP của máy khách đang chọn",
            Dock = DockStyle.Fill,
            Padding = new Padding(6)
        };
        ConfigureGrid(_connectionsGrid);
        AddTextColumn(_connectionsGrid, "process", "Tiến trình", 115);
        AddTextColumn(_connectionsGrid, "pid", "PID", 55);
        AddTextColumn(_connectionsGrid, "protocol", "Giao thức", 70);
        AddTextColumn(_connectionsGrid, "local", "IP:Cổng cục bộ", 130);
        AddTextColumn(_connectionsGrid, "remote", "IP:Cổng đích", 145);
        AddTextColumn(_connectionsGrid, "state", "Trạng thái", 90);
        connectionGroup.Controls.Add(_connectionsGrid);
        detailSplit.Panel2.Controls.Add(connectionGroup);
        layout.Controls.Add(detailSplit, 0, 2);
    }

    private void BuildStatisticsTab(TabPage page)
    {
        var layout = CreateScrollablePageLayout(page, minimumContentHeight: 590, rowCount: 2);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _lblStatsClient.Text = "Chọn một máy khách trong tab Thiết bị & Thống kê để xem số liệu.";
        _lblStatsClient.Dock = DockStyle.Fill;
        _lblStatsClient.TextAlign = ContentAlignment.MiddleLeft;
        _lblStatsClient.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        _lblStatsClient.AutoEllipsis = true;
        layout.Controls.Add(_lblStatsClient, 0, 0);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            Size = new Size(900, 540),
            Panel1MinSize = 140,
            Panel2MinSize = 160,
            SplitterDistance = 300
        };
        var summaryGroup = new GroupBox
        {
            Text = "Chỉ số thống kê của máy khách đang chọn",
            Dock = DockStyle.Fill,
            Padding = new Padding(6)
        };
        ConfigureGrid(_statsGrid);
        AddTextColumn(_statsGrid, "metric", "Chỉ số", 120);
        AddTextColumn(_statsGrid, "value", "Giá trị", 160);
        summaryGroup.Controls.Add(_statsGrid);
        split.Panel1.Controls.Add(summaryGroup);

        var charts = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty
        };
        charts.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        charts.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        var bandwidthGroup = new GroupBox
        {
            Text = "Lịch sử tốc độ tải xuống / tải lên (KB/s)",
            Dock = DockStyle.Fill,
            Padding = new Padding(6)
        };
        bandwidthGroup.Controls.Add(_statsBandwidthPlot);
        var pingGroup = new GroupBox
        {
            Text = "Lịch sử độ trễ Ping (ms)",
            Dock = DockStyle.Fill,
            Padding = new Padding(6)
        };
        pingGroup.Controls.Add(_statsPingPlot);
        charts.Controls.Add(bandwidthGroup, 0, 0);
        charts.Controls.Add(pingGroup, 0, 1);
        split.Panel2.Controls.Add(charts);
        layout.Controls.Add(split, 0, 1);
    }

    private void BuildScanTab(TabPage page)
    {
        var layout = CreateScrollablePageLayout(page, minimumContentHeight: 610, rowCount: 3);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var options = new GroupBox
        {
            Text = "Quét cổng trên máy khách đã chọn",
            Dock = DockStyle.Fill,
            Padding = new Padding(8),
            Margin = new Padding(2)
        };
        var line = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = true,
            Padding = new Padding(2),
            Margin = Padding.Empty
        };
        line.Controls.Add(new Label { Text = "Thiết bị đích:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        _lblScanTarget.Text = "Chọn một thiết bị trong tab Thiết bị & Thống kê";
        _lblScanTarget.AutoSize = true;
        _lblScanTarget.MaximumSize = new Size(360, 0);
        _lblScanTarget.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        _lblScanTarget.Padding = new Padding(0, 8, 12, 0);
        line.Controls.Add(_lblScanTarget);
        line.Controls.Add(new Label { Text = "Cổng từ:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        ConfigureNumber(_numStartPort, 1, 65535, 1, 90);
        line.Controls.Add(_numStartPort);
        line.Controls.Add(new Label { Text = "đến:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        ConfigureNumber(_numEndPort, 1, 65535, 1024, 90);
        line.Controls.Add(_numEndPort);
        line.Controls.Add(new Label { Text = "Thời gian chờ (ms):", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        ConfigureNumber(_numTimeout, 100, 5000, 500, 85);
        line.Controls.Add(_numTimeout);
        options.Controls.Add(line);
        layout.Controls.Add(options, 0, 0);

        var controls = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        controls.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        controls.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var scanButtons = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };
        for (int i = 0; i < 3; i++)
            scanButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3f));
        scanButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _btnStartScan.Text = "Bắt đầu quét";
        StyleButton(_btnStartScan, Color.FromArgb(2, 132, 199));
        _btnStartScan.Dock = DockStyle.Fill;
        _btnStartScan.Margin = new Padding(3, 2, 3, 2);
        _btnStartScan.Click += async (_, _) => await StartPortScanAsync();

        _btnStopScan.Text = "Dừng";
        StyleButton(_btnStopScan, Color.FromArgb(185, 28, 28));
        _btnStopScan.Dock = DockStyle.Fill;
        _btnStopScan.Margin = new Padding(3, 2, 3, 2);
        _btnStopScan.Enabled = false;
        _btnStopScan.Click += (_, _) => _scanCts?.Cancel();

        var btnExport = CreateButton("Xuất CSV", Color.FromArgb(51, 65, 85));
        btnExport.Dock = DockStyle.Fill;
        btnExport.Margin = new Padding(3, 2, 3, 2);
        btnExport.Click += (_, _) => ExportPortResults();
        scanButtons.Controls.Add(_btnStartScan, 0, 0);
        scanButtons.Controls.Add(_btnStopScan, 1, 0);
        scanButtons.Controls.Add(btnExport, 2, 0);

        _scanProgress.Dock = DockStyle.Fill;
        _scanProgress.Margin = new Padding(5, 5, 8, 5);
        _lblScanStatus.Text = "Sẵn sàng. Chỉ quét thiết bị bạn được phép quản trị.";
        _lblScanStatus.Dock = DockStyle.Fill;
        _lblScanStatus.AutoEllipsis = true;
        _lblScanStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblScanStatus.Padding = new Padding(4, 0, 4, 0);
        var progressLine = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        progressLine.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        progressLine.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
        progressLine.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        progressLine.Controls.Add(_scanProgress, 0, 0);
        progressLine.Controls.Add(_lblScanStatus, 1, 0);
        controls.Controls.Add(scanButtons, 0, 0);
        controls.Controls.Add(progressLine, 0, 1);
        layout.Controls.Add(controls, 0, 1);

        var resultsGroup = new GroupBox
        {
            Text = "Kết quả quét cổng TCP",
            Dock = DockStyle.Fill,
            Padding = new Padding(8),
            Margin = new Padding(2)
        };
        ConfigureGrid(_scanGrid);
        AddTextColumn(_scanGrid, "port", "Cổng", 100);
        AddTextColumn(_scanGrid, "service", "Dịch vụ", 180);
        AddTextColumn(_scanGrid, "status", "Trạng thái", 150);
        AddTextColumn(_scanGrid, "latency", "Độ trễ (ms)", 130);
        resultsGroup.Controls.Add(_scanGrid);
        layout.Controls.Add(resultsGroup, 0, 2);
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.Margin = new Padding(0);
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.EditMode = DataGridViewEditMode.EditProgrammatically;

        // Giữ độ rộng cột dễ đọc. Khi không đủ chỗ, DataGridView hiện thanh
        // cuộn ngang thay vì ép cột cuối ra ngoài; nhiều thiết bị sẽ có cuộn dọc.
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grid.ScrollBars = ScrollBars.Both;
        grid.RowHeadersVisible = false;
        grid.AllowUserToResizeRows = false;
        grid.AllowUserToResizeColumns = true;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 44;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
        grid.RowsDefaultCellStyle.SelectionForeColor = Color.White;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 232, 240);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grid.RowTemplate.Height = 28;
        grid.CellToolTipTextNeeded += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                e.ToolTipText = Convert.ToString(grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value) ?? string.Empty;
        };
        grid.SizeChanged += (_, _) => ApplyResponsiveGridColumns(grid);
        grid.ColumnAdded += (_, _) => ApplyResponsiveGridColumns(grid);
    }

    private static void AddTextColumn(DataGridView grid, string name, string header, float preferredWidth)
    {
        int width = Math.Max(56, (int)Math.Round(preferredWidth));
        var column = new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            Width = width,
            MinimumWidth = Math.Max(42, Math.Min(72, width / 2)),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Resizable = DataGridViewTriState.True,
            ToolTipText = header.Replace("\n", " "),
            Tag = width
        };
        grid.Columns.Add(column);
        ApplyResponsiveGridColumns(grid);
    }

    /// <summary>
    /// Khi bảng rộng, phân phối phần trống cho các cột theo tỷ lệ ban đầu.
    /// Khi bảng hẹp, giữ chiều rộng dễ đọc và để thanh cuộn ngang xử lý phần còn lại.
    /// </summary>
    private static void ApplyResponsiveGridColumns(DataGridView grid)
    {
        if (grid.IsDisposed || grid.Columns.Count == 0 || grid.ClientSize.Width <= 0)
            return;

        var columns = grid.Columns.Cast<DataGridViewColumn>().ToArray();
        int[] preferred = columns.Select(column => column.Tag is int width ? width : Math.Max(56, column.Width)).ToArray();
        int totalPreferred = preferred.Sum();
        if (totalPreferred <= 0)
            return;

        // Luôn dự phòng không gian cho thanh cuộn dọc và viền bảng.
        int availableWidth = Math.Max(1, grid.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4);
        int[] targetWidths = (int[])preferred.Clone();

        if (availableWidth > totalPreferred)
        {
            int extra = availableWidth - totalPreferred;
            int distributed = 0;
            for (int i = 0; i < targetWidths.Length; i++)
            {
                int addition = i == targetWidths.Length - 1
                    ? extra - distributed
                    : (int)Math.Floor(extra * (preferred[i] / (double)totalPreferred));
                targetWidths[i] += addition;
                distributed += addition;
            }
        }
        // Nếu thiếu chiều ngang, không thu cột xuống kích thước không đọc được.
        // ScrollBars.Both cho phép xem các cột còn lại bằng thanh cuộn ngang.
        grid.SuspendLayout();
        try
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            for (int i = 0; i < columns.Length; i++)
            {
                var column = columns[i];
                if (column.Frozen)
                    column.Frozen = false;
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                column.Width = Math.Max(column.MinimumWidth, targetWidths[i]);
            }
        }
        finally
        {
            grid.ResumeLayout();
        }
    }

    private static void ResizeActionButtons(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is Button button)
                FitButtonText(button);
            if (control.HasChildren)
                ResizeActionButtons(control);
        }
    }

    private static void FitButtonText(Button button)
    {
        if (button.IsDisposed || button.ClientSize.Width <= 0 || button.ClientSize.Height <= 0)
            return;

        int availableWidth = Math.Max(24, button.ClientSize.Width - button.Padding.Horizontal - 10);
        int availableHeight = Math.Max(16, button.ClientSize.Height - button.Padding.Vertical - 4);
        float fontSize = 9.5f;
        const float minimumFontSize = 7f;

        while (fontSize > minimumFontSize)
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
        var fittedFont = new Font("Segoe UI", Math.Max(minimumFontSize, fontSize), FontStyle.Bold);
        button.Font = fittedFont;
        button.Tag = fittedFont;
        previousFont?.Dispose();
        button.AutoEllipsis = true;
        button.TextAlign = ContentAlignment.MiddleCenter;
    }

    private static Button CreateButton(string text, Color color)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = false,
            Size = new Size(180, 36),
            MinimumSize = new Size(0, 0),
            Padding = new Padding(5, 2, 5, 2),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoEllipsis = true
        };
        StyleButton(button, color);
        return button;
    }

    private static void StyleButton(Button button, Color color)
    {
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Cursor = Cursors.Hand;
        button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        button.Height = 36;
        button.Padding = new Padding(4, 2, 4, 2);
        button.TextAlign = ContentAlignment.MiddleCenter;
        button.AutoEllipsis = true;
        button.SizeChanged += (_, _) => FitButtonText(button);
        button.TextChanged += (_, _) => FitButtonText(button);
        FitButtonText(button);
    }

    private static void ConfigureNumber(NumericUpDown control, int min, int max, int value, int width)
    {
        control.Minimum = min;
        control.Maximum = max;
        control.Value = value;
        control.Width = width;
        control.Height = 27;
        control.Margin = new Padding(4, 2, 12, 0);
        control.ThousandsSeparator = true;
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

    private void StartServer()
    {
        try
        {
            _server.Start();
            string localIps = string.Join(", ", NetworkInfoService.GetAllAdapters()
                .Where(a => a.Status == System.Net.NetworkInformation.OperationalStatus.Up && a.IpAddress != "N/A" && a.IpAddress != "127.0.0.1")
                .Select(a => a.IpAddress)
                .Distinct());
            if (string.IsNullOrWhiteSpace(localIps)) localIps = "127.0.0.1 (máy hiện tại)";
            _lblServerStatus.Text = $"Máy chủ đang chạy | Địa chỉ IP: {localIps} | Cổng TCP: {NetworkProtocol.TcpPort}";
            _lblServerStatus.ForeColor = Color.SeaGreen;
            _refreshTimer.Start();
        }
        catch (Exception ex)
        {
            _lblServerStatus.Text = $"Không thể khởi động máy chủ: {ex.Message}";
            _lblServerStatus.ForeColor = Color.Firebrick;
            MessageBox.Show(
                "Không thể mở cổng TCP 45888 của máy chủ. Hãy kiểm tra xem ứng dụng khác có đang sử dụng cổng này không và cho phép NetworkMonitor.Server đi qua Tường lửa Windows.\n\n" + ex.Message,
                "Lỗi khởi động máy chủ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshTimer_Tick(object? sender, EventArgs e) => RefreshDashboard();

    private void RefreshDashboard()
    {
        if (_refreshing || IsDisposed || !_server.IsRunning) return;
        _refreshing = true;
        try
        {
            var clients = _server.GetClients();
            string? keepId = _selectedClient?.ClientId ?? GetSelectedClientId();
            double totalDown = 0, totalUp = 0;
            int totalConnections = 0;

            foreach (var client in clients)
            {
                var t = client.Telemetry;
                if (t == null) continue;
                totalDown += t.DownloadBytesPerSecond;
                totalUp += t.UploadBytesPerSecond;
                totalConnections += t.Connections?.Count ?? 0;

                if (!_statisticsByClient.TryGetValue(client.ClientId, out var statistics))
                {
                    statistics = new StatisticsService();
                    _statisticsByClient[client.ClientId] = statistics;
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

            _lblDeviceCount.Text = clients.Count.ToString();
            _lblTotalDownload.Text = FormatHelper.FormatSpeed(totalDown);
            _lblTotalUpload.Text = FormatHelper.FormatSpeed(totalUp);
            _lblTotalConnections.Text = totalConnections.ToString("N0");

            // Cập nhật từng dòng theo ClientId thay vì xóa toàn bộ bảng mỗi giây.
            // Cách này giữ nguyên lựa chọn của người dùng và tránh nhấp nháy/mất dòng đang chọn.
            var activeIds = clients.Select(c => c.ClientId).ToHashSet(StringComparer.Ordinal);
            for (int rowIndex = _devicesGrid.Rows.Count - 1; rowIndex >= 0; rowIndex--)
            {
                if (_devicesGrid.Rows[rowIndex].Tag is string rowId && !activeIds.Contains(rowId))
                    _devicesGrid.Rows.RemoveAt(rowIndex);
            }

            foreach (var client in clients)
            {
                var t = client.Telemetry;
                DataGridViewRow? row = null;
                foreach (DataGridViewRow candidate in _devicesGrid.Rows)
                {
                    if (string.Equals(candidate.Tag as string, client.ClientId, StringComparison.Ordinal))
                    {
                        row = candidate;
                        break;
                    }
                }

                if (row == null)
                {
                    int newIndex = _devicesGrid.Rows.Add();
                    row = _devicesGrid.Rows[newIndex];
                    row.Tag = client.ClientId;
                }

                // Gán theo tên cột thay vì chỉ số để thay đổi thứ tự hiển thị
                // không làm sai dữ liệu ở các lần cập nhật tiếp theo.
                row.Cells["machine"].Value = client.MachineName;
                row.Cells["user"].Value = client.UserName;
                row.Cells["ip"].Value = client.IpAddress;
                row.Cells["seen"].Value = client.LastSeen.ToString("HH:mm:ss");
                row.Cells["adapter"].Value = t?.AdapterName ?? "Đang nhận dữ liệu...";
                row.Cells["download"].Value = t == null ? "-" : FormatHelper.FormatSpeed(t.DownloadBytesPerSecond);
                row.Cells["upload"].Value = t == null ? "-" : FormatHelper.FormatSpeed(t.UploadBytesPerSecond);
                row.Cells["connections"].Value = t?.Connections?.Count.ToString() ?? "-";
                row.Cells["ping"].Value = t == null || t.PingMs < 0 ? "Hết thời gian" : $"{t.PingMs} ms";
            }

            _selectedClient = clients.FirstOrDefault(c => c.ClientId == keepId);
            if (_selectedClient == null && clients.Count > 0)
                _selectedClient = clients[0];

            if (_selectedClient != null)
            {
                foreach (DataGridViewRow row in _devicesGrid.Rows)
                {
                    if (!string.Equals(row.Tag as string, _selectedClient.ClientId, StringComparison.Ordinal))
                        continue;

                    row.Selected = true;
                    if (row.Cells.Count > 0 && _devicesGrid.CurrentCell?.OwningRow != row)
                        _devicesGrid.CurrentCell = row.Cells[0];
                    break;
                }
            }
            else
            {
                _devicesGrid.ClearSelection();
                _devicesGrid.CurrentCell = null;
            }

            UpdateSelectedClientDetails();
            if (_tabs.SelectedIndex == 1) RefreshStatisticsTab();
        }
        finally { _refreshing = false; }
    }

    private string? GetSelectedClientId()
    {
        if (_devicesGrid.SelectedRows.Count > 0)
            return _devicesGrid.SelectedRows[0].Tag as string;
        return _devicesGrid.CurrentRow?.Tag as string;
    }

    private void DevicesGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_refreshing) return;
        string? id = GetSelectedClientId();
        if (!string.IsNullOrWhiteSpace(id))
            SelectClientById(id);
    }

    private void SelectDeviceRow(int rowIndex)
    {
        if (_refreshing || rowIndex < 0 || rowIndex >= _devicesGrid.Rows.Count) return;
        var row = _devicesGrid.Rows[rowIndex];
        if (row.IsNewRow || row.Tag is not string clientId) return;

        // Ép chọn cả dòng và đặt CurrentCell để thao tác chuột luôn chọn được thiết bị.
        if (row.Cells.Count > 0 && row.Cells[0].Visible)
            _devicesGrid.CurrentCell = row.Cells[0];
        row.Selected = true;
        SelectClientById(clientId);
    }

    private void SelectClientById(string clientId)
    {
        var selected = _server.GetClients().FirstOrDefault(c => c.ClientId == clientId);
        if (selected == null) return;

        _selectedClient = selected;
        UpdateSelectedClientDetails();
    }

    private void UpdateSelectedClientDetails()
    {
        if (_selectedClient == null)
        {
            _lblSelectedInfo.Text = "Chưa chọn thiết bị.";
            _lblScanTarget.Text = "Chọn một thiết bị trong tab Thiết bị & Thống kê";
            _connectionsGrid.Rows.Clear();
            DrawSelectedChart(null);
            return;
        }

        var t = _selectedClient.Telemetry;
        _lblSelectedInfo.Text = $"Đang chọn: {_selectedClient.MachineName} | IP: {_selectedClient.IpAddress} | Gateway: {t?.Gateway ?? "-"} | MAC: {t?.MacAddress ?? "-"}";
        _lblScanTarget.Text = $"{_selectedClient.MachineName}  ({_selectedClient.IpAddress})";

        _connectionsGrid.Rows.Clear();
        if (t?.Connections != null)
        {
            foreach (var c in t.Connections.OrderBy(c => c.ProcessName).ThenBy(c => c.RemotePort))
            {
                _connectionsGrid.Rows.Add(
                    c.ProcessName,
                    c.ProcessId,
                    c.Protocol,
                    FormatEndpoint(c.LocalAddress, c.LocalPort),
                    FormatEndpoint(c.RemoteAddress, c.RemotePort),
                    c.State);
            }
        }
        DrawSelectedChart(_selectedClient.ClientId);
        if (_tabs.SelectedIndex == 1) RefreshStatisticsTab();
    }

    private void RefreshStatisticsTab()
    {
        _statsGrid.Rows.Clear();
        if (_selectedClient == null || !_statisticsByClient.TryGetValue(_selectedClient.ClientId, out var statistics))
        {
            _lblStatsClient.Text = "Chưa có dữ liệu thống kê. Vui lòng chọn máy khách đang kết nối.";
            _statsBandwidthPlot.Plot.Clear();
            _statsPingPlot.Plot.Clear();
            _statsBandwidthPlot.Refresh();
            _statsPingPlot.Refresh();
            return;
        }

        var summary = statistics.GetSummary();
        var telemetry = _selectedClient.Telemetry;
        _lblStatsClient.Text = $"THỐNG KÊ MÁY KHÁCH: {_selectedClient.MachineName} ({_selectedClient.IpAddress})";
        _statsGrid.Rows.Add("Thời gian theo dõi", $"{summary.Duration:hh\\:mm\\:ss}");
        _statsGrid.Rows.Add("Số mẫu băng thông", summary.SampleCount);
        _statsGrid.Rows.Add("Tốc độ tải xuống trung bình", FormatHelper.FormatSpeed(summary.DownloadAvg));
        _statsGrid.Rows.Add("Tốc độ tải xuống cao nhất", FormatHelper.FormatSpeed(summary.DownloadMax));
        _statsGrid.Rows.Add("Tốc độ tải lên trung bình", FormatHelper.FormatSpeed(summary.UploadAvg));
        _statsGrid.Rows.Add("Tốc độ tải lên cao nhất", FormatHelper.FormatSpeed(summary.UploadMax));
        _statsGrid.Rows.Add("Tổng dữ liệu tải xuống", FormatHelper.FormatSize(summary.TotalDownloaded));
        _statsGrid.Rows.Add("Tổng dữ liệu tải lên", FormatHelper.FormatSize(summary.TotalUploaded));
        _statsGrid.Rows.Add("Số lần Ping gửi / nhận phản hồi", $"{summary.PingSent} / {summary.PingReceived}");
        _statsGrid.Rows.Add("Tỷ lệ mất gói", $"{summary.PacketLossPercent:F1}%");
        _statsGrid.Rows.Add("Ping thấp nhất / trung bình / cao nhất", summary.PingAvg.HasValue ? $"{summary.PingMin} / {summary.PingAvg:F1} / {summary.PingMax} ms" : "-");
        _statsGrid.Rows.Add("Độ dao động độ trễ (Jitter)", summary.Jitter.HasValue ? $"{summary.Jitter:F1} ms" : "-");
        _statsGrid.Rows.Add("Kết nối TCP/UDP hiện tại", telemetry?.Connections.Count ?? 0);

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
            _statsBandwidthPlot.Plot.XLabel("Mẫu đo (1 giây/mẫu)");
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
        _plot.Plot.XLabel("Mẫu đo (1 giây/mẫu)");
        _plot.Plot.YLabel("KB/s");
        _plot.Refresh();
    }

    private static string FormatEndpoint(string address, int port)
    {
        if (string.IsNullOrWhiteSpace(address)) return "-";
        return port > 0 ? $"{address}:{port}" : address;
    }

    private async Task DisconnectSelectedClientAsync()
    {
        if (_selectedClient == null)
        {
            MessageBox.Show("Vui lòng chọn một máy khách trong danh sách.", "Chưa chọn thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show(
            $"Ngắt phiên giám sát của {_selectedClient.MachineName} ({_selectedClient.IpAddress})?\n\nMáy khách sẽ được đưa về màn hình đăng nhập và có thể đăng nhập lại. Thao tác này không tắt Wi-Fi hoặc Internet của máy khách.",
            "Xác nhận ngắt phiên giám sát", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;

        string id = _selectedClient.ClientId;
        await _server.DisconnectClientAsync(id);
        _selectedClient = null;
        RefreshDashboard();
    }

    private async Task StartPortScanAsync()
    {
        if (_selectedClient == null)
        {
            MessageBox.Show("Vui lòng chọn thiết bị cần quét trong tab Thiết bị & Thống kê.", "Chưa chọn máy khách", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!IPAddress.TryParse(_selectedClient.IpAddress, out var targetIp))
        {
            MessageBox.Show("Địa chỉ IP của máy khách không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        if (end - start > 20000)
        {
            MessageBox.Show("Mỗi lượt quét giới hạn tối đa 20.001 cổng để tránh chiếm dụng tài nguyên quá lâu.", "Phạm vi quét quá lớn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _scanCts?.Dispose();
        _scanCts = new CancellationTokenSource();
        CancellationToken token = _scanCts.Token;
        _scanGrid.Rows.Clear();
        _scanProgress.Value = 0;
        _scanProgress.Maximum = end - start + 1;
        _btnStartScan.Enabled = false;
        _btnStopScan.Enabled = true;
        _lblScanStatus.Text = $"Đang quét máy {_selectedClient.MachineName} ({targetIp})...";
        int completed = 0;
        int total = end - start + 1;
        var scanResults = new List<PortScanItem>();
        try
        {
            await Task.Run(() => PortScanner.Scan(
                targetIp,
                start,
                end,
                timeout,
                50,
                result =>
                {
                    lock (scanResults) scanResults.Add(result);
                    int progress = Interlocked.Increment(ref completed);
                    if (!IsDisposed && IsHandleCreated && (result.Status == PortStatus.Open || progress % 20 == 0 || progress == total))
                    {
                        try
                        {
                            BeginInvoke(new Action(() =>
                            {
                                _scanProgress.Value = Math.Min(_scanProgress.Maximum, progress);
                                if (result.Status == PortStatus.Open)
                                    _scanGrid.Rows.Add(result.Port, result.Service, "Đang mở", result.LatencyMs);
                                _lblScanStatus.Text = $"Đã kiểm tra {progress}/{total} cổng | Đang mở: {_scanGrid.Rows.Count}";
                            }));
                        }
                        catch (InvalidOperationException) { }
                    }
                }, token), token);
            int openCount, closedCount, filteredCount;
            lock (scanResults)
            {
                openCount = scanResults.Count(r => r.Status == PortStatus.Open);
                closedCount = scanResults.Count(r => r.Status == PortStatus.Closed);
                filteredCount = scanResults.Count(r => r.Status == PortStatus.Filtered);
            }
            _lblScanStatus.Text = $"Hoàn tất {completed}/{total} cổng | Đang mở: {openCount} | Đã đóng: {closedCount} | Bị lọc: {filteredCount}.";
        }
        catch (OperationCanceledException)
        {
            _lblScanStatus.Text = $"Đã dừng quét tại {completed}/{total} cổng.";
        }
        catch (Exception ex)
        {
            _lblScanStatus.Text = "Quét cổng thất bại.";
            MessageBox.Show(ex.Message, "Lỗi quét cổng", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _btnStartScan.Enabled = true;
            _btnStopScan.Enabled = false;
        }
    }

    private void ExportSelectedConnections()
    {
        if (_connectionsGrid.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu kết nối để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        ExportGridToCsv(_connectionsGrid, "client_connections.csv");
    }

    private void ExportPortResults()
    {
        if (_scanGrid.Rows.Count == 0)
        {
            MessageBox.Show("Chưa có kết quả quét cổng. Bảng chỉ hiển thị các cổng đang mở.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        ExportGridToCsv(_scanGrid, "port_scan_results.csv");
    }

    private void ExportGridToCsv(DataGridView grid, string defaultName)
    {
        using var dialog = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = defaultName };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var writer = new StreamWriter(dialog.FileName, false, new System.Text.UTF8Encoding(true));
            writer.WriteLine(string.Join(",", grid.Columns.Cast<DataGridViewColumn>().Select(c => Csv(c.HeaderText))));
            foreach (DataGridViewRow row in grid.Rows)
                writer.WriteLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => Csv(Convert.ToString(c.Value) ?? ""))));
            MessageBox.Show("Xuất CSV thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

    private async void Form_Closing(object? sender, FormClosingEventArgs e)
    {
        if (_closing) return;
        _closing = true;
        _refreshTimer.Stop();
        _scanCts?.Cancel();
        await _server.DisposeAsync();
    }
}

using System.Drawing;
using System.Drawing.Drawing2D;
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
    private readonly ComboBox _cmbScanDevice = new();
    private readonly TextBox _txtScanFilter = new();
    private readonly ComboBox _cmbScanStatus = new();
    private readonly Label _lblScanFilter = new();
    private string _activeScanTargetName = "localhost";
    private string _activeScanTargetAddress = "127.0.0.1";
    private string? _scanDeviceListSignature;
    private bool _scanDeviceUserSelected;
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
    private readonly List<PortScanItem> _lastScanResults = new();
    private bool _refreshing;
    private bool _closing;
    public ServerForm()
    {
        Text = "Network Monitor - Server";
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
            Padding = new Padding(8, 4, 8, 8),
            BackColor = BackColor
        };
        // Thu gọn vùng trạng thái và thẻ chỉ số để tab nội dung không bị đẩy xuống thấp.
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _lblServerStatus.Text = "Đang khởi động máy chủ...";
        _lblServerStatus.Dock = DockStyle.Fill;
        _lblServerStatus.AutoEllipsis = true;
        _lblServerStatus.ForeColor = Color.DarkOrange;
        _lblServerStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblServerStatus.Margin = new Padding(2, 0, 0, 0);
        header.Controls.Add(_lblServerStatus, 0, 0);
        root.Controls.Add(header, 0, 0);

        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 2, 0, 3), Padding = new Padding(0) };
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
        var devicesTab = new TabPage("Tổng quan") { BackColor = BackColor, Padding = new Padding(8) };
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
            // ClientSize là vùng hiển thị khả dụng của TabPage; không trừ
            // thêm chiều rộng thanh cuộn lần thứ hai vì sẽ tạo dải trống bên phải.
            Size = new Size(Math.Max(160, page.ClientSize.Width - 4),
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
            // ClientSize đã là vùng nội dung; không trừ trước chiều rộng
            // scrollbar vì WinForms tự quản lý phần này.
            int width = Math.Max(160, page.ClientSize.Width - 4);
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
        var layout = CreateScrollablePageLayout(page, minimumContentHeight: 570, rowCount: 3);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 52));

        // Đặt nút ngay cạnh tiêu đề thay vì đẩy về mép phải của khung.
        // FlowLayoutPanel giữ nguyên khoảng cách khi cửa sổ thay đổi kích thước.
        var deviceHeader = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Color.Transparent
        };
        var deviceTitle = new Label
        {
            Text = "Danh sách máy khách",
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Margin = new Padding(0, 12, 0, 0)
        };
        var btnRefresh = CreateButton("Làm mới", Color.FromArgb(71, 85, 105));
        btnRefresh.Dock = DockStyle.None;
        // Chừa đủ chiều rộng cho chữ ở cả Windows scaling 125%-150%.
        // Nút gọn nhưng đủ bề ngang cho chữ, tránh TextRenderer bị cắt
        // khi Windows dùng DPI scaling 125%-150%.
        btnRefresh.Size = new Size(94, 28);
        btnRefresh.MinimumSize = new Size(94, 28);
        btnRefresh.Margin = new Padding(10, 7, 0, 0);
        btnRefresh.Padding = Padding.Empty;
        btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefresh.AutoEllipsis = false;
        btnRefresh.TextAlign = ContentAlignment.MiddleCenter;
        btnRefresh.Click += (_, _) => RefreshDashboard();
        deviceHeader.Controls.Add(deviceTitle);
        deviceHeader.Controls.Add(btnRefresh);
        layout.Controls.Add(deviceHeader, 0, 0);

        var deviceGroup = new GroupBox
        {
            Text = "Chọn máy khách trong danh sách",
            Dock = DockStyle.Fill, Padding = new Padding(8), Margin = new Padding(2)
        };
        ConfigureGrid(_devicesGrid);
        _devicesGrid.RowTemplate.Height = 34;
        AddTextColumn(_devicesGrid, "machine", "Tên máy", 140);
        AddTextColumn(_devicesGrid, "user", "Tài khoản", 110);
        AddTextColumn(_devicesGrid, "ip", "Địa chỉ IP", 120);
        AddTextColumn(_devicesGrid, "seen", "Cập nhật lúc", 112);
        AddTextColumn(_devicesGrid, "adapter", "Bộ điều hợp mạng", 150);
        AddTextColumn(_devicesGrid, "download", "Tải xuống", 100);
        AddTextColumn(_devicesGrid, "upload", "Tải lên", 100);
        AddTextColumn(_devicesGrid, "connections", "Số kết nối", 75);
        AddTextColumn(_devicesGrid, "ping", "Ping (ms)", 75);
        var disconnectColumn = new DataGridViewButtonColumn
        {
            Name = "disconnect", HeaderText = "Thao tác", Text = "Ngắt theo dõi",
            UseColumnTextForButtonValue = true, Width = 106, MinimumWidth = 106,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Resizable = DataGridViewTriState.False,
            FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
            Tag = 106, // Cột thao tác có độ rộng cố định, không nhận phần chiều rộng dư.
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(4, 3, 4, 3),
                BackColor = Color.White,
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                ForeColor = Color.FromArgb(31, 41, 55),
                SelectionForeColor = Color.FromArgb(31, 41, 55)
            }
        };
        _devicesGrid.Columns.Add(disconnectColumn);
        // Vẽ nút bo tròn, kích thước nhỏ nằm gọn bên trong ô thao tác.
        _devicesGrid.CellPainting += DevicesGrid_CellPainting;
        _devicesGrid.CellClick += async (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                _devicesGrid.Columns[e.ColumnIndex].Name != "disconnect")
                return;

            if (_devicesGrid.Rows[e.RowIndex].Tag is string clientId)
            {
                SelectClientById(clientId);
                await DisconnectClientByIdAsync(clientId);
            }
        };
        ApplyResponsiveGridColumns(_devicesGrid);
        deviceGroup.Controls.Add(_devicesGrid);
        layout.Controls.Add(deviceGroup, 0, 1);

        var detailSplit = new SplitContainer
        {
            Dock = DockStyle.Fill, Orientation = Orientation.Vertical,
            Size = new Size(900, 260), Panel1MinSize = 120, Panel2MinSize = 140,
            SplitterDistance = 310, Margin = new Padding(2)
        };
        var chartGroup = new GroupBox
        {
            Text = "Biểu đồ băng thông (KB/s)", Dock = DockStyle.Fill, Padding = new Padding(6)
        };
        chartGroup.Controls.Add(_plot);
        detailSplit.Panel1.Controls.Add(chartGroup);

        var connectionGroup = new GroupBox
        {
            Text = "Kết nối TCP/UDP của máy khách đang chọn",
            Dock = DockStyle.Fill, Padding = new Padding(6)
        };
        var connectionHeader = new Panel { Dock = DockStyle.Top, Height = 34 };
        var btnExportConnections = CreateButton("Xuất CSV", Color.FromArgb(2, 132, 199));
        btnExportConnections.Size = new Size(100, 27);
        btnExportConnections.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportConnections.Location = new Point(Math.Max(0, connectionHeader.ClientSize.Width - 104), 2);
        connectionHeader.Resize += (_, _) => btnExportConnections.Left = Math.Max(0, connectionHeader.ClientSize.Width - btnExportConnections.Width - 2);
        btnExportConnections.Click += (_, _) => ExportAllClientConnections();
        connectionHeader.Controls.Add(btnExportConnections);
        ConfigureGrid(_connectionsGrid);
        AddTextColumn(_connectionsGrid, "process", "Tiến trình", 115);
        AddTextColumn(_connectionsGrid, "pid", "PID", 55);
        AddTextColumn(_connectionsGrid, "protocol", "Giao thức", 70);
        AddTextColumn(_connectionsGrid, "local", "IP:Cổng cục bộ", 130);
        AddTextColumn(_connectionsGrid, "remote", "IP:Cổng đích", 145);
        AddTextColumn(_connectionsGrid, "state", "Trạng thái", 90);
        connectionGroup.Controls.Add(_connectionsGrid);
        connectionGroup.Controls.Add(connectionHeader);
        detailSplit.Panel2.Controls.Add(connectionGroup);
        layout.Controls.Add(detailSplit, 0, 2);
    }

    private void BuildStatisticsTab(TabPage page)
    {
        var layout = CreateScrollablePageLayout(page, minimumContentHeight: 590, rowCount: 2);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _lblStatsClient.Text = "Chọn một máy khách trong tab Tổng quan để xem số liệu.";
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
        var layout = CreateScrollablePageLayout(page, minimumContentHeight: 690, rowCount: 3);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var options = new GroupBox
        {
            Text = "Thiết bị và phạm vi quét", Dock = DockStyle.Fill,
            Padding = new Padding(8), Margin = new Padding(2)
        };
        var optionsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };
        optionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        // Dòng riêng cho thiết bị giúp dễ nhìn và không bị các trường cổng đẩy/che mất.
        var deviceLine = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = true,
            Padding = new Padding(2, 2, 2, 0),
            Margin = Padding.Empty
        };
        deviceLine.Controls.Add(new Label
        {
            Text = "Chọn thiết bị cần quét:", AutoSize = true,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Padding = new Padding(0, 7, 4, 0), Margin = new Padding(3, 0, 2, 0)
        });
        _cmbScanDevice.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbScanDevice.FlatStyle = FlatStyle.Flat;
        _cmbScanDevice.Width = 320;
        _cmbScanDevice.DropDownWidth = 440;
        _cmbScanDevice.MaxDropDownItems = 12;
        _cmbScanDevice.Height = 29;
        _cmbScanDevice.Font = new Font("Segoe UI", 9F);
        _cmbScanDevice.Margin = new Padding(4, 2, 8, 0);
        _cmbScanDevice.SelectedIndexChanged += (_, _) => UpdateScanTargetLabel();
        _cmbScanDevice.SelectionChangeCommitted += (_, _) => _scanDeviceUserSelected = true;
        deviceLine.Controls.Add(_cmbScanDevice);

        var btnRefreshScanDevices = CreateButton("Làm mới thiết bị", Color.FromArgb(71, 85, 105));
        // Chừa đủ chiều rộng cho toàn bộ nhãn, không để AutoEllipsis cắt chữ.
        btnRefreshScanDevices.Size = new Size(178, 31);
        btnRefreshScanDevices.MinimumSize = new Size(178, 31);
        btnRefreshScanDevices.AutoEllipsis = false;
        btnRefreshScanDevices.Padding = new Padding(7, 2, 7, 2);
        btnRefreshScanDevices.Margin = new Padding(2, 1, 12, 0);
        btnRefreshScanDevices.Click += (_, _) => RefreshScanDeviceChoices(forceRefresh: true);
        deviceLine.Controls.Add(btnRefreshScanDevices);

        var portLine = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = true,
            Padding = new Padding(2, 1, 2, 0),
            Margin = Padding.Empty
        };
        portLine.Controls.Add(new Label { Text = "Cổng từ:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        ConfigureNumber(_numStartPort, 1, 65535, 1, 85);
        portLine.Controls.Add(_numStartPort);
        portLine.Controls.Add(new Label { Text = "đến:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        // Dải mặc định bao phủ các cổng ứng dụng thường dùng trong bài thực hành,
        // ví dụ 1443 (MSSQL tùy cấu hình) và 3001 (ứng dụng localhost).
        ConfigureNumber(_numEndPort, 1, 65535, 10000, 90);
        portLine.Controls.Add(_numEndPort);
        portLine.Controls.Add(new Label { Text = "Timeout (ms):", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        ConfigureNumber(_numTimeout, 100, 5000, 500, 85);
        portLine.Controls.Add(_numTimeout);
        _lblScanTarget.Text = "localhost: cổng LISTEN trên máy này | Máy khách: cổng LISTEN do Client báo về";
        _lblScanTarget.AutoSize = true;
        _lblScanTarget.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        _lblScanTarget.ForeColor = Color.FromArgb(15, 23, 42);
        _lblScanTarget.Padding = new Padding(8, 7, 8, 0);
        portLine.Controls.Add(_lblScanTarget);

        optionsLayout.Controls.Add(deviceLine, 0, 0);
        optionsLayout.Controls.Add(portLine, 0, 1);
        options.Controls.Add(optionsLayout);
        layout.Controls.Add(options, 0, 0);

        var controls = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            Padding = Padding.Empty, Margin = Padding.Empty
        };
        controls.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        controls.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var scanButtons = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
            Padding = Padding.Empty, Margin = Padding.Empty
        };
        for (int i = 0; i < 3; i++) scanButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3f));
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
        _btnStopScan.Click += (_, _) => RequestStopPortScan();
        var btnExport = CreateButton("Xuất CSV", Color.FromArgb(51, 65, 85));
        btnExport.Dock = DockStyle.Fill;
        btnExport.Margin = new Padding(3, 2, 3, 2);
        btnExport.Click += (_, _) => ExportPortResults();
        scanButtons.Controls.Add(_btnStartScan, 0, 0);
        scanButtons.Controls.Add(_btnStopScan, 1, 0);
        scanButtons.Controls.Add(btnExport, 2, 0);

        var filterLine = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true, Padding = new Padding(2), Margin = Padding.Empty
        };
        filterLine.Controls.Add(new Label { Text = "Lọc:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        _txtScanFilter.Width = 210;
        _txtScanFilter.PlaceholderText = "Tìm cổng / dịch vụ...";
        _txtScanFilter.TextChanged += (_, _) => ApplyScanFilters();
        filterLine.Controls.Add(_txtScanFilter);
        filterLine.Controls.Add(new Label { Text = "Trạng thái:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        _cmbScanStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbScanStatus.Width = 130;
        _cmbScanStatus.Items.AddRange(new object[] { "Tất cả", "Đang mở", "Đã đóng", "Bị lọc" });
        _cmbScanStatus.SelectedIndex = 0;
        _cmbScanStatus.SelectedIndexChanged += (_, _) => ApplyScanFilters();
        filterLine.Controls.Add(_cmbScanStatus);
        _scanProgress.Width = 160;
        _lblScanStatus.Text = "Sẵn sàng. Chỉ quét thiết bị bạn được phép quản trị.";
        _lblScanStatus.AutoSize = true;
        _lblScanStatus.Padding = new Padding(8, 7, 0, 0);
        filterLine.Controls.Add(_scanProgress);
        filterLine.Controls.Add(_lblScanStatus);
        controls.Controls.Add(scanButtons, 0, 0);
        controls.Controls.Add(filterLine, 0, 1);
        layout.Controls.Add(controls, 0, 1);

        var resultsGroup = new GroupBox
        {
            Text = "Kết quả quét cổng TCP", Dock = DockStyle.Fill,
            Padding = new Padding(8), Margin = new Padding(2)
        };
        ConfigureGrid(_scanGrid);
        AddTextColumn(_scanGrid, "target", "Thiết bị", 150);
        AddTextColumn(_scanGrid, "port", "Cổng", 80);
        AddTextColumn(_scanGrid, "service", "Tên dịch vụ", 180);
        AddTextColumn(_scanGrid, "status", "Trạng thái", 120);
        AddTextColumn(_scanGrid, "latency", "Độ trễ (ms)", 110);
        resultsGroup.Controls.Add(_scanGrid);
        layout.Controls.Add(resultsGroup, 0, 2);
        RefreshScanDeviceChoices();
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
        var textColor = Color.FromArgb(31, 41, 55);
        var selectedBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = textColor;
        grid.DefaultCellStyle.SelectionBackColor = selectedBackColor;
        grid.DefaultCellStyle.SelectionForeColor = textColor;
        grid.RowsDefaultCellStyle.BackColor = Color.White;
        grid.RowsDefaultCellStyle.ForeColor = textColor;
        grid.RowsDefaultCellStyle.SelectionBackColor = selectedBackColor;
        grid.RowsDefaultCellStyle.SelectionForeColor = textColor;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.AlternatingRowsDefaultCellStyle.ForeColor = textColor;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = selectedBackColor;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = textColor;
        grid.BackgroundColor = Color.White;
        grid.GridColor = Color.FromArgb(226, 232, 240);
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 232, 240);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 232, 240);
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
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
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            FillWeight = width,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Resizable = DataGridViewTriState.True,
            ToolTipText = header.Replace("\n", " "),
            Tag = width
        };
        grid.Columns.Add(column);
        ApplyResponsiveGridColumns(grid);
    }

    /// <summary>
    /// Dùng cơ chế Fill gốc của DataGridView để các cột dữ liệu tự lấp đầy
    /// vùng bảng sau khi WinForms đã tính phần scrollbar. Riêng cột Thao tác
    /// luôn giữ chiều rộng cố định để nút nằm khớp trong ô.
    /// </summary>
    private static void ApplyResponsiveGridColumns(DataGridView grid)
    {
        if (grid.IsDisposed || grid.Columns.Count == 0)
            return;

        grid.SuspendLayout();
        try
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Name == "disconnect")
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    if (column.Tag is int fixedWidth)
                    {
                        column.MinimumWidth = fixedWidth;
                        column.Width = fixedWidth;
                    }
                }
                else
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    if (column.Tag is int preferredWidth)
                        column.FillWeight = Math.Max(1, preferredWidth);
                }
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
            RefreshScanDeviceChoices(clients);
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
            UpdateScanTargetLabel();
            _connectionsGrid.Rows.Clear();
            DrawSelectedChart(null);
            return;
        }

        var t = _selectedClient.Telemetry;
        _lblSelectedInfo.Text = $"Đang chọn: {_selectedClient.MachineName} | IP: {_selectedClient.IpAddress} | Gateway: {t?.Gateway ?? "-"} | MAC: {t?.MacAddress ?? "-"}";
        UpdateScanTargetLabel();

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

    private void DevicesGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
            _devicesGrid.Columns[e.ColumnIndex].Name != "disconnect")
            return;

        bool isSelected = (e.State & DataGridViewElementStates.Selected) != 0;
        e.PaintBackground(e.ClipBounds, isSelected);
        e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

        Rectangle bounds = e.CellBounds;
        int buttonWidth = Math.Min(94, Math.Max(70, bounds.Width - 12));
        int buttonHeight = Math.Min(24, Math.Max(18, bounds.Height - 8));
        var buttonRect = new Rectangle(
            bounds.Left + (bounds.Width - buttonWidth) / 2,
            bounds.Top + (bounds.Height - buttonHeight) / 2,
            buttonWidth,
            buttonHeight);

        Color buttonColor = isSelected
            ? Color.FromArgb(185, 28, 28)
            : Color.FromArgb(220, 38, 38);

        var previousSmoothing = e.Graphics.SmoothingMode;
        try
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedRectangle(buttonRect, 8);
            using var fill = new SolidBrush(buttonColor);
            e.Graphics.FillPath(fill, path);

            using var buttonFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            TextRenderer.DrawText(
                e.Graphics,
                "Ngắt theo dõi",
                buttonFont,
                buttonRect,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
        finally
        {
            e.Graphics.SmoothingMode = previousSmoothing;
        }

        e.Handled = true;
    }

    private static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
    {
        int diameter = Math.Max(2, radius * 2);
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private async Task DisconnectSelectedClientAsync()
    {
        if (_selectedClient == null)
        {
            MessageBox.Show("Vui lòng chọn một máy khách trong danh sách.", "Chưa chọn thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        await DisconnectClientByIdAsync(_selectedClient.ClientId);
    }

    private async Task DisconnectClientByIdAsync(string clientId)
    {
        var client = _server.GetClients().FirstOrDefault(c => c.ClientId == clientId);
        if (client == null) return;
        var answer = MessageBox.Show(
            $"Ngắt theo dõi và đóng kết nối của máy khách {client.MachineName} ({client.IpAddress})?",
            "Xác nhận ngắt theo dõi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;

        // Gửi lệnh Disconnect cho Client trước khi đóng socket ở phía Server.
        // Client sẽ đóng cửa sổ giám sát hiện tại và quay về màn hình đăng nhập.
        await _server.DisconnectClientAsync(
            clientId,
            "Phiên giám sát đã bị ngắt bởi quản trị viên Server. Vui lòng kết nối lại với Server khi cần.");
        if (_selectedClient?.ClientId == clientId) _selectedClient = null;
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
            _lblScanTarget.Text = IPAddress.TryParse(target.Address, out var ip) && IPAddress.IsLoopback(ip)
                ? $"Thiết bị đích: {target.Name} ({target.Address}) | đọc cổng TCP LISTEN tại máy Server"
                : $"Thiết bị đích: {target.Name} ({target.Address}) | đọc cổng TCP LISTEN từ Client";
        else
            _lblScanTarget.Text = "Chưa có thiết bị được chọn";
    }

    private void ApplyScanFilters()
    {
        string search = _txtScanFilter.Text.Trim();
        string status = Convert.ToString(_cmbScanStatus.SelectedItem) ?? "Tất cả";
        foreach (DataGridViewRow row in _scanGrid.Rows)
        {
            string port = Convert.ToString(row.Cells["port"].Value) ?? "";
            string service = Convert.ToString(row.Cells["service"].Value) ?? "";
            string target = Convert.ToString(row.Cells["target"].Value) ?? "";
            string rowStatus = Convert.ToString(row.Cells["status"].Value) ?? "";
            bool matchesText = string.IsNullOrWhiteSpace(search) ||
                port.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                service.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                target.Contains(search, StringComparison.OrdinalIgnoreCase);
            bool matchesStatus = status == "Tất cả" || rowStatus == status;
            row.Visible = matchesText && matchesStatus;
        }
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
        bool isLocalTarget = IPAddress.IsLoopback(targetIp);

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
        _scanGrid.Rows.Clear();
        _scanProgress.Value = 0;
        int total = hasDeviceInventory ? inventoryPorts!.Count : end - start + 1;
        _scanProgress.Maximum = Math.Max(1, total);
        _btnStartScan.Enabled = false;
        _btnStopScan.Enabled = true;
        _cmbScanDevice.Enabled = false;
        _lblScanStatus.Text = hasDeviceInventory
            ? isLocalTarget
                ? $"Đang đọc cổng TCP LISTEN trên máy Server ({target.Address})..."
                : $"Đang lấy cổng TCP LISTEN thực tế từ Client {target.Name} ({target.Address})..."
            : isLocalTarget
                ? $"Không đọc được bảng LISTEN. Đang kiểm tra TCP trực tiếp trên localhost, cổng {start}-{end}..."
                : $"Client chưa gửi danh sách cổng. Đang kiểm tra TCP trực tiếp trên {target.Name} ({target.Address}), cổng {start}-{end}...";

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
                            progress.Report(Math.Min(current, _scanProgress.Maximum));
                    });
            }

            if (!IsDisposed && !Disposing)
            {
                _lastScanResults.AddRange(scanResults.OrderBy(r => r.Port));
                PopulateScanResults(_lastScanResults, target.Name);
                int openCount = _lastScanResults.Count(r => r.Status == PortStatus.Open);
                int closedCount = _lastScanResults.Count(r => r.Status == PortStatus.Closed);
                int filteredCount = _lastScanResults.Count(r => r.Status == PortStatus.Filtered);
                _lblScanStatus.Text = hasDeviceInventory
                    ? $"Hoàn tất | Phát hiện {openCount} cổng TCP đang LISTEN trên {target.Name} trong khoảng {start}-{end}."
                    : $"Hoàn tất {completed}/{total} | Mở: {openCount} | Đóng: {closedCount} | Bị lọc: {filteredCount}.";
            }

            /*
             * hasDeviceInventory=true: kết quả là cổng TCP LISTEN thật đọc từ
             * chính thiết bị; hasDeviceInventory=false: dùng TCP Connect scan
             * dự phòng cho Client cũ chưa gửi danh sách cổng.
             */
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            if (!IsDisposed && !Disposing)
            {
                _lastScanResults.AddRange(scanResults.OrderBy(r => r.Port));
                PopulateScanResults(_lastScanResults, target.Name);
                _lblScanStatus.Text = $"Đã dừng quét tại {completed}/{total} cổng. Có thể xuất CSV các kết quả đã thu được.";
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                _lastScanResults.AddRange(scanResults.OrderBy(r => r.Port));
                PopulateScanResults(_lastScanResults, target.Name);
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
                _cmbScanDevice.Enabled = true;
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

    private void PopulateScanResults(IEnumerable<PortScanItem> results, string targetName)
    {
        if (IsDisposed) return;
        _scanGrid.Rows.Clear();
        foreach (var result in results.OrderBy(r => r.Port))
        {
            string statusText = result.Status switch
            {
                PortStatus.Open => "Đang mở",
                PortStatus.Closed => "Đã đóng",
                _ => "Bị lọc"
            };
            _scanGrid.Rows.Add(
                targetName,
                result.Port,
                result.Service,
                statusText,
                result.LatencyMs >= 0 ? result.LatencyMs.ToString() : "—");
        }
        _scanProgress.Value = Math.Min(_scanProgress.Maximum, _scanGrid.Rows.Count);
        ApplyScanFilters();
    }

    private void ExportAllClientConnections()
    {
        var clients = _server.GetClients().Where(c => c.Telemetry?.Connections != null).ToList();
        if (clients.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu kết nối TCP/UDP để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new FolderBrowserDialog { Description = "Chọn thư mục lưu CSV (mỗi thiết bị một file)" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            foreach (var client in clients)
            {
                string safeName = string.Join("_", client.MachineName.Split(Path.GetInvalidFileNameChars()));
                string path = Path.Combine(dialog.SelectedPath, $"{safeName}_{client.IpAddress}_connections.csv");
                using var writer = new StreamWriter(path, false, new System.Text.UTF8Encoding(true));
                writer.WriteLine(string.Join(",", new[] { "Tên máy", "IP", "Tiến trình", "PID", "Giao thức", "IP:Cổng cục bộ", "IP:Cổng đích", "Trạng thái" }.Select(Csv)));
                foreach (var c in client.Telemetry!.Connections)
                    writer.WriteLine(string.Join(",", new[]
                    {
                        client.MachineName, client.IpAddress, c.ProcessName, c.ProcessId.ToString(),
                        c.Protocol, FormatEndpoint(c.LocalAddress, c.LocalPort),
                        FormatEndpoint(c.RemoteAddress, c.RemotePort), c.State
                    }.Select(Csv)));
            }
            MessageBox.Show($"Đã xuất {clients.Count} file CSV, mỗi thiết bị một file.", "Xuất CSV thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void ExportPortResults()
    {
        if (_lastScanResults.Count == 0)
        {
            MessageBox.Show("Chưa có kết quả quét để xuất CSV. Hãy quét ít nhất một cổng trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string safeName = MakeSafeFilePart(_activeScanTargetName);
        string safeAddress = MakeSafeFilePart(_activeScanTargetAddress);
        using var dialog = new SaveFileDialog
        {
            Filter = "CSV UTF-8 (*.csv)|*.csv",
            DefaultExt = "csv",
            AddExtension = true,
            FileName = $"{safeName}_{safeAddress}_port_scan.csv",
            Title = $"Xuất kết quả quét - {_activeScanTargetName} ({_activeScanTargetAddress})"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            using var writer = new StreamWriter(dialog.FileName, false, new System.Text.UTF8Encoding(true));
            writer.WriteLine(string.Join(",", new[]
            {
                "Tên thiết bị", "Địa chỉ IP", "Cổng", "Tên dịch vụ", "Trạng thái", "Độ trễ (ms)"
            }.Select(Csv)));

            foreach (var result in _lastScanResults.OrderBy(r => r.Port))
            {
                string statusText = result.Status switch
                {
                    PortStatus.Open => "Đang mở",
                    PortStatus.Closed => "Đã đóng",
                    _ => "Bị lọc"
                };
                writer.WriteLine(string.Join(",", new[]
                {
                    _activeScanTargetName,
                    _activeScanTargetAddress,
                    result.Port.ToString(),
                    result.Service,
                    statusText,
                    result.LatencyMs >= 0 ? result.LatencyMs.ToString() : ""
                }.Select(Csv)));
            }

            MessageBox.Show(
                $"Đã xuất {_lastScanResults.Count} dòng kết quả của thiết bị {_activeScanTargetName} ({_activeScanTargetAddress}) vào file CSV.",
                "Xuất CSV thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string MakeSafeFilePart(string value)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(value.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
        return string.IsNullOrWhiteSpace(safe) ? "device" : safe;
    }

    private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

    private async void Form_Closing(object? sender, FormClosingEventArgs e)
    {
        if (_closing)
            return;

        // Tạm hoãn đóng form để lượt quét kết thúc hẳn trước khi giải phóng giao diện.
        e.Cancel = true;
        _closing = true;
        _refreshTimer.Stop();
        RequestStopPortScan();

        try
        {
            while (_scanCts != null)
                await Task.Delay(50);

            await _server.DisposeAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            if (!IsDisposed && IsHandleCreated)
                BeginInvoke(new Action(Close));
        }
    }
}

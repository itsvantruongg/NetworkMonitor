namespace NetworkMonitor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null!;

        private TabControl _tabControl = null!;
        private TabPage _tabDashboard = null!;
        private TabPage _tabStatistics = null!;
        private TabPage _tabConnections = null!;
        private TabPage _tabPortScanner = null!;

        // ===== Tong quan (Dashboard) =====
        private Panel _pnlDashboardTop = null!;
        private Label _lblAdapterPrompt = null!;
        private ComboBox _cboAdapters = null!;
        private Button _btnRefreshAdapters = null!;
        private TableLayoutPanel _tblStatsCards = null!;
        private Panel _cardDown = null!;
        private Label _lblDownTitle = null!;
        private Label _lblDownloadRate = null!;
        private Panel _cardUp = null!;
        private Label _lblUpTitle = null!;
        private Label _lblUploadRate = null!;
        private Panel _cardTotal = null!;
        private Label _lblTotalTitle = null!;
        private Label _lblTotalUsage = null!;
        private Panel _cardPing = null!;
        private Label _lblPingTitle = null!;
        private Label _lblPing = null!;
        private SplitContainer _splitDashboard = null!;
        private GroupBox _grpAdapterInfo = null!;
        private TableLayoutPanel _tblAdapterInfo = null!;
        private Label _lblIpTitle = null!;
        private Label _lblIp = null!;
        private Label _lblSubnetTitle = null!;
        private Label _lblSubnet = null!;
        private Label _lblGatewayTitle = null!;
        private Label _lblGateway = null!;
        private Label _lblDnsTitle = null!;
        private Label _lblDns = null!;
        private Label _lblMacTitle = null!;
        private Label _lblMac = null!;
        private Label _lblSpeedTitle = null!;
        private Label _lblSpeed = null!;
        private Label _lblPublicIpTitle = null!;
        private Label _lblPublicIp = null!;
        private Label _lblSourceTitle = null!;
        private Label _lblSource = null!;
        private GroupBox _grpBandwidthChart = null!;
        private ScottPlot.WinForms.FormsPlot _plotSpeed = null!;
        private System.Windows.Forms.Timer _monitorTimer = null!;

        // ===== Thong ke (Statistics) =====
        private Panel _pnlStatsTop = null!;
        private Label _lblStatsInfo = null!;
        private Button _btnReset = null!;
        private Button _btnExportStats = null!;
        private SplitContainer _splitStats = null!;
        private GroupBox _grpSummary = null!;
        private DataGridView _dgvSummary = null!;
        private DataGridViewTextBoxColumn _colStatName = null!;
        private DataGridViewTextBoxColumn _colStatValue = null!;
        private TableLayoutPanel _tblCharts = null!;
        private GroupBox _grpBandwidthHistory = null!;
        private ScottPlot.WinForms.FormsPlot _plotBandwidth = null!;
        private GroupBox _grpPingHistory = null!;
        private ScottPlot.WinForms.FormsPlot _plotPing = null!;

        // ===== Ket noi TCP/UDP (Connections) =====
        private Panel _pnlConnTop = null!;
        private Button _btnRefreshConns = null!;
        private CheckBox _chkAutoRefreshConns = null!;
        private Label _lblFilterConn = null!;
        private TextBox _txtFilterConn = null!;
        private Button _btnExportConns = null!;
        private Label _lblTotalConnections = null!;
        private DataGridView _dgvConnections = null!;
        private DataGridViewTextBoxColumn _colConnProtocol = null!;
        private DataGridViewTextBoxColumn _colConnProcess = null!;
        private DataGridViewTextBoxColumn _colConnPid = null!;
        private DataGridViewTextBoxColumn _colConnLocal = null!;
        private DataGridViewTextBoxColumn _colConnRemote = null!;
        private DataGridViewTextBoxColumn _colConnState = null!;
        private System.Windows.Forms.Timer _refreshTimer = null!;

        // ===== Quet Port (Port Scanner) =====
        private Panel _pnlScanTop = null!;
        private Label _lblScanTarget = null!;
        private TextBox _txtScanTarget = null!;
        private Label _lblStartPort = null!;
        private NumericUpDown _numStartPort = null!;
        private Label _lblEndPort = null!;
        private NumericUpDown _numEndPort = null!;
        private Label _lblTimeout = null!;
        private NumericUpDown _numTimeout = null!;
        private Button _btnStartScan = null!;
        private Button _btnStopScan = null!;
        private Button _btnExportPortResults = null!;
        private ProgressBar _pbScanProgress = null!;
        private Label _lblScanStatus = null!;
        private DataGridView _dgvPortResults = null!;
        private DataGridViewTextBoxColumn _colScanPort = null!;
        private DataGridViewTextBoxColumn _colScanService = null!;
        private DataGridViewTextBoxColumn _colScanStatus = null!;
        private DataGridViewTextBoxColumn _colScanLatency = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            _tabControl = new TabControl();
            _tabDashboard = new TabPage();
            _splitDashboard = new SplitContainer();
            _grpAdapterInfo = new GroupBox();
            _tblAdapterInfo = new TableLayoutPanel();
            _lblIpTitle = new Label();
            _lblIp = new Label();
            _lblSubnetTitle = new Label();
            _lblSubnet = new Label();
            _lblGatewayTitle = new Label();
            _lblGateway = new Label();
            _lblDnsTitle = new Label();
            _lblDns = new Label();
            _lblMacTitle = new Label();
            _lblMac = new Label();
            _lblSpeedTitle = new Label();
            _lblSpeed = new Label();
            _lblPublicIpTitle = new Label();
            _lblPublicIp = new Label();
            _lblSourceTitle = new Label();
            _lblSource = new Label();
            _grpBandwidthChart = new GroupBox();
            _plotSpeed = new ScottPlot.WinForms.FormsPlot();
            _tblStatsCards = new TableLayoutPanel();
            _cardDown = new Panel();
            _lblDownloadRate = new Label();
            _lblDownTitle = new Label();
            _cardUp = new Panel();
            _lblUploadRate = new Label();
            _lblUpTitle = new Label();
            _cardTotal = new Panel();
            _lblTotalUsage = new Label();
            _lblTotalTitle = new Label();
            _cardPing = new Panel();
            _lblPing = new Label();
            _lblPingTitle = new Label();
            _pnlDashboardTop = new Panel();
            _lblAdapterPrompt = new Label();
            _cboAdapters = new ComboBox();
            _btnRefreshAdapters = new Button();
            _tabStatistics = new TabPage();
            _splitStats = new SplitContainer();
            _grpSummary = new GroupBox();
            _dgvSummary = new DataGridView();
            _colStatName = new DataGridViewTextBoxColumn();
            _colStatValue = new DataGridViewTextBoxColumn();
            _tblCharts = new TableLayoutPanel();
            _grpBandwidthHistory = new GroupBox();
            _plotBandwidth = new ScottPlot.WinForms.FormsPlot();
            _grpPingHistory = new GroupBox();
            _plotPing = new ScottPlot.WinForms.FormsPlot();
            _pnlStatsTop = new Panel();
            _lblStatsInfo = new Label();
            _btnReset = new Button();
            _btnExportStats = new Button();
            _tabConnections = new TabPage();
            _dgvConnections = new DataGridView();
            _colConnProtocol = new DataGridViewTextBoxColumn();
            _colConnProcess = new DataGridViewTextBoxColumn();
            _colConnPid = new DataGridViewTextBoxColumn();
            _colConnLocal = new DataGridViewTextBoxColumn();
            _colConnRemote = new DataGridViewTextBoxColumn();
            _colConnState = new DataGridViewTextBoxColumn();
            _pnlConnTop = new Panel();
            _btnRefreshConns = new Button();
            _chkAutoRefreshConns = new CheckBox();
            _lblFilterConn = new Label();
            _txtFilterConn = new TextBox();
            _btnExportConns = new Button();
            _lblTotalConnections = new Label();
            _tabPortScanner = new TabPage();
            _dgvPortResults = new DataGridView();
            _colScanPort = new DataGridViewTextBoxColumn();
            _colScanService = new DataGridViewTextBoxColumn();
            _colScanStatus = new DataGridViewTextBoxColumn();
            _colScanLatency = new DataGridViewTextBoxColumn();
            _pnlScanTop = new Panel();
            _lblScanTarget = new Label();
            _txtScanTarget = new TextBox();
            _lblStartPort = new Label();
            _numStartPort = new NumericUpDown();
            _lblEndPort = new Label();
            _numEndPort = new NumericUpDown();
            _lblTimeout = new Label();
            _numTimeout = new NumericUpDown();
            _btnStartScan = new Button();
            _btnStopScan = new Button();
            _btnExportPortResults = new Button();
            _pbScanProgress = new ProgressBar();
            _lblScanStatus = new Label();
            _monitorTimer = new System.Windows.Forms.Timer(components);
            _refreshTimer = new System.Windows.Forms.Timer(components);
            _tabControl.SuspendLayout();
            _tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_splitDashboard).BeginInit();
            _splitDashboard.Panel1.SuspendLayout();
            _splitDashboard.Panel2.SuspendLayout();
            _splitDashboard.SuspendLayout();
            _grpAdapterInfo.SuspendLayout();
            _tblAdapterInfo.SuspendLayout();
            _grpBandwidthChart.SuspendLayout();
            _tblStatsCards.SuspendLayout();
            _cardDown.SuspendLayout();
            _cardUp.SuspendLayout();
            _cardTotal.SuspendLayout();
            _cardPing.SuspendLayout();
            _pnlDashboardTop.SuspendLayout();
            _tabStatistics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_splitStats).BeginInit();
            _splitStats.Panel1.SuspendLayout();
            _splitStats.Panel2.SuspendLayout();
            _splitStats.SuspendLayout();
            _grpSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_dgvSummary).BeginInit();
            _tblCharts.SuspendLayout();
            _grpBandwidthHistory.SuspendLayout();
            _grpPingHistory.SuspendLayout();
            _pnlStatsTop.SuspendLayout();
            _tabConnections.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_dgvConnections).BeginInit();
            _pnlConnTop.SuspendLayout();
            _tabPortScanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_dgvPortResults).BeginInit();
            _pnlScanTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_numStartPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numEndPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numTimeout).BeginInit();
            SuspendLayout();
            // 
            // _tabControl
            // 
            _tabControl.Controls.Add(_tabDashboard);
            _tabControl.Controls.Add(_tabStatistics);
            _tabControl.Controls.Add(_tabConnections);
            _tabControl.Controls.Add(_tabPortScanner);
            _tabControl.Dock = DockStyle.Fill;
            _tabControl.Location = new Point(0, 0);
            _tabControl.Name = "_tabControl";
            _tabControl.Padding = new Point(12, 6);
            _tabControl.SelectedIndex = 0;
            _tabControl.Size = new Size(1200, 737);
            _tabControl.TabIndex = 0;
            _tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
            // 
            // _tabDashboard
            // 
            _tabDashboard.BackColor = Color.White;
            _tabDashboard.Controls.Add(_splitDashboard);
            _tabDashboard.Controls.Add(_tblStatsCards);
            _tabDashboard.Controls.Add(_pnlDashboardTop);
            _tabDashboard.Location = new Point(4, 36);
            _tabDashboard.Name = "_tabDashboard";
            _tabDashboard.Size = new Size(1192, 697);
            _tabDashboard.TabIndex = 0;
            _tabDashboard.Text = "Tong quan (Dashboard)";
            // 
            // _splitDashboard
            // 
            _splitDashboard.Dock = DockStyle.Fill;
            _splitDashboard.Location = new Point(0, 133);
            _splitDashboard.Name = "_splitDashboard";
            // 
            // _splitDashboard.Panel1
            // 
            _splitDashboard.Panel1.Controls.Add(_grpAdapterInfo);
            // 
            // _splitDashboard.Panel2
            // 
            _splitDashboard.Panel2.Controls.Add(_grpBandwidthChart);
            _splitDashboard.Size = new Size(1192, 564);
            _splitDashboard.SplitterDistance = 386;
            _splitDashboard.TabIndex = 2;
            // 
            // _grpAdapterInfo
            // 
            _grpAdapterInfo.Controls.Add(_tblAdapterInfo);
            _grpAdapterInfo.Dock = DockStyle.Fill;
            _grpAdapterInfo.Location = new Point(0, 0);
            _grpAdapterInfo.Name = "_grpAdapterInfo";
            _grpAdapterInfo.Padding = new Padding(10);
            _grpAdapterInfo.Size = new Size(386, 564);
            _grpAdapterInfo.TabIndex = 0;
            _grpAdapterInfo.TabStop = false;
            _grpAdapterInfo.Text = "Thong tin chi tiet Card mang";
            // 
            // _tblAdapterInfo
            // 
            _tblAdapterInfo.ColumnCount = 2;
            _tblAdapterInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            _tblAdapterInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblAdapterInfo.Controls.Add(_lblIpTitle, 0, 0);
            _tblAdapterInfo.Controls.Add(_lblIp, 1, 0);
            _tblAdapterInfo.Controls.Add(_lblSubnetTitle, 0, 1);
            _tblAdapterInfo.Controls.Add(_lblSubnet, 1, 1);
            _tblAdapterInfo.Controls.Add(_lblGatewayTitle, 0, 2);
            _tblAdapterInfo.Controls.Add(_lblGateway, 1, 2);
            _tblAdapterInfo.Controls.Add(_lblDnsTitle, 0, 3);
            _tblAdapterInfo.Controls.Add(_lblDns, 1, 3);
            _tblAdapterInfo.Controls.Add(_lblMacTitle, 0, 4);
            _tblAdapterInfo.Controls.Add(_lblMac, 1, 4);
            _tblAdapterInfo.Controls.Add(_lblSpeedTitle, 0, 5);
            _tblAdapterInfo.Controls.Add(_lblSpeed, 1, 5);
            _tblAdapterInfo.Controls.Add(_lblPublicIpTitle, 0, 6);
            _tblAdapterInfo.Controls.Add(_lblPublicIp, 1, 6);
            _tblAdapterInfo.Controls.Add(_lblSourceTitle, 0, 7);
            _tblAdapterInfo.Controls.Add(_lblSource, 1, 7);
            _tblAdapterInfo.Dock = DockStyle.Fill;
            _tblAdapterInfo.Location = new Point(10, 32);
            _tblAdapterInfo.Name = "_tblAdapterInfo";
            _tblAdapterInfo.RowCount = 8;
            _tblAdapterInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            _tblAdapterInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            _tblAdapterInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            _tblAdapterInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            _tblAdapterInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            _tblAdapterInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            _tblAdapterInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            _tblAdapterInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            _tblAdapterInfo.Size = new Size(366, 522);
            _tblAdapterInfo.TabIndex = 0;
            // 
            // _lblIpTitle
            // 
            _lblIpTitle.Dock = DockStyle.Fill;
            _lblIpTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblIpTitle.Location = new Point(3, 0);
            _lblIpTitle.Name = "_lblIpTitle";
            _lblIpTitle.Size = new Size(104, 65);
            _lblIpTitle.TabIndex = 0;
            _lblIpTitle.Text = "IPv4 Local:";
            _lblIpTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblIp
            // 
            _lblIp.Dock = DockStyle.Fill;
            _lblIp.Location = new Point(113, 0);
            _lblIp.Name = "_lblIp";
            _lblIp.Size = new Size(250, 65);
            _lblIp.TabIndex = 1;
            _lblIp.Text = "-";
            _lblIp.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblSubnetTitle
            // 
            _lblSubnetTitle.Dock = DockStyle.Fill;
            _lblSubnetTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblSubnetTitle.Location = new Point(3, 65);
            _lblSubnetTitle.Name = "_lblSubnetTitle";
            _lblSubnetTitle.Size = new Size(104, 65);
            _lblSubnetTitle.TabIndex = 2;
            _lblSubnetTitle.Text = "Subnet Mask:";
            _lblSubnetTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblSubnet
            // 
            _lblSubnet.Dock = DockStyle.Fill;
            _lblSubnet.Location = new Point(113, 65);
            _lblSubnet.Name = "_lblSubnet";
            _lblSubnet.Size = new Size(250, 65);
            _lblSubnet.TabIndex = 3;
            _lblSubnet.Text = "-";
            _lblSubnet.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblGatewayTitle
            // 
            _lblGatewayTitle.Dock = DockStyle.Fill;
            _lblGatewayTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblGatewayTitle.Location = new Point(3, 130);
            _lblGatewayTitle.Name = "_lblGatewayTitle";
            _lblGatewayTitle.Size = new Size(104, 65);
            _lblGatewayTitle.TabIndex = 4;
            _lblGatewayTitle.Text = "Gateway:";
            _lblGatewayTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblGateway
            // 
            _lblGateway.Dock = DockStyle.Fill;
            _lblGateway.Location = new Point(113, 130);
            _lblGateway.Name = "_lblGateway";
            _lblGateway.Size = new Size(250, 65);
            _lblGateway.TabIndex = 5;
            _lblGateway.Text = "-";
            _lblGateway.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblDnsTitle
            // 
            _lblDnsTitle.Dock = DockStyle.Fill;
            _lblDnsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblDnsTitle.Location = new Point(3, 195);
            _lblDnsTitle.Name = "_lblDnsTitle";
            _lblDnsTitle.Size = new Size(104, 65);
            _lblDnsTitle.TabIndex = 6;
            _lblDnsTitle.Text = "DNS Server:";
            _lblDnsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblDns
            // 
            _lblDns.Dock = DockStyle.Fill;
            _lblDns.Location = new Point(113, 195);
            _lblDns.Name = "_lblDns";
            _lblDns.Size = new Size(250, 65);
            _lblDns.TabIndex = 7;
            _lblDns.Text = "-";
            _lblDns.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblMacTitle
            // 
            _lblMacTitle.Dock = DockStyle.Fill;
            _lblMacTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblMacTitle.Location = new Point(3, 260);
            _lblMacTitle.Name = "_lblMacTitle";
            _lblMacTitle.Size = new Size(104, 65);
            _lblMacTitle.TabIndex = 8;
            _lblMacTitle.Text = "MAC Address:";
            _lblMacTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblMac
            // 
            _lblMac.Dock = DockStyle.Fill;
            _lblMac.Location = new Point(113, 260);
            _lblMac.Name = "_lblMac";
            _lblMac.Size = new Size(250, 65);
            _lblMac.TabIndex = 9;
            _lblMac.Text = "-";
            _lblMac.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblSpeedTitle
            // 
            _lblSpeedTitle.Dock = DockStyle.Fill;
            _lblSpeedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblSpeedTitle.Location = new Point(3, 325);
            _lblSpeedTitle.Name = "_lblSpeedTitle";
            _lblSpeedTitle.Size = new Size(104, 65);
            _lblSpeedTitle.TabIndex = 10;
            _lblSpeedTitle.Text = "Toc do Link:";
            _lblSpeedTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblSpeed
            // 
            _lblSpeed.Dock = DockStyle.Fill;
            _lblSpeed.Location = new Point(113, 325);
            _lblSpeed.Name = "_lblSpeed";
            _lblSpeed.Size = new Size(250, 65);
            _lblSpeed.TabIndex = 11;
            _lblSpeed.Text = "-";
            _lblSpeed.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblPublicIpTitle
            // 
            _lblPublicIpTitle.Dock = DockStyle.Fill;
            _lblPublicIpTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblPublicIpTitle.Location = new Point(3, 390);
            _lblPublicIpTitle.Name = "_lblPublicIpTitle";
            _lblPublicIpTitle.Size = new Size(104, 65);
            _lblPublicIpTitle.TabIndex = 12;
            _lblPublicIpTitle.Text = "IP Public:";
            _lblPublicIpTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblPublicIp
            // 
            _lblPublicIp.Dock = DockStyle.Fill;
            _lblPublicIp.Location = new Point(113, 390);
            _lblPublicIp.Name = "_lblPublicIp";
            _lblPublicIp.Size = new Size(250, 65);
            _lblPublicIp.TabIndex = 13;
            _lblPublicIp.Text = "-";
            _lblPublicIp.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblSourceTitle
            // 
            _lblSourceTitle.Dock = DockStyle.Fill;
            _lblSourceTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblSourceTitle.Location = new Point(3, 455);
            _lblSourceTitle.Name = "_lblSourceTitle";
            _lblSourceTitle.Size = new Size(104, 67);
            _lblSourceTitle.TabIndex = 14;
            _lblSourceTitle.Text = "Nguon do:";
            _lblSourceTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblSource
            // 
            _lblSource.Dock = DockStyle.Fill;
            _lblSource.ForeColor = Color.DimGray;
            _lblSource.Location = new Point(113, 455);
            _lblSource.Name = "_lblSource";
            _lblSource.Size = new Size(250, 67);
            _lblSource.TabIndex = 15;
            _lblSource.Text = "-";
            _lblSource.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _grpBandwidthChart
            // 
            _grpBandwidthChart.Controls.Add(_plotSpeed);
            _grpBandwidthChart.Dock = DockStyle.Fill;
            _grpBandwidthChart.Location = new Point(0, 0);
            _grpBandwidthChart.Name = "_grpBandwidthChart";
            _grpBandwidthChart.Padding = new Padding(10);
            _grpBandwidthChart.Size = new Size(802, 564);
            _grpBandwidthChart.TabIndex = 0;
            _grpBandwidthChart.TabStop = false;
            _grpBandwidthChart.Text = "Bieu do bang thong thoi gian thuc (KB/s)";
            // 
            // _plotSpeed
            // 
            _plotSpeed.Dock = DockStyle.Fill;
            _plotSpeed.Location = new Point(10, 32);
            _plotSpeed.Name = "_plotSpeed";
            _plotSpeed.Size = new Size(782, 522);
            _plotSpeed.TabIndex = 0;
            // 
            // _tblStatsCards
            // 
            _tblStatsCards.ColumnCount = 4;
            _tblStatsCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            _tblStatsCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            _tblStatsCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            _tblStatsCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            _tblStatsCards.Controls.Add(_cardDown, 0, 0);
            _tblStatsCards.Controls.Add(_cardUp, 1, 0);
            _tblStatsCards.Controls.Add(_cardTotal, 2, 0);
            _tblStatsCards.Controls.Add(_cardPing, 3, 0);
            _tblStatsCards.Dock = DockStyle.Top;
            _tblStatsCards.Location = new Point(0, 48);
            _tblStatsCards.Name = "_tblStatsCards";
            _tblStatsCards.Padding = new Padding(10, 0, 10, 5);
            _tblStatsCards.RowCount = 1;
            _tblStatsCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tblStatsCards.Size = new Size(1192, 85);
            _tblStatsCards.TabIndex = 1;
            // 
            // _cardDown
            // 
            _cardDown.BackColor = Color.FromArgb(250, 250, 250);
            _cardDown.BorderStyle = BorderStyle.FixedSingle;
            _cardDown.Controls.Add(_lblDownloadRate);
            _cardDown.Controls.Add(_lblDownTitle);
            _cardDown.Dock = DockStyle.Fill;
            _cardDown.Location = new Point(14, 4);
            _cardDown.Margin = new Padding(4);
            _cardDown.Name = "_cardDown";
            _cardDown.Size = new Size(285, 72);
            _cardDown.TabIndex = 0;
            // 
            // _lblDownloadRate
            // 
            _lblDownloadRate.Dock = DockStyle.Fill;
            _lblDownloadRate.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblDownloadRate.ForeColor = Color.FromArgb(0, 120, 215);
            _lblDownloadRate.Location = new Point(0, 31);
            _lblDownloadRate.Name = "_lblDownloadRate";
            _lblDownloadRate.Padding = new Padding(5, 0, 0, 0);
            _lblDownloadRate.Size = new Size(283, 39);
            _lblDownloadRate.TabIndex = 0;
            _lblDownloadRate.Text = "0 B/s";
            _lblDownloadRate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblDownTitle
            // 
            _lblDownTitle.Dock = DockStyle.Top;
            _lblDownTitle.Font = new Font("Segoe UI", 8.5F);
            _lblDownTitle.ForeColor = Color.DimGray;
            _lblDownTitle.Location = new Point(0, 0);
            _lblDownTitle.Name = "_lblDownTitle";
            _lblDownTitle.Padding = new Padding(5, 4, 0, 0);
            _lblDownTitle.Size = new Size(283, 31);
            _lblDownTitle.TabIndex = 1;
            _lblDownTitle.Text = "Toc do Tai xuong (Download)";
            // 
            // _cardUp
            // 
            _cardUp.BackColor = Color.FromArgb(250, 250, 250);
            _cardUp.BorderStyle = BorderStyle.FixedSingle;
            _cardUp.Controls.Add(_lblUploadRate);
            _cardUp.Controls.Add(_lblUpTitle);
            _cardUp.Dock = DockStyle.Fill;
            _cardUp.Location = new Point(307, 4);
            _cardUp.Margin = new Padding(4);
            _cardUp.Name = "_cardUp";
            _cardUp.Size = new Size(285, 72);
            _cardUp.TabIndex = 1;
            // 
            // _lblUploadRate
            // 
            _lblUploadRate.Dock = DockStyle.Fill;
            _lblUploadRate.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblUploadRate.ForeColor = Color.FromArgb(16, 137, 62);
            _lblUploadRate.Location = new Point(0, 31);
            _lblUploadRate.Name = "_lblUploadRate";
            _lblUploadRate.Padding = new Padding(5, 0, 0, 0);
            _lblUploadRate.Size = new Size(283, 39);
            _lblUploadRate.TabIndex = 0;
            _lblUploadRate.Text = "0 B/s";
            _lblUploadRate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblUpTitle
            // 
            _lblUpTitle.Dock = DockStyle.Top;
            _lblUpTitle.Font = new Font("Segoe UI", 8.5F);
            _lblUpTitle.ForeColor = Color.DimGray;
            _lblUpTitle.Location = new Point(0, 0);
            _lblUpTitle.Name = "_lblUpTitle";
            _lblUpTitle.Padding = new Padding(5, 4, 0, 0);
            _lblUpTitle.Size = new Size(283, 31);
            _lblUpTitle.TabIndex = 1;
            _lblUpTitle.Text = "Toc do Tai len (Upload)";
            // 
            // _cardTotal
            // 
            _cardTotal.BackColor = Color.FromArgb(250, 250, 250);
            _cardTotal.BorderStyle = BorderStyle.FixedSingle;
            _cardTotal.Controls.Add(_lblTotalUsage);
            _cardTotal.Controls.Add(_lblTotalTitle);
            _cardTotal.Dock = DockStyle.Fill;
            _cardTotal.Location = new Point(600, 4);
            _cardTotal.Margin = new Padding(4);
            _cardTotal.Name = "_cardTotal";
            _cardTotal.Size = new Size(285, 72);
            _cardTotal.TabIndex = 2;
            // 
            // _lblTotalUsage
            // 
            _lblTotalUsage.Dock = DockStyle.Fill;
            _lblTotalUsage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblTotalUsage.ForeColor = Color.FromArgb(100, 50, 150);
            _lblTotalUsage.Location = new Point(0, 31);
            _lblTotalUsage.Name = "_lblTotalUsage";
            _lblTotalUsage.Padding = new Padding(5, 0, 0, 0);
            _lblTotalUsage.Size = new Size(283, 39);
            _lblTotalUsage.TabIndex = 0;
            _lblTotalUsage.Text = "↓ 0 B | ↑ 0 B";
            _lblTotalUsage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblTotalTitle
            // 
            _lblTotalTitle.Dock = DockStyle.Top;
            _lblTotalTitle.Font = new Font("Segoe UI", 8.5F);
            _lblTotalTitle.ForeColor = Color.DimGray;
            _lblTotalTitle.Location = new Point(0, 0);
            _lblTotalTitle.Name = "_lblTotalTitle";
            _lblTotalTitle.Padding = new Padding(5, 4, 0, 0);
            _lblTotalTitle.Size = new Size(283, 31);
            _lblTotalTitle.TabIndex = 1;
            _lblTotalTitle.Text = "Tong luu luong (tu luc chon card)";
            // 
            // _cardPing
            // 
            _cardPing.BackColor = Color.FromArgb(250, 250, 250);
            _cardPing.BorderStyle = BorderStyle.FixedSingle;
            _cardPing.Controls.Add(_lblPing);
            _cardPing.Controls.Add(_lblPingTitle);
            _cardPing.Dock = DockStyle.Fill;
            _cardPing.Location = new Point(893, 4);
            _cardPing.Margin = new Padding(4);
            _cardPing.Name = "_cardPing";
            _cardPing.Size = new Size(285, 72);
            _cardPing.TabIndex = 3;
            // 
            // _lblPing
            // 
            _lblPing.Dock = DockStyle.Fill;
            _lblPing.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblPing.ForeColor = Color.FromArgb(90, 90, 90);
            _lblPing.Location = new Point(0, 31);
            _lblPing.Name = "_lblPing";
            _lblPing.Padding = new Padding(5, 0, 0, 0);
            _lblPing.Size = new Size(283, 39);
            _lblPing.TabIndex = 0;
            _lblPing.Text = "-- ms";
            _lblPing.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _lblPingTitle
            // 
            _lblPingTitle.Dock = DockStyle.Top;
            _lblPingTitle.Font = new Font("Segoe UI", 8.5F);
            _lblPingTitle.ForeColor = Color.DimGray;
            _lblPingTitle.Location = new Point(0, 0);
            _lblPingTitle.Name = "_lblPingTitle";
            _lblPingTitle.Padding = new Padding(5, 4, 0, 0);
            _lblPingTitle.Size = new Size(283, 31);
            _lblPingTitle.TabIndex = 1;
            _lblPingTitle.Text = "Do tre (Ping Google DNS)";
            // 
            // _pnlDashboardTop
            // 
            _pnlDashboardTop.Controls.Add(_lblAdapterPrompt);
            _pnlDashboardTop.Controls.Add(_cboAdapters);
            _pnlDashboardTop.Controls.Add(_btnRefreshAdapters);
            _pnlDashboardTop.Dock = DockStyle.Top;
            _pnlDashboardTop.Location = new Point(0, 0);
            _pnlDashboardTop.Name = "_pnlDashboardTop";
            _pnlDashboardTop.Padding = new Padding(10);
            _pnlDashboardTop.Size = new Size(1192, 48);
            _pnlDashboardTop.TabIndex = 0;
            // 
            // _lblAdapterPrompt
            // 
            _lblAdapterPrompt.AutoSize = true;
            _lblAdapterPrompt.Location = new Point(10, 14);
            _lblAdapterPrompt.Name = "_lblAdapterPrompt";
            _lblAdapterPrompt.Size = new Size(131, 21);
            _lblAdapterPrompt.TabIndex = 0;
            _lblAdapterPrompt.Text = "Chon Card mang:";
            // 
            // _cboAdapters
            // 
            _cboAdapters.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboAdapters.FormattingEnabled = true;
            _cboAdapters.Location = new Point(147, 10);
            _cboAdapters.Name = "_cboAdapters";
            _cboAdapters.Size = new Size(360, 29);
            _cboAdapters.TabIndex = 1;
            _cboAdapters.SelectedIndexChanged += CboAdapters_SelectedIndexChanged;
            // 
            // _btnRefreshAdapters
            // 
            _btnRefreshAdapters.Location = new Point(513, 9);
            _btnRefreshAdapters.Name = "_btnRefreshAdapters";
            _btnRefreshAdapters.Size = new Size(90, 30);
            _btnRefreshAdapters.TabIndex = 2;
            _btnRefreshAdapters.Text = "Lam moi";
            _btnRefreshAdapters.UseVisualStyleBackColor = true;
            _btnRefreshAdapters.Click += BtnRefreshAdapters_Click;
            // 
            // _tabStatistics
            // 
            _tabStatistics.BackColor = Color.White;
            _tabStatistics.Controls.Add(_splitStats);
            _tabStatistics.Controls.Add(_pnlStatsTop);
            _tabStatistics.Location = new Point(4, 36);
            _tabStatistics.Name = "_tabStatistics";
            _tabStatistics.Size = new Size(1192, 697);
            _tabStatistics.TabIndex = 1;
            _tabStatistics.Text = "Thong ke (Statistics)";
            // 
            // _splitStats
            // 
            _splitStats.Dock = DockStyle.Fill;
            _splitStats.Location = new Point(0, 48);
            _splitStats.Name = "_splitStats";
            // 
            // _splitStats.Panel1
            // 
            _splitStats.Panel1.Controls.Add(_grpSummary);
            // 
            // _splitStats.Panel2
            // 
            _splitStats.Panel2.Controls.Add(_tblCharts);
            _splitStats.Size = new Size(1192, 649);
            _splitStats.SplitterDistance = 386;
            _splitStats.TabIndex = 1;
            // 
            // _grpSummary
            // 
            _grpSummary.Controls.Add(_dgvSummary);
            _grpSummary.Dock = DockStyle.Fill;
            _grpSummary.Location = new Point(0, 0);
            _grpSummary.Name = "_grpSummary";
            _grpSummary.Padding = new Padding(10);
            _grpSummary.Size = new Size(386, 649);
            _grpSummary.TabIndex = 0;
            _grpSummary.TabStop = false;
            _grpSummary.Text = "Bang chi so";
            // 
            // _dgvSummary
            // 
            _dgvSummary.AllowUserToAddRows = false;
            _dgvSummary.AllowUserToDeleteRows = false;
            _dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvSummary.BackgroundColor = Color.White;
            _dgvSummary.BorderStyle = BorderStyle.None;
            _dgvSummary.ColumnHeadersHeight = 29;
            _dgvSummary.Columns.AddRange(new DataGridViewColumn[] { _colStatName, _colStatValue });
            _dgvSummary.Dock = DockStyle.Fill;
            _dgvSummary.Location = new Point(10, 32);
            _dgvSummary.Name = "_dgvSummary";
            _dgvSummary.ReadOnly = true;
            _dgvSummary.RowHeadersVisible = false;
            _dgvSummary.RowHeadersWidth = 51;
            _dgvSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvSummary.Size = new Size(366, 607);
            _dgvSummary.TabIndex = 0;
            // 
            // _colStatName
            // 
            _colStatName.FillWeight = 55F;
            _colStatName.HeaderText = "Chi so";
            _colStatName.MinimumWidth = 6;
            _colStatName.Name = "_colStatName";
            _colStatName.ReadOnly = true;
            // 
            // _colStatValue
            // 
            _colStatValue.FillWeight = 45F;
            _colStatValue.HeaderText = "Gia tri";
            _colStatValue.MinimumWidth = 6;
            _colStatValue.Name = "_colStatValue";
            _colStatValue.ReadOnly = true;
            // 
            // _tblCharts
            // 
            _tblCharts.ColumnCount = 1;
            _tblCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tblCharts.Controls.Add(_grpBandwidthHistory, 0, 0);
            _tblCharts.Controls.Add(_grpPingHistory, 0, 1);
            _tblCharts.Dock = DockStyle.Fill;
            _tblCharts.Location = new Point(0, 0);
            _tblCharts.Name = "_tblCharts";
            _tblCharts.RowCount = 2;
            _tblCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            _tblCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            _tblCharts.Size = new Size(802, 649);
            _tblCharts.TabIndex = 0;
            // 
            // _grpBandwidthHistory
            // 
            _grpBandwidthHistory.Controls.Add(_plotBandwidth);
            _grpBandwidthHistory.Dock = DockStyle.Fill;
            _grpBandwidthHistory.Location = new Point(3, 3);
            _grpBandwidthHistory.Name = "_grpBandwidthHistory";
            _grpBandwidthHistory.Padding = new Padding(10);
            _grpBandwidthHistory.Size = new Size(796, 318);
            _grpBandwidthHistory.TabIndex = 0;
            _grpBandwidthHistory.TabStop = false;
            _grpBandwidthHistory.Text = "Bang thong ca phien (KB/s)";
            // 
            // _plotBandwidth
            // 
            _plotBandwidth.Dock = DockStyle.Fill;
            _plotBandwidth.Location = new Point(10, 32);
            _plotBandwidth.Name = "_plotBandwidth";
            _plotBandwidth.Size = new Size(776, 276);
            _plotBandwidth.TabIndex = 0;
            // 
            // _grpPingHistory
            // 
            _grpPingHistory.Controls.Add(_plotPing);
            _grpPingHistory.Dock = DockStyle.Fill;
            _grpPingHistory.Location = new Point(3, 327);
            _grpPingHistory.Name = "_grpPingHistory";
            _grpPingHistory.Padding = new Padding(10);
            _grpPingHistory.Size = new Size(796, 319);
            _grpPingHistory.TabIndex = 1;
            _grpPingHistory.TabStop = false;
            _grpPingHistory.Text = "Do tre Ping theo thoi gian (ms)";
            // 
            // _plotPing
            // 
            _plotPing.Dock = DockStyle.Fill;
            _plotPing.Location = new Point(10, 32);
            _plotPing.Name = "_plotPing";
            _plotPing.Size = new Size(776, 277);
            _plotPing.TabIndex = 0;
            // 
            // _pnlStatsTop
            // 
            _pnlStatsTop.Controls.Add(_lblStatsInfo);
            _pnlStatsTop.Controls.Add(_btnReset);
            _pnlStatsTop.Controls.Add(_btnExportStats);
            _pnlStatsTop.Dock = DockStyle.Top;
            _pnlStatsTop.Location = new Point(0, 0);
            _pnlStatsTop.Name = "_pnlStatsTop";
            _pnlStatsTop.Padding = new Padding(10);
            _pnlStatsTop.Size = new Size(1192, 48);
            _pnlStatsTop.TabIndex = 0;
            // 
            // _lblStatsInfo
            // 
            _lblStatsInfo.AutoSize = true;
            _lblStatsInfo.Location = new Point(10, 14);
            _lblStatsInfo.Name = "_lblStatsInfo";
            _lblStatsInfo.Size = new Size(529, 21);
            _lblStatsInfo.TabIndex = 0;
            _lblStatsInfo.Text = "Thong ke cua card mang dang chon o tab Tong quan (toi da 1 gio gan nhat)";
            // 
            // _btnReset
            // 
            _btnReset.Location = new Point(930, 9);
            _btnReset.Name = "_btnReset";
            _btnReset.Size = new Size(110, 30);
            _btnReset.TabIndex = 1;
            _btnReset.Text = "Xoa thong ke";
            _btnReset.UseVisualStyleBackColor = true;
            _btnReset.Click += BtnReset_Click;
            // 
            // _btnExportStats
            // 
            _btnExportStats.Location = new Point(1074, 9);
            _btnExportStats.Name = "_btnExportStats";
            _btnExportStats.Size = new Size(110, 30);
            _btnExportStats.TabIndex = 2;
            _btnExportStats.Text = "Xuat file CSV";
            _btnExportStats.UseVisualStyleBackColor = true;
            _btnExportStats.Click += BtnExportStats_Click;
            // 
            // _tabConnections
            // 
            _tabConnections.BackColor = Color.White;
            _tabConnections.Controls.Add(_dgvConnections);
            _tabConnections.Controls.Add(_pnlConnTop);
            _tabConnections.Location = new Point(4, 36);
            _tabConnections.Name = "_tabConnections";
            _tabConnections.Size = new Size(1192, 697);
            _tabConnections.TabIndex = 2;
            _tabConnections.Text = "Ket noi TCP/UDP (Connections)";
            // 
            // _dgvConnections
            // 
            _dgvConnections.AllowUserToAddRows = false;
            _dgvConnections.AllowUserToDeleteRows = false;
            _dgvConnections.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvConnections.BackgroundColor = Color.White;
            _dgvConnections.BorderStyle = BorderStyle.None;
            _dgvConnections.ColumnHeadersHeight = 29;
            _dgvConnections.Columns.AddRange(new DataGridViewColumn[] { _colConnProtocol, _colConnProcess, _colConnPid, _colConnLocal, _colConnRemote, _colConnState });
            _dgvConnections.Dock = DockStyle.Fill;
            _dgvConnections.Location = new Point(0, 45);
            _dgvConnections.Name = "_dgvConnections";
            _dgvConnections.ReadOnly = true;
            _dgvConnections.RowHeadersVisible = false;
            _dgvConnections.RowHeadersWidth = 51;
            _dgvConnections.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvConnections.Size = new Size(1192, 652);
            _dgvConnections.TabIndex = 0;
            // 
            // _colConnProtocol
            // 
            _colConnProtocol.FillWeight = 40F;
            _colConnProtocol.HeaderText = "Giao thuc";
            _colConnProtocol.MinimumWidth = 6;
            _colConnProtocol.Name = "_colConnProtocol";
            _colConnProtocol.ReadOnly = true;
            // 
            // _colConnProcess
            // 
            _colConnProcess.FillWeight = 80F;
            _colConnProcess.HeaderText = "Tien trinh (Process)";
            _colConnProcess.MinimumWidth = 6;
            _colConnProcess.Name = "_colConnProcess";
            _colConnProcess.ReadOnly = true;
            // 
            // _colConnPid
            // 
            _colConnPid.FillWeight = 40F;
            _colConnPid.HeaderText = "PID";
            _colConnPid.MinimumWidth = 6;
            _colConnPid.Name = "_colConnPid";
            _colConnPid.ReadOnly = true;
            // 
            // _colConnLocal
            // 
            _colConnLocal.FillWeight = 85F;
            _colConnLocal.HeaderText = "Dia chi cuc bo (Local)";
            _colConnLocal.MinimumWidth = 6;
            _colConnLocal.Name = "_colConnLocal";
            _colConnLocal.ReadOnly = true;
            // 
            // _colConnRemote
            // 
            _colConnRemote.FillWeight = 85F;
            _colConnRemote.HeaderText = "Dia chi tu xa (Remote)";
            _colConnRemote.MinimumWidth = 6;
            _colConnRemote.Name = "_colConnRemote";
            _colConnRemote.ReadOnly = true;
            // 
            // _colConnState
            // 
            _colConnState.FillWeight = 50F;
            _colConnState.HeaderText = "Trang thai (State)";
            _colConnState.MinimumWidth = 6;
            _colConnState.Name = "_colConnState";
            _colConnState.ReadOnly = true;
            // 
            // _pnlConnTop
            // 
            _pnlConnTop.Controls.Add(_btnRefreshConns);
            _pnlConnTop.Controls.Add(_chkAutoRefreshConns);
            _pnlConnTop.Controls.Add(_lblFilterConn);
            _pnlConnTop.Controls.Add(_txtFilterConn);
            _pnlConnTop.Controls.Add(_btnExportConns);
            _pnlConnTop.Controls.Add(_lblTotalConnections);
            _pnlConnTop.Dock = DockStyle.Top;
            _pnlConnTop.Location = new Point(0, 0);
            _pnlConnTop.Name = "_pnlConnTop";
            _pnlConnTop.Padding = new Padding(10);
            _pnlConnTop.Size = new Size(1192, 45);
            _pnlConnTop.TabIndex = 1;
            // 
            // _btnRefreshConns
            // 
            _btnRefreshConns.Location = new Point(10, 8);
            _btnRefreshConns.Name = "_btnRefreshConns";
            _btnRefreshConns.Size = new Size(90, 31);
            _btnRefreshConns.TabIndex = 0;
            _btnRefreshConns.Text = "Lam moi";
            _btnRefreshConns.UseVisualStyleBackColor = true;
            _btnRefreshConns.Click += BtnRefreshConns_Click;
            // 
            // _chkAutoRefreshConns
            // 
            _chkAutoRefreshConns.AutoSize = true;
            _chkAutoRefreshConns.Checked = true;
            _chkAutoRefreshConns.CheckState = CheckState.Checked;
            _chkAutoRefreshConns.Location = new Point(110, 10);
            _chkAutoRefreshConns.Name = "_chkAutoRefreshConns";
            _chkAutoRefreshConns.Size = new Size(119, 25);
            _chkAutoRefreshConns.TabIndex = 1;
            _chkAutoRefreshConns.Text = "Tu dong (3s)";
            _chkAutoRefreshConns.UseVisualStyleBackColor = true;
            // 
            // _lblFilterConn
            // 
            _lblFilterConn.AutoSize = true;
            _lblFilterConn.Location = new Point(235, 13);
            _lblFilterConn.Name = "_lblFilterConn";
            _lblFilterConn.Size = new Size(37, 21);
            _lblFilterConn.TabIndex = 2;
            _lblFilterConn.Text = "Loc:";
            // 
            // _txtFilterConn
            // 
            _txtFilterConn.Location = new Point(278, 7);
            _txtFilterConn.Name = "_txtFilterConn";
            _txtFilterConn.Size = new Size(180, 29);
            _txtFilterConn.TabIndex = 3;
            _txtFilterConn.TextChanged += TxtFilterConn_TextChanged;
            // 
            // _btnExportConns
            // 
            _btnExportConns.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnExportConns.Location = new Point(1074, 8);
            _btnExportConns.Name = "_btnExportConns";
            _btnExportConns.Size = new Size(110, 28);
            _btnExportConns.TabIndex = 4;
            _btnExportConns.Text = "Xuat file CSV";
            _btnExportConns.UseVisualStyleBackColor = true;
            _btnExportConns.Click += BtnExportConns_Click;
            // 
            // _lblTotalConnections
            // 
            _lblTotalConnections.AutoSize = true;
            _lblTotalConnections.Location = new Point(464, 10);
            _lblTotalConnections.Name = "_lblTotalConnections";
            _lblTotalConnections.Size = new Size(130, 21);
            _lblTotalConnections.TabIndex = 5;
            _lblTotalConnections.Text = "Tong so ket noi: 0";
            // 
            // _tabPortScanner
            // 
            _tabPortScanner.BackColor = Color.White;
            _tabPortScanner.Controls.Add(_dgvPortResults);
            _tabPortScanner.Controls.Add(_pnlScanTop);
            _tabPortScanner.Location = new Point(4, 36);
            _tabPortScanner.Name = "_tabPortScanner";
            _tabPortScanner.Size = new Size(1192, 697);
            _tabPortScanner.TabIndex = 3;
            _tabPortScanner.Text = "Quet Port (Port Scanner)";
            // 
            // _dgvPortResults
            // 
            _dgvPortResults.AllowUserToAddRows = false;
            _dgvPortResults.AllowUserToDeleteRows = false;
            _dgvPortResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvPortResults.BackgroundColor = Color.White;
            _dgvPortResults.BorderStyle = BorderStyle.None;
            _dgvPortResults.ColumnHeadersHeight = 29;
            _dgvPortResults.Columns.AddRange(new DataGridViewColumn[] { _colScanPort, _colScanService, _colScanStatus, _colScanLatency });
            _dgvPortResults.Dock = DockStyle.Fill;
            _dgvPortResults.Location = new Point(0, 85);
            _dgvPortResults.Name = "_dgvPortResults";
            _dgvPortResults.ReadOnly = true;
            _dgvPortResults.RowHeadersVisible = false;
            _dgvPortResults.RowHeadersWidth = 51;
            _dgvPortResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvPortResults.Size = new Size(1192, 612);
            _dgvPortResults.TabIndex = 0;
            // 
            // _colScanPort
            // 
            _colScanPort.FillWeight = 40F;
            _colScanPort.HeaderText = "Port";
            _colScanPort.MinimumWidth = 6;
            _colScanPort.Name = "_colScanPort";
            _colScanPort.ReadOnly = true;
            // 
            // _colScanService
            // 
            _colScanService.FillWeight = 80F;
            _colScanService.HeaderText = "Dich vu pho bien";
            _colScanService.MinimumWidth = 6;
            _colScanService.Name = "_colScanService";
            _colScanService.ReadOnly = true;
            // 
            // _colScanStatus
            // 
            _colScanStatus.FillWeight = 50F;
            _colScanStatus.HeaderText = "Trang thai";
            _colScanStatus.MinimumWidth = 6;
            _colScanStatus.Name = "_colScanStatus";
            _colScanStatus.ReadOnly = true;
            // 
            // _colScanLatency
            // 
            _colScanLatency.FillWeight = 50F;
            _colScanLatency.HeaderText = "Do tre ket noi (ms)";
            _colScanLatency.MinimumWidth = 6;
            _colScanLatency.Name = "_colScanLatency";
            _colScanLatency.ReadOnly = true;
            // 
            // _pnlScanTop
            // 
            _pnlScanTop.Controls.Add(_lblScanTarget);
            _pnlScanTop.Controls.Add(_txtScanTarget);
            _pnlScanTop.Controls.Add(_lblStartPort);
            _pnlScanTop.Controls.Add(_numStartPort);
            _pnlScanTop.Controls.Add(_lblEndPort);
            _pnlScanTop.Controls.Add(_numEndPort);
            _pnlScanTop.Controls.Add(_lblTimeout);
            _pnlScanTop.Controls.Add(_numTimeout);
            _pnlScanTop.Controls.Add(_btnStartScan);
            _pnlScanTop.Controls.Add(_btnStopScan);
            _pnlScanTop.Controls.Add(_btnExportPortResults);
            _pnlScanTop.Controls.Add(_pbScanProgress);
            _pnlScanTop.Controls.Add(_lblScanStatus);
            _pnlScanTop.Dock = DockStyle.Top;
            _pnlScanTop.Location = new Point(0, 0);
            _pnlScanTop.Name = "_pnlScanTop";
            _pnlScanTop.Padding = new Padding(10);
            _pnlScanTop.Size = new Size(1192, 85);
            _pnlScanTop.TabIndex = 1;
            // 
            // _lblScanTarget
            // 
            _lblScanTarget.AutoSize = true;
            _lblScanTarget.Location = new Point(10, 15);
            _lblScanTarget.Name = "_lblScanTarget";
            _lblScanTarget.Size = new Size(135, 21);
            _lblScanTarget.TabIndex = 0;
            _lblScanTarget.Text = "Host / IP can quet:";
            // 
            // _txtScanTarget
            // 
            _txtScanTarget.Location = new Point(151, 12);
            _txtScanTarget.Name = "_txtScanTarget";
            _txtScanTarget.Size = new Size(119, 29);
            _txtScanTarget.TabIndex = 1;
            _txtScanTarget.Text = "127.0.0.1";
            // 
            // _lblStartPort
            // 
            _lblStartPort.AutoSize = true;
            _lblStartPort.Location = new Point(276, 17);
            _lblStartPort.Name = "_lblStartPort";
            _lblStartPort.Size = new Size(62, 21);
            _lblStartPort.TabIndex = 2;
            _lblStartPort.Text = "Tu Port:";
            // 
            // _numStartPort
            // 
            _numStartPort.Location = new Point(348, 12);
            _numStartPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            _numStartPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _numStartPort.Name = "_numStartPort";
            _numStartPort.Size = new Size(66, 29);
            _numStartPort.TabIndex = 3;
            _numStartPort.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // _lblEndPort
            // 
            _lblEndPort.AutoSize = true;
            _lblEndPort.Location = new Point(420, 15);
            _lblEndPort.Name = "_lblEndPort";
            _lblEndPort.Size = new Size(73, 21);
            _lblEndPort.TabIndex = 4;
            _lblEndPort.Text = "Den Port:";
            // 
            // _numEndPort
            // 
            _numEndPort.Location = new Point(499, 12);
            _numEndPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            _numEndPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _numEndPort.Name = "_numEndPort";
            _numEndPort.Size = new Size(77, 29);
            _numEndPort.TabIndex = 5;
            _numEndPort.Value = new decimal(new int[] { 1024, 0, 0, 0 });
            // 
            // _lblTimeout
            // 
            _lblTimeout.AutoSize = true;
            _lblTimeout.Location = new Point(586, 15);
            _lblTimeout.Name = "_lblTimeout";
            _lblTimeout.Size = new Size(105, 21);
            _lblTimeout.TabIndex = 11;
            _lblTimeout.Text = "Timeout (ms):";
            // 
            // _numTimeout
            // 
            _numTimeout.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            _numTimeout.Location = new Point(697, 12);
            _numTimeout.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            _numTimeout.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            _numTimeout.Name = "_numTimeout";
            _numTimeout.Size = new Size(80, 29);
            _numTimeout.TabIndex = 12;
            _numTimeout.Value = new decimal(new int[] { 1500, 0, 0, 0 });
            // 
            // _btnStartScan
            // 
            _btnStartScan.Location = new Point(863, 8);
            _btnStartScan.Name = "_btnStartScan";
            _btnStartScan.Size = new Size(105, 29);
            _btnStartScan.TabIndex = 6;
            _btnStartScan.Text = "Bat dau quet";
            _btnStartScan.UseVisualStyleBackColor = true;
            _btnStartScan.Click += BtnStartScan_Click;
            // 
            // _btnStopScan
            // 
            _btnStopScan.Enabled = false;
            _btnStopScan.Location = new Point(974, 8);
            _btnStopScan.Name = "_btnStopScan";
            _btnStopScan.Size = new Size(114, 30);
            _btnStopScan.TabIndex = 7;
            _btnStopScan.Text = "Dung quet";
            _btnStopScan.UseVisualStyleBackColor = true;
            _btnStopScan.Click += BtnStopScan_Click;
            // 
            // _btnExportPortResults
            // 
            _btnExportPortResults.Location = new Point(1094, 8);
            _btnExportPortResults.Name = "_btnExportPortResults";
            _btnExportPortResults.Size = new Size(90, 28);
            _btnExportPortResults.TabIndex = 8;
            _btnExportPortResults.Text = "Xuat CSV";
            _btnExportPortResults.UseVisualStyleBackColor = true;
            _btnExportPortResults.Click += BtnExportPortResults_Click;
            // 
            // _pbScanProgress
            // 
            _pbScanProgress.Location = new Point(3, 47);
            _pbScanProgress.Name = "_pbScanProgress";
            _pbScanProgress.Size = new Size(654, 29);
            _pbScanProgress.TabIndex = 9;
            // 
            // _lblScanStatus
            // 
            _lblScanStatus.AutoSize = true;
            _lblScanStatus.Location = new Point(663, 54);
            _lblScanStatus.Name = "_lblScanStatus";
            _lblScanStatus.Size = new Size(108, 21);
            _lblScanStatus.TabIndex = 10;
            _lblScanStatus.Text = "San sang quet";
            // 
            // _monitorTimer
            // 
            _monitorTimer.Interval = 1000;
            _monitorTimer.Tick += MonitorTimer_Tick;
            // 
            // _refreshTimer
            // 
            _refreshTimer.Interval = 3000;
            _refreshTimer.Tick += RefreshTimer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1200, 737);
            Controls.Add(_tabControl);
            Font = new Font("Segoe UI", 9.5F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1026, 784);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Network Monitor Tool";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            _tabControl.ResumeLayout(false);
            _tabDashboard.ResumeLayout(false);
            _splitDashboard.Panel1.ResumeLayout(false);
            _splitDashboard.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_splitDashboard).EndInit();
            _splitDashboard.ResumeLayout(false);
            _grpAdapterInfo.ResumeLayout(false);
            _tblAdapterInfo.ResumeLayout(false);
            _grpBandwidthChart.ResumeLayout(false);
            _tblStatsCards.ResumeLayout(false);
            _cardDown.ResumeLayout(false);
            _cardUp.ResumeLayout(false);
            _cardTotal.ResumeLayout(false);
            _cardPing.ResumeLayout(false);
            _pnlDashboardTop.ResumeLayout(false);
            _pnlDashboardTop.PerformLayout();
            _tabStatistics.ResumeLayout(false);
            _splitStats.Panel1.ResumeLayout(false);
            _splitStats.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_splitStats).EndInit();
            _splitStats.ResumeLayout(false);
            _grpSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_dgvSummary).EndInit();
            _tblCharts.ResumeLayout(false);
            _grpBandwidthHistory.ResumeLayout(false);
            _grpPingHistory.ResumeLayout(false);
            _pnlStatsTop.ResumeLayout(false);
            _pnlStatsTop.PerformLayout();
            _tabConnections.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_dgvConnections).EndInit();
            _pnlConnTop.ResumeLayout(false);
            _pnlConnTop.PerformLayout();
            _tabPortScanner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_dgvPortResults).EndInit();
            _pnlScanTop.ResumeLayout(false);
            _pnlScanTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_numStartPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numEndPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numTimeout).EndInit();
            ResumeLayout(false);
        }
    }
}

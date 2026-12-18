namespace NetworkMonitor;

partial class ServerForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        _tabs = new TabControl();
        _overviewTab = new TabPage();
        _summaryLayout = new TableLayoutPanel();
        _serverSummary = new GroupBox();
        _serverMetrics = new TableLayoutPanel();
        _appCountCaption = new Label();
        _appCount = new Label();
        _serverConnectionCountCaption = new Label();
        _serverConnectionCount = new Label();
        _serverDownloadCaption = new Label();
        _serverDownload = new Label();
        _serverUploadCaption = new Label();
        _serverUpload = new Label();
        _localOverview = new Label();
        _wifiSummary = new GroupBox();
        _wifiMetrics = new TableLayoutPanel();
        _wifiStateValueCaption = new Label();
        _wifiStateValue = new Label();
        _hotspotCountCaption = new Label();
        _hotspotCount = new Label();
        _hotspotDownloadCaption = new Label();
        _hotspotDownload = new Label();
        _hotspotUploadCaption = new Label();
        _hotspotUpload = new Label();
        _hotspotOverview = new Label();
        _deviceList = new Panel();
        _deviceTitle = new Label();
        _overviewSearchLabel = new Label();
        _overviewFilter = new TextBox();
        _overviewMode = new ComboBox();
        _clearOverview = new Button();
        _overviewCount = new Label();
        _overviewGrid_name = new DataGridViewTextBoxColumn();
        _overviewGrid_ip = new DataGridViewTextBoxColumn();
        _overviewGrid_mode = new DataGridViewTextBoxColumn();
        _overviewGrid_verified = new DataGridViewTextBoxColumn();
        _overviewGrid_down = new DataGridViewTextBoxColumn();
        _overviewGrid_up = new DataGridViewTextBoxColumn();
        _overviewGrid_since = new DataGridViewTextBoxColumn();
        _overviewGrid_adapter = new DataGridViewTextBoxColumn();
        _overviewGrid = new DataGridView();
        _overviewNote = new Label();
        _refreshOverview = new Button();
        _openClients = new Button();
        _openWifi = new Button();
        _exportOverview = new Button();
        _clientTab = new TabPage();
        _networkSettings = new GroupBox();
        _bindLabel = new Label();
        _bind = new ComboBox();
        _reloadIps = new Button();
        _portLabel = new Label();
        _port = new NumericUpDown();
        _allowedLabel = new Label();
        _allowed = new TextBox();
        _start = new Button();
        _autoStart = new CheckBox();
        _clientSplit = new SplitContainer();
        _devicesGroup = new GroupBox();
        _deviceSearchLabel = new Label();
        _deviceFilter = new TextBox();
        _clearDevice = new Button();
        _deviceCount = new Label();
        _exportAllConnections = new Button();
        _disconnect = new Button();
        _devicesGrid_machine = new DataGridViewTextBoxColumn();
        _devicesGrid_user = new DataGridViewTextBoxColumn();
        _devicesGrid_ip = new DataGridViewTextBoxColumn();
        _devicesGrid_adapter = new DataGridViewTextBoxColumn();
        _devicesGrid_download = new DataGridViewTextBoxColumn();
        _devicesGrid_upload = new DataGridViewTextBoxColumn();
        _devicesGrid_connections = new DataGridViewTextBoxColumn();
        _devicesGrid_ping = new DataGridViewTextBoxColumn();
        _devicesGrid_seen = new DataGridViewTextBoxColumn();
        _devicesGrid = new DataGridView();
        _lblSelectedInfo = new Label();
        _clientDetails = new TabControl();
        _connectionTab = new TabPage();
        _connectionSearchLabel = new Label();
        _connectionFilter = new TextBox();
        _connectionProtocol = new ComboBox();
        _connectionState = new ComboBox();
        _clearConnection = new Button();
        _exportConnections = new Button();
        _connectionsGrid_process = new DataGridViewTextBoxColumn();
        _connectionsGrid_pid = new DataGridViewTextBoxColumn();
        _connectionsGrid_protocol = new DataGridViewTextBoxColumn();
        _connectionsGrid_local = new DataGridViewTextBoxColumn();
        _connectionsGrid_remote = new DataGridViewTextBoxColumn();
        _connectionsGrid_state = new DataGridViewTextBoxColumn();
        _connectionsGrid = new DataGridView();
        _connectionCount = new Label();
        _networkTab = new TabPage();
        _detailSplit = new SplitContainer();
        _networkGrid_metric = new DataGridViewTextBoxColumn();
        _networkGrid_value = new DataGridViewTextBoxColumn();
        _networkGrid = new DataGridView();
        _chartGroup = new GroupBox();
        _plot = new ScottPlot.WinForms.FormsPlot();
        _hotspotTab = new TabPage();
        _wifiConfig = new GroupBox();
        _wifiStatus = new Label();
        _refreshWifi = new Button();
        _toggleWifi = new Button();
        _ssidLabel = new Label();
        _ssid = new TextBox();
        _passLabel = new Label();
        _password = new TextBox();
        _saveWifi = new Button();
        _wifiGuide = new Label();
        _wifiDevices = new GroupBox();
        _wifiSearchLabel = new Label();
        _wifiFilter = new TextBox();
        _wifiMode = new ComboBox();
        _clearWifi = new Button();
        _wifiCount = new Label();
        _wifiGrid_name = new DataGridViewTextBoxColumn();
        _wifiGrid_ip = new DataGridViewTextBoxColumn();
        _wifiGrid_mac = new DataGridViewTextBoxColumn();
        _wifiGrid_status = new DataGridViewTextBoxColumn();
        _wifiGrid_first = new DataGridViewTextBoxColumn();
        _wifiGrid_last = new DataGridViewTextBoxColumn();
        _wifiGrid_duration = new DataGridViewTextBoxColumn();
        _wifiGrid_client = new DataGridViewTextBoxColumn();
        _wifiGrid_down = new DataGridViewTextBoxColumn();
        _wifiGrid_up = new DataGridViewTextBoxColumn();
        _wifiGrid = new DataGridView();
        _wifiNotice = new Label();
        _wifiTraffic = new Label();
        _wifiTotals = new Button();
        _statsTab = new TabPage();
        _statsHeading = new Label();
        _statsClient = new ComboBox();
        _lblStatsClient = new Label();
        _statsSplit = new SplitContainer();
        _statsGroup = new GroupBox();
        _statsGrid_metric = new DataGridViewTextBoxColumn();
        _statsGrid_value = new DataGridViewTextBoxColumn();
        _statsGrid = new DataGridView();
        _chartSplit = new SplitContainer();
        _bandwidthHistory = new GroupBox();
        _statsBandwidthPlot = new ScottPlot.WinForms.FormsPlot();
        _pingHistory = new GroupBox();
        _statsPingPlot = new ScottPlot.WinForms.FormsPlot();
        _activityTab = new TabPage();
        _activityTabs = new TabControl();
        _processPage = new TabPage();
        _processLabel = new Label();
        _processSearch = new TextBox();
        _processMode = new ComboBox();
        _processClear = new Button();
        _showSockets = new Button();
        _processExport = new Button();
        _processGrid_device = new DataGridViewTextBoxColumn();
        _processGrid_name = new DataGridViewTextBoxColumn();
        _processGrid_pid = new DataGridViewTextBoxColumn();
        _processGrid_tcp = new DataGridViewTextBoxColumn();
        _processGrid_udp = new DataGridViewTextBoxColumn();
        _processGrid_listen = new DataGridViewTextBoxColumn();
        _processGrid_status = new DataGridViewTextBoxColumn();
        _processGrid = new DataGridView();
        _processSummary = new Label();
        _socketPage = new TabPage();
        _socketLabel = new Label();
        _socketSearch = new TextBox();
        _socketMode = new ComboBox();
        _socketState = new ComboBox();
        _socketClear = new Button();
        _socketExport = new Button();
        _socketGrid_device = new DataGridViewTextBoxColumn();
        _socketGrid_name = new DataGridViewTextBoxColumn();
        _socketGrid_pid = new DataGridViewTextBoxColumn();
        _socketGrid_protocol = new DataGridViewTextBoxColumn();
        _socketGrid_local = new DataGridViewTextBoxColumn();
        _socketGrid_remote = new DataGridViewTextBoxColumn();
        _socketGrid_state = new DataGridViewTextBoxColumn();
        _socketGrid = new DataGridView();
        _socketSummary = new Label();
        _scanGrid_process = new DataGridViewTextBoxColumn();
        _scanGrid_pid = new DataGridViewTextBoxColumn();
        _scanGrid_address = new DataGridViewTextBoxColumn();
        _scanTab = new TabPage();
        _scanOptions = new GroupBox();
        _targetHeading = new Label();
        _cmbScanDevice = new ComboBox();
        _reloadScan = new Button();
        _from = new Label();
        _numStartPort = new NumericUpDown();
        _to = new Label();
        _numEndPort = new NumericUpDown();
        _timeout = new Label();
        _numTimeout = new NumericUpDown();
        _btnStartScan = new Button();
        _btnStopScan = new Button();
        _lblScanTarget = new Label();
        _scanResults = new GroupBox();
        _scanSearchLabel = new Label();
        _txtScanFilter = new TextBox();
        _cmbScanStatus = new ComboBox();
        _clearScan = new Button();
        _scanCount = new Label();
        _exportScan = new Button();
        _exportAllScan = new Button();
        _scanGrid_target = new DataGridViewTextBoxColumn();
        _scanGrid_port = new DataGridViewTextBoxColumn();
        _scanGrid_service = new DataGridViewTextBoxColumn();
        _scanGrid_status = new DataGridViewTextBoxColumn();
        _scanGrid_latency = new DataGridViewTextBoxColumn();
        _scanGrid = new DataGridView();
        _scanProgress = new ProgressBar();
        _lblScanStatus = new Label();
        _securityTab = new TabPage();
        _pairing = new GroupBox();
        _pinHeading = new Label();
        _serverPin = new TextBox();
        _copyPin = new Button();
        _peerLabel = new Label();
        _peerName = new TextBox();
        _invite = new Button();
        _showPins = new CheckBox();
        _peerPinLabel = new Label();
        _peerPin = new TextBox();
        _approve = new Button();
        _securityStatus = new Label();
        _securityEndpoint = new Label();
        _securitySplit = new SplitContainer();
        _trustedGroup = new GroupBox();
        _trustSearchLabel = new Label();
        _trustFilter = new TextBox();
        _trustMode = new ComboBox();
        _clearTrust = new Button();
        _trustGrid_label = new DataGridViewTextBoxColumn();
        _trustGrid_status = new DataGridViewTextBoxColumn();
        _trustGrid_approved = new DataGridViewTextBoxColumn();
        _trustGrid_pin = new DataGridViewTextBoxColumn();
        _trustGrid = new DataGridView();
        _trustCount = new Label();
        _revoke = new Button();
        _auditGroup = new GroupBox();
        _auditSearchLabel = new Label();
        _auditFilter = new TextBox();
        _auditMode = new ComboBox();
        _clearAudit = new Button();
        _audit = new ListBox();
        _auditCount = new Label();
        _lblServerStatus = new Label();
        _tabs.SuspendLayout();
        _overviewTab.SuspendLayout();
        _summaryLayout.SuspendLayout();
        _serverSummary.SuspendLayout();
        _serverMetrics.SuspendLayout();
        _wifiSummary.SuspendLayout();
        _wifiMetrics.SuspendLayout();
        _deviceList.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_overviewGrid).BeginInit();
        _clientTab.SuspendLayout();
        _networkSettings.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_port).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_clientSplit).BeginInit();
        _clientSplit.SuspendLayout();
        _clientSplit.Panel1.SuspendLayout();
        _clientSplit.Panel2.SuspendLayout();
        _devicesGroup.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_devicesGrid).BeginInit();
        _clientDetails.SuspendLayout();
        _connectionTab.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_connectionsGrid).BeginInit();
        _networkTab.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_detailSplit).BeginInit();
        _detailSplit.SuspendLayout();
        _detailSplit.Panel1.SuspendLayout();
        _detailSplit.Panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_networkGrid).BeginInit();
        _chartGroup.SuspendLayout();
        _hotspotTab.SuspendLayout();
        _wifiConfig.SuspendLayout();
        _wifiDevices.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_wifiGrid).BeginInit();
        _statsTab.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_statsSplit).BeginInit();
        _statsSplit.SuspendLayout();
        _statsSplit.Panel1.SuspendLayout();
        _statsSplit.Panel2.SuspendLayout();
        _statsGroup.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_statsGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_chartSplit).BeginInit();
        _chartSplit.SuspendLayout();
        _chartSplit.Panel1.SuspendLayout();
        _chartSplit.Panel2.SuspendLayout();
        _bandwidthHistory.SuspendLayout();
        _pingHistory.SuspendLayout();
        _activityTab.SuspendLayout();
        _activityTabs.SuspendLayout();
        _processPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_processGrid).BeginInit();
        _socketPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_socketGrid).BeginInit();
        _scanTab.SuspendLayout();
        _scanOptions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numStartPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numEndPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numTimeout).BeginInit();
        _scanResults.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_scanGrid).BeginInit();
        _securityTab.SuspendLayout();
        _pairing.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_securitySplit).BeginInit();
        _securitySplit.SuspendLayout();
        _securitySplit.Panel1.SuspendLayout();
        _securitySplit.Panel2.SuspendLayout();
        _trustedGroup.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_trustGrid).BeginInit();
        _auditGroup.SuspendLayout();
        _cardHeading = new Label();
        _statsAdapter = new ComboBox();
        _wifiDetails = new Button();
        _pairToggle = new Button();
        _pairYes = new Button();
        _pairNo = new Button();
        SuspendLayout();
        //
        // _tabs
        //
        _tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _tabs.Location = new Point(10, 9);
        _tabs.Name = "_tabs";
        _tabs.Size = new Size(1040, 594);
        _tabs.TabIndex = 0;
        _tabs.SelectedIndex = 0;
        _tabs.Controls.Add(_overviewTab);
        _tabs.Controls.Add(_clientTab);
        _tabs.Controls.Add(_hotspotTab);
        _tabs.Controls.Add(_statsTab);
        _tabs.Controls.Add(_activityTab);
        _tabs.Controls.Add(_securityTab);
        //
        // _overviewTab
        //
        _overviewTab.Location = new Point(4, 24);
        _overviewTab.Name = "_overviewTab";
        _overviewTab.Size = new Size(1032, 566);
        _overviewTab.TabIndex = 0;
        _overviewTab.Text = "Tổng quan";
        _overviewTab.UseVisualStyleBackColor = true;
        _overviewTab.Controls.Add(_summaryLayout);
        _overviewTab.Controls.Add(_deviceList);
        _overviewTab.Controls.Add(_overviewNote);
        //
        // _summaryLayout
        //
        _summaryLayout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _summaryLayout.ColumnCount = 2;
        _summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _summaryLayout.Location = new Point(10, 9);
        _summaryLayout.Name = "_summaryLayout";
        _summaryLayout.RowCount = 1;
        _summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _summaryLayout.Size = new Size(1012, 164);
        _summaryLayout.TabIndex = 0;
        _summaryLayout.Controls.Add(_serverSummary, 0, 0);
        _summaryLayout.Controls.Add(_wifiSummary, 1, 0);
        //
        // _serverSummary
        //
        _serverSummary.Dock = DockStyle.Fill;
        _serverSummary.Location = new Point(0, 0);
        _serverSummary.Margin = new Padding(0, 0, 5, 0);
        _serverSummary.Name = "_serverSummary";
        _serverSummary.Padding = new Padding(8, 3, 8, 4);
        _serverSummary.Size = new Size(501, 164);
        _serverSummary.TabIndex = 0;
        _serverSummary.TabStop = false;
        _serverSummary.Text = "Máy chủ và Client";
        _serverSummary.Controls.Add(_serverMetrics);
        //
        // _serverMetrics
        //
        _serverMetrics.ColumnCount = 2;
        _serverMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _serverMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _serverMetrics.Dock = DockStyle.Fill;
        _serverMetrics.Location = new Point(8, 19);
        _serverMetrics.Name = "_serverMetrics";
        _serverMetrics.RowCount = 5;
        _serverMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 16F));
        _serverMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
        _serverMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 16F));
        _serverMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
        _serverMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        _serverMetrics.Size = new Size(485, 141);
        _serverMetrics.TabIndex = 0;
        _serverMetrics.Controls.Add(_appCountCaption, 0, 0);
        _serverMetrics.Controls.Add(_appCount, 0, 1);
        _serverMetrics.Controls.Add(_serverConnectionCountCaption, 1, 0);
        _serverMetrics.Controls.Add(_serverConnectionCount, 1, 1);
        _serverMetrics.Controls.Add(_serverDownloadCaption, 0, 2);
        _serverMetrics.Controls.Add(_serverDownload, 0, 3);
        _serverMetrics.Controls.Add(_serverUploadCaption, 1, 2);
        _serverMetrics.Controls.Add(_serverUpload, 1, 3);
        _serverMetrics.Controls.Add(_localOverview, 0, 4);
        _serverMetrics.SetColumnSpan(_localOverview, 2);
        //
        // _appCountCaption
        //
        _appCountCaption.AutoEllipsis = true;
        _appCountCaption.Dock = DockStyle.Fill;
        _appCountCaption.Location = new Point(3, 0);
        _appCountCaption.Name = "_appCountCaption";
        _appCountCaption.Size = new Size(236, 22);
        _appCountCaption.TabIndex = 0;
        _appCountCaption.Text = "Client trực tuyến";
        _appCountCaption.TextAlign = ContentAlignment.MiddleCenter;
        _appCountCaption.UseMnemonic = false;
        //
        // _appCount
        //
        _appCount.AutoEllipsis = true;
        _appCount.Dock = DockStyle.Fill;
        _appCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _appCount.ForeColor = Color.FromArgb(28, 61, 94);
        _appCount.Location = new Point(3, 22);
        _appCount.Name = "_appCount";
        _appCount.Size = new Size(236, 33);
        _appCount.TabIndex = 1;
        _appCount.Text = "0";
        _appCount.TextAlign = ContentAlignment.MiddleCenter;
        _appCount.UseMnemonic = false;
        //
        // _serverConnectionCountCaption
        //
        _serverConnectionCountCaption.AutoEllipsis = true;
        _serverConnectionCountCaption.Dock = DockStyle.Fill;
        _serverConnectionCountCaption.Location = new Point(245, 0);
        _serverConnectionCountCaption.Name = "_serverConnectionCountCaption";
        _serverConnectionCountCaption.Size = new Size(236, 22);
        _serverConnectionCountCaption.TabIndex = 2;
        _serverConnectionCountCaption.Text = "TCP/UDP của máy chủ";
        _serverConnectionCountCaption.TextAlign = ContentAlignment.MiddleCenter;
        _serverConnectionCountCaption.UseMnemonic = false;
        //
        // _serverConnectionCount
        //
        _serverConnectionCount.AutoEllipsis = true;
        _serverConnectionCount.Dock = DockStyle.Fill;
        _serverConnectionCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _serverConnectionCount.ForeColor = Color.FromArgb(64, 71, 82);
        _serverConnectionCount.Location = new Point(245, 22);
        _serverConnectionCount.Name = "_serverConnectionCount";
        _serverConnectionCount.Size = new Size(236, 33);
        _serverConnectionCount.TabIndex = 3;
        _serverConnectionCount.Text = "—";
        _serverConnectionCount.TextAlign = ContentAlignment.MiddleCenter;
        _serverConnectionCount.UseMnemonic = false;
        //
        // _serverDownloadCaption
        //
        _serverDownloadCaption.AutoEllipsis = true;
        _serverDownloadCaption.Dock = DockStyle.Fill;
        _serverDownloadCaption.Location = new Point(3, 55);
        _serverDownloadCaption.Name = "_serverDownloadCaption";
        _serverDownloadCaption.Size = new Size(236, 22);
        _serverDownloadCaption.TabIndex = 4;
        _serverDownloadCaption.Text = "Máy chủ tải xuống";
        _serverDownloadCaption.TextAlign = ContentAlignment.MiddleCenter;
        _serverDownloadCaption.UseMnemonic = false;
        //
        // _serverDownload
        //
        _serverDownload.AutoEllipsis = true;
        _serverDownload.Dock = DockStyle.Fill;
        _serverDownload.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _serverDownload.ForeColor = Color.FromArgb(0, 98, 173);
        _serverDownload.Location = new Point(3, 77);
        _serverDownload.Name = "_serverDownload";
        _serverDownload.Size = new Size(236, 33);
        _serverDownload.TabIndex = 5;
        _serverDownload.Text = "—";
        _serverDownload.TextAlign = ContentAlignment.MiddleCenter;
        _serverDownload.UseMnemonic = false;
        //
        // _serverUploadCaption
        //
        _serverUploadCaption.AutoEllipsis = true;
        _serverUploadCaption.Dock = DockStyle.Fill;
        _serverUploadCaption.Location = new Point(245, 55);
        _serverUploadCaption.Name = "_serverUploadCaption";
        _serverUploadCaption.Size = new Size(236, 22);
        _serverUploadCaption.TabIndex = 6;
        _serverUploadCaption.Text = "Máy chủ tải lên";
        _serverUploadCaption.TextAlign = ContentAlignment.MiddleCenter;
        _serverUploadCaption.UseMnemonic = false;
        //
        // _serverUpload
        //
        _serverUpload.AutoEllipsis = true;
        _serverUpload.Dock = DockStyle.Fill;
        _serverUpload.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _serverUpload.ForeColor = Color.FromArgb(16, 115, 60);
        _serverUpload.Location = new Point(245, 77);
        _serverUpload.Name = "_serverUpload";
        _serverUpload.Size = new Size(236, 33);
        _serverUpload.TabIndex = 7;
        _serverUpload.Text = "—";
        _serverUpload.TextAlign = ContentAlignment.MiddleCenter;
        _serverUpload.UseMnemonic = false;
        //
        // _localOverview
        //
        _localOverview.AutoEllipsis = true;
        _localOverview.Dock = DockStyle.Fill;
        _localOverview.Location = new Point(3, 110);
        _localOverview.Name = "_localOverview";
        _localOverview.Size = new Size(479, 31);
        _localOverview.TabIndex = 8;
        _localOverview.Text = "Đang đọc card mạng của máy chủ…";
        _localOverview.TextAlign = ContentAlignment.MiddleCenter;
        _localOverview.UseMnemonic = false;
        //
        // _wifiSummary
        //
        _wifiSummary.Dock = DockStyle.Fill;
        _wifiSummary.Location = new Point(511, 0);
        _wifiSummary.Margin = new Padding(5, 0, 0, 0);
        _wifiSummary.Name = "_wifiSummary";
        _wifiSummary.Padding = new Padding(8, 3, 8, 4);
        _wifiSummary.Size = new Size(501, 164);
        _wifiSummary.TabIndex = 1;
        _wifiSummary.TabStop = false;
        _wifiSummary.Text = "Hotspot của máy chủ";
        _wifiSummary.Controls.Add(_wifiMetrics);
        //
        // _wifiMetrics
        //
        _wifiMetrics.ColumnCount = 2;
        _wifiMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _wifiMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _wifiMetrics.Dock = DockStyle.Fill;
        _wifiMetrics.Location = new Point(8, 19);
        _wifiMetrics.Name = "_wifiMetrics";
        _wifiMetrics.RowCount = 5;
        _wifiMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 16F));
        _wifiMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
        _wifiMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 16F));
        _wifiMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
        _wifiMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        _wifiMetrics.Size = new Size(485, 141);
        _wifiMetrics.TabIndex = 0;
        _wifiMetrics.Controls.Add(_wifiStateValueCaption, 0, 0);
        _wifiMetrics.Controls.Add(_wifiStateValue, 0, 1);
        _wifiMetrics.Controls.Add(_hotspotCountCaption, 1, 0);
        _wifiMetrics.Controls.Add(_hotspotCount, 1, 1);
        _wifiMetrics.Controls.Add(_hotspotDownloadCaption, 0, 2);
        _wifiMetrics.Controls.Add(_hotspotDownload, 0, 3);
        _wifiMetrics.Controls.Add(_hotspotUploadCaption, 1, 2);
        _wifiMetrics.Controls.Add(_hotspotUpload, 1, 3);
        _wifiMetrics.Controls.Add(_hotspotOverview, 0, 4);
        _wifiMetrics.SetColumnSpan(_hotspotOverview, 2);
        //
        // _wifiStateValueCaption
        //
        _wifiStateValueCaption.AutoEllipsis = true;
        _wifiStateValueCaption.Dock = DockStyle.Fill;
        _wifiStateValueCaption.Location = new Point(3, 0);
        _wifiStateValueCaption.Name = "_wifiStateValueCaption";
        _wifiStateValueCaption.Size = new Size(236, 22);
        _wifiStateValueCaption.TabIndex = 0;
        _wifiStateValueCaption.Text = "Trạng thái";
        _wifiStateValueCaption.TextAlign = ContentAlignment.MiddleCenter;
        _wifiStateValueCaption.UseMnemonic = false;
        //
        // _wifiStateValue
        //
        _wifiStateValue.AutoEllipsis = true;
        _wifiStateValue.Dock = DockStyle.Fill;
        _wifiStateValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _wifiStateValue.ForeColor = Color.FromArgb(64, 71, 82);
        _wifiStateValue.Location = new Point(3, 22);
        _wifiStateValue.Name = "_wifiStateValue";
        _wifiStateValue.Size = new Size(236, 33);
        _wifiStateValue.TabIndex = 1;
        _wifiStateValue.Text = "Đang đọc…";
        _wifiStateValue.TextAlign = ContentAlignment.MiddleCenter;
        _wifiStateValue.UseMnemonic = false;
        //
        // _hotspotCountCaption
        //
        _hotspotCountCaption.AutoEllipsis = true;
        _hotspotCountCaption.Dock = DockStyle.Fill;
        _hotspotCountCaption.Location = new Point(245, 0);
        _hotspotCountCaption.Name = "_hotspotCountCaption";
        _hotspotCountCaption.Size = new Size(236, 22);
        _hotspotCountCaption.TabIndex = 2;
        _hotspotCountCaption.Text = "Thiết bị / giới hạn";
        _hotspotCountCaption.TextAlign = ContentAlignment.MiddleCenter;
        _hotspotCountCaption.UseMnemonic = false;
        //
        // _hotspotCount
        //
        _hotspotCount.AutoEllipsis = true;
        _hotspotCount.Dock = DockStyle.Fill;
        _hotspotCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _hotspotCount.ForeColor = Color.FromArgb(28, 61, 94);
        _hotspotCount.Location = new Point(245, 22);
        _hotspotCount.Name = "_hotspotCount";
        _hotspotCount.Size = new Size(236, 33);
        _hotspotCount.TabIndex = 3;
        _hotspotCount.Text = "—";
        _hotspotCount.TextAlign = ContentAlignment.MiddleCenter;
        _hotspotCount.UseMnemonic = false;
        //
        // _hotspotDownloadCaption
        //
        _hotspotDownloadCaption.AutoEllipsis = true;
        _hotspotDownloadCaption.Dock = DockStyle.Fill;
        _hotspotDownloadCaption.Location = new Point(3, 55);
        _hotspotDownloadCaption.Name = "_hotspotDownloadCaption";
        _hotspotDownloadCaption.Size = new Size(236, 22);
        _hotspotDownloadCaption.TabIndex = 4;
        _hotspotDownloadCaption.Text = "Tổng tải xuống của thiết bị";
        _hotspotDownloadCaption.TextAlign = ContentAlignment.MiddleCenter;
        _hotspotDownloadCaption.UseMnemonic = false;
        //
        // _hotspotDownload
        //
        _hotspotDownload.AutoEllipsis = true;
        _hotspotDownload.Dock = DockStyle.Fill;
        _hotspotDownload.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _hotspotDownload.ForeColor = Color.FromArgb(0, 98, 173);
        _hotspotDownload.Location = new Point(3, 77);
        _hotspotDownload.Name = "_hotspotDownload";
        _hotspotDownload.Size = new Size(236, 33);
        _hotspotDownload.TabIndex = 5;
        _hotspotDownload.Text = "—";
        _hotspotDownload.TextAlign = ContentAlignment.MiddleCenter;
        _hotspotDownload.UseMnemonic = false;
        //
        // _hotspotUploadCaption
        //
        _hotspotUploadCaption.AutoEllipsis = true;
        _hotspotUploadCaption.Dock = DockStyle.Fill;
        _hotspotUploadCaption.Location = new Point(245, 55);
        _hotspotUploadCaption.Name = "_hotspotUploadCaption";
        _hotspotUploadCaption.Size = new Size(236, 22);
        _hotspotUploadCaption.TabIndex = 6;
        _hotspotUploadCaption.Text = "Tổng tải lên của thiết bị";
        _hotspotUploadCaption.TextAlign = ContentAlignment.MiddleCenter;
        _hotspotUploadCaption.UseMnemonic = false;
        //
        // _hotspotUpload
        //
        _hotspotUpload.AutoEllipsis = true;
        _hotspotUpload.Dock = DockStyle.Fill;
        _hotspotUpload.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _hotspotUpload.ForeColor = Color.FromArgb(16, 115, 60);
        _hotspotUpload.Location = new Point(245, 77);
        _hotspotUpload.Name = "_hotspotUpload";
        _hotspotUpload.Size = new Size(236, 33);
        _hotspotUpload.TabIndex = 7;
        _hotspotUpload.Text = "—";
        _hotspotUpload.TextAlign = ContentAlignment.MiddleCenter;
        _hotspotUpload.UseMnemonic = false;
        //
        // _hotspotOverview
        //
        _hotspotOverview.AutoEllipsis = true;
        _hotspotOverview.Dock = DockStyle.Fill;
        _hotspotOverview.Location = new Point(3, 110);
        _hotspotOverview.Name = "_hotspotOverview";
        _hotspotOverview.Size = new Size(479, 31);
        _hotspotOverview.TabIndex = 8;
        _hotspotOverview.Text = "Đang đọc điểm phát Wi-Fi…";
        _hotspotOverview.TextAlign = ContentAlignment.MiddleCenter;
        _hotspotOverview.UseMnemonic = false;
        //
        // _deviceList
        //
        _deviceList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _deviceList.Location = new Point(10, 182);
        _deviceList.Name = "_deviceList";
        _deviceList.Size = new Size(1012, 333);
        _deviceList.TabIndex = 1;
        _deviceList.TabStop = false;
        _deviceList.Controls.Add(_deviceTitle);
        _deviceList.Controls.Add(_refreshOverview);
        _deviceList.Controls.Add(_openClients);
        _deviceList.Controls.Add(_openWifi);
        _deviceList.Controls.Add(_exportOverview);
        _deviceList.Controls.Add(_overviewSearchLabel);
        _deviceList.Controls.Add(_overviewFilter);
        _deviceList.Controls.Add(_overviewMode);
        _deviceList.Controls.Add(_clearOverview);
        _deviceList.Controls.Add(_overviewCount);
        _deviceList.Controls.Add(_overviewGrid);
        //
        // _deviceTitle
        //
        _deviceTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _deviceTitle.AutoEllipsis = true;
        _deviceTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        _deviceTitle.Location = new Point(0, 0);
        _deviceTitle.Name = "_deviceTitle";
        _deviceTitle.Size = new Size(457, 30);
        _deviceTitle.TabIndex = 0;
        _deviceTitle.Text = "Danh sách thiết bị đang kết nối";
        _deviceTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // _overviewSearchLabel
        //
        _overviewSearchLabel.Location = new Point(0, 41);
        _overviewSearchLabel.Name = "_overviewSearchLabel";
        _overviewSearchLabel.Size = new Size(32, 23);
        _overviewSearchLabel.TabIndex = 5;
        _overviewSearchLabel.AutoEllipsis = true;
        _overviewSearchLabel.Text = "Tìm";
        _overviewSearchLabel.TextAlign = ContentAlignment.MiddleLeft;
        _overviewSearchLabel.UseMnemonic = false;
        //
        // _overviewFilter
        //
        _overviewFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _overviewFilter.Location = new Point(36, 41);
        _overviewFilter.Name = "_overviewFilter";
        _overviewFilter.Size = new Size(522, 23);
        _overviewFilter.TabIndex = 6;
        _overviewFilter.MaxLength = 128;
        _overviewFilter.PlaceholderText = "Tìm tên thiết bị, IP, MAC hoặc loại kết nối";
        _overviewFilter.AccessibleName = "Tìm tên thiết bị, IP, MAC hoặc loại kết nối";
        //
        // _overviewMode
        //
        _overviewMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _overviewMode.Location = new Point(568, 41);
        _overviewMode.Name = "_overviewMode";
        _overviewMode.Size = new Size(165, 23);
        _overviewMode.TabIndex = 7;
        _overviewMode.DropDownStyle = ComboBoxStyle.DropDownList;
        _overviewMode.FormattingEnabled = true;
        //
        // _clearOverview
        //
        _clearOverview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clearOverview.Location = new Point(743, 38);
        _clearOverview.Name = "_clearOverview";
        _clearOverview.Size = new Size(80, 28);
        _clearOverview.TabIndex = 8;
        _clearOverview.Text = "Xóa lọc";
        _clearOverview.UseVisualStyleBackColor = true;
        //
        // _overviewCount
        //
        _overviewCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _overviewCount.Location = new Point(835, 41);
        _overviewCount.Name = "_overviewCount";
        _overviewCount.Size = new Size(167, 23);
        _overviewCount.TabIndex = 9;
        _overviewCount.AutoEllipsis = true;
        _overviewCount.Text = "0/0 thiết bị";
        _overviewCount.TextAlign = ContentAlignment.MiddleLeft;
        _overviewCount.UseMnemonic = false;
        //
        // _overviewGrid_name
        //
        _overviewGrid_name.Name = "_overviewGrid_name";
        _overviewGrid_name.HeaderText = "Thiết bị";
        _overviewGrid_name.FillWeight = 24F;
        _overviewGrid_name.MinimumWidth = 170;
        _overviewGrid_name.ReadOnly = true;
        _overviewGrid_name.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _overviewGrid_ip
        //
        _overviewGrid_ip.Name = "_overviewGrid_ip";
        _overviewGrid_ip.HeaderText = "IP kết nối";
        _overviewGrid_ip.FillWeight = 15F;
        _overviewGrid_ip.MinimumWidth = 97;
        _overviewGrid_ip.ReadOnly = true;
        _overviewGrid_ip.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _overviewGrid_mode
        //
        _overviewGrid_mode.Name = "_overviewGrid_mode";
        _overviewGrid_mode.HeaderText = "Kết nối";
        _overviewGrid_mode.FillWeight = 15F;
        _overviewGrid_mode.MinimumWidth = 85;
        _overviewGrid_mode.ReadOnly = true;
        _overviewGrid_mode.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _overviewGrid_verified
        //
        _overviewGrid_verified.Name = "_overviewGrid_verified";
        _overviewGrid_verified.HeaderText = "Xác thực";
        _overviewGrid_verified.FillWeight = 14F;
        _overviewGrid_verified.MinimumWidth = 90;
        _overviewGrid_verified.ReadOnly = true;
        _overviewGrid_verified.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _overviewGrid_down
        //
        _overviewGrid_down.Name = "_overviewGrid_down";
        _overviewGrid_down.HeaderText = "Tải xuống";
        _overviewGrid_down.DefaultCellStyle.ForeColor = Color.FromArgb(0, 98, 173);
        _overviewGrid_down.FillWeight = 13F;
        _overviewGrid_down.MinimumWidth = 72;
        _overviewGrid_down.ReadOnly = true;
        _overviewGrid_down.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _overviewGrid_up
        //
        _overviewGrid_up.Name = "_overviewGrid_up";
        _overviewGrid_up.HeaderText = "Tải lên";
        _overviewGrid_up.DefaultCellStyle.ForeColor = Color.FromArgb(16, 115, 60);
        _overviewGrid_up.FillWeight = 13F;
        _overviewGrid_up.MinimumWidth = 72;
        _overviewGrid_up.ReadOnly = true;
        _overviewGrid_up.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _overviewGrid_since
        //
        _overviewGrid_since.Name = "_overviewGrid_since";
        _overviewGrid_since.HeaderText = "Từ lúc";
        _overviewGrid_since.FillWeight = 10F;
        _overviewGrid_since.MinimumWidth = 68;
        _overviewGrid_since.ReadOnly = true;
        _overviewGrid_since.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _overviewGrid_adapter
        //
        _overviewGrid_adapter.Name = "_overviewGrid_adapter";
        _overviewGrid_adapter.HeaderText = "Card đo";
        _overviewGrid_adapter.FillWeight = 13F;
        _overviewGrid_adapter.MinimumWidth = 72;
        _overviewGrid_adapter.ReadOnly = true;
        _overviewGrid_adapter.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _overviewGrid
        //
        _overviewGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _overviewGrid.Location = new Point(0, 76);
        _overviewGrid.Name = "_overviewGrid";
        _overviewGrid.Size = new Size(1012, 257);
        _overviewGrid.TabIndex = 10;
        _overviewGrid.VirtualMode = true;
        _overviewGrid.AllowUserToAddRows = false;
        _overviewGrid.AllowUserToDeleteRows = false;
        _overviewGrid.AllowUserToResizeRows = false;
        _overviewGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _overviewGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _overviewGrid.MultiSelect = false;
        _overviewGrid.ReadOnly = true;
        _overviewGrid.RowHeadersVisible = false;
        _overviewGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _overviewGrid.Columns.AddRange(new DataGridViewColumn[] { _overviewGrid_name, _overviewGrid_ip, _overviewGrid_mode, _overviewGrid_verified, _overviewGrid_down, _overviewGrid_up, _overviewGrid_since, _overviewGrid_adapter });
        //
        // _overviewNote
        //
        _overviewNote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _overviewNote.Location = new Point(12, 520);
        _overviewNote.Name = "_overviewNote";
        _overviewNote.Size = new Size(1008, 35);
        _overviewNote.TabIndex = 2;
        _overviewNote.AutoEllipsis = true;
        _overviewNote.Text = "Mở Thống kê để xem máy chủ, Client hoặc điểm phát Wi-Fi.";
        _overviewNote.TextAlign = ContentAlignment.MiddleLeft;
        _overviewNote.UseMnemonic = false;
        //
        // _refreshOverview
        //
        _refreshOverview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _refreshOverview.Location = new Point(470, 1);
        _refreshOverview.Name = "_refreshOverview";
        _refreshOverview.Size = new Size(104, 28);
        _refreshOverview.TabIndex = 1;
        _refreshOverview.Text = "Làm mới";
        _refreshOverview.UseVisualStyleBackColor = true;
        //
        // _openClients
        //
        _openClients.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _openClients.Location = new Point(582, 1);
        _openClients.Name = "_openClients";
        _openClients.Size = new Size(124, 28);
        _openClients.TabIndex = 2;
        _openClients.Text = "Quản lý Client";
        _openClients.UseVisualStyleBackColor = true;
        //
        // _openWifi
        //
        _openWifi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _openWifi.Location = new Point(714, 1);
        _openWifi.Name = "_openWifi";
        _openWifi.Size = new Size(120, 28);
        _openWifi.TabIndex = 3;
        _openWifi.Text = "Xem Hotspot";
        _openWifi.UseVisualStyleBackColor = true;
        //
        // _exportOverview
        //
        _exportOverview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _exportOverview.Location = new Point(842, 1);
        _exportOverview.Name = "_exportOverview";
        _exportOverview.Size = new Size(170, 28);
        _exportOverview.TabIndex = 4;
        _exportOverview.Text = "Xuất CSV đang hiện";
        _exportOverview.UseVisualStyleBackColor = true;
        //
        // _clientTab
        //
        _clientTab.Location = new Point(4, 24);
        _clientTab.Name = "_clientTab";
        _clientTab.Size = new Size(1032, 566);
        _clientTab.TabIndex = 1;
        _clientTab.Text = "Client";
        _clientTab.UseVisualStyleBackColor = true;
        _clientTab.Controls.Add(_networkSettings);
        _clientTab.Controls.Add(_clientSplit);
        //
        // _networkSettings
        //
        _networkSettings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _networkSettings.Location = new Point(10, 9);
        _networkSettings.Name = "_networkSettings";
        _networkSettings.Size = new Size(1012, 74);
        _networkSettings.TabIndex = 0;
        _networkSettings.TabStop = false;
        _networkSettings.Text = "Cấu hình máy chủ";
        _networkSettings.Controls.Add(_bindLabel);
        _networkSettings.Controls.Add(_bind);
        _networkSettings.Controls.Add(_reloadIps);
        _networkSettings.Controls.Add(_portLabel);
        _networkSettings.Controls.Add(_port);
        _networkSettings.Controls.Add(_allowedLabel);
        _networkSettings.Controls.Add(_allowed);
        _networkSettings.Controls.Add(_start);
        _networkSettings.Controls.Add(_autoStart);
        //
        // _bindLabel
        //
        _bindLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _bindLabel.Location = new Point(12, 16);
        _bindLabel.Name = "_bindLabel";
        _bindLabel.Size = new Size(323, 23);
        _bindLabel.TabIndex = 0;
        _bindLabel.AutoEllipsis = true;
        _bindLabel.Text = "IP Server để nhập bên Client";
        _bindLabel.TextAlign = ContentAlignment.MiddleLeft;
        _bindLabel.UseMnemonic = false;
        //
        // _bind
        //
        _bind.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _bind.Location = new Point(12, 39);
        _bind.Name = "_bind";
        _bind.Size = new Size(323, 23);
        _bind.TabIndex = 1;
        _bind.DropDownStyle = ComboBoxStyle.DropDownList;
        _bind.FormattingEnabled = true;
        //
        // _reloadIps
        //
        _reloadIps.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _reloadIps.Location = new Point(344, 36);
        _reloadIps.Name = "_reloadIps";
        _reloadIps.Size = new Size(148, 28);
        _reloadIps.TabIndex = 2;
        _reloadIps.Text = "Làm mới card mạng";
        _reloadIps.UseVisualStyleBackColor = true;
        //
        // _portLabel
        //
        _portLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _portLabel.Location = new Point(506, 16);
        _portLabel.Name = "_portLabel";
        _portLabel.Size = new Size(87, 23);
        _portLabel.TabIndex = 3;
        _portLabel.AutoEllipsis = true;
        _portLabel.Text = "Cổng TCP";
        _portLabel.TextAlign = ContentAlignment.MiddleLeft;
        _portLabel.UseMnemonic = false;
        //
        // _port
        //
        _port.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _port.Location = new Point(506, 39);
        _port.Name = "_port";
        _port.Size = new Size(87, 23);
        _port.TabIndex = 4;
        _port.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _port.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
        _port.Value = new decimal(new int[] { 45888, 0, 0, 0 });
        //
        // _allowedLabel
        //
        _allowedLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _allowedLabel.Location = new Point(606, 16);
        _allowedLabel.Name = "_allowedLabel";
        _allowedLabel.Size = new Size(231, 23);
        _allowedLabel.TabIndex = 5;
        _allowedLabel.AutoEllipsis = true;
        _allowedLabel.Text = "IP Client hoặc mạng CIDR được phép";
        _allowedLabel.TextAlign = ContentAlignment.MiddleLeft;
        _allowedLabel.UseMnemonic = false;
        //
        // _allowed
        //
        _allowed.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _allowed.Location = new Point(606, 39);
        _allowed.Name = "_allowed";
        _allowed.Size = new Size(231, 23);
        _allowed.TabIndex = 6;
        _allowed.PlaceholderText = "IPv4 của Client hoặc mạng CIDR";
        //
        // _start
        //
        _start.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _start.Location = new Point(849, 36);
        _start.Name = "_start";
        _start.Size = new Size(151, 28);
        _start.TabIndex = 7;
        _start.Text = "Khởi động Server";
        _start.UseVisualStyleBackColor = true;
        //
        // _autoStart
        //
        _autoStart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _autoStart.Checked = true;
        _autoStart.CheckState = CheckState.Checked;
        _autoStart.Location = new Point(849, 14);
        _autoStart.Name = "_autoStart";
        _autoStart.Size = new Size(151, 21);
        _autoStart.TabIndex = 8;
        _autoStart.Text = "Tự bật khi mở";
        _autoStart.UseVisualStyleBackColor = true;
        //
        // _clientSplit
        //
        _clientSplit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _clientSplit.Orientation = Orientation.Horizontal;
        _clientSplit.Location = new Point(10, 92);
        _clientSplit.Name = "_clientSplit";
        _clientSplit.Size = new Size(1012, 463);
        _clientSplit.TabIndex = 1;
        _clientSplit.SplitterDistance = 193;
        _clientSplit.Panel1MinSize = 145;
        _clientSplit.Panel2MinSize = 145;
        _clientSplit.Panel1.Controls.Add(_devicesGroup);
        _clientSplit.Panel2.Controls.Add(_clientDetails);
        //
        // _devicesGroup
        //
        _devicesGroup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _devicesGroup.Location = new Point(0, 0);
        _devicesGroup.Name = "_devicesGroup";
        _devicesGroup.Size = new Size(1012, 193);
        _devicesGroup.TabIndex = 0;
        _devicesGroup.TabStop = false;
        _devicesGroup.Text = "Client đã xác thực";
        _devicesGroup.Controls.Add(_deviceSearchLabel);
        _devicesGroup.Controls.Add(_deviceFilter);
        _devicesGroup.Controls.Add(_clearDevice);
        _devicesGroup.Controls.Add(_deviceCount);
        _devicesGroup.Controls.Add(_exportAllConnections);
        _devicesGroup.Controls.Add(_disconnect);
        _devicesGroup.Controls.Add(_devicesGrid);
        _devicesGroup.Controls.Add(_lblSelectedInfo);
        //
        // _deviceSearchLabel
        //
        _deviceSearchLabel.Location = new Point(10, 21);
        _deviceSearchLabel.Name = "_deviceSearchLabel";
        _deviceSearchLabel.Size = new Size(32, 23);
        _deviceSearchLabel.TabIndex = 0;
        _deviceSearchLabel.AutoEllipsis = true;
        _deviceSearchLabel.Text = "Tìm";
        _deviceSearchLabel.TextAlign = ContentAlignment.MiddleLeft;
        _deviceSearchLabel.UseMnemonic = false;
        //
        // _deviceFilter
        //
        _deviceFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _deviceFilter.Location = new Point(46, 21);
        _deviceFilter.Name = "_deviceFilter";
        _deviceFilter.Size = new Size(399, 23);
        _deviceFilter.TabIndex = 1;
        _deviceFilter.MaxLength = 128;
        _deviceFilter.PlaceholderText = "Tìm tên, tài khoản, IP, MAC hoặc card mạng";
        _deviceFilter.AccessibleName = "Tìm tên, tài khoản, IP, MAC hoặc card mạng";
        //
        // _clearDevice
        //
        _clearDevice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clearDevice.Location = new Point(455, 18);
        _clearDevice.Name = "_clearDevice";
        _clearDevice.Size = new Size(80, 28);
        _clearDevice.TabIndex = 2;
        _clearDevice.Text = "Xóa lọc";
        _clearDevice.UseVisualStyleBackColor = true;
        //
        // _deviceCount
        //
        _deviceCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _deviceCount.Location = new Point(546, 21);
        _deviceCount.Name = "_deviceCount";
        _deviceCount.Size = new Size(100, 23);
        _deviceCount.TabIndex = 3;
        _deviceCount.AutoEllipsis = true;
        _deviceCount.Text = "0/0 Client";
        _deviceCount.TextAlign = ContentAlignment.MiddleLeft;
        _deviceCount.UseMnemonic = false;
        //
        // _exportAllConnections
        //
        _exportAllConnections.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _exportAllConnections.Location = new Point(652, 18);
        _exportAllConnections.Name = "_exportAllConnections";
        _exportAllConnections.Size = new Size(188, 28);
        _exportAllConnections.TabIndex = 4;
        _exportAllConnections.Text = "CSV kết nối mọi Client";
        _exportAllConnections.UseVisualStyleBackColor = true;
        //
        // _disconnect
        //
        _disconnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _disconnect.Location = new Point(858, 18);
        _disconnect.Name = "_disconnect";
        _disconnect.Size = new Size(144, 28);
        _disconnect.TabIndex = 5;
        _disconnect.Text = "Ngắt phiên Client";
        _disconnect.UseVisualStyleBackColor = true;
        //
        // _devicesGrid_machine
        //
        _devicesGrid_machine.Name = "_devicesGrid_machine";
        _devicesGrid_machine.HeaderText = "Thiết bị";
        _devicesGrid_machine.FillWeight = 24F;
        _devicesGrid_machine.MinimumWidth = 170;
        _devicesGrid_machine.ReadOnly = true;
        _devicesGrid_machine.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _devicesGrid_user
        //
        _devicesGrid_user.Name = "_devicesGrid_user";
        _devicesGrid_user.HeaderText = "Tài khoản";
        _devicesGrid_user.FillWeight = 12F;
        _devicesGrid_user.MinimumWidth = 74;
        _devicesGrid_user.ReadOnly = true;
        _devicesGrid_user.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _devicesGrid_ip
        //
        _devicesGrid_ip.Name = "_devicesGrid_ip";
        _devicesGrid_ip.HeaderText = "IP phiên";
        _devicesGrid_ip.FillWeight = 13F;
        _devicesGrid_ip.MinimumWidth = 99;
        _devicesGrid_ip.ReadOnly = true;
        _devicesGrid_ip.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _devicesGrid_adapter
        //
        _devicesGrid_adapter.Name = "_devicesGrid_adapter";
        _devicesGrid_adapter.HeaderText = "Card đo";
        _devicesGrid_adapter.FillWeight = 12F;
        _devicesGrid_adapter.MinimumWidth = 79;
        _devicesGrid_adapter.ReadOnly = true;
        _devicesGrid_adapter.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _devicesGrid_download
        //
        _devicesGrid_download.Name = "_devicesGrid_download";
        _devicesGrid_download.HeaderText = "Tải xuống";
        _devicesGrid_download.FillWeight = 11F;
        _devicesGrid_download.MinimumWidth = 72;
        _devicesGrid_download.ReadOnly = true;
        _devicesGrid_download.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _devicesGrid_upload
        //
        _devicesGrid_upload.Name = "_devicesGrid_upload";
        _devicesGrid_upload.HeaderText = "Tải lên";
        _devicesGrid_upload.FillWeight = 11F;
        _devicesGrid_upload.MinimumWidth = 72;
        _devicesGrid_upload.ReadOnly = true;
        _devicesGrid_upload.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _devicesGrid_connections
        //
        _devicesGrid_connections.Name = "_devicesGrid_connections";
        _devicesGrid_connections.HeaderText = "Kết nối";
        _devicesGrid_connections.FillWeight = 8F;
        _devicesGrid_connections.MinimumWidth = 60;
        _devicesGrid_connections.ReadOnly = true;
        _devicesGrid_connections.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _devicesGrid_ping
        //
        _devicesGrid_ping.Name = "_devicesGrid_ping";
        _devicesGrid_ping.HeaderText = "Ping";
        _devicesGrid_ping.FillWeight = 9F;
        _devicesGrid_ping.MinimumWidth = 63;
        _devicesGrid_ping.ReadOnly = true;
        _devicesGrid_ping.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _devicesGrid_seen
        //
        _devicesGrid_seen.Name = "_devicesGrid_seen";
        _devicesGrid_seen.HeaderText = "Cập nhật";
        _devicesGrid_seen.FillWeight = 10F;
        _devicesGrid_seen.MinimumWidth = 70;
        _devicesGrid_seen.ReadOnly = true;
        _devicesGrid_seen.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _devicesGrid
        //
        _devicesGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _devicesGrid.Location = new Point(10, 53);
        _devicesGrid.Name = "_devicesGrid";
        _devicesGrid.Size = new Size(992, 105);
        _devicesGrid.TabIndex = 6;
        _devicesGrid.VirtualMode = true;
        _devicesGrid.AllowUserToAddRows = false;
        _devicesGrid.AllowUserToDeleteRows = false;
        _devicesGrid.AllowUserToResizeRows = false;
        _devicesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _devicesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _devicesGrid.MultiSelect = false;
        _devicesGrid.ReadOnly = true;
        _devicesGrid.RowHeadersVisible = false;
        _devicesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _devicesGrid.Columns.AddRange(new DataGridViewColumn[] { _devicesGrid_machine, _devicesGrid_user, _devicesGrid_ip, _devicesGrid_adapter, _devicesGrid_download, _devicesGrid_upload, _devicesGrid_connections, _devicesGrid_ping, _devicesGrid_seen });
        //
        // _lblSelectedInfo
        //
        _lblSelectedInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _lblSelectedInfo.Location = new Point(10, 161);
        _lblSelectedInfo.Name = "_lblSelectedInfo";
        _lblSelectedInfo.Size = new Size(992, 26);
        _lblSelectedInfo.TabIndex = 7;
        _lblSelectedInfo.AutoEllipsis = true;
        _lblSelectedInfo.Text = "Chọn một Client để xem kết nối và biểu đồ.";
        _lblSelectedInfo.TextAlign = ContentAlignment.MiddleLeft;
        _lblSelectedInfo.UseMnemonic = false;
        //
        // _clientDetails
        //
        _clientDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _clientDetails.Location = new Point(0, 0);
        _clientDetails.Name = "_clientDetails";
        _clientDetails.Size = new Size(1012, 266);
        _clientDetails.TabIndex = 0;
        _clientDetails.SelectedIndex = 0;
        _clientDetails.Controls.Add(_connectionTab);
        _clientDetails.Controls.Add(_networkTab);
        //
        // _connectionTab
        //
        _connectionTab.Location = new Point(4, 24);
        _connectionTab.Name = "_connectionTab";
        _connectionTab.Size = new Size(1004, 238);
        _connectionTab.TabIndex = 0;
        _connectionTab.Text = "Kết nối TCP/UDP toàn máy";
        _connectionTab.UseVisualStyleBackColor = true;
        _connectionTab.Controls.Add(_connectionSearchLabel);
        _connectionTab.Controls.Add(_connectionFilter);
        _connectionTab.Controls.Add(_connectionProtocol);
        _connectionTab.Controls.Add(_connectionState);
        _connectionTab.Controls.Add(_clearConnection);
        _connectionTab.Controls.Add(_exportConnections);
        _connectionTab.Controls.Add(_connectionsGrid);
        _connectionTab.Controls.Add(_connectionCount);
        //
        // _connectionSearchLabel
        //
        _connectionSearchLabel.Location = new Point(8, 10);
        _connectionSearchLabel.Name = "_connectionSearchLabel";
        _connectionSearchLabel.Size = new Size(32, 23);
        _connectionSearchLabel.TabIndex = 0;
        _connectionSearchLabel.AutoEllipsis = true;
        _connectionSearchLabel.Text = "Tìm";
        _connectionSearchLabel.TextAlign = ContentAlignment.MiddleLeft;
        _connectionSearchLabel.UseMnemonic = false;
        //
        // _connectionFilter
        //
        _connectionFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _connectionFilter.Location = new Point(44, 10);
        _connectionFilter.Name = "_connectionFilter";
        _connectionFilter.Size = new Size(413, 23);
        _connectionFilter.TabIndex = 1;
        _connectionFilter.MaxLength = 128;
        _connectionFilter.PlaceholderText = "Tìm tiến trình, PID, IP hoặc cổng";
        _connectionFilter.AccessibleName = "Tìm tiến trình, PID, IP hoặc cổng";
        //
        // _connectionProtocol
        //
        _connectionProtocol.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _connectionProtocol.Location = new Point(466, 10);
        _connectionProtocol.Name = "_connectionProtocol";
        _connectionProtocol.Size = new Size(105, 23);
        _connectionProtocol.TabIndex = 2;
        _connectionProtocol.DropDownStyle = ComboBoxStyle.DropDownList;
        _connectionProtocol.FormattingEnabled = true;
        //
        // _connectionState
        //
        _connectionState.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _connectionState.Location = new Point(580, 10);
        _connectionState.Name = "_connectionState";
        _connectionState.Size = new Size(157, 23);
        _connectionState.TabIndex = 3;
        _connectionState.DropDownStyle = ComboBoxStyle.DropDownList;
        _connectionState.FormattingEnabled = true;
        //
        // _clearConnection
        //
        _clearConnection.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clearConnection.Location = new Point(745, 7);
        _clearConnection.Name = "_clearConnection";
        _clearConnection.Size = new Size(78, 28);
        _clearConnection.TabIndex = 4;
        _clearConnection.Text = "Xóa lọc";
        _clearConnection.UseVisualStyleBackColor = true;
        //
        // _exportConnections
        //
        _exportConnections.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _exportConnections.Location = new Point(835, 7);
        _exportConnections.Name = "_exportConnections";
        _exportConnections.Size = new Size(160, 28);
        _exportConnections.TabIndex = 5;
        _exportConnections.Text = "CSV đang hiện";
        _exportConnections.UseVisualStyleBackColor = true;
        //
        // _connectionsGrid_process
        //
        _connectionsGrid_process.Name = "_connectionsGrid_process";
        _connectionsGrid_process.HeaderText = "Tiến trình";
        _connectionsGrid_process.FillWeight = 20F;
        _connectionsGrid_process.MinimumWidth = 100;
        _connectionsGrid_process.ReadOnly = true;
        _connectionsGrid_process.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _connectionsGrid_pid
        //
        _connectionsGrid_pid.Name = "_connectionsGrid_pid";
        _connectionsGrid_pid.HeaderText = "PID";
        _connectionsGrid_pid.FillWeight = 8F;
        _connectionsGrid_pid.MinimumWidth = 55;
        _connectionsGrid_pid.ReadOnly = true;
        _connectionsGrid_pid.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _connectionsGrid_protocol
        //
        _connectionsGrid_protocol.Name = "_connectionsGrid_protocol";
        _connectionsGrid_protocol.HeaderText = "Giao thức";
        _connectionsGrid_protocol.FillWeight = 11F;
        _connectionsGrid_protocol.MinimumWidth = 75;
        _connectionsGrid_protocol.ReadOnly = true;
        _connectionsGrid_protocol.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _connectionsGrid_local
        //
        _connectionsGrid_local.Name = "_connectionsGrid_local";
        _connectionsGrid_local.HeaderText = "IP và cổng cục bộ";
        _connectionsGrid_local.FillWeight = 23F;
        _connectionsGrid_local.MinimumWidth = 117;
        _connectionsGrid_local.ReadOnly = true;
        _connectionsGrid_local.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _connectionsGrid_remote
        //
        _connectionsGrid_remote.Name = "_connectionsGrid_remote";
        _connectionsGrid_remote.HeaderText = "IP và cổng đích";
        _connectionsGrid_remote.FillWeight = 23F;
        _connectionsGrid_remote.MinimumWidth = 117;
        _connectionsGrid_remote.ReadOnly = true;
        _connectionsGrid_remote.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _connectionsGrid_state
        //
        _connectionsGrid_state.Name = "_connectionsGrid_state";
        _connectionsGrid_state.HeaderText = "Trạng thái";
        _connectionsGrid_state.FillWeight = 15F;
        _connectionsGrid_state.MinimumWidth = 100;
        _connectionsGrid_state.ReadOnly = true;
        _connectionsGrid_state.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _connectionsGrid
        //
        _connectionsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _connectionsGrid.Location = new Point(8, 42);
        _connectionsGrid.Name = "_connectionsGrid";
        _connectionsGrid.Size = new Size(987, 158);
        _connectionsGrid.TabIndex = 6;
        _connectionsGrid.VirtualMode = true;
        _connectionsGrid.AllowUserToAddRows = false;
        _connectionsGrid.AllowUserToDeleteRows = false;
        _connectionsGrid.AllowUserToResizeRows = false;
        _connectionsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _connectionsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _connectionsGrid.MultiSelect = false;
        _connectionsGrid.ReadOnly = true;
        _connectionsGrid.RowHeadersVisible = false;
        _connectionsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _connectionsGrid.Columns.AddRange(new DataGridViewColumn[] { _connectionsGrid_process, _connectionsGrid_pid, _connectionsGrid_protocol, _connectionsGrid_local, _connectionsGrid_remote, _connectionsGrid_state });
        //
        // _connectionCount
        //
        _connectionCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _connectionCount.Location = new Point(8, 202);
        _connectionCount.Name = "_connectionCount";
        _connectionCount.Size = new Size(987, 32);
        _connectionCount.TabIndex = 7;
        _connectionCount.AutoEllipsis = true;
        _connectionCount.Text = "Chưa có dữ liệu kết nối.";
        _connectionCount.TextAlign = ContentAlignment.MiddleLeft;
        _connectionCount.UseMnemonic = false;
        //
        // _networkTab
        //
        _networkTab.Location = new Point(4, 24);
        _networkTab.Name = "_networkTab";
        _networkTab.Size = new Size(1004, 238);
        _networkTab.TabIndex = 1;
        _networkTab.Text = "Chi tiết mạng và băng thông";
        _networkTab.UseVisualStyleBackColor = true;
        _networkTab.Controls.Add(_detailSplit);
        //
        // _detailSplit
        //
        _detailSplit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _detailSplit.Location = new Point(6, 6);
        _detailSplit.Name = "_detailSplit";
        _detailSplit.Size = new Size(992, 226);
        _detailSplit.TabIndex = 0;
        _detailSplit.SplitterDistance = 528;
        _detailSplit.Panel1MinSize = 215;
        _detailSplit.Panel2MinSize = 215;
        _detailSplit.Panel1.Controls.Add(_networkGrid);
        _detailSplit.Panel2.Controls.Add(_chartGroup);
        //
        // _networkGrid_metric
        //
        _networkGrid_metric.Name = "_networkGrid_metric";
        _networkGrid_metric.HeaderText = "Thông tin";
        _networkGrid_metric.FillWeight = 39F;
        _networkGrid_metric.MinimumWidth = 122;
        _networkGrid_metric.ReadOnly = true;
        _networkGrid_metric.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // _networkGrid_value
        //
        _networkGrid_value.Name = "_networkGrid_value";
        _networkGrid_value.HeaderText = "Giá trị";
        _networkGrid_value.FillWeight = 61F;
        _networkGrid_value.MinimumWidth = 95;
        _networkGrid_value.ReadOnly = true;
        _networkGrid_value.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // _networkGrid
        //
        _networkGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _networkGrid.Location = new Point(0, 0);
        _networkGrid.Name = "_networkGrid";
        _networkGrid.Size = new Size(528, 226);
        _networkGrid.TabIndex = 0;
        _networkGrid.VirtualMode = true;
        _networkGrid.AllowUserToAddRows = false;
        _networkGrid.AllowUserToDeleteRows = false;
        _networkGrid.AllowUserToResizeRows = false;
        _networkGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _networkGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _networkGrid.MultiSelect = false;
        _networkGrid.ReadOnly = true;
        _networkGrid.RowHeadersVisible = false;
        _networkGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _networkGrid.Columns.AddRange(new DataGridViewColumn[] { _networkGrid_metric, _networkGrid_value });
        //
        // _chartGroup
        //
        _chartGroup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _chartGroup.Location = new Point(0, 0);
        _chartGroup.Name = "_chartGroup";
        _chartGroup.Size = new Size(460, 226);
        _chartGroup.TabIndex = 0;
        _chartGroup.TabStop = false;
        _chartGroup.Text = "Băng thông (60 mẫu gần nhất)";
        _chartGroup.Controls.Add(_plot);
        //
        // _plot
        //
        _plot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _plot.Location = new Point(8, 21);
        _plot.Name = "_plot";
        _plot.Size = new Size(444, 197);
        _plot.TabIndex = 0;
        //
        // _hotspotTab
        //
        _hotspotTab.Location = new Point(4, 24);
        _hotspotTab.Name = "_hotspotTab";
        _hotspotTab.Size = new Size(1032, 566);
        _hotspotTab.TabIndex = 2;
        _hotspotTab.Text = "Hotspot";
        _hotspotTab.UseVisualStyleBackColor = true;
        _hotspotTab.Controls.Add(_wifiConfig);
        _hotspotTab.Controls.Add(_wifiDevices);
        _hotspotTab.Controls.Add(_wifiTraffic);
        _hotspotTab.Controls.Add(_wifiTotals);
        //
        // _wifiConfig
        //
        _wifiConfig.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _wifiConfig.Location = new Point(10, 9);
        _wifiConfig.Name = "_wifiConfig";
        _wifiConfig.Size = new Size(1012, 140);
        _wifiConfig.TabIndex = 0;
        _wifiConfig.TabStop = false;
        _wifiConfig.Text = "Điểm phát Wi-Fi của Windows";
        _wifiConfig.Controls.Add(_wifiStatus);
        _wifiConfig.Controls.Add(_refreshWifi);
        _wifiConfig.Controls.Add(_toggleWifi);
        _wifiConfig.Controls.Add(_ssidLabel);
        _wifiConfig.Controls.Add(_ssid);
        _wifiConfig.Controls.Add(_passLabel);
        _wifiConfig.Controls.Add(_password);
        _wifiConfig.Controls.Add(_saveWifi);
        _wifiConfig.Controls.Add(_wifiGuide);
        //
        // _wifiStatus
        //
        _wifiStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _wifiStatus.Location = new Point(12, 21);
        _wifiStatus.Name = "_wifiStatus";
        _wifiStatus.Size = new Size(699, 28);
        _wifiStatus.TabIndex = 0;
        _wifiStatus.AutoEllipsis = true;
        _wifiStatus.Text = "Đang đọc trạng thái…";
        _wifiStatus.TextAlign = ContentAlignment.MiddleLeft;
        _wifiStatus.UseMnemonic = false;
        //
        // _refreshWifi
        //
        _refreshWifi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _refreshWifi.Location = new Point(724, 21);
        _refreshWifi.Name = "_refreshWifi";
        _refreshWifi.Size = new Size(134, 28);
        _refreshWifi.TabIndex = 1;
        _refreshWifi.Text = "Làm mới";
        _refreshWifi.UseVisualStyleBackColor = true;
        //
        // _toggleWifi
        //
        _toggleWifi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _toggleWifi.Location = new Point(866, 21);
        _toggleWifi.Name = "_toggleWifi";
        _toggleWifi.Size = new Size(134, 28);
        _toggleWifi.TabIndex = 2;
        _toggleWifi.Text = "Bật Hotspot";
        _toggleWifi.UseVisualStyleBackColor = true;
        //
        // _ssidLabel
        //
        _ssidLabel.Location = new Point(12, 62);
        _ssidLabel.Name = "_ssidLabel";
        _ssidLabel.Size = new Size(83, 23);
        _ssidLabel.TabIndex = 3;
        _ssidLabel.AutoEllipsis = true;
        _ssidLabel.Text = "Tên Wi-Fi";
        _ssidLabel.TextAlign = ContentAlignment.MiddleLeft;
        _ssidLabel.UseMnemonic = false;
        //
        // _ssid
        //
        _ssid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _ssid.Location = new Point(100, 62);
        _ssid.Name = "_ssid";
        _ssid.Size = new Size(376, 23);
        _ssid.TabIndex = 4;
        //
        // _passLabel
        //
        _passLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _passLabel.Location = new Point(492, 62);
        _passLabel.Name = "_passLabel";
        _passLabel.Size = new Size(78, 23);
        _passLabel.TabIndex = 5;
        _passLabel.AutoEllipsis = true;
        _passLabel.Text = "Mật khẩu";
        _passLabel.TextAlign = ContentAlignment.MiddleLeft;
        _passLabel.UseMnemonic = false;
        //
        // _password
        //
        _password.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _password.Location = new Point(576, 62);
        _password.Name = "_password";
        _password.Size = new Size(282, 23);
        _password.TabIndex = 6;
        _password.UseSystemPasswordChar = true;
        _password.MaxLength = 63;
        _password.PlaceholderText = "8–63 ký tự";
        //
        // _saveWifi
        //
        _saveWifi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _saveWifi.Location = new Point(866, 59);
        _saveWifi.Name = "_saveWifi";
        _saveWifi.Size = new Size(134, 28);
        _saveWifi.TabIndex = 7;
        _saveWifi.Text = "Lưu cấu hình";
        _saveWifi.UseVisualStyleBackColor = true;
        //
        // _wifiGuide
        //
        _wifiGuide.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _wifiGuide.Location = new Point(12, 95);
        _wifiGuide.Name = "_wifiGuide";
        _wifiGuide.Size = new Size(988, 36);
        _wifiGuide.TabIndex = 8;
        _wifiGuide.AutoEllipsis = true;
        _wifiGuide.Text = "Điểm phát chia sẻ kết nối Internet mặc định của Windows. Tắt Hotspot trước khi đổi tên hoặc mật khẩu.";
        _wifiGuide.TextAlign = ContentAlignment.MiddleLeft;
        _wifiGuide.UseMnemonic = false;
        //
        // _wifiDetails
        //
        _wifiDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _wifiDetails.Location = new Point(415, 20);
        _wifiDetails.Name = "_wifiDetails";
        _wifiDetails.Size = new Size(143, 28);
        _wifiDetails.TabIndex = 10;
        _wifiDetails.Text = "Thống kê thiết bị";
        _wifiDetails.UseVisualStyleBackColor = true;
        //
        // _wifiDevices
        //
        _wifiDevices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _wifiDevices.Location = new Point(10, 200);
        _wifiDevices.Name = "_wifiDevices";
        _wifiDevices.Size = new Size(1012, 356);
        _wifiDevices.TabIndex = 3;
        _wifiDevices.TabStop = false;
        _wifiDevices.Text = "Thiết bị Wi-Fi trong phiên";
        _wifiDevices.Controls.Add(_wifiDetails);
        _wifiDevices.Controls.Add(_wifiSearchLabel);
        _wifiDevices.Controls.Add(_wifiFilter);
        _wifiDevices.Controls.Add(_wifiMode);
        _wifiDevices.Controls.Add(_clearWifi);
        _wifiDevices.Controls.Add(_wifiCount);
        _wifiDevices.Controls.Add(_wifiGrid);
        _wifiDevices.Controls.Add(_wifiNotice);
        //
        // _wifiSearchLabel
        //
        _wifiSearchLabel.Location = new Point(10, 23);
        _wifiSearchLabel.Name = "_wifiSearchLabel";
        _wifiSearchLabel.Size = new Size(32, 23);
        _wifiSearchLabel.TabIndex = 0;
        _wifiSearchLabel.AutoEllipsis = true;
        _wifiSearchLabel.Text = "Tìm";
        _wifiSearchLabel.TextAlign = ContentAlignment.MiddleLeft;
        _wifiSearchLabel.UseMnemonic = false;
        //
        // _wifiFilter
        //
        _wifiFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _wifiFilter.Location = new Point(46, 23);
        _wifiFilter.Name = "_wifiFilter";
        _wifiFilter.Size = new Size(359, 23);
        _wifiFilter.TabIndex = 1;
        _wifiFilter.MaxLength = 128;
        _wifiFilter.PlaceholderText = "Tìm tên thiết bị, IP hoặc MAC";
        _wifiFilter.AccessibleName = "Tìm tên thiết bị, IP hoặc MAC";
        //
        // _wifiMode
        //
        _wifiMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _wifiMode.Location = new Point(568, 23);
        _wifiMode.Name = "_wifiMode";
        _wifiMode.Size = new Size(165, 23);
        _wifiMode.TabIndex = 2;
        _wifiMode.DropDownStyle = ComboBoxStyle.DropDownList;
        _wifiMode.FormattingEnabled = true;
        //
        // _clearWifi
        //
        _clearWifi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clearWifi.Location = new Point(743, 20);
        _clearWifi.Name = "_clearWifi";
        _clearWifi.Size = new Size(80, 28);
        _clearWifi.TabIndex = 3;
        _clearWifi.Text = "Xóa lọc";
        _clearWifi.UseVisualStyleBackColor = true;
        //
        // _wifiCount
        //
        _wifiCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _wifiCount.Location = new Point(835, 23);
        _wifiCount.Name = "_wifiCount";
        _wifiCount.Size = new Size(167, 23);
        _wifiCount.TabIndex = 4;
        _wifiCount.AutoEllipsis = true;
        _wifiCount.Text = "0/0 thiết bị";
        _wifiCount.TextAlign = ContentAlignment.MiddleLeft;
        _wifiCount.UseMnemonic = false;
        //
        // _wifiGrid_name
        //
        _wifiGrid_name.Name = "_wifiGrid_name";
        _wifiGrid_name.HeaderText = "Tên thiết bị";
        _wifiGrid_name.FillWeight = 16F;
        _wifiGrid_name.MinimumWidth = 55;
        _wifiGrid_name.ReadOnly = true;
        _wifiGrid_name.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid_ip
        //
        _wifiGrid_ip.Name = "_wifiGrid_ip";
        _wifiGrid_ip.HeaderText = "Địa chỉ IP";
        _wifiGrid_ip.FillWeight = 13F;
        _wifiGrid_ip.MinimumWidth = 92;
        _wifiGrid_ip.ReadOnly = true;
        _wifiGrid_ip.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid_mac
        //
        _wifiGrid_mac.Name = "_wifiGrid_mac";
        _wifiGrid_mac.HeaderText = "Địa chỉ MAC";
        _wifiGrid_mac.FillWeight = 17F;
        _wifiGrid_mac.MinimumWidth = 122;
        _wifiGrid_mac.ReadOnly = true;
        _wifiGrid_mac.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid_status
        //
        _wifiGrid_status.Name = "_wifiGrid_status";
        _wifiGrid_status.HeaderText = "Trạng thái";
        _wifiGrid_status.FillWeight = 13F;
        _wifiGrid_status.MinimumWidth = 79;
        _wifiGrid_status.ReadOnly = true;
        _wifiGrid_status.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid_first
        //
        _wifiGrid_first.Name = "_wifiGrid_first";
        _wifiGrid_first.HeaderText = "Phát hiện";
        _wifiGrid_first.FillWeight = 10F;
        _wifiGrid_first.MinimumWidth = 75;
        _wifiGrid_first.ReadOnly = true;
        _wifiGrid_first.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid_last
        //
        _wifiGrid_last.Name = "_wifiGrid_last";
        _wifiGrid_last.HeaderText = "Lần cuối";
        _wifiGrid_last.FillWeight = 10F;
        _wifiGrid_last.MinimumWidth = 75;
        _wifiGrid_last.ReadOnly = true;
        _wifiGrid_last.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid_duration
        //
        _wifiGrid_duration.Name = "_wifiGrid_duration";
        _wifiGrid_duration.HeaderText = "Theo dõi";
        _wifiGrid_duration.FillWeight = 10F;
        _wifiGrid_duration.MinimumWidth = 77;
        _wifiGrid_duration.ReadOnly = true;
        _wifiGrid_duration.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid_client
        //
        _wifiGrid_client.Name = "_wifiGrid_client";
        _wifiGrid_client.HeaderText = "Client";
        _wifiGrid_client.FillWeight = 18F;
        _wifiGrid_client.MinimumWidth = 72;
        _wifiGrid_client.ReadOnly = true;
        _wifiGrid_client.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid_down
        //
        _wifiGrid_down.Name = "_wifiGrid_down";
        _wifiGrid_down.HeaderText = "Tải xuống (app)";
        _wifiGrid_down.ToolTipText = "Tốc độ thiết bị nhận dữ liệu qua card Wi-Fi do Client báo. Dấu — là chưa có số đo riêng.";
        _wifiGrid_down.FillWeight = 11F;
        _wifiGrid_down.MinimumWidth = 78;
        _wifiGrid_down.ReadOnly = true;
        _wifiGrid_down.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid_up
        //
        _wifiGrid_up.Name = "_wifiGrid_up";
        _wifiGrid_up.HeaderText = "Tải lên (app)";
        _wifiGrid_up.ToolTipText = "Tốc độ thiết bị gửi dữ liệu qua card Wi-Fi do Client báo. Dấu — là chưa có số đo riêng.";
        _wifiGrid_up.FillWeight = 11F;
        _wifiGrid_up.MinimumWidth = 78;
        _wifiGrid_up.ReadOnly = true;
        _wifiGrid_up.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _wifiGrid
        //
        _wifiGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _wifiGrid.Location = new Point(10, 55);
        _wifiGrid.Name = "_wifiGrid";
        _wifiGrid.Size = new Size(992, 259);
        _wifiGrid.TabIndex = 5;
        _wifiGrid.VirtualMode = true;
        _wifiGrid.AllowUserToAddRows = false;
        _wifiGrid.AllowUserToDeleteRows = false;
        _wifiGrid.AllowUserToResizeRows = false;
        _wifiGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _wifiGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _wifiGrid.MultiSelect = false;
        _wifiGrid.ReadOnly = true;
        _wifiGrid.RowHeadersVisible = false;
        _wifiGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _wifiGrid.Columns.AddRange(new DataGridViewColumn[] { _wifiGrid_name, _wifiGrid_ip, _wifiGrid_mac, _wifiGrid_status, _wifiGrid_first, _wifiGrid_last, _wifiGrid_duration, _wifiGrid_client, _wifiGrid_down, _wifiGrid_up });
        //
        // _wifiNotice
        //
        _wifiNotice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _wifiNotice.Location = new Point(10, 318);
        _wifiNotice.Name = "_wifiNotice";
        _wifiNotice.Size = new Size(992, 30);
        _wifiNotice.TabIndex = 6;
        _wifiNotice.AutoEllipsis = true;
        _wifiNotice.Text = "Chưa có thiết bị đang kết nối.";
        _wifiNotice.TextAlign = ContentAlignment.MiddleLeft;
        _wifiNotice.UseMnemonic = false;
        //
        // _wifiTraffic
        //
        _wifiTraffic.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _wifiTraffic.Location = new Point(12, 151);
        _wifiTraffic.Name = "_wifiTraffic";
        _wifiTraffic.Size = new Size(813, 46);
        _wifiTraffic.TabIndex = 2;
        _wifiTraffic.AutoEllipsis = true;
        _wifiTraffic.Text = "Đang chờ dữ liệu từ card phát Wi-Fi.";
        _wifiTraffic.TextAlign = ContentAlignment.MiddleLeft;
        _wifiTraffic.UseMnemonic = false;
        //
        // _wifiTotals
        //
        _wifiTotals.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _wifiTotals.Enabled = false;
        _wifiTotals.Location = new Point(835, 159);
        _wifiTotals.Name = "_wifiTotals";
        _wifiTotals.Size = new Size(185, 30);
        _wifiTotals.TabIndex = 1;
        _wifiTotals.Text = "Thống kê toàn Hotspot";
        _wifiTotals.UseVisualStyleBackColor = true;
        //
        // _cardHeading
        //
        _cardHeading.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _cardHeading.Location = new Point(556, 12);
        _cardHeading.Name = "_cardHeading";
        _cardHeading.Size = new Size(68, 23);
        _cardHeading.TabIndex = 2;
        _cardHeading.Text = "Card đo";
        _cardHeading.AutoEllipsis = true;
        _cardHeading.TextAlign = ContentAlignment.MiddleLeft;
        _cardHeading.UseMnemonic = false;
        //
        // _statsAdapter
        //
        _statsAdapter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _statsAdapter.Location = new Point(636, 12);
        _statsAdapter.Name = "_statsAdapter";
        _statsAdapter.Size = new Size(384, 23);
        _statsAdapter.TabIndex = 3;
        _statsAdapter.DropDownStyle = ComboBoxStyle.DropDownList;
        _statsAdapter.DropDownWidth = 420;
        //
        // _statsTab
        //
        _statsTab.Location = new Point(4, 24);
        _statsTab.Name = "_statsTab";
        _statsTab.Size = new Size(1032, 566);
        _statsTab.TabIndex = 3;
        _statsTab.Text = "Thống kê";
        _statsTab.UseVisualStyleBackColor = true;
        _statsTab.Controls.Add(_statsAdapter);
        _statsTab.Controls.Add(_cardHeading);
        _statsTab.Controls.Add(_statsHeading);
        _statsTab.Controls.Add(_statsClient);
        _statsTab.Controls.Add(_lblStatsClient);
        _statsTab.Controls.Add(_statsSplit);
        //
        // _statsHeading
        //
        _statsHeading.Location = new Point(12, 12);
        _statsHeading.Name = "_statsHeading";
        _statsHeading.Size = new Size(54, 23);
        _statsHeading.TabIndex = 0;
        _statsHeading.AutoEllipsis = true;
        _statsHeading.Text = "Nguồn";
        _statsHeading.TextAlign = ContentAlignment.MiddleLeft;
        _statsHeading.UseMnemonic = false;
        //
        // _statsClient
        //
        _statsClient.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _statsClient.Location = new Point(73, 12);
        _statsClient.Name = "_statsClient";
        _statsClient.Size = new Size(468, 23);
        _statsClient.TabIndex = 1;
        _statsClient.DropDownStyle = ComboBoxStyle.DropDownList;
        _statsClient.FormattingEnabled = true;
        //
        // _lblStatsClient
        //
        _lblStatsClient.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblStatsClient.Location = new Point(12, 40);
        _lblStatsClient.Name = "_lblStatsClient";
        _lblStatsClient.Size = new Size(1008, 24);
        _lblStatsClient.TabIndex = 2;
        _lblStatsClient.AutoEllipsis = true;
        _lblStatsClient.Text = "Chưa có dữ liệu thống kê.";
        _lblStatsClient.TextAlign = ContentAlignment.MiddleLeft;
        _lblStatsClient.UseMnemonic = false;
        //
        // _statsSplit
        //
        _statsSplit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _statsSplit.Location = new Point(10, 70);
        _statsSplit.Name = "_statsSplit";
        _statsSplit.Size = new Size(1012, 485);
        _statsSplit.TabIndex = 3;
        _statsSplit.SplitterDistance = 406;
        _statsSplit.Panel1MinSize = 235;
        _statsSplit.Panel2MinSize = 235;
        _statsSplit.Panel1.Controls.Add(_statsGroup);
        _statsSplit.Panel2.Controls.Add(_chartSplit);
        //
        // _statsGroup
        //
        _statsGroup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _statsGroup.Location = new Point(0, 0);
        _statsGroup.Name = "_statsGroup";
        _statsGroup.Size = new Size(406, 485);
        _statsGroup.TabIndex = 0;
        _statsGroup.TabStop = false;
        _statsGroup.Text = "Thống kê trong phiên";
        _statsGroup.Controls.Add(_statsGrid);
        //
        // _statsGrid_metric
        //
        _statsGrid_metric.Name = "_statsGrid_metric";
        _statsGrid_metric.HeaderText = "Chỉ số";
        _statsGrid_metric.FillWeight = 48F;
        _statsGrid_metric.MinimumWidth = 140;
        _statsGrid_metric.ReadOnly = true;
        _statsGrid_metric.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // _statsGrid_value
        //
        _statsGrid_value.Name = "_statsGrid_value";
        _statsGrid_value.HeaderText = "Giá trị";
        _statsGrid_value.FillWeight = 52F;
        _statsGrid_value.MinimumWidth = 94;
        _statsGrid_value.ReadOnly = true;
        _statsGrid_value.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // _statsGrid
        //
        _statsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _statsGrid.Location = new Point(10, 21);
        _statsGrid.Name = "_statsGrid";
        _statsGrid.Size = new Size(386, 454);
        _statsGrid.TabIndex = 0;
        _statsGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        _statsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        _statsGrid.VirtualMode = true;
        _statsGrid.AllowUserToAddRows = false;
        _statsGrid.AllowUserToDeleteRows = false;
        _statsGrid.AllowUserToResizeRows = false;
        _statsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _statsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _statsGrid.MultiSelect = false;
        _statsGrid.ReadOnly = true;
        _statsGrid.RowHeadersVisible = false;
        _statsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _statsGrid.Columns.AddRange(new DataGridViewColumn[] { _statsGrid_metric, _statsGrid_value });
        //
        // _chartSplit
        //
        _chartSplit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _chartSplit.Orientation = Orientation.Horizontal;
        _chartSplit.Location = new Point(0, 0);
        _chartSplit.Name = "_chartSplit";
        _chartSplit.Size = new Size(602, 485);
        _chartSplit.TabIndex = 0;
        _chartSplit.SplitterDistance = 241;
        _chartSplit.Panel1MinSize = 112;
        _chartSplit.Panel2MinSize = 112;
        _chartSplit.Panel1.Controls.Add(_bandwidthHistory);
        _chartSplit.Panel2.Controls.Add(_pingHistory);
        //
        // _bandwidthHistory
        //
        _bandwidthHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _bandwidthHistory.Location = new Point(0, 0);
        _bandwidthHistory.Name = "_bandwidthHistory";
        _bandwidthHistory.Size = new Size(602, 241);
        _bandwidthHistory.TabIndex = 0;
        _bandwidthHistory.TabStop = false;
        _bandwidthHistory.Text = "Băng thông";
        _bandwidthHistory.Controls.Add(_statsBandwidthPlot);
        //
        // _statsBandwidthPlot
        //
        _statsBandwidthPlot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _statsBandwidthPlot.Location = new Point(8, 21);
        _statsBandwidthPlot.Name = "_statsBandwidthPlot";
        _statsBandwidthPlot.Size = new Size(586, 212);
        _statsBandwidthPlot.TabIndex = 0;
        //
        // _pingHistory
        //
        _pingHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _pingHistory.Location = new Point(0, 0);
        _pingHistory.Name = "_pingHistory";
        _pingHistory.Size = new Size(602, 240);
        _pingHistory.TabIndex = 0;
        _pingHistory.TabStop = false;
        _pingHistory.Text = "Ping";
        _pingHistory.Controls.Add(_statsPingPlot);
        //
        // _statsPingPlot
        //
        _statsPingPlot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _statsPingPlot.Location = new Point(8, 21);
        _statsPingPlot.Name = "_statsPingPlot";
        _statsPingPlot.Size = new Size(586, 211);
        _statsPingPlot.TabIndex = 0;
        //
        // _activityTab
        //
        _activityTab.Location = new Point(4, 24);
        _activityTab.Name = "_activityTab";
        _activityTab.Size = new Size(1032, 566);
        _activityTab.TabIndex = 4;
        _activityTab.Text = "Tiến trình && cổng";
        _activityTab.UseVisualStyleBackColor = true;
        _activityTab.Controls.Add(_targetHeading);
        _activityTab.Controls.Add(_cmbScanDevice);
        _activityTab.Controls.Add(_reloadScan);
        _activityTab.Controls.Add(_activityTabs);
        //
        // _activityTabs
        //
        _activityTabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _activityTabs.Location = new Point(8, 46);
        _activityTabs.Name = "_activityTabs";
        _activityTabs.Size = new Size(1016, 512);
        _activityTabs.TabIndex = 3;
        _activityTabs.SelectedIndex = 0;
        _activityTabs.Controls.Add(_processPage);
        _activityTabs.Controls.Add(_socketPage);
        _activityTabs.Controls.Add(_scanTab);
        //
        // _processPage
        //
        _processPage.Location = new Point(4, 24);
        _processPage.Name = "_processPage";
        _processPage.Size = new Size(1008, 484);
        _processPage.TabIndex = 0;
        _processPage.Text = "Tiến trình";
        _processPage.UseVisualStyleBackColor = true;
        _processPage.Controls.Add(_processLabel);
        _processPage.Controls.Add(_processSearch);
        _processPage.Controls.Add(_processMode);
        _processPage.Controls.Add(_processClear);
        _processPage.Controls.Add(_showSockets);
        _processPage.Controls.Add(_processExport);
        _processPage.Controls.Add(_processGrid);
        _processPage.Controls.Add(_processSummary);
        //
        // _processLabel
        //
        _processLabel.Location = new Point(10, 12);
        _processLabel.Name = "_processLabel";
        _processLabel.Size = new Size(30, 23);
        _processLabel.TabIndex = 0;
        _processLabel.Text = "Tìm";
        _processLabel.AutoEllipsis = true;
        _processLabel.TextAlign = ContentAlignment.MiddleLeft;
        _processLabel.UseMnemonic = false;
        //
        // _processSearch
        //
        _processSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _processSearch.Location = new Point(46, 12);
        _processSearch.Name = "_processSearch";
        _processSearch.Size = new Size(346, 23);
        _processSearch.TabIndex = 1;
        _processSearch.MaxLength = 128;
        _processSearch.PlaceholderText = "Tên tiến trình, PID, IP hoặc cổng";
        //
        // _processMode
        //
        _processMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _processMode.Location = new Point(402, 12);
        _processMode.Name = "_processMode";
        _processMode.Size = new Size(190, 23);
        _processMode.TabIndex = 2;
        _processMode.DropDownStyle = ComboBoxStyle.DropDownList;
        _processMode.FormattingEnabled = true;
        //
        // _processClear
        //
        _processClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _processClear.Location = new Point(602, 9);
        _processClear.Name = "_processClear";
        _processClear.Size = new Size(90, 28);
        _processClear.TabIndex = 4;
        _processClear.Text = "Xóa lọc";
        _processClear.UseVisualStyleBackColor = true;
        //
        // _showSockets
        //
        _showSockets.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _showSockets.Location = new Point(702, 9);
        _showSockets.Name = "_showSockets";
        _showSockets.Size = new Size(151, 28);
        _showSockets.TabIndex = 5;
        _showSockets.Text = "Xem kết nối";
        _showSockets.UseVisualStyleBackColor = true;
        //
        // _processExport
        //
        _processExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _processExport.Location = new Point(863, 9);
        _processExport.Name = "_processExport";
        _processExport.Size = new Size(135, 28);
        _processExport.TabIndex = 6;
        _processExport.Text = "CSV đang hiện";
        _processExport.UseVisualStyleBackColor = true;
        //
        // _processGrid_device
        //
        _processGrid_device.Name = "_processGrid_device";
        _processGrid_device.HeaderText = "Thiết bị";
        _processGrid_device.FillWeight = 21F;
        _processGrid_device.MinimumWidth = 110;
        _processGrid_device.ReadOnly = true;
        _processGrid_device.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGrid_name
        //
        _processGrid_name.Name = "_processGrid_name";
        _processGrid_name.HeaderText = "Tiến trình";
        _processGrid_name.FillWeight = 20F;
        _processGrid_name.MinimumWidth = 116;
        _processGrid_name.ReadOnly = true;
        _processGrid_name.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGrid_pid
        //
        _processGrid_pid.Name = "_processGrid_pid";
        _processGrid_pid.HeaderText = "PID";
        _processGrid_pid.FillWeight = 8F;
        _processGrid_pid.MinimumWidth = 62;
        _processGrid_pid.ReadOnly = true;
        _processGrid_pid.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGrid_tcp
        //
        _processGrid_tcp.Name = "_processGrid_tcp";
        _processGrid_tcp.HeaderText = "TCP";
        _processGrid_tcp.FillWeight = 8F;
        _processGrid_tcp.MinimumWidth = 54;
        _processGrid_tcp.ReadOnly = true;
        _processGrid_tcp.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGrid_udp
        //
        _processGrid_udp.Name = "_processGrid_udp";
        _processGrid_udp.HeaderText = "UDP";
        _processGrid_udp.FillWeight = 8F;
        _processGrid_udp.MinimumWidth = 54;
        _processGrid_udp.ReadOnly = true;
        _processGrid_udp.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGrid_listen
        //
        _processGrid_listen.Name = "_processGrid_listen";
        _processGrid_listen.HeaderText = "Cổng LISTEN";
        _processGrid_listen.FillWeight = 13F;
        _processGrid_listen.MinimumWidth = 90;
        _processGrid_listen.ReadOnly = true;
        _processGrid_listen.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGrid_status
        //
        _processGrid_status.Name = "_processGrid_status";
        _processGrid_status.HeaderText = "Trạng thái mạng";
        _processGrid_status.FillWeight = 22F;
        _processGrid_status.MinimumWidth = 120;
        _processGrid_status.ReadOnly = true;
        _processGrid_status.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGrid
        //
        _processGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _processGrid.Location = new Point(10, 46);
        _processGrid.Name = "_processGrid";
        _processGrid.Size = new Size(988, 398);
        _processGrid.TabIndex = 7;
        _processGrid.VirtualMode = true;
        _processGrid.ReadOnly = true;
        _processGrid.AllowUserToAddRows = false;
        _processGrid.AllowUserToDeleteRows = false;
        _processGrid.AllowUserToResizeRows = false;
        _processGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _processGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _processGrid.MultiSelect = false;
        _processGrid.RowHeadersVisible = false;
        _processGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _processGrid.Columns.AddRange(new DataGridViewColumn[] { _processGrid_device, _processGrid_name, _processGrid_pid, _processGrid_tcp, _processGrid_udp, _processGrid_listen, _processGrid_status });
        //
        // _processSummary
        //
        _processSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _processSummary.Location = new Point(10, 450);
        _processSummary.Name = "_processSummary";
        _processSummary.Size = new Size(988, 26);
        _processSummary.TabIndex = 8;
        _processSummary.Text = "Đang chờ dữ liệu…";
        _processSummary.AutoEllipsis = true;
        _processSummary.TextAlign = ContentAlignment.MiddleLeft;
        _processSummary.UseMnemonic = false;
        //
        // _socketPage
        //
        _socketPage.Location = new Point(4, 24);
        _socketPage.Name = "_socketPage";
        _socketPage.Size = new Size(1008, 484);
        _socketPage.TabIndex = 1;
        _socketPage.Text = "Kết nối TCP/UDP";
        _socketPage.UseVisualStyleBackColor = true;
        _socketPage.Controls.Add(_socketLabel);
        _socketPage.Controls.Add(_socketSearch);
        _socketPage.Controls.Add(_socketMode);
        _socketPage.Controls.Add(_socketState);
        _socketPage.Controls.Add(_socketClear);
        _socketPage.Controls.Add(_socketExport);
        _socketPage.Controls.Add(_socketGrid);
        _socketPage.Controls.Add(_socketSummary);
        //
        // _socketLabel
        //
        _socketLabel.Location = new Point(10, 12);
        _socketLabel.Name = "_socketLabel";
        _socketLabel.Size = new Size(30, 23);
        _socketLabel.TabIndex = 0;
        _socketLabel.Text = "Tìm";
        _socketLabel.AutoEllipsis = true;
        _socketLabel.TextAlign = ContentAlignment.MiddleLeft;
        _socketLabel.UseMnemonic = false;
        //
        // _socketSearch
        //
        _socketSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _socketSearch.Location = new Point(46, 12);
        _socketSearch.Name = "_socketSearch";
        _socketSearch.Size = new Size(407, 23);
        _socketSearch.TabIndex = 1;
        _socketSearch.MaxLength = 128;
        _socketSearch.PlaceholderText = "Thiết bị, tiến trình, PID, IP, cổng hoặc localhost";
        //
        // _socketMode
        //
        _socketMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _socketMode.Location = new Point(463, 12);
        _socketMode.Name = "_socketMode";
        _socketMode.Size = new Size(120, 23);
        _socketMode.TabIndex = 2;
        _socketMode.DropDownStyle = ComboBoxStyle.DropDownList;
        _socketMode.FormattingEnabled = true;
        //
        // _socketState
        //
        _socketState.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _socketState.Location = new Point(593, 12);
        _socketState.Name = "_socketState";
        _socketState.Size = new Size(160, 23);
        _socketState.TabIndex = 3;
        _socketState.DropDownStyle = ComboBoxStyle.DropDownList;
        _socketState.FormattingEnabled = true;
        //
        // _socketClear
        //
        _socketClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _socketClear.Location = new Point(763, 9);
        _socketClear.Name = "_socketClear";
        _socketClear.Size = new Size(90, 28);
        _socketClear.TabIndex = 4;
        _socketClear.Text = "Xóa lọc";
        _socketClear.UseVisualStyleBackColor = true;
        //
        // _socketExport
        //
        _socketExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _socketExport.Location = new Point(863, 9);
        _socketExport.Name = "_socketExport";
        _socketExport.Size = new Size(135, 28);
        _socketExport.TabIndex = 6;
        _socketExport.Text = "CSV đang hiện";
        _socketExport.UseVisualStyleBackColor = true;
        //
        // _socketGrid_device
        //
        _socketGrid_device.Name = "_socketGrid_device";
        _socketGrid_device.HeaderText = "Thiết bị";
        _socketGrid_device.FillWeight = 21F;
        _socketGrid_device.MinimumWidth = 110;
        _socketGrid_device.ReadOnly = true;
        _socketGrid_device.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _socketGrid_name
        //
        _socketGrid_name.Name = "_socketGrid_name";
        _socketGrid_name.HeaderText = "Tiến trình";
        _socketGrid_name.FillWeight = 20F;
        _socketGrid_name.MinimumWidth = 116;
        _socketGrid_name.ReadOnly = true;
        _socketGrid_name.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _socketGrid_pid
        //
        _socketGrid_pid.Name = "_socketGrid_pid";
        _socketGrid_pid.HeaderText = "PID";
        _socketGrid_pid.FillWeight = 8F;
        _socketGrid_pid.MinimumWidth = 62;
        _socketGrid_pid.ReadOnly = true;
        _socketGrid_pid.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _socketGrid_protocol
        //
        _socketGrid_protocol.Name = "_socketGrid_protocol";
        _socketGrid_protocol.HeaderText = "Giao thức";
        _socketGrid_protocol.FillWeight = 10F;
        _socketGrid_protocol.MinimumWidth = 68;
        _socketGrid_protocol.ReadOnly = true;
        _socketGrid_protocol.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _socketGrid_local
        //
        _socketGrid_local.Name = "_socketGrid_local";
        _socketGrid_local.HeaderText = "IP và cổng cục bộ";
        _socketGrid_local.FillWeight = 18F;
        _socketGrid_local.MinimumWidth = 120;
        _socketGrid_local.ReadOnly = true;
        _socketGrid_local.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _socketGrid_remote
        //
        _socketGrid_remote.Name = "_socketGrid_remote";
        _socketGrid_remote.HeaderText = "IP và cổng đích";
        _socketGrid_remote.FillWeight = 18F;
        _socketGrid_remote.MinimumWidth = 120;
        _socketGrid_remote.ReadOnly = true;
        _socketGrid_remote.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _socketGrid_state
        //
        _socketGrid_state.Name = "_socketGrid_state";
        _socketGrid_state.HeaderText = "Trạng thái";
        _socketGrid_state.FillWeight = 12F;
        _socketGrid_state.MinimumWidth = 87;
        _socketGrid_state.ReadOnly = true;
        _socketGrid_state.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _socketGrid
        //
        _socketGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _socketGrid.Location = new Point(10, 46);
        _socketGrid.Name = "_socketGrid";
        _socketGrid.Size = new Size(988, 398);
        _socketGrid.TabIndex = 7;
        _socketGrid.VirtualMode = true;
        _socketGrid.ReadOnly = true;
        _socketGrid.AllowUserToAddRows = false;
        _socketGrid.AllowUserToDeleteRows = false;
        _socketGrid.AllowUserToResizeRows = false;
        _socketGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _socketGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _socketGrid.MultiSelect = false;
        _socketGrid.RowHeadersVisible = false;
        _socketGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _socketGrid.Columns.AddRange(new DataGridViewColumn[] { _socketGrid_device, _socketGrid_name, _socketGrid_pid, _socketGrid_protocol, _socketGrid_local, _socketGrid_remote, _socketGrid_state });
        //
        // _socketSummary
        //
        _socketSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _socketSummary.Location = new Point(10, 450);
        _socketSummary.Name = "_socketSummary";
        _socketSummary.Size = new Size(988, 26);
        _socketSummary.TabIndex = 8;
        _socketSummary.Text = "Đang chờ dữ liệu…";
        _socketSummary.AutoEllipsis = true;
        _socketSummary.TextAlign = ContentAlignment.MiddleLeft;
        _socketSummary.UseMnemonic = false;
        //
        // _scanTab
        //
        _scanTab.Location = new Point(4, 24);
        _scanTab.Name = "_scanTab";
        _scanTab.Size = new Size(1008, 484);
        _scanTab.TabIndex = 2;
        _scanTab.Text = "Quét cổng";
        _scanTab.UseVisualStyleBackColor = true;
        _scanTab.Controls.Add(_scanOptions);
        _scanTab.Controls.Add(_scanResults);
        _scanTab.Controls.Add(_scanProgress);
        _scanTab.Controls.Add(_lblScanStatus);
        //
        // _scanOptions
        //
        _scanOptions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _scanOptions.Location = new Point(8, 4);
        _scanOptions.Name = "_scanOptions";
        _scanOptions.Size = new Size(992, 96);
        _scanOptions.TabIndex = 0;
        _scanOptions.TabStop = false;
        _scanOptions.Text = "Phạm vi cổng TCP";
        _scanOptions.Controls.Add(_from);
        _scanOptions.Controls.Add(_numStartPort);
        _scanOptions.Controls.Add(_to);
        _scanOptions.Controls.Add(_numEndPort);
        _scanOptions.Controls.Add(_timeout);
        _scanOptions.Controls.Add(_numTimeout);
        _scanOptions.Controls.Add(_btnStartScan);
        _scanOptions.Controls.Add(_btnStopScan);
        _scanOptions.Controls.Add(_lblScanTarget);
        //
        // _targetHeading
        //
        _targetHeading.Location = new Point(12, 12);
        _targetHeading.Name = "_targetHeading";
        _targetHeading.Size = new Size(68, 23);
        _targetHeading.TabIndex = 0;
        _targetHeading.AutoEllipsis = true;
        _targetHeading.Text = "Thiết bị";
        _targetHeading.TextAlign = ContentAlignment.MiddleLeft;
        _targetHeading.UseMnemonic = false;
        //
        // _cmbScanDevice
        //
        _cmbScanDevice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _cmbScanDevice.Location = new Point(88, 12);
        _cmbScanDevice.Name = "_cmbScanDevice";
        _cmbScanDevice.Size = new Size(752, 23);
        _cmbScanDevice.TabIndex = 1;
        _cmbScanDevice.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbScanDevice.FormattingEnabled = true;
        //
        // _reloadScan
        //
        _reloadScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _reloadScan.Location = new Point(850, 9);
        _reloadScan.Name = "_reloadScan";
        _reloadScan.Size = new Size(170, 28);
        _reloadScan.TabIndex = 2;
        _reloadScan.Text = "Làm mới";
        _reloadScan.UseVisualStyleBackColor = true;
        //
        // _from
        //
        _from.Location = new Point(12, 25);
        _from.Name = "_from";
        _from.Size = new Size(69, 23);
        _from.TabIndex = 3;
        _from.AutoEllipsis = true;
        _from.Text = "Từ cổng";
        _from.TextAlign = ContentAlignment.MiddleLeft;
        _from.UseMnemonic = false;
        //
        // _numStartPort
        //
        _numStartPort.Location = new Point(88, 25);
        _numStartPort.Name = "_numStartPort";
        _numStartPort.Size = new Size(86, 23);
        _numStartPort.TabIndex = 4;
        _numStartPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _numStartPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numStartPort.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // _to
        //
        _to.Location = new Point(192, 25);
        _to.Name = "_to";
        _to.Size = new Size(77, 23);
        _to.TabIndex = 5;
        _to.AutoEllipsis = true;
        _to.Text = "Đến cổng";
        _to.TextAlign = ContentAlignment.MiddleLeft;
        _to.UseMnemonic = false;
        //
        // _numEndPort
        //
        _numEndPort.Location = new Point(275, 25);
        _numEndPort.Name = "_numEndPort";
        _numEndPort.Size = new Size(86, 23);
        _numEndPort.TabIndex = 6;
        _numEndPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _numEndPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numEndPort.Value = new decimal(new int[] { 10000, 0, 0, 0 });
        //
        // _timeout
        //
        _timeout.Location = new Point(380, 25);
        _timeout.Name = "_timeout";
        _timeout.Size = new Size(72, 23);
        _timeout.TabIndex = 7;
        _timeout.AutoEllipsis = true;
        _timeout.Text = "Chờ (ms)";
        _timeout.TextAlign = ContentAlignment.MiddleLeft;
        _timeout.UseMnemonic = false;
        //
        // _numTimeout
        //
        _numTimeout.Location = new Point(458, 25);
        _numTimeout.Name = "_numTimeout";
        _numTimeout.Size = new Size(86, 23);
        _numTimeout.TabIndex = 8;
        _numTimeout.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
        _numTimeout.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
        _numTimeout.Value = new decimal(new int[] { 500, 0, 0, 0 });
        //
        // _btnStartScan
        //
        _btnStartScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnStartScan.Location = new Point(764, 22);
        _btnStartScan.Name = "_btnStartScan";
        _btnStartScan.Size = new Size(104, 28);
        _btnStartScan.TabIndex = 9;
        _btnStartScan.Text = "Bắt đầu";
        _btnStartScan.UseVisualStyleBackColor = true;
        //
        // _btnStopScan
        //
        _btnStopScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnStopScan.Location = new Point(876, 22);
        _btnStopScan.Name = "_btnStopScan";
        _btnStopScan.Size = new Size(104, 28);
        _btnStopScan.TabIndex = 10;
        _btnStopScan.Text = "Dừng";
        _btnStopScan.UseVisualStyleBackColor = true;
        //
        // _lblScanTarget
        //
        _lblScanTarget.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblScanTarget.Location = new Point(12, 56);
        _lblScanTarget.Name = "_lblScanTarget";
        _lblScanTarget.Size = new Size(968, 30);
        _lblScanTarget.TabIndex = 11;
        _lblScanTarget.AutoEllipsis = true;
        _lblScanTarget.Text = "Chọn thiết bị đã xác thực hoặc máy này.";
        _lblScanTarget.TextAlign = ContentAlignment.MiddleLeft;
        _lblScanTarget.UseMnemonic = false;
        //
        // _scanResults
        //
        _scanResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _scanResults.Location = new Point(8, 105);
        _scanResults.Name = "_scanResults";
        _scanResults.Size = new Size(992, 310);
        _scanResults.TabIndex = 1;
        _scanResults.TabStop = false;
        _scanResults.Text = "Kết quả quét";
        _scanResults.Controls.Add(_scanSearchLabel);
        _scanResults.Controls.Add(_txtScanFilter);
        _scanResults.Controls.Add(_cmbScanStatus);
        _scanResults.Controls.Add(_clearScan);
        _scanResults.Controls.Add(_scanCount);
        _scanResults.Controls.Add(_exportScan);
        _scanResults.Controls.Add(_exportAllScan);
        _scanResults.Controls.Add(_scanGrid);
        //
        // _scanSearchLabel
        //
        _scanSearchLabel.Location = new Point(10, 26);
        _scanSearchLabel.Name = "_scanSearchLabel";
        _scanSearchLabel.Size = new Size(32, 23);
        _scanSearchLabel.TabIndex = 0;
        _scanSearchLabel.AutoEllipsis = true;
        _scanSearchLabel.Text = "Tìm";
        _scanSearchLabel.TextAlign = ContentAlignment.MiddleLeft;
        _scanSearchLabel.UseMnemonic = false;
        //
        // _txtScanFilter
        //
        _txtScanFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtScanFilter.Location = new Point(46, 26);
        _txtScanFilter.Name = "_txtScanFilter";
        _txtScanFilter.Size = new Size(337, 23);
        _txtScanFilter.TabIndex = 1;
        _txtScanFilter.MaxLength = 128;
        _txtScanFilter.PlaceholderText = "Cổng, PID, tiến trình, IP, dịch vụ";
        //
        // _cmbScanStatus
        //
        _cmbScanStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _cmbScanStatus.Location = new Point(392, 26);
        _cmbScanStatus.Name = "_cmbScanStatus";
        _cmbScanStatus.Size = new Size(124, 23);
        _cmbScanStatus.TabIndex = 2;
        _cmbScanStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbScanStatus.FormattingEnabled = true;
        //
        // _clearScan
        //
        _clearScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clearScan.Location = new Point(525, 23);
        _clearScan.Name = "_clearScan";
        _clearScan.Size = new Size(80, 28);
        _clearScan.TabIndex = 3;
        _clearScan.Text = "Xóa lọc";
        _clearScan.UseVisualStyleBackColor = true;
        //
        // _scanCount
        //
        _scanCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _scanCount.Location = new Point(613, 26);
        _scanCount.Name = "_scanCount";
        _scanCount.Size = new Size(112, 23);
        _scanCount.TabIndex = 4;
        _scanCount.AutoEllipsis = true;
        _scanCount.Text = "0/0 cổng";
        _scanCount.TextAlign = ContentAlignment.MiddleLeft;
        _scanCount.UseMnemonic = false;
        //
        // _exportScan
        //
        _exportScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _exportScan.Location = new Point(732, 23);
        _exportScan.Name = "_exportScan";
        _exportScan.Size = new Size(127, 28);
        _exportScan.TabIndex = 5;
        _exportScan.Text = "CSV đang hiện";
        _exportScan.UseVisualStyleBackColor = true;
        //
        // _exportAllScan
        //
        _exportAllScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _exportAllScan.Location = new Point(867, 23);
        _exportAllScan.Name = "_exportAllScan";
        _exportAllScan.Size = new Size(115, 28);
        _exportAllScan.TabIndex = 6;
        _exportAllScan.Text = "CSV tất cả";
        _exportAllScan.UseVisualStyleBackColor = true;
        //
        // _scanGrid_target
        //
        _scanGrid_target.Name = "_scanGrid_target";
        _scanGrid_target.HeaderText = "Thiết bị";
        _scanGrid_target.FillWeight = 16F;
        _scanGrid_target.MinimumWidth = 55;
        _scanGrid_target.ReadOnly = true;
        _scanGrid_target.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _scanGrid_port
        //
        _scanGrid_port.Name = "_scanGrid_port";
        _scanGrid_port.HeaderText = "Cổng TCP";
        _scanGrid_port.FillWeight = 9F;
        _scanGrid_port.MinimumWidth = 55;
        _scanGrid_port.ReadOnly = true;
        _scanGrid_port.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _scanGrid_process
        //
        _scanGrid_process.Name = "_scanGrid_process";
        _scanGrid_process.HeaderText = "Tiến trình";
        _scanGrid_process.FillWeight = 19F;
        _scanGrid_process.MinimumWidth = 105;
        _scanGrid_process.ReadOnly = true;
        _scanGrid_process.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _scanGrid_pid
        //
        _scanGrid_pid.Name = "_scanGrid_pid";
        _scanGrid_pid.HeaderText = "PID";
        _scanGrid_pid.FillWeight = 8F;
        _scanGrid_pid.MinimumWidth = 56;
        _scanGrid_pid.ReadOnly = true;
        _scanGrid_pid.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _scanGrid_address
        //
        _scanGrid_address.Name = "_scanGrid_address";
        _scanGrid_address.HeaderText = "Địa chỉ lắng nghe";
        _scanGrid_address.FillWeight = 17F;
        _scanGrid_address.MinimumWidth = 105;
        _scanGrid_address.ReadOnly = true;
        _scanGrid_address.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _scanGrid_service
        //
        _scanGrid_service.Name = "_scanGrid_service";
        _scanGrid_service.HeaderText = "Dịch vụ gợi ý";
        _scanGrid_service.FillWeight = 13F;
        _scanGrid_service.MinimumWidth = 55;
        _scanGrid_service.ReadOnly = true;
        _scanGrid_service.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _scanGrid_status
        //
        _scanGrid_status.Name = "_scanGrid_status";
        _scanGrid_status.HeaderText = "Trạng thái";
        _scanGrid_status.FillWeight = 10F;
        _scanGrid_status.MinimumWidth = 55;
        _scanGrid_status.ReadOnly = true;
        _scanGrid_status.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _scanGrid_latency
        //
        _scanGrid_latency.Name = "_scanGrid_latency";
        _scanGrid_latency.HeaderText = "Độ trễ (ms)";
        _scanGrid_latency.FillWeight = 9F;
        _scanGrid_latency.MinimumWidth = 55;
        _scanGrid_latency.ReadOnly = true;
        _scanGrid_latency.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _scanGrid
        //
        _scanGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _scanGrid.Location = new Point(10, 61);
        _scanGrid.Name = "_scanGrid";
        _scanGrid.Size = new Size(972, 239);
        _scanGrid.TabIndex = 7;
        _scanGrid.VirtualMode = true;
        _scanGrid.AllowUserToAddRows = false;
        _scanGrid.AllowUserToDeleteRows = false;
        _scanGrid.AllowUserToResizeRows = false;
        _scanGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _scanGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _scanGrid.MultiSelect = false;
        _scanGrid.ReadOnly = true;
        _scanGrid.RowHeadersVisible = false;
        _scanGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _scanGrid.Columns.AddRange(new DataGridViewColumn[] { _scanGrid_target, _scanGrid_port, _scanGrid_process, _scanGrid_pid, _scanGrid_address, _scanGrid_service, _scanGrid_status, _scanGrid_latency });
        //
        // _scanProgress
        //
        _scanProgress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _scanProgress.Location = new Point(8, 423);
        _scanProgress.Name = "_scanProgress";
        _scanProgress.Size = new Size(992, 14);
        _scanProgress.TabIndex = 2;
        //
        // _lblScanStatus
        //
        _lblScanStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _lblScanStatus.Location = new Point(10, 441);
        _lblScanStatus.Name = "_lblScanStatus";
        _lblScanStatus.Size = new Size(988, 34);
        _lblScanStatus.TabIndex = 3;
        _lblScanStatus.AutoEllipsis = true;
        _lblScanStatus.Text = "Sẵn sàng";
        _lblScanStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblScanStatus.UseMnemonic = false;
        //
        // _securityTab
        //
        _securityTab.Location = new Point(4, 24);
        _securityTab.Name = "_securityTab";
        _securityTab.Size = new Size(1032, 566);
        _securityTab.TabIndex = 5;
        _securityTab.Text = "Bảo mật";
        _securityTab.UseVisualStyleBackColor = true;
        _securityTab.Controls.Add(_pairing);
        _securityTab.Controls.Add(_securityEndpoint);
        _securityTab.Controls.Add(_securitySplit);
        //
        // _invite
        //
        _invite.Location = new Point(12, 21);
        _invite.Name = "_invite";
        _invite.Size = new Size(158, 28);
        _invite.TabIndex = 0;
        _invite.Text = "Tạo lời mời…";
        _invite.UseVisualStyleBackColor = true;
        //
        // _showPins
        //
        _showPins.Location = new Point(400, 22);
        _showPins.Name = "_showPins";
        _showPins.Size = new Size(171, 26);
        _showPins.TabIndex = 2;
        _showPins.Text = "Nâng cao (SHA-256)";
        //
        // _pairToggle
        //
        _pairToggle.Location = new Point(178, 21);
        _pairToggle.Name = "_pairToggle";
        _pairToggle.Size = new Size(215, 28);
        _pairToggle.TabIndex = 1;
        _pairToggle.Text = "Mở ghép nối (2 phút)";
        _pairToggle.UseVisualStyleBackColor = true;
        //
        // _pairYes
        //
        _pairYes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _pairYes.Location = new Point(721, 55);
        _pairYes.Name = "_pairYes";
        _pairYes.Size = new Size(148, 28);
        _pairYes.TabIndex = 11;
        _pairYes.Text = "Mã trùng, duyệt";
        _pairYes.UseVisualStyleBackColor = true;
        _pairYes.Enabled = false;
        //
        // _pairNo
        //
        _pairNo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _pairNo.Location = new Point(879, 55);
        _pairNo.Name = "_pairNo";
        _pairNo.Size = new Size(121, 28);
        _pairNo.TabIndex = 12;
        _pairNo.Text = "Từ chối";
        _pairNo.UseVisualStyleBackColor = true;
        _pairNo.Enabled = false;
        //
        // _pairing
        //
        _pairing.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _pairing.Location = new Point(10, 9);
        _pairing.Name = "_pairing";
        _pairing.Size = new Size(1012, 156);
        _pairing.TabIndex = 0;
        _pairing.TabStop = false;
        _pairing.Text = "Ghép nối Client • Chỉ gửi lời mời qua kênh riêng cho thiết bị tin cậy";
        _pairing.Controls.Add(_pairNo);
        _pairing.Controls.Add(_pairYes);
        _pairing.Controls.Add(_pairToggle);
        _pairing.Controls.Add(_pinHeading);
        _pairing.Controls.Add(_serverPin);
        _pairing.Controls.Add(_copyPin);
        _pairing.Controls.Add(_peerLabel);
        _pairing.Controls.Add(_peerName);
        _pairing.Controls.Add(_invite);
        _pairing.Controls.Add(_showPins);
        _pairing.Controls.Add(_peerPinLabel);
        _pairing.Controls.Add(_peerPin);
        _pairing.Controls.Add(_approve);
        _pairing.Controls.Add(_securityStatus);
        //
        // _pinHeading
        //
        _pinHeading.Location = new Point(12, 90);
        _pinHeading.Name = "_pinHeading";
        _pinHeading.Size = new Size(114, 23);
        _pinHeading.TabIndex = 0;
        _pinHeading.AutoEllipsis = true;
        _pinHeading.Text = "Mã máy chủ";
        _pinHeading.TextAlign = ContentAlignment.MiddleLeft;
        _pinHeading.UseMnemonic = false;
        //
        // _serverPin
        //
        _serverPin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _serverPin.Location = new Point(137, 90);
        _serverPin.Name = "_serverPin";
        _serverPin.Size = new Size(725, 23);
        _serverPin.TabIndex = 1;
        _serverPin.ReadOnly = true;
        //
        // _copyPin
        //
        _copyPin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _copyPin.Location = new Point(872, 87);
        _copyPin.Name = "_copyPin";
        _copyPin.Size = new Size(128, 28);
        _copyPin.TabIndex = 2;
        _copyPin.Text = "Sao chép";
        _copyPin.UseVisualStyleBackColor = true;
        //
        // _peerLabel
        //
        _peerLabel.Location = new Point(575, 24);
        _peerLabel.Name = "_peerLabel";
        _peerLabel.Size = new Size(93, 23);
        _peerLabel.TabIndex = 3;
        _peerLabel.AutoEllipsis = true;
        _peerLabel.Text = "Bí danh";
        _peerLabel.TextAlign = ContentAlignment.MiddleLeft;
        _peerLabel.UseMnemonic = false;
        //
        // _peerName
        //
        _peerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _peerName.Location = new Point(670, 24);
        _peerName.Name = "_peerName";
        _peerName.Size = new Size(330, 23);
        _peerName.TabIndex = 4;
        _peerName.MaxLength = 48;
        _peerName.PlaceholderText = "Tùy chọn khi duyệt bằng mã";
        //
        // _peerPinLabel
        //
        _peerPinLabel.Location = new Point(12, 123);
        _peerPinLabel.Name = "_peerPinLabel";
        _peerPinLabel.Size = new Size(114, 23);
        _peerPinLabel.TabIndex = 6;
        _peerPinLabel.AutoEllipsis = true;
        _peerPinLabel.Text = "Mã thủ công";
        _peerPinLabel.TextAlign = ContentAlignment.MiddleLeft;
        _peerPinLabel.UseMnemonic = false;
        //
        // _peerPin
        //
        _peerPin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _peerPin.Location = new Point(137, 123);
        _peerPin.Name = "_peerPin";
        _peerPin.Size = new Size(725, 23);
        _peerPin.TabIndex = 7;
        _peerPin.PlaceholderText = "Tùy chọn nâng cao • Dán mã SHA-256 của Client";
        //
        // _approve
        //
        _approve.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _approve.Location = new Point(872, 120);
        _approve.Name = "_approve";
        _approve.Size = new Size(128, 28);
        _approve.TabIndex = 8;
        _approve.Text = "Duyệt mã dài";
        _approve.UseVisualStyleBackColor = true;
        //
        // _securityStatus
        //
        _securityStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _securityStatus.Location = new Point(12, 53);
        _securityStatus.Name = "_securityStatus";
        _securityStatus.Size = new Size(702, 32);
        _securityStatus.TabIndex = 9;
        _securityStatus.AutoEllipsis = true;
        _securityStatus.Text = "Khởi động Server ở tab Client để nhận yêu cầu ghép nối.";
        _securityStatus.TextAlign = ContentAlignment.MiddleLeft;
        _securityStatus.UseMnemonic = false;
        //
        // _securityEndpoint
        //
        _securityEndpoint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _securityEndpoint.Location = new Point(12, 169);
        _securityEndpoint.Name = "_securityEndpoint";
        _securityEndpoint.Size = new Size(1008, 33);
        _securityEndpoint.TabIndex = 1;
        _securityEndpoint.AutoEllipsis = true;
        _securityEndpoint.Text = "Chưa bật nhận Client.";
        _securityEndpoint.TextAlign = ContentAlignment.MiddleLeft;
        _securityEndpoint.UseMnemonic = false;
        //
        // _securitySplit
        //
        _securitySplit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _securitySplit.Location = new Point(10, 205);
        _securitySplit.Name = "_securitySplit";
        _securitySplit.Size = new Size(1012, 350);
        _securitySplit.TabIndex = 2;
        _securitySplit.SplitterDistance = 536;
        _securitySplit.Panel1MinSize = 325;
        _securitySplit.Panel2MinSize = 325;
        _securitySplit.Panel1.Controls.Add(_trustedGroup);
        _securitySplit.Panel2.Controls.Add(_auditGroup);
        //
        // _trustedGroup
        //
        _trustedGroup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _trustedGroup.Location = new Point(0, 0);
        _trustedGroup.Name = "_trustedGroup";
        _trustedGroup.Size = new Size(536, 350);
        _trustedGroup.TabIndex = 0;
        _trustedGroup.TabStop = false;
        _trustedGroup.Text = "Thiết bị được phép";
        _trustedGroup.Controls.Add(_trustSearchLabel);
        _trustedGroup.Controls.Add(_trustFilter);
        _trustedGroup.Controls.Add(_trustMode);
        _trustedGroup.Controls.Add(_clearTrust);
        _trustedGroup.Controls.Add(_trustGrid);
        _trustedGroup.Controls.Add(_trustCount);
        _trustedGroup.Controls.Add(_revoke);
        //
        // _trustSearchLabel
        //
        _trustSearchLabel.Location = new Point(10, 24);
        _trustSearchLabel.Name = "_trustSearchLabel";
        _trustSearchLabel.Size = new Size(32, 23);
        _trustSearchLabel.TabIndex = 0;
        _trustSearchLabel.AutoEllipsis = true;
        _trustSearchLabel.Text = "Tìm";
        _trustSearchLabel.TextAlign = ContentAlignment.MiddleLeft;
        _trustSearchLabel.UseMnemonic = false;
        //
        // _trustFilter
        //
        _trustFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _trustFilter.Location = new Point(46, 24);
        _trustFilter.Name = "_trustFilter";
        _trustFilter.Size = new Size(268, 23);
        _trustFilter.TabIndex = 1;
        _trustFilter.MaxLength = 128;
        _trustFilter.PlaceholderText = "Tìm tên hoặc mã SHA-256";
        _trustFilter.AccessibleName = "Tìm tên hoặc mã SHA-256";
        //
        // _trustMode
        //
        _trustMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _trustMode.Location = new Point(323, 24);
        _trustMode.Name = "_trustMode";
        _trustMode.Size = new Size(114, 23);
        _trustMode.TabIndex = 2;
        _trustMode.DropDownStyle = ComboBoxStyle.DropDownList;
        _trustMode.FormattingEnabled = true;
        //
        // _clearTrust
        //
        _clearTrust.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clearTrust.Location = new Point(446, 21);
        _clearTrust.Name = "_clearTrust";
        _clearTrust.Size = new Size(80, 28);
        _clearTrust.TabIndex = 3;
        _clearTrust.Text = "Xóa lọc";
        _clearTrust.UseVisualStyleBackColor = true;
        //
        // _trustGrid_label
        //
        _trustGrid_label.Name = "_trustGrid_label";
        _trustGrid_label.HeaderText = "Tên quản lý";
        _trustGrid_label.FillWeight = 36F;
        _trustGrid_label.MinimumWidth = 82;
        _trustGrid_label.ReadOnly = true;
        _trustGrid_label.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _trustGrid_status
        //
        _trustGrid_status.Name = "_trustGrid_status";
        _trustGrid_status.HeaderText = "Trạng thái";
        _trustGrid_status.FillWeight = 22F;
        _trustGrid_status.MinimumWidth = 79;
        _trustGrid_status.ReadOnly = true;
        _trustGrid_status.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _trustGrid_approved
        //
        _trustGrid_approved.Name = "_trustGrid_approved";
        _trustGrid_approved.HeaderText = "Ngày duyệt";
        _trustGrid_approved.FillWeight = 23F;
        _trustGrid_approved.MinimumWidth = 86;
        _trustGrid_approved.ReadOnly = true;
        _trustGrid_approved.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _trustGrid_pin
        //
        _trustGrid_pin.Name = "_trustGrid_pin";
        _trustGrid_pin.HeaderText = "Mã SHA-256";
        _trustGrid_pin.FillWeight = 31F;
        _trustGrid_pin.MinimumWidth = 100;
        _trustGrid_pin.ReadOnly = true;
        _trustGrid_pin.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _trustGrid
        //
        _trustGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _trustGrid.Location = new Point(10, 57);
        _trustGrid.Name = "_trustGrid";
        _trustGrid.Size = new Size(516, 246);
        _trustGrid.TabIndex = 4;
        _trustGrid.VirtualMode = true;
        _trustGrid.AllowUserToAddRows = false;
        _trustGrid.AllowUserToDeleteRows = false;
        _trustGrid.AllowUserToResizeRows = false;
        _trustGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _trustGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _trustGrid.MultiSelect = false;
        _trustGrid.ReadOnly = true;
        _trustGrid.RowHeadersVisible = false;
        _trustGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _trustGrid.Columns.AddRange(new DataGridViewColumn[] { _trustGrid_label, _trustGrid_status, _trustGrid_approved, _trustGrid_pin });
        //
        // _trustCount
        //
        _trustCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _trustCount.Location = new Point(10, 311);
        _trustCount.Name = "_trustCount";
        _trustCount.Size = new Size(319, 23);
        _trustCount.TabIndex = 5;
        _trustCount.AutoEllipsis = true;
        _trustCount.Text = "0/0 thiết bị";
        _trustCount.TextAlign = ContentAlignment.MiddleLeft;
        _trustCount.UseMnemonic = false;
        //
        // _revoke
        //
        _revoke.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _revoke.Location = new Point(338, 309);
        _revoke.Name = "_revoke";
        _revoke.Size = new Size(188, 28);
        _revoke.TabIndex = 6;
        _revoke.Text = "Thu hồi quyền gửi dữ liệu";
        _revoke.UseVisualStyleBackColor = true;
        //
        // _auditGroup
        //
        _auditGroup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _auditGroup.Location = new Point(0, 0);
        _auditGroup.Name = "_auditGroup";
        _auditGroup.Size = new Size(472, 350);
        _auditGroup.TabIndex = 0;
        _auditGroup.TabStop = false;
        _auditGroup.Text = "Nhật ký trong phiên";
        _auditGroup.Controls.Add(_auditSearchLabel);
        _auditGroup.Controls.Add(_auditFilter);
        _auditGroup.Controls.Add(_auditMode);
        _auditGroup.Controls.Add(_clearAudit);
        _auditGroup.Controls.Add(_audit);
        _auditGroup.Controls.Add(_auditCount);
        //
        // _auditSearchLabel
        //
        _auditSearchLabel.Location = new Point(10, 24);
        _auditSearchLabel.Name = "_auditSearchLabel";
        _auditSearchLabel.Size = new Size(32, 23);
        _auditSearchLabel.TabIndex = 0;
        _auditSearchLabel.AutoEllipsis = true;
        _auditSearchLabel.Text = "Tìm";
        _auditSearchLabel.TextAlign = ContentAlignment.MiddleLeft;
        _auditSearchLabel.UseMnemonic = false;
        //
        // _auditFilter
        //
        _auditFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _auditFilter.Location = new Point(46, 24);
        _auditFilter.Name = "_auditFilter";
        _auditFilter.Size = new Size(184, 23);
        _auditFilter.TabIndex = 1;
        _auditFilter.MaxLength = 128;
        _auditFilter.PlaceholderText = "Tìm giờ, tên, IP hoặc sự kiện";
        _auditFilter.AccessibleName = "Tìm giờ, tên, IP hoặc sự kiện";
        //
        // _auditMode
        //
        _auditMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _auditMode.Location = new Point(239, 24);
        _auditMode.Name = "_auditMode";
        _auditMode.Size = new Size(134, 23);
        _auditMode.TabIndex = 2;
        _auditMode.DropDownStyle = ComboBoxStyle.DropDownList;
        _auditMode.FormattingEnabled = true;
        //
        // _clearAudit
        //
        _clearAudit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clearAudit.Location = new Point(382, 21);
        _clearAudit.Name = "_clearAudit";
        _clearAudit.Size = new Size(80, 28);
        _clearAudit.TabIndex = 3;
        _clearAudit.Text = "Xóa lọc";
        _clearAudit.UseVisualStyleBackColor = true;
        //
        // _audit
        //
        _audit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _audit.Location = new Point(10, 57);
        _audit.Name = "_audit";
        _audit.Size = new Size(452, 246);
        _audit.TabIndex = 4;
        _audit.HorizontalScrollbar = true;
        _audit.IntegralHeight = false;
        //
        // _auditCount
        //
        _auditCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _auditCount.Location = new Point(10, 311);
        _auditCount.Name = "_auditCount";
        _auditCount.Size = new Size(452, 23);
        _auditCount.TabIndex = 5;
        _auditCount.AutoEllipsis = true;
        _auditCount.Text = "0/0 sự kiện";
        _auditCount.TextAlign = ContentAlignment.MiddleLeft;
        _auditCount.UseMnemonic = false;
        //
        // _lblServerStatus
        //
        _lblServerStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _lblServerStatus.Location = new Point(10, 611);
        _lblServerStatus.Name = "_lblServerStatus";
        _lblServerStatus.Size = new Size(1040, 23);
        _lblServerStatus.TabIndex = 1;
        _lblServerStatus.AutoEllipsis = true;
        _lblServerStatus.Text = "Đang đo tại máy chủ • Chưa bật nhận Client.";
        _lblServerStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblServerStatus.UseMnemonic = false;
        _lblServerStatus.BorderStyle = BorderStyle.Fixed3D;
        //
        // ServerForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1060, 642);
        Controls.Add(_tabs);
        Controls.Add(_lblServerStatus);
        MinimumSize = new Size(895, 556);
        Name = "ServerForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Network Monitor - Server";
        _auditGroup.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_trustGrid).EndInit();
        _trustedGroup.ResumeLayout(false);
        _securitySplit.Panel2.ResumeLayout(false);
        _securitySplit.Panel1.ResumeLayout(false);
        _securitySplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_securitySplit).EndInit();
        _pairing.ResumeLayout(false);
        _securityTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_scanGrid).EndInit();
        _scanResults.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_numTimeout).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numEndPort).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numStartPort).EndInit();
        _scanOptions.ResumeLayout(false);
        _scanTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_socketGrid).EndInit();
        _socketPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_processGrid).EndInit();
        _processPage.ResumeLayout(false);
        _activityTabs.ResumeLayout(false);
        _activityTab.ResumeLayout(false);
        _pingHistory.ResumeLayout(false);
        _bandwidthHistory.ResumeLayout(false);
        _chartSplit.Panel2.ResumeLayout(false);
        _chartSplit.Panel1.ResumeLayout(false);
        _chartSplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_chartSplit).EndInit();
        ((System.ComponentModel.ISupportInitialize)_statsGrid).EndInit();
        _statsGroup.ResumeLayout(false);
        _statsSplit.Panel2.ResumeLayout(false);
        _statsSplit.Panel1.ResumeLayout(false);
        _statsSplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_statsSplit).EndInit();
        _statsTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_wifiGrid).EndInit();
        _wifiDevices.ResumeLayout(false);
        _wifiConfig.ResumeLayout(false);
        _hotspotTab.ResumeLayout(false);
        _chartGroup.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_networkGrid).EndInit();
        _detailSplit.Panel2.ResumeLayout(false);
        _detailSplit.Panel1.ResumeLayout(false);
        _detailSplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_detailSplit).EndInit();
        _networkTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_connectionsGrid).EndInit();
        _connectionTab.ResumeLayout(false);
        _clientDetails.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_devicesGrid).EndInit();
        _devicesGroup.ResumeLayout(false);
        _clientSplit.Panel2.ResumeLayout(false);
        _clientSplit.Panel1.ResumeLayout(false);
        _clientSplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_clientSplit).EndInit();
        ((System.ComponentModel.ISupportInitialize)_port).EndInit();
        _networkSettings.ResumeLayout(false);
        _clientTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_overviewGrid).EndInit();
        _deviceList.ResumeLayout(false);
        _wifiMetrics.ResumeLayout(false);
        _wifiSummary.ResumeLayout(false);
        _serverMetrics.ResumeLayout(false);
        _serverSummary.ResumeLayout(false);
        _summaryLayout.ResumeLayout(false);
        _overviewTab.ResumeLayout(false);
        _tabs.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button _pairNo;

    private Button _pairYes;

    private Button _pairToggle;

    private Button _wifiDetails;


    private ComboBox _statsAdapter;

    private Label _cardHeading;

    private TabControl _tabs;
    private TabPage _overviewTab;
    private TableLayoutPanel _summaryLayout;
    private GroupBox _serverSummary;
    private TableLayoutPanel _serverMetrics;
    private Label _appCountCaption;
    private Label _appCount;
    private Label _serverConnectionCountCaption;
    private Label _serverConnectionCount;
    private Label _serverDownloadCaption;
    private Label _serverDownload;
    private Label _serverUploadCaption;
    private Label _serverUpload;
    private Label _localOverview;
    private GroupBox _wifiSummary;
    private TableLayoutPanel _wifiMetrics;
    private Label _wifiStateValueCaption;
    private Label _wifiStateValue;
    private Label _hotspotCountCaption;
    private Label _hotspotCount;
    private Label _hotspotDownloadCaption;
    private Label _hotspotDownload;
    private Label _hotspotUploadCaption;
    private Label _hotspotUpload;
    private Label _hotspotOverview;
    private Panel _deviceList;
    private Label _deviceTitle;
    private Label _overviewSearchLabel;
    private TextBox _overviewFilter;
    private ComboBox _overviewMode;
    private Button _clearOverview;
    private Label _overviewCount;
    private DataGridViewTextBoxColumn _overviewGrid_name;
    private DataGridViewTextBoxColumn _overviewGrid_ip;
    private DataGridViewTextBoxColumn _overviewGrid_mode;
    private DataGridViewTextBoxColumn _overviewGrid_verified;
    private DataGridViewTextBoxColumn _overviewGrid_down;
    private DataGridViewTextBoxColumn _overviewGrid_up;
    private DataGridViewTextBoxColumn _overviewGrid_since;
    private DataGridViewTextBoxColumn _overviewGrid_adapter;
    private DataGridView _overviewGrid;
    private Label _overviewNote;
    private Button _refreshOverview;
    private Button _openClients;
    private Button _openWifi;
    private Button _exportOverview;
    private TabPage _clientTab;
    private GroupBox _networkSettings;
    private Label _bindLabel;
    private ComboBox _bind;
    private Button _reloadIps;
    private Label _portLabel;
    private NumericUpDown _port;
    private Label _allowedLabel;
    private TextBox _allowed;
    private Button _start;
    private CheckBox _autoStart;
    private SplitContainer _clientSplit;
    private GroupBox _devicesGroup;
    private Label _deviceSearchLabel;
    private TextBox _deviceFilter;
    private Button _clearDevice;
    private Label _deviceCount;
    private Button _exportAllConnections;
    private Button _disconnect;
    private DataGridViewTextBoxColumn _devicesGrid_machine;
    private DataGridViewTextBoxColumn _devicesGrid_user;
    private DataGridViewTextBoxColumn _devicesGrid_ip;
    private DataGridViewTextBoxColumn _devicesGrid_adapter;
    private DataGridViewTextBoxColumn _devicesGrid_download;
    private DataGridViewTextBoxColumn _devicesGrid_upload;
    private DataGridViewTextBoxColumn _devicesGrid_connections;
    private DataGridViewTextBoxColumn _devicesGrid_ping;
    private DataGridViewTextBoxColumn _devicesGrid_seen;
    private DataGridView _devicesGrid;
    private Label _lblSelectedInfo;
    private TabControl _clientDetails;
    private TabPage _connectionTab;
    private Label _connectionSearchLabel;
    private TextBox _connectionFilter;
    private ComboBox _connectionProtocol;
    private ComboBox _connectionState;
    private Button _clearConnection;
    private Button _exportConnections;
    private DataGridViewTextBoxColumn _connectionsGrid_process;
    private DataGridViewTextBoxColumn _connectionsGrid_pid;
    private DataGridViewTextBoxColumn _connectionsGrid_protocol;
    private DataGridViewTextBoxColumn _connectionsGrid_local;
    private DataGridViewTextBoxColumn _connectionsGrid_remote;
    private DataGridViewTextBoxColumn _connectionsGrid_state;
    private DataGridView _connectionsGrid;
    private Label _connectionCount;
    private TabPage _networkTab;
    private SplitContainer _detailSplit;
    private DataGridViewTextBoxColumn _networkGrid_metric;
    private DataGridViewTextBoxColumn _networkGrid_value;
    private DataGridView _networkGrid;
    private GroupBox _chartGroup;
    private ScottPlot.WinForms.FormsPlot _plot;
    private TabPage _hotspotTab;
    private GroupBox _wifiConfig;
    private Label _wifiStatus;
    private Button _refreshWifi;
    private Button _toggleWifi;
    private Label _ssidLabel;
    private TextBox _ssid;
    private Label _passLabel;
    private TextBox _password;
    private Button _saveWifi;
    private Label _wifiGuide;
    private GroupBox _wifiDevices;
    private Label _wifiSearchLabel;
    private TextBox _wifiFilter;
    private ComboBox _wifiMode;
    private Button _clearWifi;
    private Label _wifiCount;
    private DataGridViewTextBoxColumn _wifiGrid_name;
    private DataGridViewTextBoxColumn _wifiGrid_ip;
    private DataGridViewTextBoxColumn _wifiGrid_mac;
    private DataGridViewTextBoxColumn _wifiGrid_status;
    private DataGridViewTextBoxColumn _wifiGrid_first;
    private DataGridViewTextBoxColumn _wifiGrid_last;
    private DataGridViewTextBoxColumn _wifiGrid_duration;
    private DataGridViewTextBoxColumn _wifiGrid_client;
    private DataGridViewTextBoxColumn _wifiGrid_down;
    private DataGridViewTextBoxColumn _wifiGrid_up;
    private DataGridView _wifiGrid;
    private Label _wifiNotice;
    private Label _wifiTraffic;
    private Button _wifiTotals;
    private TabPage _statsTab;
    private Label _statsHeading;
    private ComboBox _statsClient;
    private Label _lblStatsClient;
    private SplitContainer _statsSplit;
    private GroupBox _statsGroup;
    private DataGridViewTextBoxColumn _statsGrid_metric;
    private DataGridViewTextBoxColumn _statsGrid_value;
    private DataGridView _statsGrid;
    private SplitContainer _chartSplit;
    private GroupBox _bandwidthHistory;
    private ScottPlot.WinForms.FormsPlot _statsBandwidthPlot;
    private GroupBox _pingHistory;
    private ScottPlot.WinForms.FormsPlot _statsPingPlot;
    private TabPage _activityTab;
    private TabControl _activityTabs;
    private TabPage _processPage;
    private Label _processLabel;
    private TextBox _processSearch;
    private ComboBox _processMode;
    private Button _processClear;
    private Button _showSockets;
    private Button _processExport;
    private DataGridViewTextBoxColumn _processGrid_device;
    private DataGridViewTextBoxColumn _processGrid_name;
    private DataGridViewTextBoxColumn _processGrid_pid;
    private DataGridViewTextBoxColumn _processGrid_tcp;
    private DataGridViewTextBoxColumn _processGrid_udp;
    private DataGridViewTextBoxColumn _processGrid_listen;
    private DataGridViewTextBoxColumn _processGrid_status;
    private DataGridView _processGrid;
    private Label _processSummary;
    private TabPage _socketPage;
    private Label _socketLabel;
    private TextBox _socketSearch;
    private ComboBox _socketMode;
    private ComboBox _socketState;
    private Button _socketClear;
    private Button _socketExport;
    private DataGridViewTextBoxColumn _socketGrid_device;
    private DataGridViewTextBoxColumn _socketGrid_name;
    private DataGridViewTextBoxColumn _socketGrid_pid;
    private DataGridViewTextBoxColumn _socketGrid_protocol;
    private DataGridViewTextBoxColumn _socketGrid_local;
    private DataGridViewTextBoxColumn _socketGrid_remote;
    private DataGridViewTextBoxColumn _socketGrid_state;
    private DataGridView _socketGrid;
    private Label _socketSummary;
    private DataGridViewTextBoxColumn _scanGrid_process;
    private DataGridViewTextBoxColumn _scanGrid_pid;
    private DataGridViewTextBoxColumn _scanGrid_address;
    private TabPage _scanTab;
    private GroupBox _scanOptions;
    private Label _targetHeading;
    private ComboBox _cmbScanDevice;
    private Button _reloadScan;
    private Label _from;
    private NumericUpDown _numStartPort;
    private Label _to;
    private NumericUpDown _numEndPort;
    private Label _timeout;
    private NumericUpDown _numTimeout;
    private Button _btnStartScan;
    private Button _btnStopScan;
    private Label _lblScanTarget;
    private GroupBox _scanResults;
    private Label _scanSearchLabel;
    private TextBox _txtScanFilter;
    private ComboBox _cmbScanStatus;
    private Button _clearScan;
    private Label _scanCount;
    private Button _exportScan;
    private Button _exportAllScan;
    private DataGridViewTextBoxColumn _scanGrid_target;
    private DataGridViewTextBoxColumn _scanGrid_port;
    private DataGridViewTextBoxColumn _scanGrid_service;
    private DataGridViewTextBoxColumn _scanGrid_status;
    private DataGridViewTextBoxColumn _scanGrid_latency;
    private DataGridView _scanGrid;
    private ProgressBar _scanProgress;
    private Label _lblScanStatus;
    private TabPage _securityTab;
    private GroupBox _pairing;
    private Label _pinHeading;
    private TextBox _serverPin;
    private Button _copyPin;
    private Label _peerLabel;
    private TextBox _peerName;
    private Button _invite;
    private CheckBox _showPins;
    private Label _peerPinLabel;
    private TextBox _peerPin;
    private Button _approve;
    private Label _securityStatus;
    private Label _securityEndpoint;
    private SplitContainer _securitySplit;
    private GroupBox _trustedGroup;
    private Label _trustSearchLabel;
    private TextBox _trustFilter;
    private ComboBox _trustMode;
    private Button _clearTrust;
    private DataGridViewTextBoxColumn _trustGrid_label;
    private DataGridViewTextBoxColumn _trustGrid_status;
    private DataGridViewTextBoxColumn _trustGrid_approved;
    private DataGridViewTextBoxColumn _trustGrid_pin;
    private DataGridView _trustGrid;
    private Label _trustCount;
    private Button _revoke;
    private GroupBox _auditGroup;
    private Label _auditSearchLabel;
    private TextBox _auditFilter;
    private ComboBox _auditMode;
    private Button _clearAudit;
    private ListBox _audit;
    private Label _auditCount;
    private Label _lblServerStatus;
}

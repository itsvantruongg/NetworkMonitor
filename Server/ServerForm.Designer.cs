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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        frame = new TableLayoutPanel();
        _tabs = new TabControl();
        overviewPage = new TabPage();
        overviewLayout = new TableLayoutPanel();
        serverGroup = new GroupBox();
        serverTotals = new TableLayoutPanel();
        _serverInfo = new Label();
        _serverStatsButton = new Button();
        serverDownloadLabel = new Label();
        serverUploadLabel = new Label();
        serverPingLabel = new Label();
        serverTcpLabel = new Label();
        _serverDownload = new Label();
        _serverUpload = new Label();
        _serverPing = new Label();
        _serverTcp = new Label();
        _serverDownloaded = new Label();
        _serverUploaded = new Label();
        _serverGateway = new Label();
        serverTcpScope = new Label();
        overviewGroup = new GroupBox();
        clientTotals = new TableLayoutPanel();
        metric0 = new TableLayoutPanel();
        caption0 = new Label();
        _lblDeviceCount = new Label();
        metric1 = new TableLayoutPanel();
        caption1 = new Label();
        _lblTotalDownload = new Label();
        metric2 = new TableLayoutPanel();
        caption2 = new Label();
        _lblTotalUpload = new Label();
        metric3 = new TableLayoutPanel();
        caption3 = new Label();
        _lblTotalConnections = new Label();
        devicesGroup = new GroupBox();
        devicesLayout = new TableLayoutPanel();
        deviceTools = new Panel();
        findDeviceLabel = new Label();
        _clientSearch = new TextBox();
        clearClients = new Button();
        refreshClients = new Button();
        _allCsv = new Button();
        _disconnect = new Button();
        _devicesGrid = new DataGridView();
        devicesGridMachine = new DataGridViewTextBoxColumn();
        devicesGridUser = new DataGridViewTextBoxColumn();
        devicesGridIp = new DataGridViewTextBoxColumn();
        devicesGridAdapter = new DataGridViewTextBoxColumn();
        devicesGridDownload = new DataGridViewTextBoxColumn();
        devicesGridUpload = new DataGridViewTextBoxColumn();
        devicesGridPing = new DataGridViewTextBoxColumn();
        devicesGridConnections = new DataGridViewTextBoxColumn();
        devicesGridSeen = new DataGridViewTextBoxColumn();
        detailsLayout = new TableLayoutPanel();
        selectedGroup = new GroupBox();
        selectedLayout = new TableLayoutPanel();
        selectedTools = new Panel();
        _lblSelectedInfo = new Label();
        _selectedCsv = new Button();
        _connectionsGrid = new DataGridView();
        connectionsGridProcess = new DataGridViewTextBoxColumn();
        connectionsGridPid = new DataGridViewTextBoxColumn();
        connectionsGridProtocol = new DataGridViewTextBoxColumn();
        connectionsGridLocal = new DataGridViewTextBoxColumn();
        connectionsGridRemote = new DataGridViewTextBoxColumn();
        connectionsGridState = new DataGridViewTextBoxColumn();
        _detailInfo = new Label();
        overviewPlotGroup = new GroupBox();
        _plot = new ScottPlot.WinForms.FormsPlot();
        statisticsPage = new TabPage();
        statisticsLayout = new TableLayoutPanel();
        statisticsTools = new Panel();
        statsClientLabel = new Label();
        _statsClients = new ComboBox();
        statsAdapterLabel = new Label();
        _statsAdapter = new ComboBox();
        _stats = new StatisticsView();
        activityPage = new TabPage();
        activityLayout = new TableLayoutPanel();
        activityTools = new Panel();
        activityDeviceLabel = new Label();
        _activityDevice = new ComboBox();
        refreshActivity = new Button();
        _activity = new ActivityView();
        _lblServerStatus = new Label();
        frame.SuspendLayout();
        _tabs.SuspendLayout();
        overviewPage.SuspendLayout();
        overviewLayout.SuspendLayout();
        serverGroup.SuspendLayout();
        serverTotals.SuspendLayout();
        overviewGroup.SuspendLayout();
        clientTotals.SuspendLayout();
        metric0.SuspendLayout();
        metric1.SuspendLayout();
        metric2.SuspendLayout();
        metric3.SuspendLayout();
        devicesGroup.SuspendLayout();
        devicesLayout.SuspendLayout();
        deviceTools.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_devicesGrid).BeginInit();
        detailsLayout.SuspendLayout();
        selectedGroup.SuspendLayout();
        selectedLayout.SuspendLayout();
        selectedTools.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_connectionsGrid).BeginInit();
        overviewPlotGroup.SuspendLayout();
        statisticsPage.SuspendLayout();
        statisticsLayout.SuspendLayout();
        statisticsTools.SuspendLayout();
        activityPage.SuspendLayout();
        activityLayout.SuspendLayout();
        activityTools.SuspendLayout();
        SuspendLayout();
        // 
        // frame
        // 
        frame.ColumnCount = 1;
        frame.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        frame.Controls.Add(_tabs, 0, 0);
        frame.Controls.Add(_lblServerStatus, 0, 1);
        frame.Dock = DockStyle.Fill;
        frame.Location = new Point(7, 8);
        frame.Margin = new Padding(0);
        frame.Name = "frame";
        frame.RowCount = 2;
        frame.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        frame.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
        frame.Size = new Size(1257, 931);
        frame.TabIndex = 0;
        // 
        // _tabs
        // 
        _tabs.Controls.Add(overviewPage);
        _tabs.Controls.Add(statisticsPage);
        _tabs.Controls.Add(activityPage);
        _tabs.Dock = DockStyle.Fill;
        _tabs.Location = new Point(3, 4);
        _tabs.Margin = new Padding(3, 4, 3, 4);
        _tabs.Name = "_tabs";
        _tabs.SelectedIndex = 0;
        _tabs.Size = new Size(1251, 886);
        _tabs.TabIndex = 0;
        _tabs.SelectedIndexChanged += Tab_Changed;
        // 
        // overviewPage
        // 
        overviewPage.AutoScroll = true;
        overviewPage.Controls.Add(overviewLayout);
        overviewPage.Location = new Point(4, 29);
        overviewPage.Margin = new Padding(3, 4, 3, 4);
        overviewPage.Name = "overviewPage";
        overviewPage.Padding = new Padding(7, 8, 7, 8);
        overviewPage.Size = new Size(1243, 853);
        overviewPage.TabIndex = 0;
        overviewPage.Text = "Tổng quan";
        overviewPage.UseVisualStyleBackColor = true;
        // 
        // overviewLayout
        // 
        overviewLayout.ColumnCount = 2;
        overviewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61F));
        overviewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
        overviewLayout.Controls.Add(serverGroup, 0, 0);
        overviewLayout.Controls.Add(overviewGroup, 1, 0);
        overviewLayout.SetColumnSpan(devicesGroup, 2);
        overviewLayout.SetColumnSpan(detailsLayout, 2);
        overviewLayout.Controls.Add(devicesGroup, 0, 1);
        overviewLayout.Controls.Add(detailsLayout, 0, 2);
        overviewLayout.Dock = DockStyle.Fill;
        overviewLayout.Location = new Point(7, 8);
        overviewLayout.Margin = new Padding(0);
        overviewLayout.MinimumSize = new Size(0, 710);
        overviewLayout.Name = "overviewLayout";
        overviewLayout.RowCount = 3;
        overviewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
        overviewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 43F));
        overviewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 57F));
        overviewLayout.Size = new Size(1229, 837);
        overviewLayout.TabIndex = 0;
        // serverGroup
        serverGroup.Controls.Add(serverTotals);
        serverGroup.Dock = DockStyle.Fill;
        serverGroup.Location = new Point(3, 4);
        serverGroup.Margin = new Padding(3, 4, 3, 4);
        serverGroup.Name = "serverGroup";
        serverGroup.Padding = new Padding(9, 5, 9, 9);
        serverGroup.Size = new Size(743, 152);
        serverGroup.TabIndex = 0;
        serverGroup.TabStop = false;
        serverGroup.Text = "Máy chủ (máy này)";
        // serverTotals
        serverTotals.ColumnCount = 4;
        serverTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        serverTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        serverTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        serverTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        serverTotals.SetColumnSpan(_serverInfo, 3);
        serverTotals.Controls.Add(_serverInfo, 0, 0);
        serverTotals.Controls.Add(_serverStatsButton, 3, 0);
        serverTotals.Controls.Add(serverDownloadLabel, 0, 1);
        serverTotals.Controls.Add(serverUploadLabel, 1, 1);
        serverTotals.Controls.Add(serverPingLabel, 2, 1);
        serverTotals.Controls.Add(serverTcpLabel, 3, 1);
        serverTotals.Controls.Add(_serverDownload, 0, 2);
        serverTotals.Controls.Add(_serverUpload, 1, 2);
        serverTotals.Controls.Add(_serverPing, 2, 2);
        serverTotals.Controls.Add(_serverTcp, 3, 2);
        serverTotals.Controls.Add(_serverDownloaded, 0, 3);
        serverTotals.Controls.Add(_serverUploaded, 1, 3);
        serverTotals.Controls.Add(_serverGateway, 2, 3);
        serverTotals.Controls.Add(serverTcpScope, 3, 3);
        serverTotals.Dock = DockStyle.Fill;
        serverTotals.Location = new Point(9, 25);
        serverTotals.Margin = new Padding(0);
        serverTotals.Name = "serverTotals";
        serverTotals.RowCount = 4;
        serverTotals.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        serverTotals.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        serverTotals.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
        serverTotals.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        serverTotals.Size = new Size(725, 118);
        serverTotals.TabIndex = 0;
        // _serverInfo
        _serverInfo.AutoEllipsis = true;
        _serverInfo.Dock = DockStyle.Fill;
        _serverInfo.Location = new Point(3, 0);
        _serverInfo.Name = "_serverInfo";
        _serverInfo.Size = new Size(537, 40);
        _serverInfo.TabIndex = 0;
        _serverInfo.Text = "Chưa có thông tin card mạng";
        _serverInfo.TextAlign = ContentAlignment.MiddleLeft;
        _serverInfo.UseMnemonic = false;
        // _serverStatsButton
        _serverStatsButton.Dock = DockStyle.Fill;
        _serverStatsButton.Location = new Point(546, 2);
        _serverStatsButton.Margin = new Padding(3, 2, 3, 2);
        _serverStatsButton.Name = "_serverStatsButton";
        _serverStatsButton.Size = new Size(176, 36);
        _serverStatsButton.TabIndex = 1;
        _serverStatsButton.Text = "Xem thống kê";
        _serverStatsButton.UseVisualStyleBackColor = true;
        _serverStatsButton.Click += ServerStats_Click;
        // serverDownloadLabel
        serverDownloadLabel.AutoEllipsis = true;
        serverDownloadLabel.Dock = DockStyle.Fill;
        serverDownloadLabel.Location = new Point(3, 40);
        serverDownloadLabel.Name = "serverDownloadLabel";
        serverDownloadLabel.Size = new Size(175, 25);
        serverDownloadLabel.TabIndex = 2;
        serverDownloadLabel.Text = "Tải xuống";
        serverDownloadLabel.TextAlign = ContentAlignment.MiddleLeft;
        serverDownloadLabel.UseMnemonic = false;
        // serverUploadLabel
        serverUploadLabel.AutoEllipsis = true;
        serverUploadLabel.Dock = DockStyle.Fill;
        serverUploadLabel.Location = new Point(184, 40);
        serverUploadLabel.Name = "serverUploadLabel";
        serverUploadLabel.Size = new Size(175, 25);
        serverUploadLabel.TabIndex = 3;
        serverUploadLabel.Text = "Tải lên";
        serverUploadLabel.TextAlign = ContentAlignment.MiddleLeft;
        serverUploadLabel.UseMnemonic = false;
        // serverPingLabel
        serverPingLabel.AutoEllipsis = true;
        serverPingLabel.Dock = DockStyle.Fill;
        serverPingLabel.Location = new Point(365, 40);
        serverPingLabel.Name = "serverPingLabel";
        serverPingLabel.Size = new Size(175, 25);
        serverPingLabel.TabIndex = 4;
        serverPingLabel.Text = "Ping gateway";
        serverPingLabel.TextAlign = ContentAlignment.MiddleLeft;
        serverPingLabel.UseMnemonic = false;
        // serverTcpLabel
        serverTcpLabel.AutoEllipsis = true;
        serverTcpLabel.Dock = DockStyle.Fill;
        serverTcpLabel.Location = new Point(546, 40);
        serverTcpLabel.Name = "serverTcpLabel";
        serverTcpLabel.Size = new Size(176, 25);
        serverTcpLabel.TabIndex = 5;
        serverTcpLabel.Text = "TCP/UDP";
        serverTcpLabel.TextAlign = ContentAlignment.MiddleLeft;
        serverTcpLabel.UseMnemonic = false;
        // _serverDownload
        _serverDownload.AutoEllipsis = true;
        _serverDownload.Dock = DockStyle.Fill;
        _serverDownload.ForeColor = Color.FromArgb(0, 102, 184);
        _serverDownload.Location = new Point(3, 65);
        _serverDownload.Name = "_serverDownload";
        _serverDownload.Size = new Size(175, 26);
        _serverDownload.TabIndex = 6;
        _serverDownload.Text = "—";
        _serverDownload.TextAlign = ContentAlignment.MiddleLeft;
        _serverDownload.UseMnemonic = false;
        // _serverUpload
        _serverUpload.AutoEllipsis = true;
        _serverUpload.Dock = DockStyle.Fill;
        _serverUpload.ForeColor = Color.FromArgb(16, 124, 65);
        _serverUpload.Location = new Point(184, 65);
        _serverUpload.Name = "_serverUpload";
        _serverUpload.Size = new Size(175, 26);
        _serverUpload.TabIndex = 7;
        _serverUpload.Text = "—";
        _serverUpload.TextAlign = ContentAlignment.MiddleLeft;
        _serverUpload.UseMnemonic = false;
        // _serverPing
        _serverPing.AutoEllipsis = true;
        _serverPing.Dock = DockStyle.Fill;
        _serverPing.Location = new Point(365, 65);
        _serverPing.Name = "_serverPing";
        _serverPing.Size = new Size(175, 26);
        _serverPing.TabIndex = 8;
        _serverPing.Text = "—";
        _serverPing.TextAlign = ContentAlignment.MiddleLeft;
        _serverPing.UseMnemonic = false;
        // _serverTcp
        _serverTcp.AutoEllipsis = true;
        _serverTcp.Dock = DockStyle.Fill;
        _serverTcp.Location = new Point(546, 65);
        _serverTcp.Name = "_serverTcp";
        _serverTcp.Size = new Size(176, 26);
        _serverTcp.TabIndex = 9;
        _serverTcp.Text = "—";
        _serverTcp.TextAlign = ContentAlignment.MiddleLeft;
        _serverTcp.UseMnemonic = false;
        // _serverDownloaded
        _serverDownloaded.AutoEllipsis = true;
        _serverDownloaded.Dock = DockStyle.Fill;
        _serverDownloaded.ForeColor = Color.FromArgb(0, 102, 184);
        _serverDownloaded.Location = new Point(3, 91);
        _serverDownloaded.Name = "_serverDownloaded";
        _serverDownloaded.Size = new Size(175, 27);
        _serverDownloaded.TabIndex = 10;
        _serverDownloaded.Text = "Tổng —";
        _serverDownloaded.TextAlign = ContentAlignment.MiddleLeft;
        _serverDownloaded.UseMnemonic = false;
        // _serverUploaded
        _serverUploaded.AutoEllipsis = true;
        _serverUploaded.Dock = DockStyle.Fill;
        _serverUploaded.ForeColor = Color.FromArgb(16, 124, 65);
        _serverUploaded.Location = new Point(184, 91);
        _serverUploaded.Name = "_serverUploaded";
        _serverUploaded.Size = new Size(175, 27);
        _serverUploaded.TabIndex = 11;
        _serverUploaded.Text = "Tổng —";
        _serverUploaded.TextAlign = ContentAlignment.MiddleLeft;
        _serverUploaded.UseMnemonic = false;
        // _serverGateway
        _serverGateway.AutoEllipsis = true;
        _serverGateway.Dock = DockStyle.Fill;
        _serverGateway.Location = new Point(365, 91);
        _serverGateway.Name = "_serverGateway";
        _serverGateway.Size = new Size(175, 27);
        _serverGateway.TabIndex = 12;
        _serverGateway.Text = "—";
        _serverGateway.TextAlign = ContentAlignment.MiddleLeft;
        _serverGateway.UseMnemonic = false;
        // serverTcpScope
        serverTcpScope.AutoEllipsis = true;
        serverTcpScope.Dock = DockStyle.Fill;
        serverTcpScope.Location = new Point(546, 91);
        serverTcpScope.Name = "serverTcpScope";
        serverTcpScope.Size = new Size(176, 27);
        serverTcpScope.TabIndex = 13;
        serverTcpScope.Text = "Toàn máy";
        serverTcpScope.TextAlign = ContentAlignment.MiddleLeft;
        serverTcpScope.UseMnemonic = false;
        // 
        // overviewGroup
        // 
        overviewGroup.Controls.Add(clientTotals);
        overviewGroup.Dock = DockStyle.Fill;
        overviewGroup.Location = new Point(752, 4);
        overviewGroup.Margin = new Padding(3, 4, 3, 4);
        overviewGroup.Name = "overviewGroup";
        overviewGroup.Padding = new Padding(9, 5, 9, 9);
        overviewGroup.Size = new Size(474, 152);
        overviewGroup.TabIndex = 1;
        overviewGroup.TabStop = false;
        overviewGroup.Text = "Các Client đang kết nối";
        // 
        // clientTotals
        // 
        clientTotals.ColumnCount = 2;
        clientTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        clientTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        clientTotals.Controls.Add(metric0, 0, 0);
        clientTotals.Controls.Add(metric3, 1, 0);
        clientTotals.Controls.Add(metric1, 0, 1);
        clientTotals.Controls.Add(metric2, 1, 1);
        clientTotals.Dock = DockStyle.Fill;
        clientTotals.Location = new Point(9, 25);
        clientTotals.Margin = new Padding(0);
        clientTotals.Name = "clientTotals";
        clientTotals.RowCount = 2;
        clientTotals.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        clientTotals.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        clientTotals.Size = new Size(456, 118);
        clientTotals.TabIndex = 0;
        // 
        // metric0
        // 
        metric0.ColumnCount = 1;
        metric0.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        metric0.Controls.Add(caption0, 0, 0);
        metric0.Controls.Add(_lblDeviceCount, 0, 1);
        metric0.Dock = DockStyle.Fill;
        metric0.Location = new Point(0, 0);
        metric0.Margin = new Padding(0);
        metric0.Name = "metric0";
        metric0.RowCount = 2;
        metric0.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        metric0.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        metric0.Size = new Size(216, 59);
        metric0.TabIndex = 0;
        // 
        // caption0
        // 
        caption0.AutoEllipsis = true;
        caption0.Dock = DockStyle.Fill;
        caption0.Location = new Point(3, 0);
        caption0.Name = "caption0";
        caption0.Size = new Size(210, 28);
        caption0.TabIndex = 0;
        caption0.Text = "Số Client";
        caption0.TextAlign = ContentAlignment.MiddleLeft;
        caption0.UseMnemonic = false;
        // 
        // _lblDeviceCount
        // 
        _lblDeviceCount.AutoEllipsis = true;
        _lblDeviceCount.Dock = DockStyle.Fill;
        _lblDeviceCount.Location = new Point(3, 28);
        _lblDeviceCount.Name = "_lblDeviceCount";
        _lblDeviceCount.Size = new Size(210, 31);
        _lblDeviceCount.TabIndex = 1;
        _lblDeviceCount.Text = "0";
        _lblDeviceCount.TextAlign = ContentAlignment.MiddleLeft;
        _lblDeviceCount.UseMnemonic = false;
        // 
        // metric1
        // 
        metric1.ColumnCount = 1;
        metric1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        metric1.Controls.Add(caption1, 0, 0);
        metric1.Controls.Add(_lblTotalDownload, 0, 1);
        metric1.Dock = DockStyle.Fill;
        metric1.Location = new Point(216, 0);
        metric1.Margin = new Padding(0);
        metric1.Name = "metric1";
        metric1.RowCount = 2;
        metric1.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        metric1.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        metric1.Size = new Size(337, 59);
        metric1.TabIndex = 1;
        // 
        // caption1
        // 
        caption1.AutoEllipsis = true;
        caption1.Dock = DockStyle.Fill;
        caption1.Location = new Point(3, 0);
        caption1.Name = "caption1";
        caption1.Size = new Size(331, 28);
        caption1.TabIndex = 0;
        caption1.Text = "Tổng tải xuống";
        caption1.TextAlign = ContentAlignment.MiddleLeft;
        caption1.UseMnemonic = false;
        // 
        // _lblTotalDownload
        // 
        _lblTotalDownload.AutoEllipsis = true;
        _lblTotalDownload.Dock = DockStyle.Fill;
        _lblTotalDownload.ForeColor = Color.FromArgb(0, 102, 184);
        _lblTotalDownload.Location = new Point(3, 28);
        _lblTotalDownload.Name = "_lblTotalDownload";
        _lblTotalDownload.Size = new Size(331, 31);
        _lblTotalDownload.TabIndex = 1;
        _lblTotalDownload.Text = "0 B/s";
        _lblTotalDownload.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalDownload.UseMnemonic = false;
        // 
        // metric2
        // 
        metric2.ColumnCount = 1;
        metric2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        metric2.Controls.Add(caption2, 0, 0);
        metric2.Controls.Add(_lblTotalUpload, 0, 1);
        metric2.Dock = DockStyle.Fill;
        metric2.Location = new Point(553, 0);
        metric2.Margin = new Padding(0);
        metric2.Name = "metric2";
        metric2.RowCount = 2;
        metric2.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        metric2.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        metric2.Size = new Size(337, 59);
        metric2.TabIndex = 2;
        // 
        // caption2
        // 
        caption2.AutoEllipsis = true;
        caption2.Dock = DockStyle.Fill;
        caption2.Location = new Point(3, 0);
        caption2.Name = "caption2";
        caption2.Size = new Size(331, 28);
        caption2.TabIndex = 0;
        caption2.Text = "Tổng tải lên";
        caption2.TextAlign = ContentAlignment.MiddleLeft;
        caption2.UseMnemonic = false;
        // 
        // _lblTotalUpload
        // 
        _lblTotalUpload.AutoEllipsis = true;
        _lblTotalUpload.Dock = DockStyle.Fill;
        _lblTotalUpload.ForeColor = Color.FromArgb(16, 124, 65);
        _lblTotalUpload.Location = new Point(3, 28);
        _lblTotalUpload.Name = "_lblTotalUpload";
        _lblTotalUpload.Size = new Size(331, 31);
        _lblTotalUpload.TabIndex = 1;
        _lblTotalUpload.Text = "0 B/s";
        _lblTotalUpload.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalUpload.UseMnemonic = false;
        // 
        // metric3
        // 
        metric3.ColumnCount = 1;
        metric3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        metric3.Controls.Add(caption3, 0, 0);
        metric3.Controls.Add(_lblTotalConnections, 0, 1);
        metric3.Dock = DockStyle.Fill;
        metric3.Location = new Point(890, 0);
        metric3.Margin = new Padding(0);
        metric3.Name = "metric3";
        metric3.RowCount = 2;
        metric3.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        metric3.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        metric3.Size = new Size(315, 59);
        metric3.TabIndex = 3;
        // 
        // caption3
        // 
        caption3.AutoEllipsis = true;
        caption3.Dock = DockStyle.Fill;
        caption3.Location = new Point(3, 0);
        caption3.Name = "caption3";
        caption3.Size = new Size(309, 28);
        caption3.TabIndex = 0;
        caption3.Text = "TCP/UDP đã báo";
        caption3.TextAlign = ContentAlignment.MiddleLeft;
        caption3.UseMnemonic = false;
        // 
        // _lblTotalConnections
        // 
        _lblTotalConnections.AutoEllipsis = true;
        _lblTotalConnections.Dock = DockStyle.Fill;
        _lblTotalConnections.Location = new Point(3, 28);
        _lblTotalConnections.Name = "_lblTotalConnections";
        _lblTotalConnections.Size = new Size(309, 31);
        _lblTotalConnections.TabIndex = 1;
        _lblTotalConnections.Text = "0";
        _lblTotalConnections.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalConnections.UseMnemonic = false;
        // 
        // devicesGroup
        // 
        devicesGroup.Controls.Add(devicesLayout);
        devicesGroup.Dock = DockStyle.Fill;
        devicesGroup.Location = new Point(3, 164);
        devicesGroup.Margin = new Padding(3, 4, 3, 4);
        devicesGroup.Name = "devicesGroup";
        devicesGroup.Padding = new Padding(9, 5, 9, 5);
        devicesGroup.Size = new Size(1223, 283);
        devicesGroup.TabIndex = 2;
        devicesGroup.TabStop = false;
        devicesGroup.Text = "Danh sách Client";
        // 
        // devicesLayout
        // 
        devicesLayout.ColumnCount = 1;
        devicesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        devicesLayout.Controls.Add(deviceTools, 0, 0);
        devicesLayout.Controls.Add(_devicesGrid, 0, 1);
        devicesLayout.Dock = DockStyle.Fill;
        devicesLayout.Location = new Point(9, 25);
        devicesLayout.Margin = new Padding(0);
        devicesLayout.Name = "devicesLayout";
        devicesLayout.RowCount = 2;
        devicesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        devicesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        devicesLayout.Size = new Size(1205, 253);
        devicesLayout.TabIndex = 0;
        // 
        // deviceTools
        // 
        deviceTools.Controls.Add(findDeviceLabel);
        deviceTools.Controls.Add(_clientSearch);
        deviceTools.Controls.Add(clearClients);
        deviceTools.Controls.Add(refreshClients);
        deviceTools.Controls.Add(_allCsv);
        deviceTools.Controls.Add(_disconnect);
        deviceTools.Dock = DockStyle.Fill;
        deviceTools.Location = new Point(0, 0);
        deviceTools.Margin = new Padding(0);
        deviceTools.Name = "deviceTools";
        deviceTools.Size = new Size(1205, 52);
        deviceTools.TabIndex = 0;
        // 
        // findDeviceLabel
        // 
        findDeviceLabel.AutoEllipsis = true;
        findDeviceLabel.Location = new Point(5, 8);
        findDeviceLabel.Name = "findDeviceLabel";
        findDeviceLabel.Size = new Size(42, 32);
        findDeviceLabel.TabIndex = 0;
        findDeviceLabel.Text = "Tìm";
        findDeviceLabel.TextAlign = ContentAlignment.MiddleLeft;
        findDeviceLabel.UseMnemonic = false;
        // 
        // _clientSearch
        // 
        _clientSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _clientSearch.Location = new Point(53, 11);
        _clientSearch.Margin = new Padding(3, 4, 3, 4);
        _clientSearch.Name = "_clientSearch";
        _clientSearch.PlaceholderText = "Tên máy, tài khoản hoặc IP";
        _clientSearch.Size = new Size(455, 27);
        _clientSearch.TabIndex = 1;
        _clientSearch.TextChanged += Search_Changed;
        // 
        // clearClients
        // 
        clearClients.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        clearClients.Location = new Point(521, 5);
        clearClients.Margin = new Padding(3, 4, 3, 4);
        clearClients.Name = "clearClients";
        clearClients.Size = new Size(101, 39);
        clearClients.TabIndex = 2;
        clearClients.Text = "Xóa lọc";
        clearClients.UseVisualStyleBackColor = true;
        clearClients.Click += ClearClients_Click;
        // 
        // refreshClients
        // 
        refreshClients.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refreshClients.Location = new Point(633, 5);
        refreshClients.Margin = new Padding(3, 4, 3, 4);
        refreshClients.Name = "refreshClients";
        refreshClients.Size = new Size(109, 39);
        refreshClients.TabIndex = 3;
        refreshClients.Text = "Làm mới";
        refreshClients.UseVisualStyleBackColor = true;
        refreshClients.Click += Refresh_Click;
        // 
        // _allCsv
        // 
        _allCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _allCsv.Enabled = false;
        _allCsv.Location = new Point(754, 5);
        _allCsv.Margin = new Padding(3, 4, 3, 4);
        _allCsv.Name = "_allCsv";
        _allCsv.Size = new Size(237, 39);
        _allCsv.TabIndex = 4;
        _allCsv.Text = "CSV kết nối tất cả Client";
        _allCsv.UseVisualStyleBackColor = true;
        _allCsv.Click += AllCsv_Click;
        // 
        // _disconnect
        // 
        _disconnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _disconnect.Enabled = false;
        _disconnect.Location = new Point(1031, 5);
        _disconnect.Margin = new Padding(3, 4, 3, 4);
        _disconnect.Name = "_disconnect";
        _disconnect.Size = new Size(169, 39);
        _disconnect.TabIndex = 5;
        _disconnect.Text = "Ngắt theo dõi";
        _disconnect.UseVisualStyleBackColor = true;
        _disconnect.Click += Disconnect_Click;
        // 
        // _devicesGrid
        // 
        _devicesGrid.AllowUserToAddRows = false;
        _devicesGrid.AllowUserToDeleteRows = false;
        _devicesGrid.AllowUserToResizeRows = false;
        _devicesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _devicesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _devicesGrid.Columns.AddRange(new DataGridViewColumn[] { devicesGridMachine, devicesGridUser, devicesGridIp, devicesGridAdapter, devicesGridDownload, devicesGridUpload, devicesGridPing, devicesGridConnections, devicesGridSeen });
        _devicesGrid.Dock = DockStyle.Fill;
        _devicesGrid.Location = new Point(3, 56);
        _devicesGrid.Margin = new Padding(3, 0, 3, 0);
        _devicesGrid.MultiSelect = false;
        _devicesGrid.Name = "_devicesGrid";
        _devicesGrid.ReadOnly = true;
        _devicesGrid.RowHeadersVisible = false;
        _devicesGrid.RowHeadersWidth = 51;
        _devicesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _devicesGrid.Size = new Size(1199, 201);
        _devicesGrid.TabIndex = 1;
        _devicesGrid.CurrentCellChanged += Device_Changed;
        // 
        // devicesGridMachine
        // 
        devicesGridMachine.FillWeight = 17F;
        devicesGridMachine.HeaderText = "Tên máy";
        devicesGridMachine.MinimumWidth = 104;
        devicesGridMachine.Name = "devicesGridMachine";
        devicesGridMachine.ReadOnly = true;
        // 
        // devicesGridUser
        // 
        devicesGridUser.FillWeight = 11F;
        devicesGridUser.HeaderText = "Tài khoản";
        devicesGridUser.MinimumWidth = 78;
        devicesGridUser.Name = "devicesGridUser";
        devicesGridUser.ReadOnly = true;
        // 
        // devicesGridIp
        // 
        devicesGridIp.FillWeight = 13F;
        devicesGridIp.HeaderText = "IP kết nối";
        devicesGridIp.MinimumWidth = 98;
        devicesGridIp.Name = "devicesGridIp";
        devicesGridIp.ReadOnly = true;
        // 
        // devicesGridAdapter
        // 
        devicesGridAdapter.FillWeight = 11F;
        devicesGridAdapter.HeaderText = "Card đo";
        devicesGridAdapter.MinimumWidth = 73;
        devicesGridAdapter.Name = "devicesGridAdapter";
        devicesGridAdapter.ReadOnly = true;
        // 
        // devicesGridDownload
        // 
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(0, 102, 184);
        devicesGridDownload.DefaultCellStyle = dataGridViewCellStyle1;
        devicesGridDownload.FillWeight = 11F;
        devicesGridDownload.HeaderText = "Tải xuống";
        devicesGridDownload.MinimumWidth = 82;
        devicesGridDownload.Name = "devicesGridDownload";
        devicesGridDownload.ReadOnly = true;
        // 
        // devicesGridUpload
        // 
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(16, 124, 65);
        devicesGridUpload.DefaultCellStyle = dataGridViewCellStyle2;
        devicesGridUpload.FillWeight = 11F;
        devicesGridUpload.HeaderText = "Tải lên";
        devicesGridUpload.MinimumWidth = 82;
        devicesGridUpload.Name = "devicesGridUpload";
        devicesGridUpload.ReadOnly = true;
        // 
        // devicesGridPing
        // 
        devicesGridPing.FillWeight = 8F;
        devicesGridPing.HeaderText = "Ping";
        devicesGridPing.MinimumWidth = 62;
        devicesGridPing.Name = "devicesGridPing";
        devicesGridPing.ReadOnly = true;
        // 
        // devicesGridConnections
        // 
        devicesGridConnections.FillWeight = 9F;
        devicesGridConnections.HeaderText = "TCP/UDP";
        devicesGridConnections.MinimumWidth = 72;
        devicesGridConnections.Name = "devicesGridConnections";
        devicesGridConnections.ReadOnly = true;
        // 
        // devicesGridSeen
        // 
        devicesGridSeen.FillWeight = 9F;
        devicesGridSeen.HeaderText = "Lần cuối";
        devicesGridSeen.MinimumWidth = 72;
        devicesGridSeen.Name = "devicesGridSeen";
        devicesGridSeen.ReadOnly = true;
        // 
        // detailsLayout
        // 
        detailsLayout.ColumnCount = 2;
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61F));
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
        detailsLayout.Controls.Add(selectedGroup, 0, 0);
        detailsLayout.Controls.Add(overviewPlotGroup, 1, 0);
        detailsLayout.Dock = DockStyle.Fill;
        detailsLayout.Location = new Point(0, 451);
        detailsLayout.Margin = new Padding(0);
        detailsLayout.Name = "detailsLayout";
        detailsLayout.RowCount = 1;
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailsLayout.Size = new Size(1229, 386);
        detailsLayout.TabIndex = 3;
        // 
        // selectedGroup
        // 
        selectedGroup.Controls.Add(selectedLayout);
        selectedGroup.Dock = DockStyle.Fill;
        selectedGroup.Location = new Point(3, 4);
        selectedGroup.Margin = new Padding(3, 4, 3, 4);
        selectedGroup.Name = "selectedGroup";
        selectedGroup.Padding = new Padding(9, 5, 9, 9);
        selectedGroup.Size = new Size(743, 419);
        selectedGroup.TabIndex = 0;
        selectedGroup.TabStop = false;
        selectedGroup.Text = "Kết nối TCP/UDP của Client đang chọn";
        // 
        // selectedLayout
        // 
        selectedLayout.ColumnCount = 1;
        selectedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        selectedLayout.Controls.Add(selectedTools, 0, 0);
        selectedLayout.Controls.Add(_connectionsGrid, 0, 1);
        selectedLayout.Controls.Add(_detailInfo, 0, 2);
        selectedLayout.Dock = DockStyle.Fill;
        selectedLayout.Location = new Point(9, 25);
        selectedLayout.Margin = new Padding(0);
        selectedLayout.Name = "selectedLayout";
        selectedLayout.RowCount = 3;
        selectedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
        selectedLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        selectedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        selectedLayout.Size = new Size(725, 385);
        selectedLayout.TabIndex = 0;
        // 
        // selectedTools
        // 
        selectedTools.Controls.Add(_lblSelectedInfo);
        selectedTools.Controls.Add(_selectedCsv);
        selectedTools.Dock = DockStyle.Fill;
        selectedTools.Location = new Point(0, 0);
        selectedTools.Margin = new Padding(0);
        selectedTools.Name = "selectedTools";
        selectedTools.Size = new Size(725, 51);
        selectedTools.TabIndex = 0;
        // 
        // _lblSelectedInfo
        // 
        _lblSelectedInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblSelectedInfo.AutoEllipsis = true;
        _lblSelectedInfo.Location = new Point(3, 7);
        _lblSelectedInfo.Name = "_lblSelectedInfo";
        _lblSelectedInfo.Size = new Size(520, 35);
        _lblSelectedInfo.TabIndex = 0;
        _lblSelectedInfo.Text = "Chưa chọn Client.";
        _lblSelectedInfo.TextAlign = ContentAlignment.MiddleLeft;
        _lblSelectedInfo.UseMnemonic = false;
        // 
        // _selectedCsv
        // 
        _selectedCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _selectedCsv.Enabled = false;
        _selectedCsv.Location = new Point(534, 4);
        _selectedCsv.Margin = new Padding(3, 4, 3, 4);
        _selectedCsv.Name = "_selectedCsv";
        _selectedCsv.Size = new Size(186, 39);
        _selectedCsv.TabIndex = 1;
        _selectedCsv.Text = "CSV Client đang chọn";
        _selectedCsv.UseVisualStyleBackColor = true;
        _selectedCsv.Click += SelectedCsv_Click;
        // 
        // _connectionsGrid
        // 
        _connectionsGrid.AllowUserToAddRows = false;
        _connectionsGrid.AllowUserToDeleteRows = false;
        _connectionsGrid.AllowUserToResizeRows = false;
        _connectionsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _connectionsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _connectionsGrid.Columns.AddRange(new DataGridViewColumn[] { connectionsGridProcess, connectionsGridPid, connectionsGridProtocol, connectionsGridLocal, connectionsGridRemote, connectionsGridState });
        _connectionsGrid.Dock = DockStyle.Fill;
        _connectionsGrid.Location = new Point(3, 55);
        _connectionsGrid.Margin = new Padding(3, 0, 3, 0);
        _connectionsGrid.MultiSelect = false;
        _connectionsGrid.Name = "_connectionsGrid";
        _connectionsGrid.ReadOnly = true;
        _connectionsGrid.RowHeadersVisible = false;
        _connectionsGrid.RowHeadersWidth = 51;
        _connectionsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _connectionsGrid.Size = new Size(719, 291);
        _connectionsGrid.TabIndex = 1;
        // 
        // connectionsGridProcess
        // 
        connectionsGridProcess.FillWeight = 22F;
        connectionsGridProcess.HeaderText = "Tiến trình";
        connectionsGridProcess.MinimumWidth = 87;
        connectionsGridProcess.Name = "connectionsGridProcess";
        connectionsGridProcess.ReadOnly = true;
        // 
        // connectionsGridPid
        // 
        connectionsGridPid.FillWeight = 10F;
        connectionsGridPid.HeaderText = "PID";
        connectionsGridPid.MinimumWidth = 50;
        connectionsGridPid.Name = "connectionsGridPid";
        connectionsGridPid.ReadOnly = true;
        // 
        // connectionsGridProtocol
        // 
        connectionsGridProtocol.FillWeight = 10F;
        connectionsGridProtocol.HeaderText = "Loại";
        connectionsGridProtocol.MinimumWidth = 49;
        connectionsGridProtocol.Name = "connectionsGridProtocol";
        connectionsGridProtocol.ReadOnly = true;
        // 
        // connectionsGridLocal
        // 
        connectionsGridLocal.FillWeight = 21F;
        connectionsGridLocal.HeaderText = "Cục bộ";
        connectionsGridLocal.MinimumWidth = 105;
        connectionsGridLocal.Name = "connectionsGridLocal";
        connectionsGridLocal.ReadOnly = true;
        // 
        // connectionsGridRemote
        // 
        connectionsGridRemote.FillWeight = 21F;
        connectionsGridRemote.HeaderText = "Đích";
        connectionsGridRemote.MinimumWidth = 105;
        connectionsGridRemote.Name = "connectionsGridRemote";
        connectionsGridRemote.ReadOnly = true;
        // 
        // connectionsGridState
        // 
        connectionsGridState.FillWeight = 16F;
        connectionsGridState.HeaderText = "Trạng thái";
        connectionsGridState.MinimumWidth = 78;
        connectionsGridState.Name = "connectionsGridState";
        connectionsGridState.ReadOnly = true;
        // 
        // _detailInfo
        // 
        _detailInfo.AutoEllipsis = true;
        _detailInfo.Dock = DockStyle.Fill;
        _detailInfo.Location = new Point(3, 350);
        _detailInfo.Name = "_detailInfo";
        _detailInfo.Size = new Size(719, 35);
        _detailInfo.TabIndex = 2;
        _detailInfo.Text = "Tối đa 300 dòng kết nối mỗi Client.";
        _detailInfo.TextAlign = ContentAlignment.MiddleLeft;
        _detailInfo.UseMnemonic = false;
        // 
        // overviewPlotGroup
        // 
        overviewPlotGroup.Controls.Add(_plot);
        overviewPlotGroup.Dock = DockStyle.Fill;
        overviewPlotGroup.Location = new Point(752, 4);
        overviewPlotGroup.Margin = new Padding(3, 4, 3, 4);
        overviewPlotGroup.Name = "overviewPlotGroup";
        overviewPlotGroup.Padding = new Padding(9, 5, 9, 9);
        overviewPlotGroup.Size = new Size(474, 419);
        overviewPlotGroup.TabIndex = 1;
        overviewPlotGroup.TabStop = false;
        overviewPlotGroup.Text = "Băng thông Client đang chọn · 60 mẫu gần nhất";
        // 
        // _plot
        // 
        _plot.Dock = DockStyle.Fill;
        _plot.Location = new Point(9, 25);
        _plot.Margin = new Padding(3, 4, 3, 4);
        _plot.Name = "_plot";
        _plot.Size = new Size(456, 385);
        _plot.TabIndex = 0;
        // 
        // statisticsPage
        // 
        statisticsPage.Controls.Add(statisticsLayout);
        statisticsPage.Location = new Point(4, 29);
        statisticsPage.Margin = new Padding(3, 4, 3, 4);
        statisticsPage.Name = "statisticsPage";
        statisticsPage.Padding = new Padding(7, 8, 7, 8);
        statisticsPage.Size = new Size(1243, 853);
        statisticsPage.TabIndex = 1;
        statisticsPage.Text = "Thống kê";
        statisticsPage.UseVisualStyleBackColor = true;
        // 
        // statisticsLayout
        // 
        statisticsLayout.ColumnCount = 1;
        statisticsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        statisticsLayout.Controls.Add(statisticsTools, 0, 0);
        statisticsLayout.Controls.Add(_stats, 0, 1);
        statisticsLayout.Dock = DockStyle.Fill;
        statisticsLayout.Location = new Point(7, 8);
        statisticsLayout.Margin = new Padding(0);
        statisticsLayout.Name = "statisticsLayout";
        statisticsLayout.RowCount = 2;
        statisticsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
        statisticsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statisticsLayout.Size = new Size(1229, 837);
        statisticsLayout.TabIndex = 0;
        // 
        // statisticsTools
        // 
        statisticsTools.Controls.Add(statsClientLabel);
        statisticsTools.Controls.Add(_statsClients);
        statisticsTools.Controls.Add(statsAdapterLabel);
        statisticsTools.Controls.Add(_statsAdapter);
        statisticsTools.Dock = DockStyle.Fill;
        statisticsTools.Location = new Point(0, 0);
        statisticsTools.Margin = new Padding(0);
        statisticsTools.Name = "statisticsTools";
        statisticsTools.Size = new Size(1229, 53);
        statisticsTools.TabIndex = 0;
        // 
        // statsClientLabel
        // 
        statsClientLabel.AutoEllipsis = true;
        statsClientLabel.Location = new Point(7, 8);
        statsClientLabel.Name = "statsClientLabel";
        statsClientLabel.Size = new Size(91, 32);
        statsClientLabel.TabIndex = 0;
        statsClientLabel.Text = "Thiết bị";
        statsClientLabel.TextAlign = ContentAlignment.MiddleLeft;
        statsClientLabel.UseMnemonic = false;
        // 
        // _statsClients
        // 
        _statsClients.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _statsClients.DropDownStyle = ComboBoxStyle.DropDownList;
        _statsClients.FormattingEnabled = true;
        _statsClients.Location = new Point(105, 9);
        _statsClients.Margin = new Padding(3, 4, 3, 4);
        _statsClients.Name = "_statsClients";
        _statsClients.Size = new Size(516, 28);
        _statsClients.TabIndex = 1;
        _statsClients.SelectedIndexChanged += StatsClient_Changed;
        //
        // statsAdapterLabel
        //
        statsAdapterLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        statsAdapterLabel.Location = new Point(642, 8);
        statsAdapterLabel.Name = "statsAdapterLabel";
        statsAdapterLabel.Size = new Size(97, 32);
        statsAdapterLabel.TabIndex = 2;
        statsAdapterLabel.Text = "Card mạng";
        statsAdapterLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // _statsAdapter
        //
        _statsAdapter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _statsAdapter.DropDownStyle = ComboBoxStyle.DropDownList;
        _statsAdapter.FormattingEnabled = true;
        _statsAdapter.Location = new Point(746, 9);
        _statsAdapter.Margin = new Padding(3, 4, 3, 4);
        _statsAdapter.Name = "_statsAdapter";
        _statsAdapter.Size = new Size(468, 28);
        _statsAdapter.TabIndex = 3;
        _statsAdapter.SelectionChangeCommitted += StatsAdapter_Changed;
        // 
        // _stats
        // 
        _stats.Dock = DockStyle.Fill;
        _stats.Location = new Point(3, 58);
        _stats.Margin = new Padding(3, 5, 3, 5);
        _stats.Name = "_stats";
        _stats.Size = new Size(1223, 774);
        _stats.TabIndex = 1;
        // 
        // activityPage
        // 
        activityPage.Controls.Add(activityLayout);
        activityPage.Location = new Point(4, 29);
        activityPage.Margin = new Padding(3, 4, 3, 4);
        activityPage.Name = "activityPage";
        activityPage.Padding = new Padding(7, 8, 7, 8);
        activityPage.Size = new Size(1243, 853);
        activityPage.TabIndex = 2;
        activityPage.Text = "Tiến trình & cổng";
        activityPage.UseVisualStyleBackColor = true;
        // 
        // activityLayout
        // 
        activityLayout.ColumnCount = 1;
        activityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        activityLayout.Controls.Add(activityTools, 0, 0);
        activityLayout.Controls.Add(_activity, 0, 1);
        activityLayout.Dock = DockStyle.Fill;
        activityLayout.Location = new Point(7, 8);
        activityLayout.Margin = new Padding(0);
        activityLayout.Name = "activityLayout";
        activityLayout.RowCount = 2;
        activityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
        activityLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        activityLayout.Size = new Size(1229, 837);
        activityLayout.TabIndex = 0;
        // 
        // activityTools
        // 
        activityTools.Controls.Add(activityDeviceLabel);
        activityTools.Controls.Add(_activityDevice);
        activityTools.Controls.Add(refreshActivity);
        activityTools.Dock = DockStyle.Fill;
        activityTools.Location = new Point(0, 0);
        activityTools.Margin = new Padding(0);
        activityTools.Name = "activityTools";
        activityTools.Size = new Size(1229, 53);
        activityTools.TabIndex = 0;
        // 
        // activityDeviceLabel
        // 
        activityDeviceLabel.AutoEllipsis = true;
        activityDeviceLabel.Location = new Point(7, 8);
        activityDeviceLabel.Name = "activityDeviceLabel";
        activityDeviceLabel.Size = new Size(91, 32);
        activityDeviceLabel.TabIndex = 0;
        activityDeviceLabel.Text = "Thiết bị";
        activityDeviceLabel.TextAlign = ContentAlignment.MiddleLeft;
        activityDeviceLabel.UseMnemonic = false;
        // 
        // _activityDevice
        // 
        _activityDevice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _activityDevice.DropDownStyle = ComboBoxStyle.DropDownList;
        _activityDevice.FormattingEnabled = true;
        _activityDevice.Location = new Point(105, 9);
        _activityDevice.Margin = new Padding(3, 4, 3, 4);
        _activityDevice.Name = "_activityDevice";
        _activityDevice.Size = new Size(504, 28);
        _activityDevice.TabIndex = 1;
        _activityDevice.SelectedIndexChanged += ActivityDevice_Changed;
        // 
        // refreshActivity
        // 
        refreshActivity.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refreshActivity.Location = new Point(1076, 4);
        refreshActivity.Margin = new Padding(3, 4, 3, 4);
        refreshActivity.Name = "refreshActivity";
        refreshActivity.Size = new Size(142, 40);
        refreshActivity.TabIndex = 2;
        refreshActivity.Text = "Làm mới";
        refreshActivity.UseVisualStyleBackColor = true;
        refreshActivity.Click += RefreshActivity_Click;
        // 
        // _activity
        // 
        _activity.Dock = DockStyle.Fill;
        _activity.Location = new Point(3, 58);
        _activity.Margin = new Padding(3, 5, 3, 5);
        _activity.Name = "_activity";
        _activity.Size = new Size(1223, 774);
        _activity.TabIndex = 1;
        _activity.Load += _activity_Load;
        // 
        // _lblServerStatus
        // 
        _lblServerStatus.AutoEllipsis = true;
        _lblServerStatus.Dock = DockStyle.Fill;
        _lblServerStatus.Location = new Point(3, 894);
        _lblServerStatus.Name = "_lblServerStatus";
        _lblServerStatus.Size = new Size(1251, 37);
        _lblServerStatus.TabIndex = 1;
        _lblServerStatus.Text = "Chưa khởi động máy chủ.";
        _lblServerStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblServerStatus.UseMnemonic = false;
        // 
        // ServerForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1271, 947);
        Controls.Add(frame);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1003, 744);
        Name = "ServerForm";
        Padding = new Padding(7, 8, 7, 8);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Network Monitor - Server";
        frame.ResumeLayout(false);
        _tabs.ResumeLayout(false);
        overviewPage.ResumeLayout(false);
        overviewLayout.ResumeLayout(false);
        serverGroup.ResumeLayout(false);
        serverTotals.ResumeLayout(false);
        overviewGroup.ResumeLayout(false);
        clientTotals.ResumeLayout(false);
        metric0.ResumeLayout(false);
        metric1.ResumeLayout(false);
        metric2.ResumeLayout(false);
        metric3.ResumeLayout(false);
        devicesGroup.ResumeLayout(false);
        devicesLayout.ResumeLayout(false);
        deviceTools.ResumeLayout(false);
        deviceTools.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_devicesGrid).EndInit();
        detailsLayout.ResumeLayout(false);
        selectedGroup.ResumeLayout(false);
        selectedLayout.ResumeLayout(false);
        selectedTools.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_connectionsGrid).EndInit();
        overviewPlotGroup.ResumeLayout(false);
        statisticsPage.ResumeLayout(false);
        statisticsLayout.ResumeLayout(false);
        statisticsTools.ResumeLayout(false);
        activityPage.ResumeLayout(false);
        activityLayout.ResumeLayout(false);
        activityTools.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel frame;
    private TabControl _tabs;
    private TabPage overviewPage;
    private TabPage statisticsPage;
    private TabPage activityPage;
    private TableLayoutPanel overviewLayout;
    private GroupBox serverGroup;
    private TableLayoutPanel serverTotals;
    private Label _serverInfo;
    private Button _serverStatsButton;
    private Label serverDownloadLabel;
    private Label serverUploadLabel;
    private Label serverPingLabel;
    private Label serverTcpLabel;
    private Label _serverDownload;
    private Label _serverUpload;
    private Label _serverPing;
    private Label _serverTcp;
    private Label _serverDownloaded;
    private Label _serverUploaded;
    private Label _serverGateway;
    private Label serverTcpScope;
    private GroupBox overviewGroup;
    private TableLayoutPanel clientTotals;
    private TableLayoutPanel metric0;
    private Label caption0;
    private Label _lblDeviceCount;
    private TableLayoutPanel metric1;
    private Label caption1;
    private Label _lblTotalDownload;
    private TableLayoutPanel metric2;
    private Label caption2;
    private Label _lblTotalUpload;
    private TableLayoutPanel metric3;
    private Label caption3;
    private Label _lblTotalConnections;
    private GroupBox devicesGroup;
    private TableLayoutPanel devicesLayout;
    private Panel deviceTools;
    private Label findDeviceLabel;
    private TextBox _clientSearch;
    private Button clearClients;
    private Button refreshClients;
    private Button _allCsv;
    private Button _disconnect;
    private DataGridViewTextBoxColumn devicesGridMachine;
    private DataGridViewTextBoxColumn devicesGridUser;
    private DataGridViewTextBoxColumn devicesGridIp;
    private DataGridViewTextBoxColumn devicesGridAdapter;
    private DataGridViewTextBoxColumn devicesGridDownload;
    private DataGridViewTextBoxColumn devicesGridUpload;
    private DataGridViewTextBoxColumn devicesGridPing;
    private DataGridViewTextBoxColumn devicesGridConnections;
    private DataGridViewTextBoxColumn devicesGridSeen;
    private DataGridView _devicesGrid;
    private TableLayoutPanel detailsLayout;
    private GroupBox selectedGroup;
    private TableLayoutPanel selectedLayout;
    private Panel selectedTools;
    private Label _lblSelectedInfo;
    private Button _selectedCsv;
    private DataGridViewTextBoxColumn connectionsGridProcess;
    private DataGridViewTextBoxColumn connectionsGridPid;
    private DataGridViewTextBoxColumn connectionsGridProtocol;
    private DataGridViewTextBoxColumn connectionsGridLocal;
    private DataGridViewTextBoxColumn connectionsGridRemote;
    private DataGridViewTextBoxColumn connectionsGridState;
    private DataGridView _connectionsGrid;
    private Label _detailInfo;
    private GroupBox overviewPlotGroup;
    private ScottPlot.WinForms.FormsPlot _plot;
    private TableLayoutPanel statisticsLayout;
    private Panel statisticsTools;
    private Label statsClientLabel;
    private ComboBox _statsClients;
    private Label statsAdapterLabel;
    private ComboBox _statsAdapter;
    private StatisticsView _stats;
    private TableLayoutPanel activityLayout;
    private Panel activityTools;
    private Label activityDeviceLabel;
    private ComboBox _activityDevice;
    private Button refreshActivity;
    private ActivityView _activity;
    private Label _lblServerStatus;
}

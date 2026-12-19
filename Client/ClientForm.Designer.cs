namespace NetworkMonitor;

partial class ClientForm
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
        frame = new TableLayoutPanel();
        clientTools = new Panel();
        adapterLabel = new Label();
        _cmbAdapters = new ComboBox();
        btnExit = new Button();
        _tabs = new TabControl();
        overviewPage = new TabPage();
        overviewLayout = new TableLayoutPanel();
        overviewGroup = new GroupBox();
        clientMetrics = new TableLayoutPanel();
        _lblDownloadCaption = new Label();
        _lblDownload = new Label();
        _lblUploadCaption = new Label();
        _lblUpload = new Label();
        _totalDownCaption = new Label();
        _totalDown = new Label();
        _totalUpCaption = new Label();
        _totalUp = new Label();
        _lblPingCaption = new Label();
        _lblPing = new Label();
        _lblLastUpdatedCaption = new Label();
        _lblLastUpdated = new Label();
        adapterGroup = new GroupBox();
        networkLayout = new TableLayoutPanel();
        _lblIpCaption = new Label();
        _lblIp = new Label();
        _lblMacCaption = new Label();
        _lblMac = new Label();
        _lblGatewayCaption = new Label();
        _lblGateway = new Label();
        _lblSpeedCaption = new Label();
        _lblSpeed = new Label();
        _adapterStatusCaption = new Label();
        _adapterStatus = new Label();
        _lblSourceCaption = new Label();
        _lblSource = new Label();
        overviewPlotGroup = new GroupBox();
        _plot = new ScottPlot.WinForms.FormsPlot();
        statisticsPage = new TabPage();
        statisticsLayout = new TableLayoutPanel();
        statisticsTools = new Panel();
        _statsCard = new Label();
        _stats = new StatisticsView();
        activityPage = new TabPage();
        activityLayout = new TableLayoutPanel();
        activityTools = new Panel();
        _localDevice = new Label();
        refreshActivity = new Button();
        _activity = new ActivityView();
        _lblStatus = new Label();
        frame.SuspendLayout();
        clientTools.SuspendLayout();
        _tabs.SuspendLayout();
        overviewPage.SuspendLayout();
        overviewLayout.SuspendLayout();
        overviewGroup.SuspendLayout();
        clientMetrics.SuspendLayout();
        adapterGroup.SuspendLayout();
        networkLayout.SuspendLayout();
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
        frame.Controls.Add(clientTools, 0, 0);
        frame.Controls.Add(_tabs, 0, 1);
        frame.Controls.Add(_lblStatus, 0, 2);
        frame.Dock = DockStyle.Fill;
        frame.Location = new Point(7, 8);
        frame.Margin = new Padding(0);
        frame.Name = "frame";
        frame.RowCount = 3;
        frame.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
        frame.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        frame.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        frame.Size = new Size(1257, 931);
        frame.TabIndex = 0;
        // 
        // clientTools
        // 
        clientTools.Controls.Add(adapterLabel);
        clientTools.Controls.Add(_cmbAdapters);
        clientTools.Controls.Add(btnExit);
        clientTools.Dock = DockStyle.Fill;
        clientTools.Location = new Point(0, 0);
        clientTools.Margin = new Padding(0);
        clientTools.Name = "clientTools";
        clientTools.Size = new Size(1257, 53);
        clientTools.TabIndex = 0;
        // 
        // adapterLabel
        // 
        adapterLabel.AutoEllipsis = true;
        adapterLabel.Location = new Point(7, 8);
        adapterLabel.Name = "adapterLabel";
        adapterLabel.Size = new Size(101, 32);
        adapterLabel.TabIndex = 0;
        adapterLabel.Text = "Card mạng";
        adapterLabel.TextAlign = ContentAlignment.MiddleLeft;
        adapterLabel.UseMnemonic = false;
        // 
        // _cmbAdapters
        // 
        _cmbAdapters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _cmbAdapters.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbAdapters.FormattingEnabled = true;
        _cmbAdapters.Location = new Point(112, 9);
        _cmbAdapters.Margin = new Padding(3, 4, 3, 4);
        _cmbAdapters.Name = "_cmbAdapters";
        _cmbAdapters.Size = new Size(1002, 28);
        _cmbAdapters.TabIndex = 1;
        _cmbAdapters.SelectedIndexChanged += AdapterSelectionChanged;
        // 
        // btnExit
        // 
        btnExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExit.Location = new Point(1132, 4);
        btnExit.Margin = new Padding(3, 4, 3, 4);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(121, 40);
        btnExit.TabIndex = 2;
        btnExit.Text = "Thoát";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += Exit_Click;
        // 
        // _tabs
        // 
        _tabs.Controls.Add(overviewPage);
        _tabs.Controls.Add(statisticsPage);
        _tabs.Controls.Add(activityPage);
        _tabs.Dock = DockStyle.Fill;
        _tabs.Location = new Point(3, 57);
        _tabs.Margin = new Padding(3, 4, 3, 4);
        _tabs.Name = "_tabs";
        _tabs.SelectedIndex = 0;
        _tabs.Size = new Size(1251, 830);
        _tabs.TabIndex = 1;
        _tabs.SelectedIndexChanged += Tab_Changed;
        // 
        // overviewPage
        // 
        overviewPage.Controls.Add(overviewLayout);
        overviewPage.Location = new Point(4, 29);
        overviewPage.Margin = new Padding(3, 4, 3, 4);
        overviewPage.Name = "overviewPage";
        overviewPage.Padding = new Padding(7, 8, 7, 8);
        overviewPage.Size = new Size(1243, 797);
        overviewPage.TabIndex = 0;
        overviewPage.Text = "Tổng quan";
        overviewPage.UseVisualStyleBackColor = true;
        // 
        // overviewLayout
        // 
        overviewLayout.ColumnCount = 1;
        overviewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        overviewLayout.Controls.Add(overviewGroup, 0, 0);
        overviewLayout.Controls.Add(adapterGroup, 0, 1);
        overviewLayout.Controls.Add(overviewPlotGroup, 0, 2);
        overviewLayout.Dock = DockStyle.Fill;
        overviewLayout.Location = new Point(7, 8);
        overviewLayout.Margin = new Padding(0);
        overviewLayout.Name = "overviewLayout";
        overviewLayout.RowCount = 3;
        overviewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 187F));
        overviewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 176F));
        overviewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        overviewLayout.Size = new Size(1229, 781);
        overviewLayout.TabIndex = 0;
        // 
        // overviewGroup
        // 
        overviewGroup.Controls.Add(clientMetrics);
        overviewGroup.Dock = DockStyle.Fill;
        overviewGroup.Location = new Point(3, 4);
        overviewGroup.Margin = new Padding(3, 4, 3, 4);
        overviewGroup.Name = "overviewGroup";
        overviewGroup.Padding = new Padding(9, 5, 9, 9);
        overviewGroup.Size = new Size(1223, 179);
        overviewGroup.TabIndex = 0;
        overviewGroup.TabStop = false;
        overviewGroup.Text = "Lưu lượng của card đang chọn";
        // 
        // clientMetrics
        // 
        clientMetrics.ColumnCount = 4;
        clientMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        clientMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        clientMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        clientMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        clientMetrics.Controls.Add(_lblDownloadCaption, 0, 0);
        clientMetrics.Controls.Add(_lblDownload, 1, 0);
        clientMetrics.Controls.Add(_lblUploadCaption, 2, 0);
        clientMetrics.Controls.Add(_lblUpload, 3, 0);
        clientMetrics.Controls.Add(_totalDownCaption, 0, 1);
        clientMetrics.Controls.Add(_totalDown, 1, 1);
        clientMetrics.Controls.Add(_totalUpCaption, 2, 1);
        clientMetrics.Controls.Add(_totalUp, 3, 1);
        clientMetrics.Controls.Add(_lblPingCaption, 0, 2);
        clientMetrics.Controls.Add(_lblPing, 1, 2);
        clientMetrics.Controls.Add(_lblLastUpdatedCaption, 2, 2);
        clientMetrics.Controls.Add(_lblLastUpdated, 3, 2);
        clientMetrics.Dock = DockStyle.Fill;
        clientMetrics.Location = new Point(9, 25);
        clientMetrics.Margin = new Padding(0);
        clientMetrics.Name = "clientMetrics";
        clientMetrics.RowCount = 3;
        clientMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        clientMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        clientMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
        clientMetrics.Size = new Size(1205, 145);
        clientMetrics.TabIndex = 0;
        // 
        // _lblDownloadCaption
        // 
        _lblDownloadCaption.AutoEllipsis = true;
        _lblDownloadCaption.Dock = DockStyle.Fill;
        _lblDownloadCaption.Location = new Point(3, 0);
        _lblDownloadCaption.Name = "_lblDownloadCaption";
        _lblDownloadCaption.Size = new Size(210, 47);
        _lblDownloadCaption.TabIndex = 0;
        _lblDownloadCaption.Text = "Tải xuống";
        _lblDownloadCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblDownloadCaption.UseMnemonic = false;
        // 
        // _lblDownload
        // 
        _lblDownload.AutoEllipsis = true;
        _lblDownload.Dock = DockStyle.Fill;
        _lblDownload.ForeColor = Color.FromArgb(0, 102, 184);
        _lblDownload.Location = new Point(219, 0);
        _lblDownload.Name = "_lblDownload";
        _lblDownload.Size = new Size(379, 47);
        _lblDownload.TabIndex = 1;
        _lblDownload.Text = "—";
        _lblDownload.TextAlign = ContentAlignment.MiddleLeft;
        _lblDownload.UseMnemonic = false;
        // 
        // _lblUploadCaption
        // 
        _lblUploadCaption.AutoEllipsis = true;
        _lblUploadCaption.Dock = DockStyle.Fill;
        _lblUploadCaption.Location = new Point(604, 0);
        _lblUploadCaption.Name = "_lblUploadCaption";
        _lblUploadCaption.Size = new Size(210, 47);
        _lblUploadCaption.TabIndex = 2;
        _lblUploadCaption.Text = "Tải lên";
        _lblUploadCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblUploadCaption.UseMnemonic = false;
        // 
        // _lblUpload
        // 
        _lblUpload.AutoEllipsis = true;
        _lblUpload.Dock = DockStyle.Fill;
        _lblUpload.ForeColor = Color.FromArgb(16, 124, 65);
        _lblUpload.Location = new Point(820, 0);
        _lblUpload.Name = "_lblUpload";
        _lblUpload.Size = new Size(382, 47);
        _lblUpload.TabIndex = 3;
        _lblUpload.Text = "—";
        _lblUpload.TextAlign = ContentAlignment.MiddleLeft;
        _lblUpload.UseMnemonic = false;
        // 
        // _totalDownCaption
        // 
        _totalDownCaption.AutoEllipsis = true;
        _totalDownCaption.Dock = DockStyle.Fill;
        _totalDownCaption.Location = new Point(3, 47);
        _totalDownCaption.Name = "_totalDownCaption";
        _totalDownCaption.Size = new Size(210, 47);
        _totalDownCaption.TabIndex = 4;
        _totalDownCaption.Text = "Tổng tải xuống";
        _totalDownCaption.TextAlign = ContentAlignment.MiddleLeft;
        _totalDownCaption.UseMnemonic = false;
        // 
        // _totalDown
        // 
        _totalDown.AutoEllipsis = true;
        _totalDown.Dock = DockStyle.Fill;
        _totalDown.ForeColor = Color.FromArgb(0, 102, 184);
        _totalDown.Location = new Point(219, 47);
        _totalDown.Name = "_totalDown";
        _totalDown.Size = new Size(379, 47);
        _totalDown.TabIndex = 5;
        _totalDown.Text = "—";
        _totalDown.TextAlign = ContentAlignment.MiddleLeft;
        _totalDown.UseMnemonic = false;
        // 
        // _totalUpCaption
        // 
        _totalUpCaption.AutoEllipsis = true;
        _totalUpCaption.Dock = DockStyle.Fill;
        _totalUpCaption.Location = new Point(604, 47);
        _totalUpCaption.Name = "_totalUpCaption";
        _totalUpCaption.Size = new Size(210, 47);
        _totalUpCaption.TabIndex = 6;
        _totalUpCaption.Text = "Tổng tải lên";
        _totalUpCaption.TextAlign = ContentAlignment.MiddleLeft;
        _totalUpCaption.UseMnemonic = false;
        // 
        // _totalUp
        // 
        _totalUp.AutoEllipsis = true;
        _totalUp.Dock = DockStyle.Fill;
        _totalUp.ForeColor = Color.FromArgb(16, 124, 65);
        _totalUp.Location = new Point(820, 47);
        _totalUp.Name = "_totalUp";
        _totalUp.Size = new Size(382, 47);
        _totalUp.TabIndex = 7;
        _totalUp.Text = "—";
        _totalUp.TextAlign = ContentAlignment.MiddleLeft;
        _totalUp.UseMnemonic = false;
        // 
        // _lblPingCaption
        // 
        _lblPingCaption.AutoEllipsis = true;
        _lblPingCaption.Dock = DockStyle.Fill;
        _lblPingCaption.Location = new Point(3, 94);
        _lblPingCaption.Name = "_lblPingCaption";
        _lblPingCaption.Size = new Size(210, 51);
        _lblPingCaption.TabIndex = 8;
        _lblPingCaption.Text = "Ping";
        _lblPingCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblPingCaption.UseMnemonic = false;
        // 
        // _lblPing
        // 
        _lblPing.AutoEllipsis = true;
        _lblPing.Dock = DockStyle.Fill;
        _lblPing.Location = new Point(219, 94);
        _lblPing.Name = "_lblPing";
        _lblPing.Size = new Size(379, 51);
        _lblPing.TabIndex = 9;
        _lblPing.Text = "—";
        _lblPing.TextAlign = ContentAlignment.MiddleLeft;
        _lblPing.UseMnemonic = false;
        // 
        // _lblLastUpdatedCaption
        // 
        _lblLastUpdatedCaption.AutoEllipsis = true;
        _lblLastUpdatedCaption.Dock = DockStyle.Fill;
        _lblLastUpdatedCaption.Location = new Point(604, 94);
        _lblLastUpdatedCaption.Name = "_lblLastUpdatedCaption";
        _lblLastUpdatedCaption.Size = new Size(210, 51);
        _lblLastUpdatedCaption.TabIndex = 10;
        _lblLastUpdatedCaption.Text = "Cập nhật lúc";
        _lblLastUpdatedCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblLastUpdatedCaption.UseMnemonic = false;
        // 
        // _lblLastUpdated
        // 
        _lblLastUpdated.AutoEllipsis = true;
        _lblLastUpdated.Dock = DockStyle.Fill;
        _lblLastUpdated.Location = new Point(820, 94);
        _lblLastUpdated.Name = "_lblLastUpdated";
        _lblLastUpdated.Size = new Size(382, 51);
        _lblLastUpdated.TabIndex = 11;
        _lblLastUpdated.Text = "—";
        _lblLastUpdated.TextAlign = ContentAlignment.MiddleLeft;
        _lblLastUpdated.UseMnemonic = false;
        // 
        // adapterGroup
        // 
        adapterGroup.Controls.Add(networkLayout);
        adapterGroup.Dock = DockStyle.Fill;
        adapterGroup.Location = new Point(3, 191);
        adapterGroup.Margin = new Padding(3, 4, 3, 4);
        adapterGroup.Name = "adapterGroup";
        adapterGroup.Padding = new Padding(9, 5, 9, 9);
        adapterGroup.Size = new Size(1223, 168);
        adapterGroup.TabIndex = 1;
        adapterGroup.TabStop = false;
        adapterGroup.Text = "Thông tin mạng";
        // 
        // networkLayout
        // 
        networkLayout.ColumnCount = 4;
        networkLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        networkLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        networkLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        networkLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        networkLayout.Controls.Add(_lblIpCaption, 0, 0);
        networkLayout.Controls.Add(_lblIp, 1, 0);
        networkLayout.Controls.Add(_lblMacCaption, 2, 0);
        networkLayout.Controls.Add(_lblMac, 3, 0);
        networkLayout.Controls.Add(_lblGatewayCaption, 0, 1);
        networkLayout.Controls.Add(_lblGateway, 1, 1);
        networkLayout.Controls.Add(_lblSpeedCaption, 2, 1);
        networkLayout.Controls.Add(_lblSpeed, 3, 1);
        networkLayout.Controls.Add(_adapterStatusCaption, 0, 2);
        networkLayout.Controls.Add(_adapterStatus, 1, 2);
        networkLayout.Controls.Add(_lblSourceCaption, 2, 2);
        networkLayout.Controls.Add(_lblSource, 3, 2);
        networkLayout.Dock = DockStyle.Fill;
        networkLayout.Location = new Point(9, 25);
        networkLayout.Margin = new Padding(0);
        networkLayout.Name = "networkLayout";
        networkLayout.RowCount = 3;
        networkLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        networkLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
        networkLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
        networkLayout.Size = new Size(1205, 134);
        networkLayout.TabIndex = 0;
        // 
        // _lblIpCaption
        // 
        _lblIpCaption.AutoEllipsis = true;
        _lblIpCaption.Dock = DockStyle.Fill;
        _lblIpCaption.Location = new Point(3, 0);
        _lblIpCaption.Name = "_lblIpCaption";
        _lblIpCaption.Size = new Size(210, 44);
        _lblIpCaption.TabIndex = 0;
        _lblIpCaption.Text = "Địa chỉ IP";
        _lblIpCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblIpCaption.UseMnemonic = false;
        // 
        // _lblIp
        // 
        _lblIp.AutoEllipsis = true;
        _lblIp.Dock = DockStyle.Fill;
        _lblIp.Location = new Point(219, 0);
        _lblIp.Name = "_lblIp";
        _lblIp.Size = new Size(379, 44);
        _lblIp.TabIndex = 1;
        _lblIp.Text = "—";
        _lblIp.TextAlign = ContentAlignment.MiddleLeft;
        _lblIp.UseMnemonic = false;
        // 
        // _lblMacCaption
        // 
        _lblMacCaption.AutoEllipsis = true;
        _lblMacCaption.Dock = DockStyle.Fill;
        _lblMacCaption.Location = new Point(604, 0);
        _lblMacCaption.Name = "_lblMacCaption";
        _lblMacCaption.Size = new Size(210, 44);
        _lblMacCaption.TabIndex = 2;
        _lblMacCaption.Text = "Địa chỉ MAC";
        _lblMacCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblMacCaption.UseMnemonic = false;
        // 
        // _lblMac
        // 
        _lblMac.AutoEllipsis = true;
        _lblMac.Dock = DockStyle.Fill;
        _lblMac.Location = new Point(820, 0);
        _lblMac.Name = "_lblMac";
        _lblMac.Size = new Size(382, 44);
        _lblMac.TabIndex = 3;
        _lblMac.Text = "—";
        _lblMac.TextAlign = ContentAlignment.MiddleLeft;
        _lblMac.UseMnemonic = false;
        // 
        // _lblGatewayCaption
        // 
        _lblGatewayCaption.AutoEllipsis = true;
        _lblGatewayCaption.Dock = DockStyle.Fill;
        _lblGatewayCaption.Location = new Point(3, 44);
        _lblGatewayCaption.Name = "_lblGatewayCaption";
        _lblGatewayCaption.Size = new Size(210, 44);
        _lblGatewayCaption.TabIndex = 4;
        _lblGatewayCaption.Text = "Gateway";
        _lblGatewayCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblGatewayCaption.UseMnemonic = false;
        // 
        // _lblGateway
        // 
        _lblGateway.AutoEllipsis = true;
        _lblGateway.Dock = DockStyle.Fill;
        _lblGateway.Location = new Point(219, 44);
        _lblGateway.Name = "_lblGateway";
        _lblGateway.Size = new Size(379, 44);
        _lblGateway.TabIndex = 5;
        _lblGateway.Text = "—";
        _lblGateway.TextAlign = ContentAlignment.MiddleLeft;
        _lblGateway.UseMnemonic = false;
        // 
        // _lblSpeedCaption
        // 
        _lblSpeedCaption.AutoEllipsis = true;
        _lblSpeedCaption.Dock = DockStyle.Fill;
        _lblSpeedCaption.Location = new Point(604, 44);
        _lblSpeedCaption.Name = "_lblSpeedCaption";
        _lblSpeedCaption.Size = new Size(210, 44);
        _lblSpeedCaption.TabIndex = 6;
        _lblSpeedCaption.Text = "Tốc độ liên kết";
        _lblSpeedCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblSpeedCaption.UseMnemonic = false;
        // 
        // _lblSpeed
        // 
        _lblSpeed.AutoEllipsis = true;
        _lblSpeed.Dock = DockStyle.Fill;
        _lblSpeed.Location = new Point(820, 44);
        _lblSpeed.Name = "_lblSpeed";
        _lblSpeed.Size = new Size(382, 44);
        _lblSpeed.TabIndex = 7;
        _lblSpeed.Text = "—";
        _lblSpeed.TextAlign = ContentAlignment.MiddleLeft;
        _lblSpeed.UseMnemonic = false;
        // 
        // _adapterStatusCaption
        // 
        _adapterStatusCaption.AutoEllipsis = true;
        _adapterStatusCaption.Dock = DockStyle.Fill;
        _adapterStatusCaption.Location = new Point(3, 88);
        _adapterStatusCaption.Name = "_adapterStatusCaption";
        _adapterStatusCaption.Size = new Size(210, 46);
        _adapterStatusCaption.TabIndex = 8;
        _adapterStatusCaption.Text = "Card đang đo";
        _adapterStatusCaption.TextAlign = ContentAlignment.MiddleLeft;
        _adapterStatusCaption.UseMnemonic = false;
        // 
        // _adapterStatus
        // 
        _adapterStatus.AutoEllipsis = true;
        _adapterStatus.Dock = DockStyle.Fill;
        _adapterStatus.Location = new Point(219, 88);
        _adapterStatus.Name = "_adapterStatus";
        _adapterStatus.Size = new Size(379, 46);
        _adapterStatus.TabIndex = 9;
        _adapterStatus.Text = "—";
        _adapterStatus.TextAlign = ContentAlignment.MiddleLeft;
        _adapterStatus.UseMnemonic = false;
        // 
        // _lblSourceCaption
        // 
        _lblSourceCaption.AutoEllipsis = true;
        _lblSourceCaption.Dock = DockStyle.Fill;
        _lblSourceCaption.Location = new Point(604, 88);
        _lblSourceCaption.Name = "_lblSourceCaption";
        _lblSourceCaption.Size = new Size(210, 46);
        _lblSourceCaption.TabIndex = 10;
        _lblSourceCaption.Text = "Nguồn đo";
        _lblSourceCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblSourceCaption.UseMnemonic = false;
        // 
        // _lblSource
        // 
        _lblSource.AutoEllipsis = true;
        _lblSource.Dock = DockStyle.Fill;
        _lblSource.Location = new Point(820, 88);
        _lblSource.Name = "_lblSource";
        _lblSource.Size = new Size(382, 46);
        _lblSource.TabIndex = 11;
        _lblSource.Text = "—";
        _lblSource.TextAlign = ContentAlignment.MiddleLeft;
        _lblSource.UseMnemonic = false;
        // 
        // overviewPlotGroup
        // 
        overviewPlotGroup.Controls.Add(_plot);
        overviewPlotGroup.Dock = DockStyle.Fill;
        overviewPlotGroup.Location = new Point(3, 367);
        overviewPlotGroup.Margin = new Padding(3, 4, 3, 4);
        overviewPlotGroup.Name = "overviewPlotGroup";
        overviewPlotGroup.Padding = new Padding(9, 5, 9, 9);
        overviewPlotGroup.Size = new Size(1223, 410);
        overviewPlotGroup.TabIndex = 2;
        overviewPlotGroup.TabStop = false;
        overviewPlotGroup.Text = "Băng thông · 60 mẫu gần nhất";
        // 
        // _plot
        // 
        _plot.Dock = DockStyle.Fill;
        _plot.Location = new Point(9, 25);
        _plot.Margin = new Padding(3, 4, 3, 4);
        _plot.Name = "_plot";
        _plot.Size = new Size(1205, 376);
        _plot.TabIndex = 0;
        // 
        // statisticsPage
        // 
        statisticsPage.Controls.Add(statisticsLayout);
        statisticsPage.Location = new Point(4, 29);
        statisticsPage.Margin = new Padding(3, 4, 3, 4);
        statisticsPage.Name = "statisticsPage";
        statisticsPage.Padding = new Padding(7, 8, 7, 8);
        statisticsPage.Size = new Size(1243, 797);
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
        statisticsLayout.Size = new Size(1229, 781);
        statisticsLayout.TabIndex = 0;
        // 
        // statisticsTools
        // 
        statisticsTools.Controls.Add(_statsCard);
        statisticsTools.Dock = DockStyle.Fill;
        statisticsTools.Location = new Point(0, 0);
        statisticsTools.Margin = new Padding(0);
        statisticsTools.Name = "statisticsTools";
        statisticsTools.Size = new Size(1229, 53);
        statisticsTools.TabIndex = 0;
        // 
        // _statsCard
        // 
        _statsCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _statsCard.AutoEllipsis = true;
        _statsCard.Location = new Point(7, 7);
        _statsCard.Name = "_statsCard";
        _statsCard.Size = new Size(1214, 35);
        _statsCard.TabIndex = 0;
        _statsCard.Text = "Thống kê theo card đang chọn";
        _statsCard.TextAlign = ContentAlignment.MiddleLeft;
        _statsCard.UseMnemonic = false;
        // 
        // _stats
        // 
        _stats.Dock = DockStyle.Fill;
        _stats.Location = new Point(3, 58);
        _stats.Margin = new Padding(3, 5, 3, 5);
        _stats.Name = "_stats";
        _stats.Size = new Size(1223, 718);
        _stats.TabIndex = 1;
        // 
        // activityPage
        // 
        activityPage.Controls.Add(activityLayout);
        activityPage.Location = new Point(4, 29);
        activityPage.Margin = new Padding(3, 4, 3, 4);
        activityPage.Name = "activityPage";
        activityPage.Padding = new Padding(7, 8, 7, 8);
        activityPage.Size = new Size(1243, 797);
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
        activityLayout.Size = new Size(1229, 781);
        activityLayout.TabIndex = 0;
        // 
        // activityTools
        // 
        activityTools.Controls.Add(_localDevice);
        activityTools.Controls.Add(refreshActivity);
        activityTools.Dock = DockStyle.Fill;
        activityTools.Location = new Point(0, 0);
        activityTools.Margin = new Padding(0);
        activityTools.Name = "activityTools";
        activityTools.Size = new Size(1229, 53);
        activityTools.TabIndex = 0;
        // 
        // _localDevice
        // 
        _localDevice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _localDevice.AutoEllipsis = true;
        _localDevice.Location = new Point(7, 7);
        _localDevice.Name = "_localDevice";
        _localDevice.Size = new Size(1055, 35);
        _localDevice.TabIndex = 0;
        _localDevice.Text = "Máy này · TCP/UDP trên tất cả card mạng";
        _localDevice.TextAlign = ContentAlignment.MiddleLeft;
        _localDevice.UseMnemonic = false;
        // 
        // refreshActivity
        // 
        refreshActivity.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refreshActivity.Location = new Point(1076, 4);
        refreshActivity.Margin = new Padding(3, 4, 3, 4);
        refreshActivity.Name = "refreshActivity";
        refreshActivity.Size = new Size(142, 40);
        refreshActivity.TabIndex = 1;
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
        _activity.Size = new Size(1223, 718);
        _activity.TabIndex = 1;
        // 
        // _lblStatus
        // 
        _lblStatus.AutoEllipsis = true;
        _lblStatus.Dock = DockStyle.Fill;
        _lblStatus.Location = new Point(3, 891);
        _lblStatus.Name = "_lblStatus";
        _lblStatus.Size = new Size(1251, 40);
        _lblStatus.TabIndex = 2;
        _lblStatus.Text = "Chưa kết nối máy chủ.";
        _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblStatus.UseMnemonic = false;
        // 
        // ClientForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1271, 947);
        Controls.Add(frame);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1003, 744);
        Name = "ClientForm";
        Padding = new Padding(7, 8, 7, 8);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Network Monitor - Client";
        frame.ResumeLayout(false);
        clientTools.ResumeLayout(false);
        _tabs.ResumeLayout(false);
        overviewPage.ResumeLayout(false);
        overviewLayout.ResumeLayout(false);
        overviewGroup.ResumeLayout(false);
        clientMetrics.ResumeLayout(false);
        adapterGroup.ResumeLayout(false);
        networkLayout.ResumeLayout(false);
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
    private Panel clientTools;
    private Label adapterLabel;
    private ComboBox _cmbAdapters;
    private Button btnExit;
    private TabControl _tabs;
    private TabPage overviewPage;
    private TabPage statisticsPage;
    private TabPage activityPage;
    private TableLayoutPanel overviewLayout;
    private GroupBox overviewGroup;
    private TableLayoutPanel clientMetrics;
    private Label _lblDownloadCaption;
    private Label _lblDownload;
    private Label _lblUploadCaption;
    private Label _lblUpload;
    private Label _totalDownCaption;
    private Label _totalDown;
    private Label _totalUpCaption;
    private Label _totalUp;
    private Label _lblPingCaption;
    private Label _lblPing;
    private Label _lblLastUpdatedCaption;
    private Label _lblLastUpdated;
    private GroupBox adapterGroup;
    private TableLayoutPanel networkLayout;
    private Label _lblIpCaption;
    private Label _lblIp;
    private Label _lblMacCaption;
    private Label _lblMac;
    private Label _lblGatewayCaption;
    private Label _lblGateway;
    private Label _lblSpeedCaption;
    private Label _lblSpeed;
    private Label _adapterStatusCaption;
    private Label _adapterStatus;
    private Label _lblSourceCaption;
    private Label _lblSource;
    private GroupBox overviewPlotGroup;
    private ScottPlot.WinForms.FormsPlot _plot;
    private TableLayoutPanel statisticsLayout;
    private Panel statisticsTools;
    private Label _statsCard;
    private StatisticsView _stats;
    private TableLayoutPanel activityLayout;
    private Panel activityTools;
    private Label _localDevice;
    private Button refreshActivity;
    private ActivityView _activity;
    private Label _lblStatus;
}

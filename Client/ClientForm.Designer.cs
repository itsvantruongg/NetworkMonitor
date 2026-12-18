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
        _tabs = new TabControl();
        _usagePage = new TabPage();
        _processPage = new TabPage();
        _portPage = new TabPage();
        _processHint = new Label();
        _processLabel = new Label();
        _processSearch = new TextBox();
        _clearProcesses = new Button();
        _refreshProcesses = new Button();
        _viewProcessPorts = new Button();
        _processGridName = new DataGridViewTextBoxColumn();
        _processGridPid = new DataGridViewTextBoxColumn();
        _processGridListen = new DataGridViewTextBoxColumn();
        _processGridTcp = new DataGridViewTextBoxColumn();
        _processGridUdp = new DataGridViewTextBoxColumn();
        _processGrid = new DataGridView();
        _processCount = new Label();
        _portHint = new Label();
        _fromLabel = new Label();
        _portFrom = new NumericUpDown();
        _toLabel = new Label();
        _portTo = new NumericUpDown();
        _portMode = new ComboBox();
        _refreshPorts = new Button();
        _portSearchLabel = new Label();
        _portSearch = new TextBox();
        _clearPorts = new Button();
        _portGridName = new DataGridViewTextBoxColumn();
        _portGridPid = new DataGridViewTextBoxColumn();
        _portGridProtocol = new DataGridViewTextBoxColumn();
        _portGridIp = new DataGridViewTextBoxColumn();
        _portGridPort = new DataGridViewTextBoxColumn();
        _portGridRemote = new DataGridViewTextBoxColumn();
        _portGridState = new DataGridViewTextBoxColumn();
        _portGrid = new DataGridView();
        _portCount = new Label();
        _adapterLabel = new Label();
        _cmbAdapters = new ComboBox();
        _btnLogout = new Button();
        _info = new GroupBox();
        _nameLabel = new Label();
        _identity = new Label();
        _ipLabel = new Label();
        _lblIp = new Label();
        _gatewayLabel = new Label();
        _lblGateway = new Label();
        _macLabel = new Label();
        _lblMac = new Label();
        _speedLabel = new Label();
        _lblSpeed = new Label();
        _updatedLabel = new Label();
        _lblLastUpdated = new Label();
        _maskLabel = new Label();
        _lblMask = new Label();
        _dnsLabel = new Label();
        _lblDns = new Label();
        _adapterStatus = new Label();
        _usage = new GroupBox();
        _trafficMetrics = new TableLayoutPanel();
        _lblDownloadCaption = new Label();
        _lblDownload = new Label();
        _downloadBits = new Label();
        _lblTotalDownload = new Label();
        _lblUploadCaption = new Label();
        _lblUpload = new Label();
        _uploadBits = new Label();
        _lblTotalUpload = new Label();
        _pingLabel = new Label();
        _lblPing = new Label();
        _pingTarget = new Label();
        _pingTime = new Label();
        _sourceLabel = new Label();
        _lblSource = new Label();
        _chartPanel = new GroupBox();
        _plot = new ScottPlot.WinForms.FormsPlot();
        _lblStatus = new Label();
        _tabs.SuspendLayout();
        _usagePage.SuspendLayout();
        _processPage.SuspendLayout();
        _portPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_processGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_portFrom).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_portTo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_portGrid).BeginInit();
        _info.SuspendLayout();
        _usage.SuspendLayout();
        _trafficMetrics.SuspendLayout();
        _chartPanel.SuspendLayout();
        SuspendLayout();
        //
        // _tabs
        //
        _tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _tabs.Location = new Point(0, 0);
        _tabs.Name = "_tabs";
        _tabs.Size = new Size(840, 560);
        _tabs.TabIndex = 0;
        _tabs.SelectedIndex = 0;
        _tabs.Controls.Add(_usagePage);
        _tabs.Controls.Add(_processPage);
        _tabs.Controls.Add(_portPage);
        //
        // _usagePage
        //
        _usagePage.Location = new Point(4, 24);
        _usagePage.Name = "_usagePage";
        _usagePage.Size = new Size(832, 532);
        _usagePage.TabIndex = 0;
        _usagePage.Text = "Tổng quan";
        _usagePage.UseVisualStyleBackColor = true;
        _usagePage.Controls.Add(_adapterLabel);
        _usagePage.Controls.Add(_cmbAdapters);
        _usagePage.Controls.Add(_btnLogout);
        _usagePage.Controls.Add(_usage);
        _usagePage.Controls.Add(_chartPanel);
        _usagePage.Controls.Add(_info);
        //
        // _processPage
        //
        _processPage.Location = new Point(4, 24);
        _processPage.Name = "_processPage";
        _processPage.Size = new Size(832, 532);
        _processPage.TabIndex = 1;
        _processPage.Text = "Tiến trình";
        _processPage.UseVisualStyleBackColor = true;
        _processPage.Controls.Add(_processHint);
        _processPage.Controls.Add(_processLabel);
        _processPage.Controls.Add(_processSearch);
        _processPage.Controls.Add(_clearProcesses);
        _processPage.Controls.Add(_refreshProcesses);
        _processPage.Controls.Add(_viewProcessPorts);
        _processPage.Controls.Add(_processGrid);
        _processPage.Controls.Add(_processCount);
        //
        // _portPage
        //
        _portPage.Location = new Point(4, 24);
        _portPage.Name = "_portPage";
        _portPage.Size = new Size(832, 532);
        _portPage.TabIndex = 2;
        _portPage.Text = "Cổng và kết nối";
        _portPage.UseVisualStyleBackColor = true;
        _portPage.Controls.Add(_portHint);
        _portPage.Controls.Add(_fromLabel);
        _portPage.Controls.Add(_portFrom);
        _portPage.Controls.Add(_toLabel);
        _portPage.Controls.Add(_portTo);
        _portPage.Controls.Add(_portMode);
        _portPage.Controls.Add(_refreshPorts);
        _portPage.Controls.Add(_portSearchLabel);
        _portPage.Controls.Add(_portSearch);
        _portPage.Controls.Add(_clearPorts);
        _portPage.Controls.Add(_portGrid);
        _portPage.Controls.Add(_portCount);
        //
        // _processHint
        //
        _processHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _processHint.Location = new Point(10, 7);
        _processHint.Name = "_processHint";
        _processHint.Size = new Size(812, 23);
        _processHint.TabIndex = 0;
        _processHint.AutoEllipsis = true;
        _processHint.Text = "Danh sách này chỉ hiện trên Client. Chọn một tiến trình rồi bấm Xem kết nối để xem các cổng của nó.";
        _processHint.TextAlign = ContentAlignment.MiddleLeft;
        _processHint.UseMnemonic = false;
        //
        // _processLabel
        //
        _processLabel.Location = new Point(10, 39);
        _processLabel.Name = "_processLabel";
        _processLabel.Size = new Size(40, 24);
        _processLabel.TabIndex = 1;
        _processLabel.AutoEllipsis = true;
        _processLabel.Text = "Tìm";
        _processLabel.TextAlign = ContentAlignment.MiddleLeft;
        _processLabel.UseMnemonic = false;
        //
        // _processSearch
        //
        _processSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _processSearch.Location = new Point(54, 40);
        _processSearch.Name = "_processSearch";
        _processSearch.Size = new Size(410, 23);
        _processSearch.TabIndex = 2;
        _processSearch.PlaceholderText = "Tên tiến trình hoặc PID";
        //
        // _clearProcesses
        //
        _clearProcesses.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clearProcesses.Location = new Point(474, 37);
        _clearProcesses.Name = "_clearProcesses";
        _clearProcesses.Size = new Size(92, 29);
        _clearProcesses.TabIndex = 3;
        _clearProcesses.Text = "Xóa lọc";
        _clearProcesses.UseVisualStyleBackColor = true;
        //
        // _refreshProcesses
        //
        _refreshProcesses.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _refreshProcesses.Location = new Point(576, 37);
        _refreshProcesses.Name = "_refreshProcesses";
        _refreshProcesses.Size = new Size(98, 29);
        _refreshProcesses.TabIndex = 4;
        _refreshProcesses.Text = "Làm mới";
        _refreshProcesses.UseVisualStyleBackColor = true;
        //
        // _viewProcessPorts
        //
        _viewProcessPorts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _viewProcessPorts.Location = new Point(684, 37);
        _viewProcessPorts.Name = "_viewProcessPorts";
        _viewProcessPorts.Size = new Size(138, 29);
        _viewProcessPorts.TabIndex = 5;
        _viewProcessPorts.Text = "Xem kết nối";
        _viewProcessPorts.UseVisualStyleBackColor = true;
        //
        // _processGridName
        //
        _processGridName.Name = "_processGridName";
        _processGridName.HeaderText = "Tiến trình";
        _processGridName.MinimumWidth = 155;
        _processGridName.FillWeight = 35F;
        _processGridName.ReadOnly = true;
        _processGridName.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGridPid
        //
        _processGridPid.Name = "_processGridPid";
        _processGridPid.HeaderText = "PID";
        _processGridPid.MinimumWidth = 76;
        _processGridPid.FillWeight = 12F;
        _processGridPid.ReadOnly = true;
        _processGridPid.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGridListen
        //
        _processGridListen.Name = "_processGridListen";
        _processGridListen.HeaderText = "Cổng TCP LISTEN";
        _processGridListen.MinimumWidth = 130;
        _processGridListen.FillWeight = 20F;
        _processGridListen.ReadOnly = true;
        _processGridListen.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGridTcp
        //
        _processGridTcp.Name = "_processGridTcp";
        _processGridTcp.HeaderText = "TCP ESTABLISHED";
        _processGridTcp.MinimumWidth = 139;
        _processGridTcp.FillWeight = 20F;
        _processGridTcp.ReadOnly = true;
        _processGridTcp.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGridUdp
        //
        _processGridUdp.Name = "_processGridUdp";
        _processGridUdp.HeaderText = "Cổng UDP";
        _processGridUdp.MinimumWidth = 92;
        _processGridUdp.FillWeight = 13F;
        _processGridUdp.ReadOnly = true;
        _processGridUdp.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _processGrid
        //
        _processGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _processGrid.Location = new Point(10, 77);
        _processGrid.Name = "_processGrid";
        _processGrid.Size = new Size(812, 416);
        _processGrid.TabIndex = 6;
        _processGrid.VirtualMode = true;
        _processGrid.AllowUserToAddRows = false;
        _processGrid.AllowUserToDeleteRows = false;
        _processGrid.AllowUserToResizeRows = false;
        _processGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _processGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _processGrid.MultiSelect = false;
        _processGrid.ReadOnly = true;
        _processGrid.RowHeadersVisible = false;
        _processGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _processGrid.Columns.AddRange(new DataGridViewColumn[] { _processGridName, _processGridPid, _processGridListen, _processGridTcp, _processGridUdp });
        //
        // _processCount
        //
        _processCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _processCount.Location = new Point(10, 499);
        _processCount.Name = "_processCount";
        _processCount.Size = new Size(812, 24);
        _processCount.TabIndex = 7;
        _processCount.AutoEllipsis = true;
        _processCount.Text = "Chưa đọc danh sách tiến trình.";
        _processCount.TextAlign = ContentAlignment.MiddleLeft;
        _processCount.UseMnemonic = false;
        //
        // _portHint
        //
        _portHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _portHint.Location = new Point(10, 7);
        _portHint.Name = "_portHint";
        _portHint.Size = new Size(812, 23);
        _portHint.TabIndex = 0;
        _portHint.AutoEllipsis = true;
        _portHint.Text = "Chỉ đọc cổng trên máy này. Nhập cùng một số ở hai ô để tìm một cổng.";
        _portHint.TextAlign = ContentAlignment.MiddleLeft;
        _portHint.UseMnemonic = false;
        //
        // _fromLabel
        //
        _fromLabel.Location = new Point(10, 39);
        _fromLabel.Name = "_fromLabel";
        _fromLabel.Size = new Size(76, 24);
        _fromLabel.TabIndex = 1;
        _fromLabel.AutoEllipsis = true;
        _fromLabel.Text = "Từ cổng";
        _fromLabel.TextAlign = ContentAlignment.MiddleLeft;
        _fromLabel.UseMnemonic = false;
        //
        // _portFrom
        //
        _portFrom.Location = new Point(88, 39);
        _portFrom.Name = "_portFrom";
        _portFrom.Size = new Size(84, 23);
        _portFrom.TabIndex = 2;
        _portFrom.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _portFrom.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _portFrom.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // _toLabel
        //
        _toLabel.Location = new Point(187, 39);
        _toLabel.Name = "_toLabel";
        _toLabel.Size = new Size(42, 24);
        _toLabel.TabIndex = 3;
        _toLabel.AutoEllipsis = true;
        _toLabel.Text = "đến";
        _toLabel.TextAlign = ContentAlignment.MiddleLeft;
        _toLabel.UseMnemonic = false;
        //
        // _portTo
        //
        _portTo.Location = new Point(234, 39);
        _portTo.Name = "_portTo";
        _portTo.Size = new Size(84, 23);
        _portTo.TabIndex = 4;
        _portTo.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _portTo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _portTo.Value = new decimal(new int[] { 65535, 0, 0, 0 });
        //
        // _portMode
        //
        _portMode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _portMode.Location = new Point(332, 39);
        _portMode.Name = "_portMode";
        _portMode.Size = new Size(354, 23);
        _portMode.TabIndex = 5;
        _portMode.DropDownStyle = ComboBoxStyle.DropDownList;
        _portMode.FormattingEnabled = true;
        _portMode.Items.AddRange(new object[] { "TCP đang lắng nghe (LISTEN)", "Cổng UDP", "Tất cả kết nối TCP/UDP" });
        //
        // _refreshPorts
        //
        _refreshPorts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _refreshPorts.Location = new Point(696, 36);
        _refreshPorts.Name = "_refreshPorts";
        _refreshPorts.Size = new Size(126, 29);
        _refreshPorts.TabIndex = 6;
        _refreshPorts.Text = "Quét lại";
        _refreshPorts.UseVisualStyleBackColor = true;
        //
        // _portSearchLabel
        //
        _portSearchLabel.Location = new Point(10, 76);
        _portSearchLabel.Name = "_portSearchLabel";
        _portSearchLabel.Size = new Size(48, 23);
        _portSearchLabel.TabIndex = 7;
        _portSearchLabel.AutoEllipsis = true;
        _portSearchLabel.Text = "Tìm";
        _portSearchLabel.TextAlign = ContentAlignment.MiddleLeft;
        _portSearchLabel.UseMnemonic = false;
        //
        // _portSearch
        //
        _portSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _portSearch.Location = new Point(88, 76);
        _portSearch.Name = "_portSearch";
        _portSearch.Size = new Size(598, 23);
        _portSearch.TabIndex = 8;
        _portSearch.PlaceholderText = "Tên tiến trình, PID, IP, localhost, cổng hoặc trạng thái";
        //
        // _clearPorts
        //
        _clearPorts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _clearPorts.Location = new Point(696, 73);
        _clearPorts.Name = "_clearPorts";
        _clearPorts.Size = new Size(126, 29);
        _clearPorts.TabIndex = 9;
        _clearPorts.Text = "Xóa lọc";
        _clearPorts.UseVisualStyleBackColor = true;
        //
        // _portGridName
        //
        _portGridName.Name = "_portGridName";
        _portGridName.HeaderText = "Tiến trình";
        _portGridName.MinimumWidth = 100;
        _portGridName.FillWeight = 19F;
        _portGridName.ReadOnly = true;
        _portGridName.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _portGridPid
        //
        _portGridPid.Name = "_portGridPid";
        _portGridPid.HeaderText = "PID";
        _portGridPid.MinimumWidth = 60;
        _portGridPid.FillWeight = 8F;
        _portGridPid.ReadOnly = true;
        _portGridPid.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _portGridProtocol
        //
        _portGridProtocol.Name = "_portGridProtocol";
        _portGridProtocol.HeaderText = "Giao thức";
        _portGridProtocol.MinimumWidth = 80;
        _portGridProtocol.FillWeight = 11F;
        _portGridProtocol.ReadOnly = true;
        _portGridProtocol.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _portGridIp
        //
        _portGridIp.Name = "_portGridIp";
        _portGridIp.HeaderText = "IP cục bộ";
        _portGridIp.MinimumWidth = 105;
        _portGridIp.FillWeight = 17F;
        _portGridIp.ReadOnly = true;
        _portGridIp.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _portGridPort
        //
        _portGridPort.Name = "_portGridPort";
        _portGridPort.HeaderText = "Cổng";
        _portGridPort.MinimumWidth = 68;
        _portGridPort.FillWeight = 9F;
        _portGridPort.ReadOnly = true;
        _portGridPort.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _portGridRemote
        //
        _portGridRemote.Name = "_portGridRemote";
        _portGridRemote.HeaderText = "Đầu bên kia";
        _portGridRemote.MinimumWidth = 118;
        _portGridRemote.FillWeight = 19F;
        _portGridRemote.ReadOnly = true;
        _portGridRemote.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _portGridState
        //
        _portGridState.Name = "_portGridState";
        _portGridState.HeaderText = "Trạng thái";
        _portGridState.MinimumWidth = 110;
        _portGridState.FillWeight = 17F;
        _portGridState.ReadOnly = true;
        _portGridState.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // _portGrid
        //
        _portGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _portGrid.Location = new Point(10, 112);
        _portGrid.Name = "_portGrid";
        _portGrid.Size = new Size(812, 381);
        _portGrid.TabIndex = 10;
        _portGrid.VirtualMode = true;
        _portGrid.AllowUserToAddRows = false;
        _portGrid.AllowUserToDeleteRows = false;
        _portGrid.AllowUserToResizeRows = false;
        _portGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _portGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _portGrid.MultiSelect = false;
        _portGrid.ReadOnly = true;
        _portGrid.RowHeadersVisible = false;
        _portGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _portGrid.Columns.AddRange(new DataGridViewColumn[] { _portGridName, _portGridPid, _portGridProtocol, _portGridIp, _portGridPort, _portGridRemote, _portGridState });
        //
        // _portCount
        //
        _portCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _portCount.Location = new Point(10, 499);
        _portCount.Name = "_portCount";
        _portCount.Size = new Size(812, 24);
        _portCount.TabIndex = 11;
        _portCount.AutoEllipsis = true;
        _portCount.Text = "Chưa đọc bảng TCP/UDP.";
        _portCount.TextAlign = ContentAlignment.MiddleLeft;
        _portCount.UseMnemonic = false;
        //
        // _adapterLabel
        //
        _adapterLabel.Location = new Point(8, 11);
        _adapterLabel.Name = "_adapterLabel";
        _adapterLabel.Size = new Size(82, 23);
        _adapterLabel.TabIndex = 0;
        _adapterLabel.AutoEllipsis = true;
        _adapterLabel.Text = "Card mạng";
        _adapterLabel.TextAlign = ContentAlignment.MiddleLeft;
        _adapterLabel.UseMnemonic = false;
        //
        // _cmbAdapters
        //
        _cmbAdapters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _cmbAdapters.Location = new Point(95, 11);
        _cmbAdapters.Name = "_cmbAdapters";
        _cmbAdapters.Size = new Size(593, 23);
        _cmbAdapters.TabIndex = 1;
        _cmbAdapters.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbAdapters.FormattingEnabled = true;
        //
        // _btnLogout
        //
        _btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnLogout.Location = new Point(700, 8);
        _btnLogout.Name = "_btnLogout";
        _btnLogout.Size = new Size(124, 28);
        _btnLogout.TabIndex = 2;
        _btnLogout.Text = "Đổi máy chủ";
        _btnLogout.UseVisualStyleBackColor = true;
        //
        // _info
        //
        _info.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _info.Location = new Point(8, 364);
        _info.Name = "_info";
        _info.Size = new Size(816, 160);
        _info.TabIndex = 5;
        _info.TabStop = false;
        _info.Text = "Thông tin mạng";
        _info.Controls.Add(_nameLabel);
        _info.Controls.Add(_identity);
        _info.Controls.Add(_ipLabel);
        _info.Controls.Add(_lblIp);
        _info.Controls.Add(_gatewayLabel);
        _info.Controls.Add(_lblGateway);
        _info.Controls.Add(_macLabel);
        _info.Controls.Add(_lblMac);
        _info.Controls.Add(_speedLabel);
        _info.Controls.Add(_lblSpeed);
        _info.Controls.Add(_updatedLabel);
        _info.Controls.Add(_lblLastUpdated);
        _info.Controls.Add(_maskLabel);
        _info.Controls.Add(_lblMask);
        _info.Controls.Add(_dnsLabel);
        _info.Controls.Add(_lblDns);
        _info.Controls.Add(_adapterStatus);
        _info.Controls.Add(_sourceLabel);
        _info.Controls.Add(_lblSource);
        //
        // _nameLabel
        //
        _nameLabel.Location = new Point(14, 20);
        _nameLabel.Name = "_nameLabel";
        _nameLabel.Size = new Size(105, 21);
        _nameLabel.TabIndex = 0;
        _nameLabel.AutoEllipsis = true;
        _nameLabel.Text = "Tên máy";
        _nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        _nameLabel.UseMnemonic = false;
        //
        // _identity
        //
        _identity.Location = new Point(124, 20);
        _identity.Name = "_identity";
        _identity.Size = new Size(241, 21);
        _identity.TabIndex = 1;
        _identity.AutoEllipsis = true;
        _identity.Text = "—";
        _identity.TextAlign = ContentAlignment.MiddleLeft;
        _identity.UseMnemonic = false;
        //
        // _ipLabel
        //
        _ipLabel.Location = new Point(14, 42);
        _ipLabel.Name = "_ipLabel";
        _ipLabel.Size = new Size(105, 21);
        _ipLabel.TabIndex = 2;
        _ipLabel.AutoEllipsis = true;
        _ipLabel.Text = "Địa chỉ IPv4";
        _ipLabel.TextAlign = ContentAlignment.MiddleLeft;
        _ipLabel.UseMnemonic = false;
        //
        // _lblIp
        //
        _lblIp.Location = new Point(124, 42);
        _lblIp.Name = "_lblIp";
        _lblIp.Size = new Size(241, 21);
        _lblIp.TabIndex = 3;
        _lblIp.AutoEllipsis = true;
        _lblIp.Text = "—";
        _lblIp.TextAlign = ContentAlignment.MiddleLeft;
        _lblIp.UseMnemonic = false;
        //
        // _gatewayLabel
        //
        _gatewayLabel.Location = new Point(14, 64);
        _gatewayLabel.Name = "_gatewayLabel";
        _gatewayLabel.Size = new Size(105, 21);
        _gatewayLabel.TabIndex = 4;
        _gatewayLabel.AutoEllipsis = true;
        _gatewayLabel.Text = "Gateway";
        _gatewayLabel.TextAlign = ContentAlignment.MiddleLeft;
        _gatewayLabel.UseMnemonic = false;
        //
        // _lblGateway
        //
        _lblGateway.Location = new Point(124, 64);
        _lblGateway.Name = "_lblGateway";
        _lblGateway.Size = new Size(241, 21);
        _lblGateway.TabIndex = 5;
        _lblGateway.AutoEllipsis = true;
        _lblGateway.Text = "—";
        _lblGateway.TextAlign = ContentAlignment.MiddleLeft;
        _lblGateway.UseMnemonic = false;
        //
        // _macLabel
        //
        _macLabel.Location = new Point(378, 20);
        _macLabel.Name = "_macLabel";
        _macLabel.Size = new Size(115, 21);
        _macLabel.TabIndex = 6;
        _macLabel.AutoEllipsis = true;
        _macLabel.Text = "Địa chỉ MAC";
        _macLabel.TextAlign = ContentAlignment.MiddleLeft;
        _macLabel.UseMnemonic = false;
        //
        // _lblMac
        //
        _lblMac.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblMac.Location = new Point(502, 20);
        _lblMac.Name = "_lblMac";
        _lblMac.Size = new Size(302, 21);
        _lblMac.TabIndex = 7;
        _lblMac.AutoEllipsis = true;
        _lblMac.Text = "—";
        _lblMac.TextAlign = ContentAlignment.MiddleLeft;
        _lblMac.UseMnemonic = false;
        //
        // _speedLabel
        //
        _speedLabel.Location = new Point(378, 42);
        _speedLabel.Name = "_speedLabel";
        _speedLabel.Size = new Size(115, 21);
        _speedLabel.TabIndex = 8;
        _speedLabel.AutoEllipsis = true;
        _speedLabel.Text = "Tốc độ liên kết";
        _speedLabel.TextAlign = ContentAlignment.MiddleLeft;
        _speedLabel.UseMnemonic = false;
        //
        // _lblSpeed
        //
        _lblSpeed.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblSpeed.Location = new Point(502, 42);
        _lblSpeed.Name = "_lblSpeed";
        _lblSpeed.Size = new Size(302, 21);
        _lblSpeed.TabIndex = 9;
        _lblSpeed.AutoEllipsis = true;
        _lblSpeed.Text = "—";
        _lblSpeed.TextAlign = ContentAlignment.MiddleLeft;
        _lblSpeed.UseMnemonic = false;
        //
        // _updatedLabel
        //
        _updatedLabel.Location = new Point(378, 64);
        _updatedLabel.Name = "_updatedLabel";
        _updatedLabel.Size = new Size(115, 21);
        _updatedLabel.TabIndex = 10;
        _updatedLabel.AutoEllipsis = true;
        _updatedLabel.Text = "Cập nhật lúc";
        _updatedLabel.TextAlign = ContentAlignment.MiddleLeft;
        _updatedLabel.UseMnemonic = false;
        //
        // _lblLastUpdated
        //
        _lblLastUpdated.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblLastUpdated.Location = new Point(502, 64);
        _lblLastUpdated.Name = "_lblLastUpdated";
        _lblLastUpdated.Size = new Size(302, 21);
        _lblLastUpdated.TabIndex = 11;
        _lblLastUpdated.AutoEllipsis = true;
        _lblLastUpdated.Text = "—";
        _lblLastUpdated.TextAlign = ContentAlignment.MiddleLeft;
        _lblLastUpdated.UseMnemonic = false;
        //
        // _maskLabel
        //
        _maskLabel.Location = new Point(14, 86);
        _maskLabel.Name = "_maskLabel";
        _maskLabel.Size = new Size(105, 21);
        _maskLabel.TabIndex = 12;
        _maskLabel.AutoEllipsis = true;
        _maskLabel.Text = "Subnet mask";
        _maskLabel.TextAlign = ContentAlignment.MiddleLeft;
        _maskLabel.UseMnemonic = false;
        //
        // _lblMask
        //
        _lblMask.Location = new Point(124, 86);
        _lblMask.Name = "_lblMask";
        _lblMask.Size = new Size(241, 21);
        _lblMask.TabIndex = 13;
        _lblMask.AutoEllipsis = true;
        _lblMask.Text = "—";
        _lblMask.TextAlign = ContentAlignment.MiddleLeft;
        _lblMask.UseMnemonic = false;
        //
        // _dnsLabel
        //
        _dnsLabel.Location = new Point(378, 86);
        _dnsLabel.Name = "_dnsLabel";
        _dnsLabel.Size = new Size(115, 21);
        _dnsLabel.TabIndex = 14;
        _dnsLabel.AutoEllipsis = true;
        _dnsLabel.Text = "DNS IPv4";
        _dnsLabel.TextAlign = ContentAlignment.MiddleLeft;
        _dnsLabel.UseMnemonic = false;
        //
        // _lblDns
        //
        _lblDns.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblDns.Location = new Point(502, 86);
        _lblDns.Name = "_lblDns";
        _lblDns.Size = new Size(302, 21);
        _lblDns.TabIndex = 15;
        _lblDns.AutoEllipsis = true;
        _lblDns.Text = "—";
        _lblDns.TextAlign = ContentAlignment.MiddleLeft;
        _lblDns.UseMnemonic = false;
        //
        // _adapterStatus
        //
        _adapterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _adapterStatus.Location = new Point(14, 108);
        _adapterStatus.Name = "_adapterStatus";
        _adapterStatus.Size = new Size(790, 21);
        _adapterStatus.TabIndex = 16;
        _adapterStatus.AutoEllipsis = true;
        _adapterStatus.Text = "Đang chọn card mạng…";
        _adapterStatus.TextAlign = ContentAlignment.MiddleLeft;
        _adapterStatus.UseMnemonic = false;
        //
        // _usage
        //
        _usage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _usage.Location = new Point(8, 43);
        _usage.Name = "_usage";
        _usage.Padding = new Padding(8, 3, 8, 4);
        _usage.Size = new Size(816, 128);
        _usage.TabIndex = 3;
        _usage.TabStop = false;
        _usage.Text = "Lưu lượng và độ trễ";
        _usage.Controls.Add(_trafficMetrics);
        //
        // _trafficMetrics
        //
        _trafficMetrics.ColumnCount = 3;
        _trafficMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        _trafficMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        _trafficMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        _trafficMetrics.Dock = DockStyle.Fill;
        _trafficMetrics.Location = new Point(8, 19);
        _trafficMetrics.Name = "_trafficMetrics";
        _trafficMetrics.RowCount = 4;
        _trafficMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        _trafficMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
        _trafficMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        _trafficMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 26F));
        _trafficMetrics.Size = new Size(800, 105);
        _trafficMetrics.TabIndex = 0;
        _trafficMetrics.Controls.Add(_lblDownloadCaption, 0, 0);
        _trafficMetrics.Controls.Add(_lblDownload, 0, 1);
        _trafficMetrics.Controls.Add(_downloadBits, 0, 2);
        _trafficMetrics.Controls.Add(_lblTotalDownload, 0, 3);
        _trafficMetrics.Controls.Add(_lblUploadCaption, 1, 0);
        _trafficMetrics.Controls.Add(_lblUpload, 1, 1);
        _trafficMetrics.Controls.Add(_uploadBits, 1, 2);
        _trafficMetrics.Controls.Add(_lblTotalUpload, 1, 3);
        _trafficMetrics.Controls.Add(_pingLabel, 2, 0);
        _trafficMetrics.Controls.Add(_lblPing, 2, 1);
        _trafficMetrics.Controls.Add(_pingTarget, 2, 2);
        _trafficMetrics.Controls.Add(_pingTime, 2, 3);
        //
        // _lblDownloadCaption
        //
        _lblDownloadCaption.AutoEllipsis = true;
        _lblDownloadCaption.Dock = DockStyle.Fill;
        _lblDownloadCaption.Location = new Point(3, 0);
        _lblDownloadCaption.Name = "_lblDownloadCaption";
        _lblDownloadCaption.Size = new Size(260, 21);
        _lblDownloadCaption.TabIndex = 0;
        _lblDownloadCaption.Text = "Tải xuống";
        _lblDownloadCaption.TextAlign = ContentAlignment.MiddleCenter;
        _lblDownloadCaption.UseMnemonic = false;
        //
        // _lblDownload
        //
        _lblDownload.AutoEllipsis = true;
        _lblDownload.Dock = DockStyle.Fill;
        _lblDownload.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _lblDownload.ForeColor = Color.FromArgb(0, 98, 173);
        _lblDownload.Location = new Point(3, 21);
        _lblDownload.Name = "_lblDownload";
        _lblDownload.Size = new Size(260, 35);
        _lblDownload.TabIndex = 1;
        _lblDownload.Text = "—";
        _lblDownload.TextAlign = ContentAlignment.MiddleCenter;
        _lblDownload.UseMnemonic = false;
        //
        // _downloadBits
        //
        _downloadBits.AutoEllipsis = true;
        _downloadBits.Dock = DockStyle.Fill;
        _downloadBits.Location = new Point(3, 56);
        _downloadBits.Name = "_downloadBits";
        _downloadBits.Size = new Size(260, 21);
        _downloadBits.TabIndex = 2;
        _downloadBits.Text = "—";
        _downloadBits.TextAlign = ContentAlignment.MiddleCenter;
        _downloadBits.UseMnemonic = false;
        //
        // _lblTotalDownload
        //
        _lblTotalDownload.AutoEllipsis = true;
        _lblTotalDownload.Dock = DockStyle.Fill;
        _lblTotalDownload.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        _lblTotalDownload.Location = new Point(3, 77);
        _lblTotalDownload.Name = "_lblTotalDownload";
        _lblTotalDownload.Size = new Size(260, 28);
        _lblTotalDownload.TabIndex = 3;
        _lblTotalDownload.Text = "Tổng phiên  —";
        _lblTotalDownload.TextAlign = ContentAlignment.MiddleCenter;
        _lblTotalDownload.UseMnemonic = false;
        //
        // _lblUploadCaption
        //
        _lblUploadCaption.AutoEllipsis = true;
        _lblUploadCaption.Dock = DockStyle.Fill;
        _lblUploadCaption.Location = new Point(269, 0);
        _lblUploadCaption.Name = "_lblUploadCaption";
        _lblUploadCaption.Size = new Size(260, 21);
        _lblUploadCaption.TabIndex = 4;
        _lblUploadCaption.Text = "Tải lên";
        _lblUploadCaption.TextAlign = ContentAlignment.MiddleCenter;
        _lblUploadCaption.UseMnemonic = false;
        //
        // _lblUpload
        //
        _lblUpload.AutoEllipsis = true;
        _lblUpload.Dock = DockStyle.Fill;
        _lblUpload.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _lblUpload.ForeColor = Color.FromArgb(16, 115, 60);
        _lblUpload.Location = new Point(269, 21);
        _lblUpload.Name = "_lblUpload";
        _lblUpload.Size = new Size(260, 35);
        _lblUpload.TabIndex = 5;
        _lblUpload.Text = "—";
        _lblUpload.TextAlign = ContentAlignment.MiddleCenter;
        _lblUpload.UseMnemonic = false;
        //
        // _uploadBits
        //
        _uploadBits.AutoEllipsis = true;
        _uploadBits.Dock = DockStyle.Fill;
        _uploadBits.Location = new Point(269, 56);
        _uploadBits.Name = "_uploadBits";
        _uploadBits.Size = new Size(260, 21);
        _uploadBits.TabIndex = 6;
        _uploadBits.Text = "—";
        _uploadBits.TextAlign = ContentAlignment.MiddleCenter;
        _uploadBits.UseMnemonic = false;
        //
        // _lblTotalUpload
        //
        _lblTotalUpload.AutoEllipsis = true;
        _lblTotalUpload.Dock = DockStyle.Fill;
        _lblTotalUpload.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        _lblTotalUpload.Location = new Point(269, 77);
        _lblTotalUpload.Name = "_lblTotalUpload";
        _lblTotalUpload.Size = new Size(260, 28);
        _lblTotalUpload.TabIndex = 7;
        _lblTotalUpload.Text = "Tổng phiên  —";
        _lblTotalUpload.TextAlign = ContentAlignment.MiddleCenter;
        _lblTotalUpload.UseMnemonic = false;
        //
        // _pingLabel
        //
        _pingLabel.AutoEllipsis = true;
        _pingLabel.Dock = DockStyle.Fill;
        _pingLabel.Location = new Point(535, 0);
        _pingLabel.Name = "_pingLabel";
        _pingLabel.Size = new Size(262, 21);
        _pingLabel.TabIndex = 8;
        _pingLabel.Text = "Ping";
        _pingLabel.TextAlign = ContentAlignment.MiddleCenter;
        _pingLabel.UseMnemonic = false;
        //
        // _lblPing
        //
        _lblPing.AutoEllipsis = true;
        _lblPing.Dock = DockStyle.Fill;
        _lblPing.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        _lblPing.ForeColor = Color.FromArgb(64, 71, 82);
        _lblPing.Location = new Point(535, 21);
        _lblPing.Name = "_lblPing";
        _lblPing.Size = new Size(262, 35);
        _lblPing.TabIndex = 9;
        _lblPing.Text = "—";
        _lblPing.TextAlign = ContentAlignment.MiddleCenter;
        _lblPing.UseMnemonic = false;
        //
        // _pingTarget
        //
        _pingTarget.AutoEllipsis = true;
        _pingTarget.Dock = DockStyle.Fill;
        _pingTarget.Location = new Point(535, 56);
        _pingTarget.Name = "_pingTarget";
        _pingTarget.Size = new Size(262, 21);
        _pingTarget.TabIndex = 10;
        _pingTarget.Text = "Đích  —";
        _pingTarget.TextAlign = ContentAlignment.MiddleCenter;
        _pingTarget.UseMnemonic = false;
        //
        // _pingTime
        //
        _pingTime.AutoEllipsis = true;
        _pingTime.Dock = DockStyle.Fill;
        _pingTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        _pingTime.Location = new Point(535, 77);
        _pingTime.Name = "_pingTime";
        _pingTime.Size = new Size(262, 28);
        _pingTime.TabIndex = 11;
        _pingTime.Text = "Lần đo  —";
        _pingTime.TextAlign = ContentAlignment.MiddleCenter;
        _pingTime.UseMnemonic = false;
        //
        // _sourceLabel
        //
        _sourceLabel.Location = new Point(14, 130);
        _sourceLabel.Name = "_sourceLabel";
        _sourceLabel.Size = new Size(105, 21);
        _sourceLabel.TabIndex = 17;
        _sourceLabel.AutoEllipsis = true;
        _sourceLabel.Text = "Nguồn đo";
        _sourceLabel.TextAlign = ContentAlignment.MiddleLeft;
        _sourceLabel.UseMnemonic = false;
        //
        // _lblSource
        //
        _lblSource.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblSource.Location = new Point(124, 130);
        _lblSource.Name = "_lblSource";
        _lblSource.Size = new Size(680, 21);
        _lblSource.TabIndex = 18;
        _lblSource.AutoEllipsis = true;
        _lblSource.Text = "—";
        _lblSource.TextAlign = ContentAlignment.MiddleLeft;
        _lblSource.UseMnemonic = false;
        //
        // _chartPanel
        //
        _chartPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _chartPanel.Location = new Point(8, 179);
        _chartPanel.Name = "_chartPanel";
        _chartPanel.Size = new Size(816, 177);
        _chartPanel.TabIndex = 4;
        _chartPanel.TabStop = false;
        _chartPanel.Text = "Biểu đồ băng thông (60 mẫu gần nhất)";
        _chartPanel.Controls.Add(_plot);
        //
        // _plot
        //
        _plot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _plot.Location = new Point(10, 21);
        _plot.Name = "_plot";
        _plot.Size = new Size(796, 146);
        _plot.TabIndex = 0;
        //
        // _lblStatus
        //
        _lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _lblStatus.Location = new Point(12, 565);
        _lblStatus.Name = "_lblStatus";
        _lblStatus.Size = new Size(816, 25);
        _lblStatus.TabIndex = 1;
        _lblStatus.AutoEllipsis = true;
        _lblStatus.Text = "Đang chuẩn bị kết nối…";
        _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblStatus.UseMnemonic = false;
        _lblStatus.BorderStyle = BorderStyle.Fixed3D;
        //
        // ClientForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(840, 600);
        Controls.Add(_tabs);
        Controls.Add(_lblStatus);
        MinimumSize = new Size(730, 556);
        Name = "ClientForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Network Monitor - Client";
        ((System.ComponentModel.ISupportInitialize)_portGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)_portTo).EndInit();
        ((System.ComponentModel.ISupportInitialize)_portFrom).EndInit();
        ((System.ComponentModel.ISupportInitialize)_processGrid).EndInit();
        _portPage.ResumeLayout(false);
        _portPage.PerformLayout();
        _processPage.ResumeLayout(false);
        _processPage.PerformLayout();
        _usagePage.ResumeLayout(false);
        _usagePage.PerformLayout();
        _tabs.ResumeLayout(false);
        _tabs.PerformLayout();
        _chartPanel.ResumeLayout(false);
        _trafficMetrics.ResumeLayout(false);
        _usage.ResumeLayout(false);
        _info.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
    private TabControl _tabs;
    private TabPage _usagePage;
    private TabPage _processPage;
    private TabPage _portPage;
    private Label _processHint;
    private Label _processLabel;
    private TextBox _processSearch;
    private Button _clearProcesses;
    private Button _refreshProcesses;
    private Button _viewProcessPorts;
    private DataGridViewTextBoxColumn _processGridName;
    private DataGridViewTextBoxColumn _processGridPid;
    private DataGridViewTextBoxColumn _processGridListen;
    private DataGridViewTextBoxColumn _processGridTcp;
    private DataGridViewTextBoxColumn _processGridUdp;
    private DataGridView _processGrid;
    private Label _processCount;
    private Label _portHint;
    private Label _fromLabel;
    private NumericUpDown _portFrom;
    private Label _toLabel;
    private NumericUpDown _portTo;
    private ComboBox _portMode;
    private Button _refreshPorts;
    private Label _portSearchLabel;
    private TextBox _portSearch;
    private Button _clearPorts;
    private DataGridViewTextBoxColumn _portGridName;
    private DataGridViewTextBoxColumn _portGridPid;
    private DataGridViewTextBoxColumn _portGridProtocol;
    private DataGridViewTextBoxColumn _portGridIp;
    private DataGridViewTextBoxColumn _portGridPort;
    private DataGridViewTextBoxColumn _portGridRemote;
    private DataGridViewTextBoxColumn _portGridState;
    private DataGridView _portGrid;
    private Label _portCount;

    private Label _adapterLabel;
    private ComboBox _cmbAdapters;
    private Button _btnLogout;
    private GroupBox _info;
    private Label _nameLabel;
    private Label _identity;
    private Label _ipLabel;
    private Label _lblIp;
    private Label _gatewayLabel;
    private Label _lblGateway;
    private Label _macLabel;
    private Label _lblMac;
    private Label _speedLabel;
    private Label _lblSpeed;
    private Label _updatedLabel;
    private Label _lblLastUpdated;
    private Label _maskLabel;
    private Label _lblMask;
    private Label _dnsLabel;
    private Label _lblDns;
    private Label _adapterStatus;
    private GroupBox _usage;
    private TableLayoutPanel _trafficMetrics;
    private Label _lblDownloadCaption;
    private Label _lblDownload;
    private Label _downloadBits;
    private Label _lblTotalDownload;
    private Label _lblUploadCaption;
    private Label _lblUpload;
    private Label _uploadBits;
    private Label _lblTotalUpload;
    private Label _pingLabel;
    private Label _lblPing;
    private Label _pingTarget;
    private Label _pingTime;
    private Label _sourceLabel;
    private Label _lblSource;
    private GroupBox _chartPanel;
    private ScottPlot.WinForms.FormsPlot _plot;
    private Label _lblStatus;
}

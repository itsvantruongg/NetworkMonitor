namespace NetworkMonitor;

partial class ActivityView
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
        components = new System.ComponentModel.Container();
        activityTabs = new TabControl();
        processPage = new TabPage();
        connectionPage = new TabPage();
        scanPage = new TabPage();
        processLayout = new TableLayoutPanel();
        processTools = new Panel();
        processFindLabel = new Label();
        _processSearch = new TextBox();
        _processFilter = new ComboBox();
        clearProcess = new Button();
        _showConnections = new Button();
        _processCsv = new Button();
        processGridName = new DataGridViewTextBoxColumn();
        processGridPid = new DataGridViewTextBoxColumn();
        processGridTcp = new DataGridViewTextBoxColumn();
        processGridUdp = new DataGridViewTextBoxColumn();
        processGridListen = new DataGridViewTextBoxColumn();
        processGridStatus = new DataGridViewTextBoxColumn();
        _processGrid = new DataGridView();
        _processInfo = new Label();
        connectionLayout = new TableLayoutPanel();
        connectionTools = new Panel();
        connectionFindLabel = new Label();
        _connectionSearch = new TextBox();
        _protocol = new ComboBox();
        _state = new ComboBox();
        clearConnections = new Button();
        _connectionCsv = new Button();
        connectionGridName = new DataGridViewTextBoxColumn();
        connectionGridPid = new DataGridViewTextBoxColumn();
        connectionGridProtocol = new DataGridViewTextBoxColumn();
        connectionGridLocal = new DataGridViewTextBoxColumn();
        connectionGridRemote = new DataGridViewTextBoxColumn();
        connectionGridState = new DataGridViewTextBoxColumn();
        _connectionGrid = new DataGridView();
        _connectionInfo = new Label();
        scanLayout = new TableLayoutPanel();
        scanTools = new Panel();
        fromPortLabel = new Label();
        _numStartPort = new NumericUpDown();
        toPortLabel = new Label();
        _numEndPort = new NumericUpDown();
        _timeoutLabel = new Label();
        _numTimeout = new NumericUpDown();
        _btnStartScan = new Button();
        _btnStopScan = new Button();
        _scanProgress = new ProgressBar();
        scanFilters = new Panel();
        scanFindLabel = new Label();
        _scanSearch = new TextBox();
        _scanFilter = new ComboBox();
        clearScan = new Button();
        _scanCsv = new Button();
        scanGridDevice = new DataGridViewTextBoxColumn();
        scanGridPort = new DataGridViewTextBoxColumn();
        scanGridIp = new DataGridViewTextBoxColumn();
        scanGridProcess = new DataGridViewTextBoxColumn();
        scanGridPid = new DataGridViewTextBoxColumn();
        scanGridService = new DataGridViewTextBoxColumn();
        scanGridState = new DataGridViewTextBoxColumn();
        scanGridMs = new DataGridViewTextBoxColumn();
        _scanGrid = new DataGridView();
        _scanStatus = new Label();
        ((System.ComponentModel.ISupportInitialize)_processGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_connectionGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numStartPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numEndPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numTimeout).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_scanGrid).BeginInit();
        activityTabs.SuspendLayout();
        processPage.SuspendLayout();
        connectionPage.SuspendLayout();
        scanPage.SuspendLayout();
        processLayout.SuspendLayout();
        processTools.SuspendLayout();
        connectionLayout.SuspendLayout();
        connectionTools.SuspendLayout();
        scanLayout.SuspendLayout();
        scanTools.SuspendLayout();
        scanFilters.SuspendLayout();
        SuspendLayout();
        // activityTabs
        activityTabs.Dock = DockStyle.Fill;
        activityTabs.Name = "activityTabs";
        activityTabs.Size = new Size(1080, 585);
        activityTabs.TabIndex = 0;
        activityTabs.SelectedIndex = 0;
        activityTabs.Controls.Add(processPage);
        activityTabs.Controls.Add(connectionPage);
        activityTabs.Controls.Add(scanPage);
        // processPage
        processPage.Name = "processPage";
        processPage.Size = new Size(1072, 557);
        processPage.TabIndex = 0;
        processPage.Text = "Tiến trình";
        processPage.Padding = new Padding(6);
        processPage.UseVisualStyleBackColor = true;
        processPage.Controls.Add(processLayout);
        // connectionPage
        connectionPage.Name = "connectionPage";
        connectionPage.Size = new Size(1072, 557);
        connectionPage.TabIndex = 1;
        connectionPage.Text = "Kết nối TCP/UDP";
        connectionPage.Padding = new Padding(6);
        connectionPage.UseVisualStyleBackColor = true;
        connectionPage.Controls.Add(connectionLayout);
        // scanPage
        scanPage.Name = "scanPage";
        scanPage.Size = new Size(1072, 557);
        scanPage.TabIndex = 2;
        scanPage.Text = "Quét cổng";
        scanPage.Padding = new Padding(6);
        scanPage.UseVisualStyleBackColor = true;
        scanPage.Controls.Add(scanLayout);
        // processLayout
        processLayout.Dock = DockStyle.Fill;
        processLayout.Name = "processLayout";
        processLayout.Size = new Size(1060, 545);
        processLayout.TabIndex = 0;
        processLayout.ColumnCount = 1;
        processLayout.RowCount = 3;
        processLayout.Margin = new Padding(0);
        processLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        processLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        processLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        processLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        processLayout.Controls.Add(processTools, 0, 0);
        processLayout.Controls.Add(_processGrid, 0, 1);
        processLayout.Controls.Add(_processInfo, 0, 2);
        // processTools
        processTools.Dock = DockStyle.Fill;
        processTools.Size = new Size(1060, 40);
        processTools.Margin = new Padding(0);
        processTools.Name = "processTools";
        processTools.TabIndex = 0;
        processTools.Controls.Add(processFindLabel);
        processTools.Controls.Add(_processSearch);
        processTools.Controls.Add(_processFilter);
        processTools.Controls.Add(clearProcess);
        processTools.Controls.Add(_showConnections);
        processTools.Controls.Add(_processCsv);
        // processFindLabel
        processFindLabel.Location = new Point(4, 6);
        processFindLabel.Size = new Size(36, 24);
        processFindLabel.Name = "processFindLabel";
        processFindLabel.TabIndex = 0;
        processFindLabel.Text = "Tìm";
        processFindLabel.AutoEllipsis = true;
        processFindLabel.TextAlign = ContentAlignment.MiddleLeft;
        processFindLabel.UseMnemonic = false;
        // _processSearch
        _processSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _processSearch.Location = new Point(44, 7);
        _processSearch.Size = new Size(466, 23);
        _processSearch.Name = "_processSearch";
        _processSearch.TabIndex = 1;
        _processSearch.PlaceholderText = "Tên tiến trình hoặc PID";
        _processSearch.TextChanged += ProcessFilter_Changed;
        // _processFilter
        _processFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _processFilter.Location = new Point(520, 7);
        _processFilter.Size = new Size(188, 23);
        _processFilter.Name = "_processFilter";
        _processFilter.TabIndex = 2;
        _processFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _processFilter.FormattingEnabled = true;
        _processFilter.Items.AddRange(new object[] { "Tất cả tiến trình", "Có TCP/UDP", "Đang lắng nghe", "Không có TCP/UDP" });
        _processFilter.SelectedIndexChanged += ProcessFilter_Changed;
        // clearProcess
        clearProcess.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        clearProcess.Location = new Point(718, 4);
        clearProcess.Size = new Size(88, 29);
        clearProcess.Name = "clearProcess";
        clearProcess.TabIndex = 3;
        clearProcess.Text = "Xóa lọc";
        clearProcess.UseVisualStyleBackColor = true;
        clearProcess.Click += ClearProcess_Click;
        // _showConnections
        _showConnections.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _showConnections.Location = new Point(816, 4);
        _showConnections.Size = new Size(116, 29);
        _showConnections.Name = "_showConnections";
        _showConnections.TabIndex = 4;
        _showConnections.Text = "Xem kết nối";
        _showConnections.Enabled = false;
        _showConnections.UseVisualStyleBackColor = true;
        _showConnections.Click += ViewConnections_Click;
        // _processCsv
        _processCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _processCsv.Location = new Point(942, 4);
        _processCsv.Size = new Size(114, 29);
        _processCsv.Name = "_processCsv";
        _processCsv.TabIndex = 5;
        _processCsv.Text = "CSV đang hiện";
        _processCsv.UseVisualStyleBackColor = true;
        _processCsv.Click += ExportProcess_Click;
        // processGridName
        processGridName.HeaderText = "Tiến trình";
        processGridName.Name = "processGridName";
        processGridName.ReadOnly = true;
        processGridName.FillWeight = 32F;
        processGridName.MinimumWidth = 132;
        // processGridPid
        processGridPid.HeaderText = "PID";
        processGridPid.Name = "processGridPid";
        processGridPid.ReadOnly = true;
        processGridPid.FillWeight = 10F;
        processGridPid.MinimumWidth = 62;
        // processGridTcp
        processGridTcp.HeaderText = "TCP";
        processGridTcp.Name = "processGridTcp";
        processGridTcp.ReadOnly = true;
        processGridTcp.FillWeight = 9F;
        processGridTcp.MinimumWidth = 56;
        // processGridUdp
        processGridUdp.HeaderText = "UDP";
        processGridUdp.Name = "processGridUdp";
        processGridUdp.ReadOnly = true;
        processGridUdp.FillWeight = 9F;
        processGridUdp.MinimumWidth = 56;
        // processGridListen
        processGridListen.HeaderText = "Cổng LISTEN";
        processGridListen.Name = "processGridListen";
        processGridListen.ReadOnly = true;
        processGridListen.FillWeight = 14F;
        processGridListen.MinimumWidth = 100;
        // processGridStatus
        processGridStatus.HeaderText = "Trạng thái mạng";
        processGridStatus.Name = "processGridStatus";
        processGridStatus.ReadOnly = true;
        processGridStatus.FillWeight = 26F;
        processGridStatus.MinimumWidth = 155;
        // _processGrid
        _processGrid.Dock = DockStyle.Fill;
        _processGrid.Name = "_processGrid";
        _processGrid.TabIndex = 1;
        _processGrid.AllowUserToAddRows = false;
        _processGrid.AllowUserToDeleteRows = false;
        _processGrid.AllowUserToResizeRows = false;
        _processGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _processGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _processGrid.Columns.AddRange(new DataGridViewColumn[] { processGridName, processGridPid, processGridTcp, processGridUdp, processGridListen, processGridStatus });
        _processGrid.MultiSelect = false;
        _processGrid.ReadOnly = true;
        _processGrid.RowHeadersVisible = false;
        _processGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _processGrid.CurrentCellChanged += ProcessSelection_Changed;
        _processGrid.CellDoubleClick += Process_DoubleClick;
        // _processInfo
        _processInfo.Dock = DockStyle.Fill;
        _processInfo.Name = "_processInfo";
        _processInfo.TabIndex = 2;
        _processInfo.Text = "Đang chờ dữ liệu tiến trình.";
        _processInfo.AutoEllipsis = true;
        _processInfo.TextAlign = ContentAlignment.MiddleLeft;
        _processInfo.UseMnemonic = false;
        // connectionLayout
        connectionLayout.Dock = DockStyle.Fill;
        connectionLayout.Name = "connectionLayout";
        connectionLayout.Size = new Size(1060, 545);
        connectionLayout.TabIndex = 0;
        connectionLayout.ColumnCount = 1;
        connectionLayout.RowCount = 3;
        connectionLayout.Margin = new Padding(0);
        connectionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        connectionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        connectionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        connectionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        connectionLayout.Controls.Add(connectionTools, 0, 0);
        connectionLayout.Controls.Add(_connectionGrid, 0, 1);
        connectionLayout.Controls.Add(_connectionInfo, 0, 2);
        // connectionTools
        connectionTools.Dock = DockStyle.Fill;
        connectionTools.Size = new Size(1060, 40);
        connectionTools.Margin = new Padding(0);
        connectionTools.Name = "connectionTools";
        connectionTools.TabIndex = 0;
        connectionTools.Controls.Add(connectionFindLabel);
        connectionTools.Controls.Add(_connectionSearch);
        connectionTools.Controls.Add(_protocol);
        connectionTools.Controls.Add(_state);
        connectionTools.Controls.Add(clearConnections);
        connectionTools.Controls.Add(_connectionCsv);
        // connectionFindLabel
        connectionFindLabel.Location = new Point(4, 6);
        connectionFindLabel.Size = new Size(36, 24);
        connectionFindLabel.Name = "connectionFindLabel";
        connectionFindLabel.TabIndex = 0;
        connectionFindLabel.Text = "Tìm";
        connectionFindLabel.AutoEllipsis = true;
        connectionFindLabel.TextAlign = ContentAlignment.MiddleLeft;
        connectionFindLabel.UseMnemonic = false;
        // _connectionSearch
        _connectionSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _connectionSearch.Location = new Point(44, 7);
        _connectionSearch.Size = new Size(428, 23);
        _connectionSearch.Name = "_connectionSearch";
        _connectionSearch.TabIndex = 1;
        _connectionSearch.PlaceholderText = "Tiến trình, PID, IP hoặc cổng";
        _connectionSearch.TextChanged += ConnectionFilter_Changed;
        // _protocol
        _protocol.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _protocol.Location = new Point(482, 7);
        _protocol.Size = new Size(143, 23);
        _protocol.Name = "_protocol";
        _protocol.TabIndex = 2;
        _protocol.DropDownStyle = ComboBoxStyle.DropDownList;
        _protocol.FormattingEnabled = true;
        _protocol.Items.AddRange(new object[] { "Tất cả", "TCP", "UDP", "TCPv6", "UDPv6", "Localhost" });
        _protocol.SelectedIndexChanged += ConnectionFilter_Changed;
        // _state
        _state.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _state.Location = new Point(635, 7);
        _state.Size = new Size(173, 23);
        _state.Name = "_state";
        _state.TabIndex = 3;
        _state.DropDownStyle = ComboBoxStyle.DropDownList;
        _state.FormattingEnabled = true;
        _state.Items.AddRange(new object[] { "Mọi trạng thái", "LISTEN", "ESTABLISHED", "TIME_WAIT", "CLOSE_WAIT", "SYN_SENT", "SYN_RCVD", "FIN_WAIT1", "FIN_WAIT2", "CLOSING", "LAST_ACK", "DELETE_TCB", "CLOSED", "UDP" });
        _state.SelectedIndexChanged += ConnectionFilter_Changed;
        // clearConnections
        clearConnections.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        clearConnections.Location = new Point(818, 4);
        clearConnections.Size = new Size(88, 29);
        clearConnections.Name = "clearConnections";
        clearConnections.TabIndex = 4;
        clearConnections.Text = "Xóa lọc";
        clearConnections.UseVisualStyleBackColor = true;
        clearConnections.Click += ClearConnections_Click;
        // _connectionCsv
        _connectionCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _connectionCsv.Location = new Point(942, 4);
        _connectionCsv.Size = new Size(114, 29);
        _connectionCsv.Name = "_connectionCsv";
        _connectionCsv.TabIndex = 5;
        _connectionCsv.Text = "CSV đang hiện";
        _connectionCsv.UseVisualStyleBackColor = true;
        _connectionCsv.Click += ExportConnections_Click;
        // connectionGridName
        connectionGridName.HeaderText = "Tiến trình";
        connectionGridName.Name = "connectionGridName";
        connectionGridName.ReadOnly = true;
        connectionGridName.FillWeight = 21F;
        connectionGridName.MinimumWidth = 105;
        // connectionGridPid
        connectionGridPid.HeaderText = "PID";
        connectionGridPid.Name = "connectionGridPid";
        connectionGridPid.ReadOnly = true;
        connectionGridPid.FillWeight = 8F;
        connectionGridPid.MinimumWidth = 58;
        // connectionGridProtocol
        connectionGridProtocol.HeaderText = "Giao thức";
        connectionGridProtocol.Name = "connectionGridProtocol";
        connectionGridProtocol.ReadOnly = true;
        connectionGridProtocol.FillWeight = 10F;
        connectionGridProtocol.MinimumWidth = 75;
        // connectionGridLocal
        connectionGridLocal.HeaderText = "IP và cổng cục bộ";
        connectionGridLocal.Name = "connectionGridLocal";
        connectionGridLocal.ReadOnly = true;
        connectionGridLocal.FillWeight = 23F;
        connectionGridLocal.MinimumWidth = 147;
        // connectionGridRemote
        connectionGridRemote.HeaderText = "IP và cổng đích";
        connectionGridRemote.Name = "connectionGridRemote";
        connectionGridRemote.ReadOnly = true;
        connectionGridRemote.FillWeight = 23F;
        connectionGridRemote.MinimumWidth = 147;
        // connectionGridState
        connectionGridState.HeaderText = "Trạng thái";
        connectionGridState.Name = "connectionGridState";
        connectionGridState.ReadOnly = true;
        connectionGridState.FillWeight = 15F;
        connectionGridState.MinimumWidth = 98;
        // _connectionGrid
        _connectionGrid.Dock = DockStyle.Fill;
        _connectionGrid.Name = "_connectionGrid";
        _connectionGrid.TabIndex = 1;
        _connectionGrid.AllowUserToAddRows = false;
        _connectionGrid.AllowUserToDeleteRows = false;
        _connectionGrid.AllowUserToResizeRows = false;
        _connectionGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _connectionGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _connectionGrid.Columns.AddRange(new DataGridViewColumn[] { connectionGridName, connectionGridPid, connectionGridProtocol, connectionGridLocal, connectionGridRemote, connectionGridState });
        _connectionGrid.MultiSelect = false;
        _connectionGrid.ReadOnly = true;
        _connectionGrid.RowHeadersVisible = false;
        _connectionGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // _connectionInfo
        _connectionInfo.Dock = DockStyle.Fill;
        _connectionInfo.Name = "_connectionInfo";
        _connectionInfo.TabIndex = 2;
        _connectionInfo.Text = "Đang chờ dữ liệu TCP/UDP.";
        _connectionInfo.AutoEllipsis = true;
        _connectionInfo.TextAlign = ContentAlignment.MiddleLeft;
        _connectionInfo.UseMnemonic = false;
        // scanLayout
        scanLayout.Dock = DockStyle.Fill;
        scanLayout.Name = "scanLayout";
        scanLayout.Size = new Size(1060, 545);
        scanLayout.TabIndex = 0;
        scanLayout.ColumnCount = 1;
        scanLayout.RowCount = 5;
        scanLayout.Margin = new Padding(0);
        scanLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        scanLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        scanLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 14F));
        scanLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        scanLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        scanLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        scanLayout.Controls.Add(scanTools, 0, 0);
        scanLayout.Controls.Add(_scanProgress, 0, 1);
        scanLayout.Controls.Add(scanFilters, 0, 2);
        scanLayout.Controls.Add(_scanGrid, 0, 3);
        scanLayout.Controls.Add(_scanStatus, 0, 4);
        // scanTools
        scanTools.Dock = DockStyle.Fill;
        scanTools.Size = new Size(1060, 40);
        scanTools.Margin = new Padding(0);
        scanTools.Name = "scanTools";
        scanTools.TabIndex = 0;
        scanTools.Controls.Add(fromPortLabel);
        scanTools.Controls.Add(_numStartPort);
        scanTools.Controls.Add(toPortLabel);
        scanTools.Controls.Add(_numEndPort);
        scanTools.Controls.Add(_timeoutLabel);
        scanTools.Controls.Add(_numTimeout);
        scanTools.Controls.Add(_btnStartScan);
        scanTools.Controls.Add(_btnStopScan);
        // fromPortLabel
        fromPortLabel.Location = new Point(4, 6);
        fromPortLabel.Size = new Size(64, 24);
        fromPortLabel.Name = "fromPortLabel";
        fromPortLabel.TabIndex = 0;
        fromPortLabel.Text = "Từ cổng";
        fromPortLabel.AutoEllipsis = true;
        fromPortLabel.TextAlign = ContentAlignment.MiddleLeft;
        fromPortLabel.UseMnemonic = false;
        // _numStartPort
        _numStartPort.Location = new Point(70, 7);
        _numStartPort.Size = new Size(83, 23);
        _numStartPort.Name = "_numStartPort";
        _numStartPort.TabIndex = 1;
        _numStartPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _numStartPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numStartPort.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // toPortLabel
        toPortLabel.Location = new Point(172, 6);
        toPortLabel.Size = new Size(69, 24);
        toPortLabel.Name = "toPortLabel";
        toPortLabel.TabIndex = 2;
        toPortLabel.Text = "Đến cổng";
        toPortLabel.AutoEllipsis = true;
        toPortLabel.TextAlign = ContentAlignment.MiddleLeft;
        toPortLabel.UseMnemonic = false;
        // _numEndPort
        _numEndPort.Location = new Point(244, 7);
        _numEndPort.Size = new Size(83, 23);
        _numEndPort.Name = "_numEndPort";
        _numEndPort.TabIndex = 3;
        _numEndPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _numEndPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numEndPort.Value = new decimal(new int[] { 10000, 0, 0, 0 });
        // _timeoutLabel
        _timeoutLabel.Location = new Point(349, 6);
        _timeoutLabel.Size = new Size(120, 24);
        _timeoutLabel.Name = "_timeoutLabel";
        _timeoutLabel.TabIndex = 4;
        _timeoutLabel.Text = "Chờ phản hồi (ms)";
        _timeoutLabel.AutoEllipsis = true;
        _timeoutLabel.TextAlign = ContentAlignment.MiddleLeft;
        _timeoutLabel.UseMnemonic = false;
        // _numTimeout
        _numTimeout.Location = new Point(474, 7);
        _numTimeout.Size = new Size(78, 23);
        _numTimeout.Name = "_numTimeout";
        _numTimeout.TabIndex = 5;
        _numTimeout.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
        _numTimeout.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
        _numTimeout.Value = new decimal(new int[] { 500, 0, 0, 0 });
        // _btnStartScan
        _btnStartScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnStartScan.Location = new Point(824, 4);
        _btnStartScan.Size = new Size(130, 29);
        _btnStartScan.Name = "_btnStartScan";
        _btnStartScan.TabIndex = 6;
        _btnStartScan.Text = "Bắt đầu quét";
        _btnStartScan.UseVisualStyleBackColor = true;
        _btnStartScan.Click += StartScan_Click;
        // _btnStopScan
        _btnStopScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnStopScan.Location = new Point(964, 4);
        _btnStopScan.Size = new Size(92, 29);
        _btnStopScan.Name = "_btnStopScan";
        _btnStopScan.TabIndex = 7;
        _btnStopScan.Text = "Dừng";
        _btnStopScan.Enabled = false;
        _btnStopScan.UseVisualStyleBackColor = true;
        _btnStopScan.Click += StopScan_Click;
        // _scanProgress
        _scanProgress.Dock = DockStyle.Fill;
        _scanProgress.Name = "_scanProgress";
        _scanProgress.TabIndex = 1;
        // scanFilters
        scanFilters.Dock = DockStyle.Fill;
        scanFilters.Size = new Size(1060, 40);
        scanFilters.Margin = new Padding(0);
        scanFilters.Name = "scanFilters";
        scanFilters.TabIndex = 2;
        scanFilters.Controls.Add(scanFindLabel);
        scanFilters.Controls.Add(_scanSearch);
        scanFilters.Controls.Add(_scanFilter);
        scanFilters.Controls.Add(clearScan);
        scanFilters.Controls.Add(_scanCsv);
        // scanFindLabel
        scanFindLabel.Location = new Point(4, 6);
        scanFindLabel.Size = new Size(36, 24);
        scanFindLabel.Name = "scanFindLabel";
        scanFindLabel.TabIndex = 0;
        scanFindLabel.Text = "Tìm";
        scanFindLabel.AutoEllipsis = true;
        scanFindLabel.TextAlign = ContentAlignment.MiddleLeft;
        scanFindLabel.UseMnemonic = false;
        // _scanSearch
        _scanSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _scanSearch.Location = new Point(44, 7);
        _scanSearch.Size = new Size(598, 23);
        _scanSearch.Name = "_scanSearch";
        _scanSearch.TabIndex = 1;
        _scanSearch.PlaceholderText = "Cổng, tiến trình, PID, IP hoặc dịch vụ";
        _scanSearch.TextChanged += ScanFilter_Changed;
        // _scanFilter
        _scanFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _scanFilter.Location = new Point(652, 7);
        _scanFilter.Size = new Size(158, 23);
        _scanFilter.Name = "_scanFilter";
        _scanFilter.TabIndex = 2;
        _scanFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _scanFilter.FormattingEnabled = true;
        _scanFilter.Items.AddRange(new object[] { "Tất cả", "Đang mở", "Đã đóng", "Bị lọc" });
        _scanFilter.SelectedIndexChanged += ScanFilter_Changed;
        // clearScan
        clearScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        clearScan.Location = new Point(820, 4);
        clearScan.Size = new Size(88, 29);
        clearScan.Name = "clearScan";
        clearScan.TabIndex = 3;
        clearScan.Text = "Xóa lọc";
        clearScan.UseVisualStyleBackColor = true;
        clearScan.Click += ClearScan_Click;
        // _scanCsv
        _scanCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _scanCsv.Location = new Point(942, 4);
        _scanCsv.Size = new Size(114, 29);
        _scanCsv.Name = "_scanCsv";
        _scanCsv.TabIndex = 4;
        _scanCsv.Text = "CSV đang hiện";
        _scanCsv.Enabled = false;
        _scanCsv.UseVisualStyleBackColor = true;
        _scanCsv.Click += ExportScan_Click;
        // scanGridDevice
        scanGridDevice.HeaderText = "Thiết bị";
        scanGridDevice.Name = "scanGridDevice";
        scanGridDevice.ReadOnly = true;
        scanGridDevice.FillWeight = 19F;
        scanGridDevice.MinimumWidth = 125;
        // scanGridPort
        scanGridPort.HeaderText = "Cổng TCP";
        scanGridPort.Name = "scanGridPort";
        scanGridPort.ReadOnly = true;
        scanGridPort.FillWeight = 10F;
        scanGridPort.MinimumWidth = 76;
        // scanGridIp
        scanGridIp.HeaderText = "IP lắng nghe";
        scanGridIp.Name = "scanGridIp";
        scanGridIp.ReadOnly = true;
        scanGridIp.FillWeight = 15F;
        scanGridIp.MinimumWidth = 110;
        // scanGridProcess
        scanGridProcess.HeaderText = "Tiến trình";
        scanGridProcess.Name = "scanGridProcess";
        scanGridProcess.ReadOnly = true;
        scanGridProcess.FillWeight = 17F;
        scanGridProcess.MinimumWidth = 110;
        // scanGridPid
        scanGridPid.HeaderText = "PID";
        scanGridPid.Name = "scanGridPid";
        scanGridPid.ReadOnly = true;
        scanGridPid.FillWeight = 8F;
        scanGridPid.MinimumWidth = 56;
        // scanGridService
        scanGridService.HeaderText = "Dịch vụ gợi ý";
        scanGridService.Name = "scanGridService";
        scanGridService.ReadOnly = true;
        scanGridService.FillWeight = 13F;
        scanGridService.MinimumWidth = 97;
        // scanGridState
        scanGridState.HeaderText = "Trạng thái";
        scanGridState.Name = "scanGridState";
        scanGridState.ReadOnly = true;
        scanGridState.FillWeight = 10F;
        scanGridState.MinimumWidth = 83;
        // scanGridMs
        scanGridMs.HeaderText = "Trễ (ms)";
        scanGridMs.Name = "scanGridMs";
        scanGridMs.ReadOnly = true;
        scanGridMs.FillWeight = 8F;
        scanGridMs.MinimumWidth = 68;
        // _scanGrid
        _scanGrid.Dock = DockStyle.Fill;
        _scanGrid.Name = "_scanGrid";
        _scanGrid.TabIndex = 3;
        _scanGrid.AllowUserToAddRows = false;
        _scanGrid.AllowUserToDeleteRows = false;
        _scanGrid.AllowUserToResizeRows = false;
        _scanGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _scanGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _scanGrid.Columns.AddRange(new DataGridViewColumn[] { scanGridDevice, scanGridPort, scanGridIp, scanGridProcess, scanGridPid, scanGridService, scanGridState, scanGridMs });
        _scanGrid.MultiSelect = false;
        _scanGrid.ReadOnly = true;
        _scanGrid.RowHeadersVisible = false;
        _scanGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // _scanStatus
        _scanStatus.Dock = DockStyle.Fill;
        _scanStatus.Name = "_scanStatus";
        _scanStatus.TabIndex = 4;
        _scanStatus.Text = "Chọn khoảng cổng TCP rồi bấm Bắt đầu quét.";
        _scanStatus.AutoEllipsis = true;
        _scanStatus.TextAlign = ContentAlignment.MiddleLeft;
        _scanStatus.UseMnemonic = false;
        // ActivityView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Size = new Size(1080, 585);
        Name = "ActivityView";
        Controls.Add(activityTabs);
        ((System.ComponentModel.ISupportInitialize)_processGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)_connectionGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numStartPort).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numEndPort).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numTimeout).EndInit();
        ((System.ComponentModel.ISupportInitialize)_scanGrid).EndInit();
        scanFilters.ResumeLayout(false);
        scanFilters.PerformLayout();
        scanTools.ResumeLayout(false);
        scanLayout.ResumeLayout(false);
        connectionTools.ResumeLayout(false);
        connectionTools.PerformLayout();
        connectionLayout.ResumeLayout(false);
        processTools.ResumeLayout(false);
        processTools.PerformLayout();
        processLayout.ResumeLayout(false);
        scanPage.ResumeLayout(false);
        connectionPage.ResumeLayout(false);
        processPage.ResumeLayout(false);
        activityTabs.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TabControl activityTabs;
    private TabPage processPage;
    private TabPage connectionPage;
    private TabPage scanPage;
    private TableLayoutPanel processLayout;
    private Panel processTools;
    private Label processFindLabel;
    private TextBox _processSearch;
    private ComboBox _processFilter;
    private Button clearProcess;
    private Button _showConnections;
    private Button _processCsv;
    private DataGridViewTextBoxColumn processGridName;
    private DataGridViewTextBoxColumn processGridPid;
    private DataGridViewTextBoxColumn processGridTcp;
    private DataGridViewTextBoxColumn processGridUdp;
    private DataGridViewTextBoxColumn processGridListen;
    private DataGridViewTextBoxColumn processGridStatus;
    private DataGridView _processGrid;
    private Label _processInfo;
    private TableLayoutPanel connectionLayout;
    private Panel connectionTools;
    private Label connectionFindLabel;
    private TextBox _connectionSearch;
    private ComboBox _protocol;
    private ComboBox _state;
    private Button clearConnections;
    private Button _connectionCsv;
    private DataGridViewTextBoxColumn connectionGridName;
    private DataGridViewTextBoxColumn connectionGridPid;
    private DataGridViewTextBoxColumn connectionGridProtocol;
    private DataGridViewTextBoxColumn connectionGridLocal;
    private DataGridViewTextBoxColumn connectionGridRemote;
    private DataGridViewTextBoxColumn connectionGridState;
    private DataGridView _connectionGrid;
    private Label _connectionInfo;
    private TableLayoutPanel scanLayout;
    private Panel scanTools;
    private Label fromPortLabel;
    private NumericUpDown _numStartPort;
    private Label toPortLabel;
    private NumericUpDown _numEndPort;
    private Label _timeoutLabel;
    private NumericUpDown _numTimeout;
    private Button _btnStartScan;
    private Button _btnStopScan;
    private ProgressBar _scanProgress;
    private Panel scanFilters;
    private Label scanFindLabel;
    private TextBox _scanSearch;
    private ComboBox _scanFilter;
    private Button clearScan;
    private Button _scanCsv;
    private DataGridViewTextBoxColumn scanGridDevice;
    private DataGridViewTextBoxColumn scanGridPort;
    private DataGridViewTextBoxColumn scanGridIp;
    private DataGridViewTextBoxColumn scanGridProcess;
    private DataGridViewTextBoxColumn scanGridPid;
    private DataGridViewTextBoxColumn scanGridService;
    private DataGridViewTextBoxColumn scanGridState;
    private DataGridViewTextBoxColumn scanGridMs;
    private DataGridView _scanGrid;
    private Label _scanStatus;
}

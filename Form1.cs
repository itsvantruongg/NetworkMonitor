using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScottPlot.WinForms;

namespace NetworkMonitor
{
    public partial class Form1 : Form
    {
        // UI Tabs
        private TabControl _tabControl = null!;
        private TabPage _tabDashboard = null!;
        private TabPage _tabProcessMonitor = null!;
        private TabPage _tabConnections = null!;
        private TabPage _tabPortScanner = null!;

        // Tab 1: Dashboard Controls
        private ComboBox _cboAdapters = null!;
        private Button _btnRefreshAdapters = null!;
        private Label _lblIp = null!;
        private Label _lblSubnet = null!;
        private Label _lblGateway = null!;
        private Label _lblDns = null!;
        private Label _lblMac = null!;
        private Label _lblSpeed = null!;
        private Label _lblPublicIp = null!;
        private Label _lblPing = null!;
        private Label _lblDownloadRate = null!;
        private Label _lblUploadRate = null!;
        private Label _lblTotalUsage = null!;
        private FormsPlot _plotSpeed = null!;

        // Total accumulated usage
        private double _accumulatedDownloadBytes = 0;
        private double _accumulatedUploadBytes = 0;

        // Tab 2: Process Monitor (Kernel ETW)
        private DataGridView _dgvProcesses = null!;
        private Label _lblEtwStatus = null!;
        private Button _btnToggleEtw = null!;
        private Button _btnExportProcesses = null!;
        private readonly ProcessNetworkMonitor _processMonitor = new();
        private System.Windows.Forms.Timer _etwRefreshTimer = new();

        // Tab 3: Active Connections
        private DataGridView _dgvConnections = null!;
        private Button _btnRefreshConns = null!;
        private CheckBox _chkAutoRefreshConns = null!;
        private Button _btnExportConns = null!;
        private TextBox _txtFilterConn = null!;
        private Label _lblTotalConnections = null!;
        private System.Windows.Forms.Timer _connRefreshTimer = new();
        private List<NetworkConnectionItem> _cachedConnections = new();

        // Tab 4: Port Scanner
        private TextBox _txtScanTarget = null!;
        private NumericUpDown _numStartPort = null!;
        private NumericUpDown _numEndPort = null!;
        private Button _btnStartScan = null!;
        private Button _btnStopScan = null!;
        private Button _btnExportPortResults = null!;
        private ProgressBar _pbScanProgress = null!;
        private Label _lblScanStatus = null!;
        private DataGridView _dgvPortResults = null!;
        private CancellationTokenSource? _scanCts;

        // Bandwidth & Main Timer
        private readonly BandwidthMonitor _bandwidthMonitor = new();
        private readonly System.Windows.Forms.Timer _monitorTimer = new();
        private const int MaxHistoryPoints = 60;
        private double[] _plotDataDown = new double[MaxHistoryPoints];
        private double[] _plotDataUp = new double[MaxHistoryPoints];

        public Form1()
        {
            InitializeComponent();
            BuildUI();

            _monitorTimer.Interval = 1000;
            _monitorTimer.Tick += OnMonitorTick;

            _connRefreshTimer.Interval = 3000;
            _connRefreshTimer.Tick += async (s, e) =>
            {
                if (_chkAutoRefreshConns.Checked && _tabControl.SelectedTab == _tabConnections)
                {
                    await LoadConnectionsAsync();
                }
            };

            _etwRefreshTimer.Interval = 1000;
            _etwRefreshTimer.Tick += (s, e) =>
            {
                if (_processMonitor.IsRunning && _tabControl.SelectedTab == _tabProcessMonitor)
                {
                    RefreshProcessGrid();
                }
            };
        }

        private void BuildUI()
        {
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.BackColor = Color.FromArgb(245, 247, 250);

            _tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(12, 6)
            };

            _tabDashboard = new TabPage("Tong quan (Dashboard)");
            _tabProcessMonitor = new TabPage("Tien trinh Kernel (Process Monitor)");
            _tabConnections = new TabPage("Ket noi TCP/UDP (Connections)");
            _tabPortScanner = new TabPage("Quet Port (Port Scanner)");

            _tabControl.TabPages.Add(_tabDashboard);
            _tabControl.TabPages.Add(_tabProcessMonitor);
            _tabControl.TabPages.Add(_tabConnections);
            _tabControl.TabPages.Add(_tabPortScanner);
            this.Controls.Add(_tabControl);

            SetupDashboardTab();
            SetupProcessMonitorTab();
            SetupConnectionsTab();
            SetupPortScannerTab();

            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;
        }

        #region Tab 1: Dashboard Setup

        private void SetupDashboardTab()
        {
            _tabDashboard.BackColor = Color.White;

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(10)
            };

            var lblAdapter = new Label
            {
                Text = "Chon Card mang:",
                AutoSize = true,
                Location = new Point(10, 14)
            };

            _cboAdapters = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(130, 10),
                Width = 360
            };
            _cboAdapters.SelectedIndexChanged += CboAdapters_SelectedIndexChanged;

            _btnRefreshAdapters = new Button
            {
                Text = "Lam moi",
                Location = new Point(500, 9),
                Width = 90,
                Height = 28
            };
            _btnRefreshAdapters.Click += (s, e) => LoadAdapters();

            topPanel.Controls.AddRange(new Control[] { lblAdapter, _cboAdapters, _btnRefreshAdapters });

            // Stats Cards Panel
            var statsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 85,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(10, 0, 10, 5)
            };
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            var cardDown = CreateStatCard("Toc do Tai xuong (Download)", out _lblDownloadRate, "0.00 KB/s", Color.FromArgb(0, 120, 215));
            var cardUp = CreateStatCard("Toc do Tai len (Upload)", out _lblUploadRate, "0.00 KB/s", Color.FromArgb(16, 137, 62));
            var cardTotal = CreateStatCard("Tong luu luong (Tu luc bat)", out _lblTotalUsage, "↓ 0 MB | ↑ 0 MB", Color.FromArgb(100, 50, 150));
            var cardPing = CreateStatCard("Do tre (Ping Google DNS)", out _lblPing, "-- ms", Color.FromArgb(90, 90, 90));

            statsPanel.Controls.Add(cardDown, 0, 0);
            statsPanel.Controls.Add(cardUp, 1, 0);
            statsPanel.Controls.Add(cardTotal, 2, 0);
            statsPanel.Controls.Add(cardPing, 3, 0);

            // Split Container
            var splitPanel = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 330
            };

            var grpInfo = new GroupBox
            {
                Text = "Thong tin chi tiet Card mang",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            var tableInfo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 7
            };
            tableInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            tableInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddInfoRow(tableInfo, 0, "IPv4 Local:", out _lblIp);
            AddInfoRow(tableInfo, 1, "Subnet Mask:", out _lblSubnet);
            AddInfoRow(tableInfo, 2, "Gateway:", out _lblGateway);
            AddInfoRow(tableInfo, 3, "DNS Server:", out _lblDns);
            AddInfoRow(tableInfo, 4, "MAC Address:", out _lblMac);
            AddInfoRow(tableInfo, 5, "Toc do Link:", out _lblSpeed);
            AddInfoRow(tableInfo, 6, "IP Public:", out _lblPublicIp);

            grpInfo.Controls.Add(tableInfo);
            splitPanel.Panel1.Controls.Add(grpInfo);

            var grpChart = new GroupBox
            {
                Text = "Bieu do bang thong thoi gian thuc (KB/s)",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            _plotSpeed = new FormsPlot { Dock = DockStyle.Fill };
            SetupScottPlot();
            grpChart.Controls.Add(_plotSpeed);
            splitPanel.Panel2.Controls.Add(grpChart);

            _tabDashboard.Controls.Add(splitPanel);
            _tabDashboard.Controls.Add(statsPanel);
            _tabDashboard.Controls.Add(topPanel);
        }

        private Panel CreateStatCard(string title, out Label valueLabel, string initialVal, Color accent)
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 250, 250),
                Margin = new Padding(4)
            };

            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                Dock = DockStyle.Top,
                Height = 22,
                Padding = new Padding(5, 4, 0, 0)
            };

            valueLabel = new Label
            {
                Text = initialVal,
                ForeColor = accent,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };

            pnl.Controls.Add(valueLabel);
            pnl.Controls.Add(lblTitle);
            return pnl;
        }

        private void AddInfoRow(TableLayoutPanel panel, int row, string labelText, out Label valueLabel)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28f));
            var lblTitle = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            valueLabel = new Label
            {
                Text = "-",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(lblTitle, 0, row);
            panel.Controls.Add(valueLabel, 1, row);
        }

        private void SetupScottPlot()
        {
            _plotDataDown = new double[MaxHistoryPoints];
            _plotDataUp = new double[MaxHistoryPoints];

            _plotSpeed.Plot.Clear();
            var sigDown = _plotSpeed.Plot.Add.Signal(_plotDataDown);
            sigDown.LegendText = "Download (KB/s)";
            sigDown.Color = ScottPlot.Color.FromHex("#0078D7");
            sigDown.LineWidth = 2;

            var sigUp = _plotSpeed.Plot.Add.Signal(_plotDataUp);
            sigUp.LegendText = "Upload (KB/s)";
            sigUp.Color = ScottPlot.Color.FromHex("#107C41");
            sigUp.LineWidth = 2;

            _plotSpeed.Plot.Axes.SetLimits(0, MaxHistoryPoints, 0, 100);
            _plotSpeed.Plot.ShowLegend(ScottPlot.Alignment.UpperRight);
            _plotSpeed.Refresh();
        }

        #endregion

        #region Tab 2: Process Monitor (Kernel ETW) Setup

        private void SetupProcessMonitorTab()
        {
            _tabProcessMonitor.BackColor = Color.White;

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(10)
            };

            _lblEtwStatus = new Label
            {
                Text = "Trang thai: Dang khoi tao...",
                AutoSize = true,
                Location = new Point(10, 14),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            _btnToggleEtw = new Button
            {
                Text = "Khoi dong ETW",
                Location = new Point(360, 9),
                Width = 130,
                Height = 28
            };
            _btnToggleEtw.Click += BtnToggleEtw_Click;

            _btnExportProcesses = new Button
            {
                Text = "Xuat file CSV",
                Location = new Point(500, 9),
                Width = 110,
                Height = 28
            };
            _btnExportProcesses.Click += (s, e) => ExportGridToCsv(_dgvProcesses, "process_network_usage.csv");

            topPanel.Controls.AddRange(new Control[] { _lblEtwStatus, _btnToggleEtw, _btnExportProcesses });

            _dgvProcesses = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            _dgvProcesses.Columns.Add("PID", "PID");
            _dgvProcesses.Columns.Add("ProcessName", "Tien trinh (Process)");
            _dgvProcesses.Columns.Add("DownSpeed", "Download (KB/s)");
            _dgvProcesses.Columns.Add("UpSpeed", "Upload (KB/s)");
            _dgvProcesses.Columns.Add("TotalDown", "Tong Download (MB)");
            _dgvProcesses.Columns.Add("TotalUp", "Tong Upload (MB)");

            _dgvProcesses.Columns["PID"]!.FillWeight = 40;
            _dgvProcesses.Columns["ProcessName"]!.FillWeight = 100;
            _dgvProcesses.Columns["DownSpeed"]!.FillWeight = 70;
            _dgvProcesses.Columns["UpSpeed"]!.FillWeight = 70;
            _dgvProcesses.Columns["TotalDown"]!.FillWeight = 70;
            _dgvProcesses.Columns["TotalUp"]!.FillWeight = 70;

            _tabProcessMonitor.Controls.Add(_dgvProcesses);
            _tabProcessMonitor.Controls.Add(topPanel);
        }

        private void BtnToggleEtw_Click(object? sender, EventArgs e)
        {
            if (_processMonitor.IsRunning)
            {
                _processMonitor.Stop();
                _etwRefreshTimer.Stop();
                _lblEtwStatus.Text = "Trang thai: Da dung giam sat ETW";
                _lblEtwStatus.ForeColor = Color.Black;
                _btnToggleEtw.Text = "Khoi dong ETW";
            }
            else
            {
                bool ok = _processMonitor.Start();
                if (ok)
                {
                    _etwRefreshTimer.Start();
                    _lblEtwStatus.Text = "Trang thai: Dang lang nghe Windows Kernel ETW";
                    _lblEtwStatus.ForeColor = Color.FromArgb(16, 137, 62);
                    _btnToggleEtw.Text = "Dung ETW";
                }
                else
                {
                    _lblEtwStatus.Text = "Trang thai: Can quyen Administrator de doc Kernel ETW!";
                    _lblEtwStatus.ForeColor = Color.Red;
                    MessageBox.Show("Khong the khoi dong ETW Kernel Session.\nVui long chay ung dung voi quyen Run as Administrator.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void RefreshProcessGrid()
        {
            var list = _processMonitor.GetProcessUsages();
            _dgvProcesses.Rows.Clear();

            foreach (var p in list)
            {
                _dgvProcesses.Rows.Add(
                    p.ProcessId,
                    p.ProcessName,
                    $"{p.DownloadSpeedBps / 1024.0:F2}",
                    $"{p.UploadSpeedBps / 1024.0:F2}",
                    $"{p.TotalBytesDownloaded / (1024.0 * 1024.0):F2}",
                    $"{p.TotalBytesUploaded / (1024.0 * 1024.0):F2}"
                );
            }
        }

        #endregion

        #region Tab 3: Connections Setup

        private void SetupConnectionsTab()
        {
            _tabConnections.BackColor = Color.White;

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(10)
            };

            _btnRefreshConns = new Button
            {
                Text = "Lam moi",
                Width = 90,
                Height = 28,
                Location = new Point(10, 8)
            };
            _btnRefreshConns.Click += async (s, e) => await LoadConnectionsAsync();

            _chkAutoRefreshConns = new CheckBox
            {
                Text = "Tu dong (3s)",
                Checked = true,
                Location = new Point(110, 12),
                AutoSize = true
            };

            var lblFilter = new Label
            {
                Text = "Loc:",
                AutoSize = true,
                Location = new Point(220, 13)
            };

            _txtFilterConn = new TextBox
            {
                Location = new Point(255, 9),
                Width = 180
            };
            _txtFilterConn.TextChanged += (s, e) => FilterConnections();

            _btnExportConns = new Button
            {
                Text = "Xuat file CSV",
                Location = new Point(450, 8),
                Width = 110,
                Height = 28
            };
            _btnExportConns.Click += (s, e) => ExportGridToCsv(_dgvConnections, "active_connections.csv");

            _lblTotalConnections = new Label
            {
                Text = "Tong so ket noi: 0",
                AutoSize = true,
                Location = new Point(575, 13)
            };

            topPanel.Controls.AddRange(new Control[] {
                _btnRefreshConns, _chkAutoRefreshConns, lblFilter, _txtFilterConn,
                _btnExportConns, _lblTotalConnections
            });

            _dgvConnections = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            _dgvConnections.Columns.Add("Protocol", "Giao thuc");
            _dgvConnections.Columns.Add("ProcessName", "Tien trinh (Process)");
            _dgvConnections.Columns.Add("PID", "PID");
            _dgvConnections.Columns.Add("Local", "Dia chi cuc bo (Local)");
            _dgvConnections.Columns.Add("Remote", "Dia chi tu xa (Remote)");
            _dgvConnections.Columns.Add("State", "Trang thai (State)");

            _dgvConnections.Columns["Protocol"]!.FillWeight = 40;
            _dgvConnections.Columns["ProcessName"]!.FillWeight = 80;
            _dgvConnections.Columns["PID"]!.FillWeight = 40;
            _dgvConnections.Columns["Local"]!.FillWeight = 85;
            _dgvConnections.Columns["Remote"]!.FillWeight = 85;
            _dgvConnections.Columns["State"]!.FillWeight = 50;

            _tabConnections.Controls.Add(_dgvConnections);
            _tabConnections.Controls.Add(topPanel);
        }

        private async Task LoadConnectionsAsync()
        {
            _btnRefreshConns.Enabled = false;
            try
            {
                var conns = await Task.Run(() => ProcessConnectionHelper.GetAllConnections());
                _cachedConnections = conns;
                FilterConnections();
            }
            finally
            {
                _btnRefreshConns.Enabled = true;
            }
        }

        private void FilterConnections()
        {
            string keyword = _txtFilterConn.Text.Trim().ToLowerInvariant();
            _dgvConnections.Rows.Clear();

            var filtered = _cachedConnections
                .Where(c => string.IsNullOrEmpty(keyword) ||
                            c.ProcessName.ToLowerInvariant().Contains(keyword) ||
                            c.RemoteAddress.Contains(keyword) ||
                            c.LocalAddress.Contains(keyword) ||
                            c.Protocol.ToLowerInvariant().Contains(keyword) ||
                            c.State.ToLowerInvariant().Contains(keyword))
                .ToList();

            foreach (var c in filtered)
            {
                _dgvConnections.Rows.Add(
                    c.Protocol,
                    c.ProcessName,
                    c.ProcessId,
                    $"{c.LocalAddress}:{c.LocalPort}",
                    c.RemotePort > 0 ? $"{c.RemoteAddress}:{c.RemotePort}" : c.RemoteAddress,
                    c.State
                );
            }

            _lblTotalConnections.Text = $"Tong so ket noi: {filtered.Count} / {_cachedConnections.Count}";
        }

        #endregion

        #region Tab 4: Port Scanner Setup

        private void SetupPortScannerTab()
        {
            _tabPortScanner.BackColor = Color.White;

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                Padding = new Padding(10)
            };

            var lblTarget = new Label { Text = "Host / IP can quet:", Location = new Point(10, 15), AutoSize = true };
            _txtScanTarget = new TextBox { Text = "127.0.0.1", Location = new Point(130, 12), Width = 140 };

            var lblPortRange = new Label { Text = "Tu Port:", Location = new Point(280, 15), AutoSize = true };
            _numStartPort = new NumericUpDown { Minimum = 1, Maximum = 65535, Value = 1, Location = new Point(335, 12), Width = 65 };

            var lblToPort = new Label { Text = "Den Port:", Location = new Point(410, 15), AutoSize = true };
            _numEndPort = new NumericUpDown { Minimum = 1, Maximum = 65535, Value = 1024, Location = new Point(475, 12), Width = 65 };

            _btnStartScan = new Button { Text = "Bat dau quet", Location = new Point(555, 10), Width = 105, Height = 28 };
            _btnStartScan.Click += BtnStartScan_Click;

            _btnStopScan = new Button { Text = "Dung quet", Location = new Point(665, 10), Width = 90, Height = 28, Enabled = false };
            _btnStopScan.Click += (s, e) => _scanCts?.Cancel();

            _btnExportPortResults = new Button { Text = "Xuat CSV", Location = new Point(765, 10), Width = 90, Height = 28 };
            _btnExportPortResults.Click += (s, e) => ExportGridToCsv(_dgvPortResults, "port_scan_results.csv");

            _pbScanProgress = new ProgressBar { Location = new Point(10, 50), Width = 650, Height = 20 };
            _lblScanStatus = new Label { Text = "San sang quet", Location = new Point(670, 52), AutoSize = true };

            topPanel.Controls.AddRange(new Control[] {
                lblTarget, _txtScanTarget,
                lblPortRange, _numStartPort,
                lblToPort, _numEndPort,
                _btnStartScan, _btnStopScan, _btnExportPortResults,
                _pbScanProgress, _lblScanStatus
            });

            _dgvPortResults = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            _dgvPortResults.Columns.Add("Port", "Port");
            _dgvPortResults.Columns.Add("Service", "Dich vu pho bien");
            _dgvPortResults.Columns.Add("Status", "Trang thai");
            _dgvPortResults.Columns.Add("Latency", "Do tre (ms)");

            _dgvPortResults.Columns["Port"]!.FillWeight = 40;
            _dgvPortResults.Columns["Service"]!.FillWeight = 80;
            _dgvPortResults.Columns["Status"]!.FillWeight = 50;
            _dgvPortResults.Columns["Latency"]!.FillWeight = 50;

            _tabPortScanner.Controls.Add(_dgvPortResults);
            _tabPortScanner.Controls.Add(topPanel);
        }

        private async void BtnStartScan_Click(object? sender, EventArgs e)
        {
            string host = _txtScanTarget.Text.Trim();
            if (string.IsNullOrEmpty(host))
            {
                MessageBox.Show("Vui long nhap Host hoac IP hop le.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int start = (int)_numStartPort.Value;
            int end = (int)_numEndPort.Value;
            if (start > end)
            {
                MessageBox.Show("Port bat dau phai nho hon hoac bang Port ket thuc.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _dgvPortResults.Rows.Clear();
            _btnStartScan.Enabled = false;
            _btnStopScan.Enabled = true;
            _scanCts = new CancellationTokenSource();
            var ct = _scanCts.Token;

            int total = end - start + 1;
            _pbScanProgress.Minimum = 0;
            _pbScanProgress.Maximum = total;
            _pbScanProgress.Value = 0;

            int scannedCount = 0;
            int openCount = 0;

            var ports = Enumerable.Range(start, total).ToList();
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = 40,
                CancellationToken = ct
            };

            try
            {
                await Task.Run(() =>
                {
                    Parallel.ForEach(ports, parallelOptions, port =>
                    {
                        if (ct.IsCancellationRequested) return;

                        var result = PortScanner.ScanPortAsync(host, port, 600, ct).GetAwaiter().GetResult();
                        int current = Interlocked.Increment(ref scannedCount);

                        if (result.Status == "Open")
                        {
                            Interlocked.Increment(ref openCount);
                            this.Invoke((MethodInvoker)(() =>
                            {
                                _dgvPortResults.Rows.Add(result.Port, result.Service, result.Status, $"{result.LatencyMs} ms");
                            }));
                        }

                        if (current % 10 == 0 || current == total)
                        {
                            this.Invoke((MethodInvoker)(() =>
                            {
                                _pbScanProgress.Value = Math.Min(current, total);
                                _lblScanStatus.Text = $"Quet: {current}/{total} (Mo: {openCount})";
                            }));
                        }
                    });
                }, ct);

                _lblScanStatus.Text = $"Hoan tat! Phat hien {openCount} port mo.";
            }
            catch (OperationCanceledException)
            {
                _lblScanStatus.Text = $"Da dung quet. Phat hien {openCount} port mo.";
            }
            catch (Exception ex)
            {
                _lblScanStatus.Text = $"Loi: {ex.Message}";
            }
            finally
            {
                _btnStartScan.Enabled = true;
                _btnStopScan.Enabled = false;
                _scanCts?.Dispose();
                _scanCts = null;
            }
        }

        #endregion

        #region Logic & Event Handlers

        private async void Form1_Load(object? sender, EventArgs e)
        {
            LoadAdapters();
            _monitorTimer.Start();
            _connRefreshTimer.Start();

            // Background load public IP
            _ = Task.Run(async () =>
            {
                string pubIp = await NetworkService.GetPublicIpAsync();
                this.Invoke((MethodInvoker)(() => _lblPublicIp.Text = pubIp));
            });

            // Initial ETW start attempt
            BtnToggleEtw_Click(this, EventArgs.Empty);

            await LoadConnectionsAsync();
        }

        private void LoadAdapters()
        {
            var adapters = NetworkService.GetAllAdapters();
            _cboAdapters.Items.Clear();

            foreach (var ad in adapters)
            {
                _cboAdapters.Items.Add(ad);
            }

            var active = adapters.FirstOrDefault(a => a.Status == System.Net.NetworkInformation.OperationalStatus.Up && a.IpAddress != "N/A")
                         ?? adapters.FirstOrDefault();

            if (active != null)
            {
                _cboAdapters.SelectedItem = active;
            }
        }

        private void CboAdapters_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cboAdapters.SelectedItem is NetworkAdapterItem item)
            {
                _lblIp.Text = item.IpAddress;
                _lblSubnet.Text = item.SubnetMask;
                _lblGateway.Text = item.Gateway;
                _lblDns.Text = item.Dns;
                _lblMac.Text = item.MacAddress;

                string speedStr = item.SpeedBits switch
                {
                    >= 1_000_000_000 => $"{item.SpeedBits / 1_000_000_000.0:F1} Gbps",
                    >= 1_000_000 => $"{item.SpeedBits / 1_000_000.0:F0} Mbps",
                    _ => $"{item.SpeedBits} bps"
                };
                _lblSpeed.Text = speedStr;

                _bandwidthMonitor.Initialize(item.Description, item.Name);
            }
        }

        private int _tickCount = 0;

        private async void OnMonitorTick(object? sender, EventArgs e)
        {
            _tickCount++;

            // 1. Read Speed from BandwidthMonitor
            var (downBps, upBps) = _bandwidthMonitor.GetSpeed();

            // Accumulate total usage
            _accumulatedDownloadBytes += downBps;
            _accumulatedUploadBytes += upBps;

            _lblDownloadRate.Text = FormatSpeed(downBps);
            _lblUploadRate.Text = FormatSpeed(upBps);
            _lblTotalUsage.Text = $"↓ {FormatSize(_accumulatedDownloadBytes)} | ↑ {FormatSize(_accumulatedUploadBytes)}";

            double downKbps = downBps / 1024.0;
            double upKbps = upBps / 1024.0;

            // Shift plot arrays left
            for (int i = 0; i < MaxHistoryPoints - 1; i++)
            {
                _plotDataDown[i] = _plotDataDown[i + 1];
                _plotDataUp[i] = _plotDataUp[i + 1];
            }
            _plotDataDown[MaxHistoryPoints - 1] = downKbps;
            _plotDataUp[MaxHistoryPoints - 1] = upKbps;

            // Auto-scale Y axis
            double maxVal = Math.Max(100, Math.Max(_plotDataDown.Max(), _plotDataUp.Max()) * 1.25);
            _plotSpeed.Plot.Axes.SetLimits(0, MaxHistoryPoints, 0, maxVal);
            _plotSpeed.Refresh();

            // 2. Ping Google DNS (8.8.8.8) every 3 ticks
            if (_tickCount % 3 == 0)
            {
                long ping = await NetworkService.PingHostAsync("8.8.8.8", 1000);
                _lblPing.Text = ping >= 0 ? $"{ping} ms" : "Timeout";
                _lblPing.ForeColor = ping switch
                {
                    < 0 => Color.Red,
                    <= 50 => Color.FromArgb(16, 137, 62),
                    <= 150 => Color.DarkOrange,
                    _ => Color.Red
                };
            }
        }

        private static string FormatSpeed(double bytesPerSec)
        {
            return bytesPerSec switch
            {
                >= 1024 * 1024 => $"{bytesPerSec / (1024 * 1024):F2} MB/s",
                >= 1024 => $"{bytesPerSec / 1024:F2} KB/s",
                _ => $"{bytesPerSec:F0} B/s"
            };
        }

        private static string FormatSize(double bytes)
        {
            return bytes switch
            {
                >= 1024 * 1024 * 1024 => $"{bytes / (1024 * 1024 * 1024):F2} GB",
                >= 1024 * 1024 => $"{bytes / (1024 * 1024):F2} MB",
                >= 1024 => $"{bytes / 1024:F2} KB",
                _ => $"{bytes:F0} B"
            };
        }

        private void ExportGridToCsv(DataGridView dgv, string defaultFileName)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = defaultFileName
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    NetworkService.ExportToCsv(dgv, sfd.FileName);
                    MessageBox.Show("Xuat file CSV thanh cong!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Loi khi xuat file: {ex.Message}", "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _monitorTimer.Stop();
            _connRefreshTimer.Stop();
            _etwRefreshTimer.Stop();
            _bandwidthMonitor.Dispose();
            _processMonitor.Dispose();
            _scanCts?.Cancel();
        }

        #endregion
    }
}

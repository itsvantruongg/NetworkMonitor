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
        // Total accumulated usage
        private double _accumulatedDownloadBytes = 0;
        private double _accumulatedUploadBytes = 0;

        // Tab 2: Process Monitor (Kernel ETW)
        private readonly ProcessNetworkMonitor _processMonitor = new();
        private System.Windows.Forms.Timer _etwRefreshTimer = new();

        // Tab 3: Active Connections
        private System.Windows.Forms.Timer _connRefreshTimer = new();
        private List<NetworkConnectionItem> _cachedConnections = new();

        // Tab 4: Port Scanner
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
            SetupScottPlot();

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

        #region Tab 1: Dashboard Setup

        private void BtnRefreshAdapters_Click(object? sender, EventArgs e)
        {
            LoadAdapters();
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

        #region Tab 2: Process Monitor (Kernel ETW)

        private void BtnExportProcesses_Click(object? sender, EventArgs e)
        {
            ExportGridToCsv(_dgvProcesses, "process_network_usage.csv");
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

        #region Tab 3: Connections

        private async void BtnRefreshConns_Click(object? sender, EventArgs e)
        {
            await LoadConnectionsAsync();
        }

        private void TxtFilterConn_TextChanged(object? sender, EventArgs e)
        {
            FilterConnections();
        }

        private void BtnExportConns_Click(object? sender, EventArgs e)
        {
            ExportGridToCsv(_dgvConnections, "active_connections.csv");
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

        #region Tab 4: Port Scanner

        private void BtnStopScan_Click(object? sender, EventArgs e)
        {
            _scanCts?.Cancel();
        }

        private void BtnExportPortResults_Click(object? sender, EventArgs e)
        {
            ExportGridToCsv(_dgvPortResults, "port_scan_results.csv");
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

        private void _dgvConnections_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void _lblTotalConnections_Click(object sender, EventArgs e)
        {

        }

        private void _lblFilterConn_Click(object sender, EventArgs e)
        {

        }

        private void _chkAutoRefreshConns_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void _lblPing_Click(object sender, EventArgs e)
        {

        }

        private void _lblScanStatus_Click(object sender, EventArgs e)
        {

        }
    }
}

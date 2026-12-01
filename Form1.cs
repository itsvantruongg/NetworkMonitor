using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetworkMonitor
{
    // Giao dien chinh: toan bo 4 tab nam trong Form1 (Form1.Designer.cs).
    // Form1 chi lo doc input, goi Service va do ket qua len control;
    // logic do dac nam trong Services/.
    public partial class Form1 : Form
    {
        // Tab 1 - Tong quan
        private const int MaxHistoryPoints = 60;
        private const string PingHost = "8.8.8.8";
        private readonly BandwidthMonitor _bandwidthMonitor = new();
        private readonly double[] _plotDataDown = new double[MaxHistoryPoints];
        private readonly double[] _plotDataUp = new double[MaxHistoryPoints];
        private bool _pingInFlight;

        // Tab 2 - Thong ke
        private readonly StatisticsService _stats = new();

        // Tab 3 - Ket noi
        private List<NetworkConnectionItem> _cachedConnections = new();
        private bool _loadingConnections;

        // Tab 4 - Quet Port
        private const int ScanThreadCount = 50;
        private CancellationTokenSource? _scanCts;

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            SetupPlot();
            LoadAdapters();
            _monitorTimer.Start();
            _refreshTimer.Start();
            _lblPublicIp.Text = await NetworkInfoService.GetPublicIpAsync();
        }

        private async void TabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_tabControl.SelectedTab == _tabStatistics)
                RefreshStatistics();
            else if (_tabControl.SelectedTab == _tabConnections)
                await LoadConnectionsAsync();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _monitorTimer.Stop();
            _refreshTimer.Stop();
            _scanCts?.Cancel();
            _bandwidthMonitor.Dispose();
        }

        #region Tab 1: Tong quan (Dashboard)

        private void SetupPlot()
        {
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

        private void LoadAdapters()
        {
            var adapters = NetworkInfoService.GetAllAdapters();
            _cboAdapters.Items.Clear();
            foreach (var ad in adapters)
                _cboAdapters.Items.Add(ad);

            // Mac dinh chon card ma Windows dung de ra Internet (tranh chon nham card ao/VPN).
            string? routeIp = NetworkInfoService.GetDefaultRouteIp();
            var selected = adapters.FirstOrDefault(a => a.IpAddress == routeIp)
                           ?? adapters.FirstOrDefault(a => a.Status == OperationalStatus.Up && a.IpAddress != "N/A")
                           ?? adapters.FirstOrDefault();

            if (selected != null)
                _cboAdapters.SelectedItem = selected;
        }

        private void BtnRefreshAdapters_Click(object? sender, EventArgs e)
        {
            LoadAdapters();
        }

        private void CboAdapters_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cboAdapters.SelectedItem is not NetworkAdapterItem item) return;

            _lblIp.Text = item.IpAddress;
            _lblSubnet.Text = item.SubnetMask;
            _lblGateway.Text = item.Gateway;
            _lblDns.Text = item.Dns;
            _lblMac.Text = item.MacAddress;
            _lblSpeed.Text = FormatHelper.FormatBits(item.SpeedBits);

            _bandwidthMonitor.Initialize(item.Id);
            _lblSource.Text = _bandwidthMonitor.Source;

            Array.Clear(_plotDataDown);
            Array.Clear(_plotDataUp);

            // So lieu thong ke cu thuoc card khac nen xoa di
            _stats.Reset();
            if (_tabControl.SelectedTab == _tabStatistics)
                RefreshStatistics();
        }

        private async void MonitorTimer_Tick(object? sender, EventArgs e)
        {
            var reading = _bandwidthMonitor.Read();

            _lblDownloadRate.Text = $"{FormatHelper.FormatSpeed(reading.DownloadBps)} ({FormatHelper.FormatBits(reading.DownloadBps * 8)})";
            _lblUploadRate.Text = $"{FormatHelper.FormatSpeed(reading.UploadBps)} ({FormatHelper.FormatBits(reading.UploadBps * 8)})";
            _lblTotalUsage.Text = $"↓ {FormatHelper.FormatSize(reading.TotalDownloadedBytes)} | ↑ {FormatHelper.FormatSize(reading.TotalUploadedBytes)}";
            _lblSource.Text = _bandwidthMonitor.Source;

            // Day mang du lieu bieu do sang trai 1 o, them diem moi vao cuoi
            Array.Copy(_plotDataDown, 1, _plotDataDown, 0, MaxHistoryPoints - 1);
            Array.Copy(_plotDataUp, 1, _plotDataUp, 0, MaxHistoryPoints - 1);
            _plotDataDown[^1] = reading.DownloadBps / 1024.0;
            _plotDataUp[^1] = reading.UploadBps / 1024.0;

            double maxVal = Math.Max(100, Math.Max(_plotDataDown.Max(), _plotDataUp.Max()) * 1.25);
            _plotSpeed.Plot.Axes.SetLimits(0, MaxHistoryPoints, 0, maxVal);
            _plotSpeed.Refresh();

            // Day mau sang Tab Thong ke
            _stats.AddBandwidth(reading);
            if (_tabControl.SelectedTab == _tabStatistics)
                RefreshStatistics();

            // Moi giay ping 1 lan; neu lan truoc chua xong thi bo qua de khong chong cheo.
            if (_pingInFlight) return;
            _pingInFlight = true;
            try
            {
                long ping = await NetworkInfoService.PingHostAsync(PingHost, 1000);
                if (IsDisposed) return;
                _lblPing.Text = ping >= 0 ? $"{ping} ms" : "Timeout";
                _lblPing.ForeColor = ping switch
                {
                    < 0 => Color.Red,
                    <= 50 => Color.FromArgb(16, 137, 62),
                    <= 150 => Color.DarkOrange,
                    _ => Color.Red
                };
                _stats.AddPing(ping);
            }
            finally
            {
                _pingInFlight = false;
            }
        }

        #endregion

        #region Tab 2: Thong ke (Statistics)

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            _stats.Reset();
            RefreshStatistics();
        }

        private void BtnExportStats_Click(object? sender, EventArgs e)
        {
            CsvExporter.ExportWithDialog(_dgvSummary, "network_statistics.csv");
        }

        private void RefreshStatistics()
        {
            var s = _stats.GetSummary();

            _dgvSummary.Rows.Clear();
            _dgvSummary.Rows.Add("Thoi gian theo doi", $"{s.Duration:hh\\:mm\\:ss} ({s.SampleCount} mau)");
            _dgvSummary.Rows.Add("Download trung binh", FormatHelper.FormatSpeed(s.DownloadAvg));
            _dgvSummary.Rows.Add("Download cao nhat", FormatHelper.FormatSpeed(s.DownloadMax));
            _dgvSummary.Rows.Add("Upload trung binh", FormatHelper.FormatSpeed(s.UploadAvg));
            _dgvSummary.Rows.Add("Upload cao nhat", FormatHelper.FormatSpeed(s.UploadMax));
            _dgvSummary.Rows.Add("Tong Download", FormatHelper.FormatSize(s.TotalDownloaded));
            _dgvSummary.Rows.Add("Tong Upload", FormatHelper.FormatSize(s.TotalUploaded));
            _dgvSummary.Rows.Add("Ping da gui / nhan", $"{s.PingSent} / {s.PingReceived}");
            _dgvSummary.Rows.Add("Ty le mat goi", $"{s.PacketLossPercent:F1} %");
            _dgvSummary.Rows.Add("Ping thap nhat", s.PingMin.HasValue ? $"{s.PingMin} ms" : "-");
            _dgvSummary.Rows.Add("Ping trung binh", s.PingAvg.HasValue ? $"{s.PingAvg:F1} ms" : "-");
            _dgvSummary.Rows.Add("Ping cao nhat", s.PingMax.HasValue ? $"{s.PingMax} ms" : "-");
            _dgvSummary.Rows.Add("Jitter (do dao dong ping)", s.Jitter.HasValue ? $"{s.Jitter:F1} ms" : "-");

            // Bieu do bang thong ca phien (1 diem / giay)
            _plotBandwidth.Plot.Clear();
            if (_stats.Bandwidth.Count > 0)
            {
                var down = _plotBandwidth.Plot.Add.Signal(_stats.Bandwidth.Select(b => b.DownloadBps / 1024.0).ToArray());
                down.LegendText = "Download (KB/s)";
                down.Color = ScottPlot.Color.FromHex("#0078D7");
                var up = _plotBandwidth.Plot.Add.Signal(_stats.Bandwidth.Select(b => b.UploadBps / 1024.0).ToArray());
                up.LegendText = "Upload (KB/s)";
                up.Color = ScottPlot.Color.FromHex("#107C41");
                _plotBandwidth.Plot.ShowLegend(ScottPlot.Alignment.UpperRight);
            }
            _plotBandwidth.Plot.XLabel("Giay");
            _plotBandwidth.Plot.YLabel("KB/s");
            _plotBandwidth.Plot.Axes.AutoScale();
            _plotBandwidth.Refresh();

            // Bieu do do tre: chi ve cac lan ping thanh cong; lan mat goi tinh trong bang tren
            _plotPing.Plot.Clear();
            var okIndexes = Enumerable.Range(0, _stats.Pings.Count).Where(i => _stats.Pings[i] >= 0).ToArray();
            if (okIndexes.Length > 0)
            {
                var line = _plotPing.Plot.Add.Scatter(
                    okIndexes.Select(i => (double)i).ToArray(),
                    okIndexes.Select(i => (double)_stats.Pings[i]).ToArray());
                line.LegendText = "Ping 8.8.8.8 (ms)";
                line.Color = ScottPlot.Color.FromHex("#C25E00");
                line.MarkerSize = 3;
                _plotPing.Plot.ShowLegend(ScottPlot.Alignment.UpperRight);
            }
            _plotPing.Plot.XLabel("Lan ping");
            _plotPing.Plot.YLabel("ms");
            _plotPing.Plot.Axes.AutoScale();
            _plotPing.Refresh();
        }

        #endregion

        #region Tab 3: Ket noi (Connections)

        private async void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            // Chi tu lam moi khi tab dang hien va nguoi dung bat che do tu dong
            if (_chkAutoRefreshConns.Checked && _tabControl.SelectedTab == _tabConnections)
                await LoadConnectionsAsync();
        }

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
            CsvExporter.ExportWithDialog(_dgvConnections, "active_connections.csv");
        }

        private async Task LoadConnectionsAsync()
        {
            if (_loadingConnections) return;
            _loadingConnections = true;
            _btnRefreshConns.Enabled = false;
            try
            {
                _cachedConnections = await Task.Run(ConnectionTracker.GetAllConnections);
                FilterConnections();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                _lblTotalConnections.Text = $"Loi doc bang ket noi: {ex.Message}";
            }
            finally
            {
                _btnRefreshConns.Enabled = true;
                _loadingConnections = false;
            }
        }

        private void FilterConnections()
        {
            string keyword = _txtFilterConn.Text.Trim();

            var filtered = _cachedConnections
                .Where(c => keyword.Length == 0 ||
                            c.ProcessName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            c.RemoteAddress.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            c.LocalAddress.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            c.Protocol.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            c.State.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            c.LocalPort.ToString() == keyword ||
                            c.RemotePort.ToString() == keyword)
                .ToList();

            // Giu vi tri cuon khi lam moi de nguoi dung khong bi nhay ve dau bang
            int firstRow = _dgvConnections.FirstDisplayedScrollingRowIndex;

            _dgvConnections.SuspendLayout();
            _dgvConnections.Rows.Clear();
            foreach (var c in filtered)
            {
                _dgvConnections.Rows.Add(
                    c.Protocol,
                    c.ProcessName,
                    c.ProcessId,
                    FormatEndpoint(c.LocalAddress, c.LocalPort),
                    c.RemoteAddress == "*" ? "*" : FormatEndpoint(c.RemoteAddress, c.RemotePort),
                    c.State);
            }
            _dgvConnections.ResumeLayout();

            if (firstRow >= 0 && firstRow < _dgvConnections.Rows.Count)
                _dgvConnections.FirstDisplayedScrollingRowIndex = firstRow;

            _lblTotalConnections.Text = $"Tong so ket noi: {filtered.Count} / {_cachedConnections.Count}";
        }

        // IPv6 duoc dat trong ngoac vuong theo quy uoc: [::1]:443
        private static string FormatEndpoint(string address, int port)
        {
            return address.Contains(':') ? $"[{address}]:{port}" : $"{address}:{port}";
        }

        #endregion

        #region Tab 4: Quet Port (Port Scanner)

        private void BtnStopScan_Click(object? sender, EventArgs e)
        {
            _scanCts?.Cancel();
        }

        private void BtnExportPortResults_Click(object? sender, EventArgs e)
        {
            CsvExporter.ExportWithDialog(_dgvPortResults, "port_scan_results.csv");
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
            int timeoutMs = (int)_numTimeout.Value;
            if (start > end)
            {
                MessageBox.Show("Port bat dau phai nho hon hoac bang Port ket thuc.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IPAddress ip;
            try
            {
                ip = await PortScanner.ResolveAsync(host);
            }
            catch (SocketException ex)
            {
                _lblScanStatus.Text = $"Khong phan giai duoc '{host}': {ex.Message}";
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

            int scanned = 0, open = 0, closed = 0, filtered = 0;
            string Summary() => $"{ip} - Quet: {scanned}/{total} | Mo: {open} | Dong: {closed} | Bi loc: {filtered}";

            // Ham nay chay tren cac Thread quet (khong phai UI thread)
            void OnResult(PortScanItem result)
            {
                int current = Interlocked.Increment(ref scanned);
                switch (result.Status)
                {
                    case PortStatus.Open: Interlocked.Increment(ref open); break;
                    case PortStatus.Closed: Interlocked.Increment(ref closed); break;
                    default: Interlocked.Increment(ref filtered); break;
                }

                bool updateProgress = current % 10 == 0 || current == total;
                if (result.Status != PortStatus.Open && !updateProgress) return;
                if (IsDisposed || !IsHandleCreated) return;

                BeginInvoke(() =>
                {
                    if (result.Status == PortStatus.Open)
                        _dgvPortResults.Rows.Add(result.Port, result.Service, result.Status.ToString(), $"{result.LatencyMs} ms");
                    if (updateProgress)
                    {
                        _pbScanProgress.Value = Math.Min(current, total);
                        _lblScanStatus.Text = Summary();
                    }
                });
            }

            try
            {
                await Task.Run(() => PortScanner.Scan(ip, start, end, timeoutMs, ScanThreadCount, OnResult, ct), ct);
                _lblScanStatus.Text = "Hoan tat! " + Summary();
            }
            catch (OperationCanceledException)
            {
                _lblScanStatus.Text = "Da dung quet. " + Summary();
            }
            finally
            {
                _btnStartScan.Enabled = true;
                _btnStopScan.Enabled = false;
                _scanCts.Dispose();
                _scanCts = null;
            }
        }

        #endregion
    }
}

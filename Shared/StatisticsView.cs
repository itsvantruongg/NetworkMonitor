using ScottPlot.WinForms;

namespace NetworkMonitor;

public sealed partial class StatisticsView : UserControl
{
    public StatisticsView()
    {
        InitializeComponent();
    }

    internal void Display(StatisticsService? statistics, int? connections, string? gateway, bool remote,
        string? message = null)
    {
        var readings = statistics?.Bandwidth ?? Array.Empty<BandwidthReading>();
        var pings = statistics?.Pings ?? Array.Empty<long>();
        var rows = new List<object[]>();
        if (statistics != null && readings.Count > 0)
        {
            var s = statistics.GetSummary();
            var last = readings[^1];
            rows.Add(["Thời gian trong biểu đồ", s.Duration.ToString(@"hh\:mm\:ss")]);
            rows.Add(["Số mẫu băng thông", readings.Count]);
            rows.Add(["Tải xuống hiện tại", FormatHelper.FormatSpeed(last.DownloadBps)]);
            rows.Add(["Tải xuống trung bình", FormatHelper.FormatSpeed(s.DownloadAvg)]);
            rows.Add(["Tải xuống cao nhất", FormatHelper.FormatSpeed(s.DownloadMax)]);
            rows.Add(["Tổng tải xuống từ khi đo", FormatHelper.FormatSize(last.TotalDownloadedBytes)]);
            rows.Add(["Tải lên hiện tại", FormatHelper.FormatSpeed(last.UploadBps)]);
            rows.Add(["Tải lên trung bình", FormatHelper.FormatSpeed(s.UploadAvg)]);
            rows.Add(["Tải lên cao nhất", FormatHelper.FormatSpeed(s.UploadMax)]);
            rows.Add(["Tổng tải lên từ khi đo", FormatHelper.FormatSize(last.TotalUploadedBytes)]);
            rows.Add(["Ping gần nhất", pings.Count == 0 ? "—" : pings[^1] < 0 ? "Hết thời gian" : $"{pings[^1]} ms"]);
            rows.Add(["Ping đã gửi / nhận", $"{s.PingSent} / {s.PingReceived}"]);
            rows.Add(["Mất gói", s.PingSent == 0 ? "—" : $"{s.PacketLossPercent:F1}%"]);
            rows.Add(["Ping thấp nhất / TB / cao nhất", s.PingAvg == null ? "—" : $"{s.PingMin} / {s.PingAvg:F1} / {s.PingMax} ms"]);
            rows.Add(["Dao động (jitter)", s.Jitter == null ? "—" : $"{s.Jitter:F1} ms"]);
        }
        if (message != null || readings.Count == 0) rows.Add(["Dữ liệu", message ?? "Chưa có mẫu đo"]);
        rows.Add([remote ? "TCP/UDP Client báo (tối đa 300)" : "TCP/UDP toàn máy", connections?.ToString() ?? "—"]);

        MonitorTable.Fill(_statsGrid, rows, row => row[0]);
        foreach (DataGridViewRow row in _statsGrid.Rows)
        {
            string title = row.Cells[0].Value?.ToString() ?? "";
            row.Cells[1].Style.ForeColor = title.Contains("tải xuống", StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb(0, 102, 184)
                : title.Contains("tải lên", StringComparison.OrdinalIgnoreCase) ? Color.FromArgb(16, 124, 65) : Color.Empty;
        }

        _pingGroup.Text = pings.Count == 0 ? "Ping" : $"Ping tới {(gateway is null or "" or "N/A" ? "8.8.8.8" : gateway)}";
        DrawBandwidth(_statsBandwidthPlot, readings);
        var ping = _statsPingPlot.Plot;
        ping.Clear();
        var good = pings.Where(p => p >= 0).Select(p => (double)p).ToArray();
        if (good.Length > 0)
        {
            var series = ping.Add.Signal(good);
            series.Color = ScottPlot.Colors.Gray;
            ping.Axes.SetLimits(0, Math.Max(1, good.Length - 1), 0, Math.Max(1, good.Max() * 1.1));
        }
        ping.YLabel("ms");
        ping.XLabel("Lần ping thành công");
        _statsPingPlot.Refresh();
    }

    internal static void DrawBandwidth(FormsPlot chart, IEnumerable<BandwidthReading> samples)
    {
        var values = samples.ToArray();
        var plot = chart.Plot;
        plot.Clear();
        if (values.Length > 0)
        {
            var down = plot.Add.Signal(values.Select(x => x.DownloadBps / 1024).ToArray());
            down.LegendText = "Tải xuống";
            down.Color = ScottPlot.Color.FromHex("#0066B8");
            var up = plot.Add.Signal(values.Select(x => x.UploadBps / 1024).ToArray());
            up.LegendText = "Tải lên";
            up.Color = ScottPlot.Color.FromHex("#107C41");
            plot.ShowLegend(ScottPlot.Alignment.UpperRight);
            double peak = values.Max(x => Math.Max(x.DownloadBps, x.UploadBps)) / 1024;
            plot.Axes.SetLimits(0, Math.Max(1, values.Length - 1), 0, Math.Max(0.1, peak * 1.15));
        }
        plot.XLabel("Mẫu đo");
        plot.YLabel("KB/s");
        chart.Refresh();
    }
}

namespace NetworkMonitor;

internal static class BandwidthChart
{
    internal const int WindowSize = 60;

    // Cùng quy ước ở hai đầu. Chỉ vẽ mẫu đã nhận, không chèn số 0 vào phần còn trống.
    internal static void Draw(ScottPlot.WinForms.FormsPlot view, IReadOnlyList<BandwidthReading> samples)
    {
        var plot = view.Plot;
        plot.Clear();
        int count = Math.Min(WindowSize, samples.Count);
        var down = new double[count];
        var up = new double[count];
        for (int i = 0; i < count; i++)
        {
            var sample = samples[samples.Count - count + i];
            down[i] = sample.DownloadBps / 1024d;
            up[i] = sample.UploadBps / 1024d;
        }
        double top = 1;
        if (count > 0)
        {
            void Line(double[] values, string label, string color)
            {
                var line = plot.Add.Signal(values);
                line.LegendText = label;
                line.Color = ScottPlot.Color.FromHex(color);
                line.MarkerSize = count < 10 ? 5 : 0;
                line.LineWidth = 2;
            }
            Line(down, "Tải xuống (KB/s)", "#0078D7");
            Line(up, "Tải lên (KB/s)", "#107C41");
            top = Math.Max(1, Math.Max(down.Max(), up.Max()) * 1.2);
        }
        plot.ShowLegend(ScottPlot.Alignment.UpperRight);
        plot.XLabel("Mẫu đo");
        plot.YLabel("KB/s");
        plot.Axes.SetLimits(0, Math.Max(1, count - 1), 0, top);
        view.Refresh();
    }
}

using System.Text;

namespace NetworkMonitor;

public static class CsvExporter
{
    internal static string FilePart(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return new string(name.Take(70).Select(c => invalid.Contains(c) ? '_' : c).ToArray());
    }

    private static string Quote(string value)
    {
        value ??= "";
        // Tên máy và tiến trình có thể đến từ một Client. Giữ giá trị ở dạng văn bản khi mở trong Excel.
        string trimmed = value.TrimStart();
        if (trimmed.Length > 0 && trimmed[0] is '=' or '+' or '-' or '@') value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    internal static string Line(params string[] values) => string.Join(",", values.Select(Quote));

    private static string Capture(DataGridView grid)
    {
        var columns = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
        var data = new StringBuilder();
        data.AppendLine(Line(columns.Select(c => c.HeaderText).ToArray()));
        foreach (DataGridViewRow row in grid.Rows)
            if (row.Visible && !row.IsNewRow)
                data.AppendLine(Line(columns.Select(c => row.Cells[c.Index].Value?.ToString() ?? "").ToArray()));
        return data.ToString();
    }

    public static void ExportToCsv(DataGridView grid, string path) => File.WriteAllText(path, Capture(grid), Encoding.UTF8);

    public static void ExportWithDialog(DataGridView grid, string defaultFileName)
    {
        // Chụp dữ liệu trước khi mở hộp lưu, tránh xuất nhầm Client nếu danh sách tự cập nhật.
        string data = Capture(grid);
        using var dialog = new SaveFileDialog { Filter = "CSV UTF-8 (*.csv)|*.csv", FileName = defaultFileName };
        if (dialog.ShowDialog(grid.FindForm()) != DialogResult.OK) return;
        try { File.WriteAllText(dialog.FileName, data, Encoding.UTF8); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(ex.Message, "Không thể xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

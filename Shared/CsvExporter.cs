using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NetworkMonitor
{
    // Xuat noi dung DataGridView ra file CSV (dung chung cho cac tab).
    public static class CsvExporter
    {
        public static void ExportToCsv(DataGridView dgv, string filePath)
        {
            var sb = new StringBuilder();
            var visibleCols = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();

            sb.AppendLine(string.Join(",", visibleCols.Select(c => Quote(c.HeaderText))));

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                sb.AppendLine(string.Join(",", visibleCols.Select(c => Quote(row.Cells[c.Index].Value?.ToString() ?? ""))));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        // Mo hop thoai luu file roi xuat; bao ket qua bang MessageBox.
        public static void ExportWithDialog(DataGridView dgv, string defaultFileName)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = defaultFileName
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                ExportToCsv(dgv, sfd.FileName);
                MessageBox.Show("Xuat file CSV thanh cong!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi khi xuat file: {ex.Message}", "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Quote(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}

using System.ComponentModel;

namespace NetworkMonitor;

internal static class MonitorTable
{
    // Cập nhật các ô đã thay đổi, giữ lựa chọn và thanh cuộn khi có mẫu mới.
    public static void Fill(DataGridView grid, IEnumerable<object[]> source, Func<object[], object>? rowKey = null)
    {
        var rows = source.ToList();
        var sorted = grid.SortedColumn;
        var direction = grid.SortOrder;
        int scroll = grid.FirstDisplayedScrollingRowIndex;
        int selectedColumn = grid.CurrentCell?.ColumnIndex ?? 0;
        var key = grid.CurrentRow?.Tag;
        if (grid.Rows.Count > rows.Count + 20)
            grid.Rows.Clear();
        while (grid.Rows.Count > rows.Count)
            grid.Rows.RemoveAt(grid.Rows.Count - 1);

        DataGridViewRow? selected = null;
        for (int i = 0; i < rows.Count; i++)
        {
            var values = rows[i];
            if (i == grid.Rows.Count)
                grid.Rows.Add(values);
            var row = grid.Rows[i];
            for (int j = 0; j < values.Length; j++)
                if (!Equals(row.Cells[j].Value, values[j])) row.Cells[j].Value = values[j];
            row.Tag = rowKey == null ? (values[0], values[1]) : rowKey(values);
            if (Equals(row.Tag, key)) selected ??= row;
        }

        if (sorted != null && grid.RowCount > 0)
            grid.Sort(sorted, direction == SortOrder.Descending ? ListSortDirection.Descending : ListSortDirection.Ascending);
        if (selected != null && grid.CurrentRow != selected)
            grid.CurrentCell = selected.Cells[selectedColumn];
        if (scroll >= 0 && scroll < grid.RowCount && grid.FirstDisplayedScrollingRowIndex != scroll)
            grid.FirstDisplayedScrollingRowIndex = scroll;
    }
}

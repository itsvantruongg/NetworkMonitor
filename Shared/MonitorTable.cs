namespace NetworkMonitor;

internal sealed record MonitorRow(object Key, params object[] Cells);

// Client và Server giữ dữ liệu ngoài DataGridView để lọc mà không tạo lại hàng nghìn dòng.
internal sealed class MonitorTable
{
    private readonly DataGridView _grid;
    private readonly Dictionary<int, Func<MonitorRow, IComparable>> _sortKeys = new();
    private List<MonitorRow> _rows = new();
    private int _column = -1;
    private bool _descending;
    public bool Updating { get; private set; }
    public IReadOnlyList<MonitorRow> Rows => _rows;
    public object? SelectedKey => KeyAt(_grid.CurrentCellAddress.Y);

    public MonitorTable(DataGridView grid)
    {
        _grid = grid;
        grid.CellValueNeeded += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.RowIndex < _rows.Count && e.ColumnIndex >= 0)
                e.Value = _rows[e.RowIndex].Cells[e.ColumnIndex];
        };
        grid.ColumnHeaderMouseClick += (_, e) =>
        {
            if (e.Button != MouseButtons.Left || e.ColumnIndex < 0) return;
            var column = grid.Columns[e.ColumnIndex];
            if (column.SortMode != DataGridViewColumnSortMode.Programmatic) return;
            if (_column >= 0) grid.Columns[_column].HeaderCell.SortGlyphDirection = SortOrder.None;
            _descending = _column == e.ColumnIndex && !_descending;
            _column = e.ColumnIndex;
            column.HeaderCell.SortGlyphDirection = _descending ? SortOrder.Descending : SortOrder.Ascending;
            Show(_rows.ToList());
        };
    }

    public void SortBy(DataGridViewColumn column, Func<MonitorRow, IComparable> key) =>
        _sortKeys[column.Index] = key;

    private object? KeyAt(int index) => index < 0 || index >= _rows.Count ? null : _rows[index].Key;

    public void Show(List<MonitorRow> rows, object? preferred = null, bool selectFirst = false)
    {
        int top = _grid.FirstDisplayedScrollingRowIndex;
        object? first = KeyAt(top);
        object? selected = preferred ?? SelectedKey;
        int cell = Math.Max(0, _grid.CurrentCellAddress.X);
        if (_column >= 0)
        {
            var key = _sortKeys.GetValueOrDefault(_column) ?? (row => (IComparable)row.Cells[_column]);
            rows = (_descending ? rows.OrderByDescending(key) : rows.OrderBy(key)).ToList();
        }

        Updating = true;
        try
        {
            _rows = rows;
            if (_grid.RowCount != rows.Count) _grid.RowCount = rows.Count;
            int index = selected == null ? -1 : rows.FindIndex(r => Equals(r.Key, selected));
            if (index < 0 && selectFirst && rows.Count > 0) index = 0;
            if (index < 0)
            {
                _grid.CurrentCell = null;
                _grid.ClearSelection();
            }
            else if (_grid.CurrentCellAddress.Y != index)
                _grid.CurrentCell = _grid[cell, index];

            if (top >= 0 && rows.Count > 0 && _grid.Visible && _grid.DisplayedRowCount(false) > 0)
            {
                int target = top == 0 ? 0 : rows.FindIndex(r => Equals(r.Key, first));
                if (target < 0) target = Math.Min(top, rows.Count - 1);
                if (_grid.FirstDisplayedScrollingRowIndex != target) _grid.FirstDisplayedScrollingRowIndex = target;
            }
            _grid.Invalidate();
        }
        finally { Updating = false; }
    }
}

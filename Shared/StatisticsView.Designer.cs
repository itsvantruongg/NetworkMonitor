namespace NetworkMonitor;

partial class StatisticsView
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
        statsLayout = new TableLayoutPanel();
        summaryGroup = new GroupBox();
        statsGridKey = new DataGridViewTextBoxColumn();
        statsGridValue = new DataGridViewTextBoxColumn();
        _statsGrid = new DataGridView();
        chartsLayout = new TableLayoutPanel();
        bandwidthGroup = new GroupBox();
        _statsBandwidthPlot = new ScottPlot.WinForms.FormsPlot();
        _pingGroup = new GroupBox();
        _statsPingPlot = new ScottPlot.WinForms.FormsPlot();
        ((System.ComponentModel.ISupportInitialize)_statsGrid).BeginInit();
        statsLayout.SuspendLayout();
        summaryGroup.SuspendLayout();
        chartsLayout.SuspendLayout();
        bandwidthGroup.SuspendLayout();
        _pingGroup.SuspendLayout();
        SuspendLayout();
        // statsLayout
        statsLayout.Dock = DockStyle.Fill;
        statsLayout.Name = "statsLayout";
        statsLayout.TabIndex = 0;
        statsLayout.ColumnCount = 2;
        statsLayout.RowCount = 1;
        statsLayout.Margin = new Padding(0);
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41F));
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59F));
        statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statsLayout.Controls.Add(summaryGroup, 0, 0);
        statsLayout.Controls.Add(chartsLayout, 1, 0);
        // summaryGroup
        summaryGroup.Dock = DockStyle.Fill;
        summaryGroup.Name = "summaryGroup";
        summaryGroup.TabIndex = 0;
        summaryGroup.Text = "Thống kê lưu lượng";
        summaryGroup.Padding = new Padding(8, 4, 8, 7);
        summaryGroup.TabStop = false;
        summaryGroup.Controls.Add(_statsGrid);
        // statsGridKey
        statsGridKey.HeaderText = "Chỉ số";
        statsGridKey.Name = "statsGridKey";
        statsGridKey.ReadOnly = true;
        statsGridKey.FillWeight = 55F;
        statsGridKey.MinimumWidth = 150;
        statsGridKey.SortMode = DataGridViewColumnSortMode.NotSortable;
        // statsGridValue
        statsGridValue.HeaderText = "Giá trị";
        statsGridValue.Name = "statsGridValue";
        statsGridValue.ReadOnly = true;
        statsGridValue.FillWeight = 45F;
        statsGridValue.MinimumWidth = 120;
        statsGridValue.SortMode = DataGridViewColumnSortMode.NotSortable;
        // _statsGrid
        _statsGrid.Dock = DockStyle.Fill;
        _statsGrid.Name = "_statsGrid";
        _statsGrid.TabIndex = 0;
        _statsGrid.AllowUserToAddRows = false;
        _statsGrid.AllowUserToDeleteRows = false;
        _statsGrid.AllowUserToResizeRows = false;
        _statsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _statsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _statsGrid.Columns.AddRange(new DataGridViewColumn[] { statsGridKey, statsGridValue });
        _statsGrid.MultiSelect = false;
        _statsGrid.ReadOnly = true;
        _statsGrid.RowHeadersVisible = false;
        _statsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // chartsLayout
        chartsLayout.Dock = DockStyle.Fill;
        chartsLayout.Name = "chartsLayout";
        chartsLayout.TabIndex = 1;
        chartsLayout.ColumnCount = 1;
        chartsLayout.RowCount = 2;
        chartsLayout.Margin = new Padding(0);
        chartsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chartsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        chartsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        chartsLayout.Controls.Add(bandwidthGroup, 0, 0);
        chartsLayout.Controls.Add(_pingGroup, 0, 1);
        // bandwidthGroup
        bandwidthGroup.Dock = DockStyle.Fill;
        bandwidthGroup.Name = "bandwidthGroup";
        bandwidthGroup.TabIndex = 0;
        bandwidthGroup.Text = "Băng thông";
        bandwidthGroup.Padding = new Padding(8, 4, 8, 7);
        bandwidthGroup.TabStop = false;
        bandwidthGroup.Controls.Add(_statsBandwidthPlot);
        // _statsBandwidthPlot
        _statsBandwidthPlot.Dock = DockStyle.Fill;
        _statsBandwidthPlot.Name = "_statsBandwidthPlot";
        _statsBandwidthPlot.TabIndex = 0;
        // _pingGroup
        _pingGroup.Dock = DockStyle.Fill;
        _pingGroup.Name = "_pingGroup";
        _pingGroup.TabIndex = 1;
        _pingGroup.Text = "Ping";
        _pingGroup.Padding = new Padding(8, 4, 8, 7);
        _pingGroup.TabStop = false;
        _pingGroup.Controls.Add(_statsPingPlot);
        // _statsPingPlot
        _statsPingPlot.Dock = DockStyle.Fill;
        _statsPingPlot.Name = "_statsPingPlot";
        _statsPingPlot.TabIndex = 0;
        // StatisticsView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Size = new Size(1080, 592);
        Name = "StatisticsView";
        Controls.Add(statsLayout);
        ((System.ComponentModel.ISupportInitialize)_statsGrid).EndInit();
        _pingGroup.ResumeLayout(false);
        bandwidthGroup.ResumeLayout(false);
        chartsLayout.ResumeLayout(false);
        summaryGroup.ResumeLayout(false);
        statsLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel statsLayout;
    private GroupBox summaryGroup;
    private DataGridViewTextBoxColumn statsGridKey;
    private DataGridViewTextBoxColumn statsGridValue;
    private DataGridView _statsGrid;
    private TableLayoutPanel chartsLayout;
    private GroupBox bandwidthGroup;
    private ScottPlot.WinForms.FormsPlot _statsBandwidthPlot;
    private GroupBox _pingGroup;
    private ScottPlot.WinForms.FormsPlot _statsPingPlot;
}

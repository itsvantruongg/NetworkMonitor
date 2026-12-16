using NetworkMonitor.Client.Services;
using NetworkMonitor.Shared;
using System.Drawing.Drawing2D;

namespace NetworkMonitor.Client;

public sealed class AgentSessionForm : Form
{
    private static readonly Color Background = Color.FromArgb(12, 19, 32);
    private static readonly Color Surface = Color.FromArgb(20, 32, 51);
    private static readonly Color Accent = Color.FromArgb(73, 225, 178);
    private static readonly Color Muted = Color.FromArgb(135, 157, 181);

    private AgentConnection? _connection;
    private readonly ClientConnectionSettings _settings;
    private readonly string _deviceId;
    private readonly string _username;
    private readonly string _password;
    private readonly AgentMetricsCollector _collector = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 2000 };
    private readonly Label _connectionStatus = new()
    {
        Text = "● CONNECTED",
        ForeColor = Color.FromArgb(58, 211, 161),
        AutoSize = true,
        Font = new Font("Segoe UI", 8, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleCenter
    };
    private readonly Label _ip = ValueLabel();
    private readonly Label _gateway = ValueLabel();
    private readonly Label _machine = ValueLabel();
    private readonly Label _deviceIdValue = ValueLabel();
    private readonly Label _download = MetricValue();
    private readonly Label _upload = MetricValue();
    private readonly Label _cpu = MetricValue();
    private readonly Label _memory = MetricValue();
    private readonly Label _ping = ValueLabel();
    private readonly Label _traffic = ValueLabel();
    private readonly DataGridView _ports = new();
    private readonly BandwidthChartPanel _chart = new();
    private readonly List<double> _downHistory = new();
    private readonly List<double> _upHistory = new();
    private bool _sampling;
    private CancellationTokenSource _cts = new();
    private readonly NotifyIcon _trayIcon = new() { Text = "Network Monitor Agent", Icon = SystemIcons.Application, Visible = true };

    public AgentSessionForm(AgentConnection connection, ClientConnectionSettings settings, string deviceId, string username, string password)
    {
        _connection = connection;
        _settings = settings;
        _deviceId = deviceId;
        _username = username;
        _password = password;
        Text = "Network Monitor Agent";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        var workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
        MinimumSize = new Size(Math.Min(900, Math.Max(820, workArea.Width - 40)), Math.Min(560, Math.Max(500, workArea.Height - 60)));
        Size = new Size(Math.Min(1180, workArea.Width - 40), Math.Min(740, workArea.Height - 60));
        BackColor = Background;
        Font = new Font("Segoe UI", 9.5f);
        BuildUi();

        _timer.Tick += async (_, _) => await SampleAsync();
        Shown += async (_, _) => { await SampleAsync(); _timer.Start(); };
        Resize += (_, _) =>
        {
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();
                _trayIcon.ShowBalloonTip(1200, "Network Monitor Agent", "Agent is still monitoring this device in the background.", ToolTipIcon.Info);
            }
        };
        _trayIcon.DoubleClick += (_, _) => RestoreFromTray();
        var trayMenu = new ContextMenuStrip();
        trayMenu.Items.Add("Open dashboard", null, (_, _) => RestoreFromTray());
        trayMenu.Items.Add("Exit Agent", null, (_, _) => Close());
        _trayIcon.ContextMenuStrip = trayMenu;
        FormClosing += (_, _) => Cleanup();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Background
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var header = BuildHeader();
        root.Controls.Add(header, 0, 0);

        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(20, 14, 20, 14),
            BackColor = Background,
            Margin = Padding.Empty
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        root.Controls.Add(body, 0, 1);

        var pageHeading = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(2, 0, 2, 3),
            BackColor = Background
        };
        pageHeading.RowStyles.Add(new RowStyle(SizeType.Absolute, 31));
        pageHeading.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        pageHeading.Controls.Add(new Label
        {
            Text = "Tổng quan thiết bị",
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        pageHeading.Controls.Add(new Label
        {
            Text = "Dữ liệu được thu thập trên máy này và đồng bộ về Server theo chu kỳ 2 giây.",
            Dock = DockStyle.Fill,
            ForeColor = Muted,
            Font = new Font("Segoe UI", 8.5f),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 1);
        body.Controls.Add(pageHeading, 0, 0);

        body.Controls.Add(BuildMetricCards(), 0, 1);
        body.Controls.Add(BuildNetworkInfo(), 0, 2);
        body.Controls.Add(BuildMainPanels(), 0, 3);

        var footer = new Label
        {
            Text = $"Signed in as {_username}   •   Security and administration tools are available only on the Server.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(105, 130, 157),
            Font = new Font("Segoe UI", 8.2f),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        body.Controls.Add(footer, 0, 4);

        _deviceIdValue.Text = _deviceId.Length > 10 ? _deviceId[..10] + "…" : _deviceId;
        _traffic.Font = new Font("Segoe UI", 8, FontStyle.Bold);
        _machine.Text = Environment.MachineName;
    }

    private Panel BuildHeader()
    {
        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(20, 34, 55),
            Padding = new Padding(20, 9, 20, 9),
            Margin = Padding.Empty
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = header.BackColor,
            Margin = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23));
        layout.Controls.Add(new Label
        {
            Text = "◉  NETWORK MONITOR",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 0);
        layout.Controls.Add(new Label
        {
            Text = "AGENT CLIENT  /  LOCAL DEVICE",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            ForeColor = Color.FromArgb(123, 150, 179),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 1, 0);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = header.BackColor,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right
        };
        var logout = new Button
        {
            Text = "ĐĂNG XUẤT",
            Size = new Size(104, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(38, 54, 75),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(8, 9, 0, 0)
        };
        logout.Click += (_, _) => Close();
        actions.Controls.Add(logout);
        _connectionStatus.Margin = new Padding(8, 15, 4, 0);
        actions.Controls.Add(_connectionStatus);
        layout.Controls.Add(actions, 2, 0);
        header.Controls.Add(layout);
        return header;
    }

    private Control BuildMetricCards()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Background,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        for (int i = 0; i < 4; i++) layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(CreateMetricCard("DOWNLOAD", _download, "↓  Nhận dữ liệu"), 0, 0);
        layout.Controls.Add(CreateMetricCard("UPLOAD", _upload, "↑  Gửi dữ liệu"), 1, 0);
        layout.Controls.Add(CreateMetricCard("CPU USAGE", _cpu, "Processor / Total"), 2, 0);
        layout.Controls.Add(CreateMetricCard("MEMORY", _memory, "Physical memory load"), 3, 0);
        return layout;
    }

    private Control BuildNetworkInfo()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2,
            Padding = new Padding(12, 8, 12, 7),
            BackColor = Surface,
            Margin = new Padding(0, 4, 0, 4)
        };
        for (int i = 0; i < 3; i++) layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
        for (int i = 0; i < 2; i++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        layout.Controls.Add(CreateInfoItem("LOCAL IP", _ip), 0, 0);
        layout.Controls.Add(CreateInfoItem("DEFAULT GATEWAY", _gateway), 1, 0);
        layout.Controls.Add(CreateInfoItem("MACHINE", _machine), 2, 0);
        layout.Controls.Add(CreateInfoItem("DEVICE ID", _deviceIdValue), 0, 1);
        layout.Controls.Add(CreateInfoItem("GATEWAY PING", _ping), 1, 1);
        layout.Controls.Add(CreateInfoItem("SESSION TRAFFIC", _traffic), 2, 1);
        return layout;
    }

    private Control BuildMainPanels()
    {
        var split = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Background,
            Margin = new Padding(0, 5, 0, 0)
        };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41));
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var chartCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Surface,
            Padding = new Padding(14),
            Margin = new Padding(0, 0, 8, 0)
        };
        var chartLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Surface,
            Margin = Padding.Empty
        };
        chartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        chartLayout.Controls.Add(new Label
        {
            Text = "BĂNG THÔNG THEO THỜI GIAN",
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 0);
        chartLayout.Controls.Add(new Label
        {
            Text = "● Download       ● Upload",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(149, 172, 198),
            Font = new Font("Segoe UI", 8),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);
        _chart.Dock = DockStyle.Fill;
        _chart.Margin = new Padding(0, 4, 0, 0);
        chartLayout.Controls.Add(_chart, 0, 2);
        chartCard.Controls.Add(chartLayout);
        split.Controls.Add(chartCard, 0, 0);

        var portsCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Surface,
            Padding = new Padding(12),
            Margin = new Padding(8, 0, 0, 0)
        };
        var portsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Surface,
            Margin = Padding.Empty
        };
        portsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        portsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
        portsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 23));
        portsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        portsLayout.Controls.Add(new Label
        {
            Text = "TCP / UDP CONNECTIONS",
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 0);
        portsLayout.Controls.Add(new Label
        {
            Text = "Kết nối và port cục bộ trên Client này.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(134, 158, 184),
            Font = new Font("Segoe UI", 8),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 1);
        SetupGrid(_ports);
        _ports.Dock = DockStyle.Fill;
        _ports.Margin = new Padding(0, 4, 0, 0);
        _ports.Columns.Add("Protocol", "PROTO");
        _ports.Columns.Add("Local", "LOCAL ENDPOINT");
        _ports.Columns.Add("Remote", "REMOTE ENDPOINT");
        _ports.Columns.Add("State", "STATE");
        _ports.Columns[0].FillWeight = 55;
        _ports.Columns[1].FillWeight = 120;
        _ports.Columns[2].FillWeight = 120;
        _ports.Columns[3].FillWeight = 70;
        portsLayout.Controls.Add(_ports, 0, 2);
        portsCard.Controls.Add(portsLayout);
        split.Controls.Add(portsCard, 1, 0);
        return split;
    }

    private static Label ValueLabel() => new()
    {
        AutoSize = false,
        Dock = DockStyle.Fill,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 9, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleLeft,
        AutoEllipsis = true
    };

    private static Label MetricValue() => new()
    {
        AutoSize = false,
        Dock = DockStyle.Fill,
        ForeColor = Accent,
        Font = new Font("Segoe UI", 17, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleLeft,
        AutoEllipsis = true
    };

    private static Control CreateMetricCard(string title, Label value, string hint)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Surface,
            Margin = new Padding(0, 0, 8, 0),
            Padding = new Padding(13, 8, 11, 8)
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Surface,
            Margin = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
        layout.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(140, 165, 193),
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 0);
        value.Margin = Padding.Empty;
        layout.Controls.Add(value, 0, 1);
        layout.Controls.Add(new Label
        {
            Text = hint,
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(104, 132, 160),
            Font = new Font("Segoe UI", 7.8f),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 2);
        card.Controls.Add(layout);
        return card;
    }

    private static Control CreateInfoItem(string caption, Label value)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(3, 0, 8, 0),
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 17));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(new Label
        {
            Text = caption,
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(119, 145, 174),
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 0);
        value.Margin = Padding.Empty;
        layout.Controls.Add(value, 0, 1);
        return layout;
    }

    private static void SetupGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 32;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 45, 68);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(175, 194, 216);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = Color.White;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 8);
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(39, 70, 91);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(23, 37, 57);
        grid.RowTemplate.Height = 27;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ScrollBars = ScrollBars.Both;
    }

    private async Task SampleAsync()
    {
        if (_sampling || IsDisposed) return;
        _sampling = true;
        try
        {
            var metrics = await _collector.ReadAsync();
            _download.Text = FormatSpeed(metrics.DownloadBps);
            _upload.Text = FormatSpeed(metrics.UploadBps);
            _cpu.Text = $"{metrics.CpuPercent:F0}%";
            _memory.Text = $"{metrics.MemoryPercent:F0}%";
            _ip.Text = metrics.IpAddress;
            _gateway.Text = metrics.Gateway;
            _ping.Text = metrics.PingMs >= 0 ? $"{metrics.PingMs:F0} ms" : "Timeout";
            _traffic.Text = $"↓ {FormatSize(metrics.TotalReceivedBytes)}  ↑ {FormatSize(metrics.TotalSentBytes)}";
            _downHistory.Add(metrics.DownloadBps / 1024.0);
            _upHistory.Add(metrics.UploadBps / 1024.0);
            if (_downHistory.Count > 60)
            {
                _downHistory.RemoveAt(0);
                _upHistory.RemoveAt(0);
            }
            _chart.SetData(_downHistory, _upHistory);

            _ports.Rows.Clear();
            foreach (var connection in metrics.Connections)
                _ports.Rows.Add(connection.Protocol, $"{connection.LocalAddress}:{connection.LocalPort}",
                    connection.RemotePort > 0 ? $"{connection.RemoteAddress}:{connection.RemotePort}" : "-", connection.State);

            if (_connection == null)
            {
                _connectionStatus.Text = "● RECONNECTING";
                _connectionStatus.ForeColor = Color.Orange;
                _connection = await AgentConnection.AuthenticateAsync(_settings, "login", _username, _password, null, _deviceId, _settings.DeviceName, _cts.Token);
            }
            await _connection.SendMetricsAsync(_deviceId, metrics, _cts.Token);
            _connectionStatus.Text = "● CONNECTED";
            _connectionStatus.ForeColor = Color.FromArgb(58, 211, 161);
        }
        catch (Exception ex)
        {
            _connection?.Dispose();
            _connection = null;
            _connectionStatus.Text = "● OFFLINE";
            _connectionStatus.ForeColor = Color.FromArgb(255, 158, 110);
            _connectionStatus.Tag = ex.Message;
        }
        finally
        {
            _sampling = false;
        }
    }

    private static string FormatSize(long bytes) => bytes switch
    {
        >= 1024L * 1024 * 1024 => $"{bytes / 1024d / 1024 / 1024:F1} GB",
        >= 1024L * 1024 => $"{bytes / 1024d / 1024:F1} MB",
        >= 1024 => $"{bytes / 1024d:F1} KB",
        _ => $"{bytes} B"
    };

    private static string FormatSpeed(double bytesPerSecond) => bytesPerSecond switch
    {
        >= 1024 * 1024 => $"{bytesPerSecond / 1024 / 1024:F2} MB/s",
        >= 1024 => $"{bytesPerSecond / 1024:F1} KB/s",
        _ => $"{bytesPerSecond:F0} B/s"
    };

    private void RestoreFromTray()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void Cleanup()
    {
        _timer.Stop();
        _cts.Cancel();
        _connection?.Dispose();
        _collector.Dispose();
        _timer.Dispose();
        _cts.Dispose();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
    }
}

internal sealed class BandwidthChartPanel : Panel
{
    private List<double> _down = new();
    private List<double> _up = new();

    public BandwidthChartPanel()
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(16, 27, 44);
        MinimumSize = new Size(180, 120);
    }

    public void SetData(IEnumerable<double> down, IEnumerable<double> up)
    {
        _down = down.ToList();
        _up = up.ToList();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        int left = 42;
        int right = Math.Max(left + 20, Width - 12);
        int top = 14;
        int bottom = Math.Max(top + 20, Height - 28);
        using var gridPen = new Pen(Color.FromArgb(42, 61, 83), 1);
        using var labelBrush = new SolidBrush(Color.FromArgb(128, 151, 177));
        for (int i = 0; i <= 4; i++)
        {
            int y = top + (bottom - top) * i / 4;
            e.Graphics.DrawLine(gridPen, left, y, right, y);
            e.Graphics.DrawString((4 - i).ToString(), Font, labelBrush, 8, y - 8);
        }

        int count = Math.Max(_down.Count, _up.Count);
        if (count < 2)
        {
            e.Graphics.DrawString("Đang thu thập dữ liệu băng thông...", Font, labelBrush, left + 10, top + 25);
            return;
        }

        double max = Math.Max(100, Math.Max(_down.DefaultIfEmpty(0).Max(), _up.DefaultIfEmpty(0).Max()) * 1.15);
        DrawSeries(e.Graphics, _down, Color.FromArgb(57, 200, 169), left, right, top, bottom, max);
        DrawSeries(e.Graphics, _up, Color.FromArgb(90, 148, 243), left, right, top, bottom, max);
        e.Graphics.DrawString("60 mẫu gần nhất · KB/s", Font, labelBrush, left, bottom + 7);
    }

    private static void DrawSeries(Graphics graphics, List<double> values, Color color, int left, int right, int top, int bottom, double max)
    {
        if (values.Count < 2) return;
        var points = values.Select((value, index) => new PointF(
            left + (right - left) * index / Math.Max(1, values.Count - 1),
            bottom - (float)(Math.Max(0, value) / max) * (bottom - top))).ToArray();
        using var pen = new Pen(color, 2.3f);
        graphics.DrawLines(pen, points);
    }
}

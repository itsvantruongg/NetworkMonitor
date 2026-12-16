using NetworkMonitor.Client.Services;
using NetworkMonitor.Shared;

namespace NetworkMonitor.Client;

public sealed class LoginForm : Form
{
    private static readonly Color Background = Color.FromArgb(13, 20, 34);
    private static readonly Color Surface = Color.FromArgb(20, 34, 55);
    private static readonly Color SurfaceAlt = Color.FromArgb(25, 40, 61);
    private static readonly Color Accent = Color.FromArgb(55, 205, 163);
    private static readonly Color Muted = Color.FromArgb(145, 164, 186);

    private readonly TextBox _serverHost = new() { Text = "127.0.0.1" };
    private readonly NumericUpDown _serverPort = new() { Minimum = 1, Maximum = 65535, Value = 5055 };
    private readonly TextBox _loginUser = new();
    private readonly TextBox _loginPassword = new() { UseSystemPasswordChar = true };
    private readonly TextBox _registerUser = new();
    private readonly TextBox _registerEmail = new();
    private readonly TextBox _registerPassword = new() { UseSystemPasswordChar = true };
    private readonly Label _status = new()
    {
        ForeColor = Color.FromArgb(255, 169, 120),
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        AutoEllipsis = true
    };
    private readonly string _deviceId = AgentSettingsStore.GetDeviceId();
    private ClientConnectionSettings _settings;
    private bool _openingDashboard;

    public LoginForm()
    {
        _settings = AgentSettingsStore.Load();
        Text = "Network Monitor Agent | Sign in";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        var workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
        MinimumSize = new Size(Math.Min(840, Math.Max(720, workArea.Width - 40)), Math.Min(540, Math.Max(480, workArea.Height - 60)));
        Size = new Size(Math.Min(1040, workArea.Width - 40), Math.Min(700, workArea.Height - 60));
        BackColor = Background;
        Font = new Font("Segoe UI", 9.5f);
        BuildUi();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Background
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var hero = BuildHeroPanel();
        root.Controls.Add(hero, 0, 0);

        var scroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Background,
            Padding = new Padding(28, 24, 28, 20)
        };
        root.Controls.Add(scroll, 1, 0);

        // Important: keep this table at the full width of the scroll panel.
        // AutoSize=true caused WinForms to shrink it to the preferred width of
        // its children (about 200px), leaving a large empty area on the right.
        // Dock=Top + AutoSize=false makes it use the scroll panel's full display width.
        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 602,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Background,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 350));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        scroll.Controls.Add(content);

        var heading = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            BackColor = Background
        };
        heading.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        heading.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        heading.Controls.Add(new Label
        {
            Text = "Kết nối máy chủ",
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 19, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        heading.Controls.Add(new Label
        {
            Text = "Nhập địa chỉ Server do quản trị viên cung cấp.",
            Dock = DockStyle.Fill,
            ForeColor = Muted,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);
        content.Controls.Add(heading, 0, 0);

        var serverCard = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(14, 10, 14, 10),
            BackColor = Surface,
            Margin = new Padding(0, 4, 0, 8)
        };
        serverCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        serverCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        serverCard.Controls.Add(BuildField("SERVER IP / HOST", _serverHost), 0, 0);
        serverCard.Controls.Add(BuildField("TCP PORT", _serverPort), 1, 0);
        _serverHost.Text = _settings.ServerHost;
        _serverPort.Value = Math.Clamp(_settings.ServerPort, 1, 65535);
        content.Controls.Add(serverCard, 0, 1);

        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Padding = new Point(16, 7),
            Margin = new Padding(0, 2, 0, 6)
        };
        var loginTab = new TabPage("Đăng nhập") { BackColor = SurfaceAlt, Padding = new Padding(16), AutoScroll = false };
        var registerTab = new TabPage("Tạo tài khoản") { BackColor = SurfaceAlt, Padding = new Padding(16), AutoScroll = false };
        tabs.TabPages.Add(loginTab);
        tabs.TabPages.Add(registerTab);
        BuildLoginTab(loginTab);
        BuildRegisterTab(registerTab);
        content.Controls.Add(tabs, 0, 2);

        _status.Dock = DockStyle.Fill;
        _status.Margin = new Padding(2, 0, 2, 0);
        content.Controls.Add(_status, 0, 3);

        var footer = new Label
        {
            Text = "Mỗi máy trạm có một Device ID riêng. Không chia sẻ tài khoản đăng nhập.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(112, 136, 163),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 8.5f)
        };
        content.Controls.Add(footer, 0, 4);
    }

    private static Panel BuildHeroPanel()
    {
        var hero = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(20, 35, 58),
            Padding = new Padding(30, 34, 28, 24)
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = hero.BackColor,
            Margin = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        hero.Controls.Add(layout);

        layout.Controls.Add(new Label
        {
            Text = "◉",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Symbol", 43, FontStyle.Bold),
            ForeColor = Accent,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        layout.Controls.Add(new Label
        {
            Text = "NETWORK\nMONITOR",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 25, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);
        layout.Controls.Add(new Label
        {
            Text = "AGENT CLIENT",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Accent,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 2);
        layout.Controls.Add(new Label
        {
            Text = "Theo dõi tình trạng máy trạm và gửi telemetry về máy chủ giám sát.\n\nClient chỉ xem dữ liệu của thiết bị này. Các chức năng quản trị, log tập trung và cấu hình bảo mật được giới hạn ở ứng dụng Server.",
            Dock = DockStyle.Top,
            AutoSize = true,
            MaximumSize = new Size(330, 0),
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(190, 204, 222),
            TextAlign = ContentAlignment.TopLeft,
            Margin = new Padding(0, 12, 0, 0)
        }, 0, 3);
        layout.Controls.Add(new Label
        {
            Text = "SOCKET  •  THREAD  •  PERFORMANCE COUNTER",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            ForeColor = Color.FromArgb(131, 154, 179),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 4);
        return hero;
    }

    private void BuildLoginTab(TabPage page)
    {
        var layout = CreateTabLayout(page, 3);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        layout.Controls.Add(BuildField("TÊN ĐĂNG NHẬP", _loginUser), 0, 0);
        layout.Controls.Add(BuildField("MẬT KHẨU", _loginPassword), 0, 1);
        var loginButton = MakeButton("ĐĂNG NHẬP VÀO HỆ THỐNG", Accent);
        loginButton.Dock = DockStyle.Fill;
        loginButton.Margin = new Padding(0, 7, 0, 0);
        loginButton.Click += LoginClicked;
        layout.Controls.Add(loginButton, 0, 2);
    }

    private void BuildRegisterTab(TabPage page)
    {
        var layout = CreateTabLayout(page, 4);
        for (int i = 0; i < 3; i++) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        layout.Controls.Add(BuildField("TÊN ĐĂNG NHẬP", _registerUser), 0, 0);
        layout.Controls.Add(BuildField("EMAIL", _registerEmail), 0, 1);
        layout.Controls.Add(BuildField("MẬT KHẨU (TỐI THIỂU 8 KÝ TỰ)", _registerPassword), 0, 2);
        var registerButton = MakeButton("ĐĂNG KÝ VÀ KẾT NỐI", Accent);
        registerButton.Dock = DockStyle.Fill;
        registerButton.Margin = new Padding(0, 7, 0, 0);
        registerButton.Click += RegisterClicked;
        layout.Controls.Add(registerButton, 0, 3);
    }

    private static TableLayoutPanel CreateTabLayout(TabPage page, int rows)
    {
        var layout = new TableLayoutPanel
        {
            // Fill the TabPage so its percentage column receives the real
            // available width instead of the controls' preferred width.
            Dock = DockStyle.Fill,
            AutoSize = false,
            ColumnCount = 1,
            RowCount = rows,
            BackColor = page.BackColor,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.Controls.Add(layout);
        return layout;
    }

    private static Control BuildField(string label, Control input)
    {
        var wrapper = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 2, 10, 2),
            Padding = Padding.Empty
        };
        wrapper.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        wrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        wrapper.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(150, 173, 198),
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 0);
        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(0, 1, 0, 2);
        input.Font = new Font("Segoe UI", 10);
        input.BackColor = Color.FromArgb(10, 18, 31);
        input.ForeColor = Color.White;
        if (input is TextBox textBox) textBox.BorderStyle = BorderStyle.FixedSingle;
        if (input is NumericUpDown number)
        {
            number.BorderStyle = BorderStyle.FixedSingle;
            number.ForeColor = Color.White;
        }
        wrapper.Controls.Add(input, 0, 1);
        return wrapper;
    }

    private static Button MakeButton(string text, Color color) => new()
    {
        Text = text,
        FlatStyle = FlatStyle.Flat,
        BackColor = color,
        ForeColor = Color.FromArgb(8, 24, 28),
        Font = new Font("Segoe UI", 9, FontStyle.Bold),
        Cursor = Cursors.Hand,
        UseVisualStyleBackColor = false
    };

    private async void LoginClicked(object? sender, EventArgs e) => await AuthenticateAsync("login");
    private async void RegisterClicked(object? sender, EventArgs e) => await AuthenticateAsync("register");

    private async Task AuthenticateAsync(string mode)
    {
        if (_openingDashboard) return;
        string username = mode == "login" ? _loginUser.Text.Trim() : _registerUser.Text.Trim();
        string password = mode == "login" ? _loginPassword.Text : _registerPassword.Text;
        string? email = mode == "register" ? _registerEmail.Text.Trim() : null;
        _settings.ServerHost = _serverHost.Text.Trim();
        _settings.ServerPort = (int)_serverPort.Value;

        if (string.IsNullOrWhiteSpace(_settings.ServerHost) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            _status.Text = "Vui lòng nhập đầy đủ thông tin.";
            return;
        }
        if (mode == "register" && password.Length < 8)
        {
            _status.Text = "Mật khẩu đăng ký phải có ít nhất 8 ký tự.";
            return;
        }

        SetBusy(true, mode == "login" ? "Đang xác thực với Server..." : "Đang tạo tài khoản...");
        try
        {
            var connection = await AgentConnection.AuthenticateAsync(_settings, mode, username, password, email,
                _deviceId, _settings.DeviceName);
            AgentSettingsStore.Save(_settings);
            _openingDashboard = true;
            Hide();
            using (var dashboard = new AgentSessionForm(connection, _settings, _deviceId, username, password))
                dashboard.ShowDialog();
            Close();
        }
        catch (Exception ex)
        {
            SetBusy(false, ex.Message);
        }
    }

    private void SetBusy(bool busy, string message)
    {
        UseWaitCursor = busy;
        _status.Text = message;
    }
}

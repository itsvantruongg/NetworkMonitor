using System.Drawing;
using System.Net;

namespace NetworkMonitor;

/// <summary>Thông tin đăng nhập dành riêng cho ứng dụng Client.</summary>
public sealed record LoginInfo(string DisplayName, string ServerAddress);

/// <summary>Màn đăng nhập Client. Server không sử dụng và không hiển thị màn hình này.</summary>
public sealed class LoginDialog : Form
{
    private readonly TextBox _txtName = new();
    private readonly TextBox _txtServer = new();

    public LoginInfo? Result { get; private set; }

    public LoginDialog(string? defaultName = null, string? defaultServer = null)
    {
        Text = "Đăng nhập - Hệ thống Giám sát Mạng";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        ClientSize = new Size(440, 235);
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.White;

        BuildUi(defaultName, defaultServer);
    }

    private void BuildUi(string? defaultName, string? defaultServer)
    {
        var heading = new Label
        {
            Text = "HỆ THỐNG GIÁM SÁT MẠNG",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(28, 91, 143),
            AutoSize = true,
            Location = new Point(76, 18)
        };
        Controls.Add(heading);

        Controls.Add(new Label
        {
            Text = "Tên máy:",
            AutoSize = true,
            Location = new Point(30, 76),
            ForeColor = Color.FromArgb(55, 65, 81)
        });
        _txtName.Location = new Point(145, 72);
        _txtName.Size = new Size(260, 25);
        _txtName.Text = string.IsNullOrWhiteSpace(defaultName) ? Environment.MachineName : defaultName;
        Controls.Add(_txtName);

        Controls.Add(new Label
        {
            Text = "IP Server:",
            AutoSize = true,
            Location = new Point(30, 111),
            ForeColor = Color.FromArgb(55, 65, 81)
        });
        _txtServer.Location = new Point(145, 107);
        _txtServer.Size = new Size(260, 25);
        _txtServer.Text = string.IsNullOrWhiteSpace(defaultServer) ? "127.0.0.1" : defaultServer;
        Controls.Add(_txtServer);

        var note = new Label
        {
            Text = "Không cần mật khẩu hoặc mã kết nối.",
            AutoSize = true,
            ForeColor = Color.Gray,
            Location = new Point(30, 147)
        };
        Controls.Add(note);

        var login = new Button
        {
            Text = "Đăng nhập",
            Location = new Point(145, 180),
            Size = new Size(105, 32),
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        login.FlatAppearance.BorderSize = 0;
        login.Click += (_, _) => Submit();
        Controls.Add(login);

        var exit = new Button
        {
            Text = "Thoát",
            Location = new Point(260, 180),
            Size = new Size(90, 32),
            DialogResult = DialogResult.Cancel
        };
        Controls.Add(exit);

        AcceptButton = login;
        CancelButton = exit;
    }

    private void Submit()
    {
        string name = _txtName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Vui lòng nhập tên máy/tên hiển thị.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtName.Focus();
            return;
        }

        string serverAddress = _txtServer.Text.Trim();
        if (!IsValidHost(serverAddress))
        {
            MessageBox.Show("Vui lòng nhập IP hoặc tên máy chủ hợp lệ, ví dụ 192.168.1.10 hoặc localhost.",
                "IP Server không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtServer.Focus();
            return;
        }

        Result = new LoginInfo(name, serverAddress);
        DialogResult = DialogResult.OK;
        Close();
    }

    private static bool IsValidHost(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        if (IPAddress.TryParse(value, out _)) return true;
        return Uri.CheckHostName(value) is UriHostNameType.Dns or UriHostNameType.IPv4 or UriHostNameType.IPv6;
    }
}

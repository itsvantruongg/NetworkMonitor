using System.Net;

namespace NetworkMonitor;

public sealed partial class LoginDialog : Form
{
    public LoginInfo? Result { get; private set; }

    public LoginDialog()
    {
        InitializeComponent();
    }

    public LoginDialog(string defaultName, string defaultServer) : this()
    {
        _txtName.Text = string.IsNullOrWhiteSpace(defaultName) ? Environment.MachineName : defaultName;
        _txtServer.Text = string.IsNullOrWhiteSpace(defaultServer) ? "127.0.0.1" : defaultServer;
    }

    private void Connect_Click(object? sender, EventArgs e)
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

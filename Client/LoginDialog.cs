using System.Security.Cryptography.X509Certificates;

namespace NetworkMonitor;

public partial class LoginDialog : Form
{
    public LoginInfo? Result { get; private set; }

    public LoginDialog()
    {
        InitializeComponent();
        _login.Click += (_, _) => Submit();
        _copy.Click += (_, _) => CopyPin();
    }

    internal LoginDialog(LoginInfo? previous, X509Certificate2 identity) : this()
    {
        _txtName.Text = previous?.DisplayName ?? Environment.MachineName;
        _txtServer.Text = previous?.ServerAddress ?? "127.0.0.1";
        _port.Value = previous?.Port ?? NetworkProtocol.TcpPort;
        _serverPin.Text = previous?.ServerPin ?? "";
        _myPin.Text = DeviceCertificate.Pin(identity);
        ActiveControl = _txtName;
    }

    private void CopyPin()
    {
        try { Clipboard.SetText(_myPin.Text); _notice.Text = "Đã sao chép mã thiết bị. Gửi cho quản trị viên qua kênh tin cậy."; }
        catch (System.Runtime.InteropServices.ExternalException) { _myPin.SelectAll(); _myPin.Focus(); }
    }

    private void Submit()
    {
        string name = _txtName.Text.Trim();
        string server = _txtServer.Text.Trim();
        string pin = _serverPin.Text.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(name) || !SecureChannel.TextOk(name, 64))
        {
            _notice.Text = "Nhập tên hiển thị từ 1 đến 64 ký tự.";
            _txtName.Focus();
            return;
        }
        if (Uri.CheckHostName(server) is not (UriHostNameType.Dns or UriHostNameType.IPv4))
        {
            _notice.Text = "Nhập IPv4 hoặc tên máy chủ hợp lệ.";
            _txtServer.Focus();
            return;
        }
        if (!DeviceCertificate.IsPin(pin))
        {
            _notice.Text = "Nhập đủ 64 ký tự mã SHA-256 do quản trị viên cung cấp.";
            _serverPin.Focus();
            return;
        }
        Result = new(name, server, (int)_port.Value, pin);
        DialogResult = DialogResult.OK;
    }
}

public sealed record LoginInfo(string DisplayName, string ServerAddress, int Port, string ServerPin);

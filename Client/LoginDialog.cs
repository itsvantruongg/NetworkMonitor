using System.Security.Cryptography.X509Certificates;

namespace NetworkMonitor;

public partial class LoginDialog : Form
{
    private KnownServers? _known;
    private PairingInvite? _invite;
    private readonly X509Certificate2? _identity;
    private CancellationTokenSource? _pairing;
    private TaskCompletionSource<bool>? _confirm;
    private bool _leaving;
    public LoginInfo? Result { get; private set; }

    public LoginDialog()
    {
        InitializeComponent();
        Shown += (_, _) => ToggleDetails(false);
        _advanced.CheckedChanged += (_, _) => ToggleDetails(_advanced.Checked);
        _login.Click += async (_, _) => await SubmitAsync();
        _openInvite.Click += (_, _) =>
        {
            if (_invite != null) { ClearInvite(); return; }
            using var dialog = new OpenFileDialog { Filter = PairingInvite.Filter, RestoreDirectory = true,
                Title = "Chỉ mở lời mời do quản trị viên gửi riêng" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                using var file = File.OpenRead(dialog.FileName);
                LoadInvite(PairingInvite.Read(file));
            }
            catch (Exception) { _notice.Text = "Không đọc được lời mời. Kiểm tra tệp do quản trị viên gửi."; }
        };
        _pairAgain.Click += (_, _) =>
        {
            _serverPin.Clear();
            _guide.Text = "Mở ghép nối trên Server rồi đối chiếu mã mới. Mã đã lưu sẽ chỉ đổi nếu cả hai cùng duyệt.";
            _notice.Text = "Bật ghép nối tại Server, sau đó bấm Kết nối. Mã cũ chỉ đổi khi ghép thành công.";
        };
        FormClosing += (_, _) => { _leaving = true; _pairing?.Cancel(); };
        _copy.Click += (_, _) => CopyPin();
    }

    internal LoginDialog(LoginInfo? previous, X509Certificate2 identity, KnownServers? known = null) : this()
    {
        _identity = identity;
        try
        {
            _known = known ?? new KnownServers(Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData), "NetworkMonitor", "Client"));
        }
        catch (Exception) { _notice.Text = "Không đọc được máy chủ đã lưu. Hãy xác minh lại mã."; }
        _txtName.Text = Environment.MachineName;
        _txtServer.Text = previous?.ServerAddress ?? _known?.Last?.Host ?? "";
        _port.Value = previous?.Port ?? _known?.Last?.Port ?? NetworkProtocol.TcpPort;
        _serverPin.Text = previous?.ServerPin ?? _known?.Last?.Pin ?? "";
        void ShowKnown(object? sender, EventArgs e)
        {
            _serverPin.Text = _known?.Find(_txtServer.Text.Trim(), (int)_port.Value)?.Pin ?? "";
            _notice.Text = _serverPin.TextLength > 0 ? "Đang dùng chứng chỉ Server đã lưu." : "";
            UpdateGuide();
        }
        _txtServer.TextChanged += ShowKnown;
        _port.ValueChanged += ShowKnown;
        _myPin.Text = DeviceCertificate.Pin(identity);
        _serverPin.TextChanged += (_, _) => UpdateGuide();
        UpdateGuide();
        ActiveControl = _txtServer;
    }

    private int _detailHeight;

    internal void LoadInvite(PairingInvite invite)
    {
        if (_pairing != null || _invite != null) return;
        if (_known == null)
        {
            _notice.Text = "Không đọc được chứng chỉ đã lưu. Hãy xác minh bằng mã trên hai máy.";
            return;
        }
        if (_known.Find(invite.Host, invite.Port) is { } known && known.Pin != invite.Pin)
        {
            _notice.Text = "Server khác chứng chỉ đã lưu. Hãy kiểm tra với quản trị viên và ghép lại bằng mã.";
            return;
        }
        _txtServer.Text = invite.Host;
        _port.Value = invite.Port;
        _serverPin.Text = invite.Pin;
        _invite = invite;
        _advanced.Checked = false;
        _openInvite.Text = "Bỏ lời mời";
        _txtServer.ReadOnly = true;
        _authentication.Enabled = false;
        _notice.Text = "Chỉ kết nối nếu bạn tin tưởng người gửi và đúng địa chỉ máy chủ.";
        UpdateGuide();
    }

    private void ClearInvite()
    {
        _invite = null;
        _openInvite.Text = "Mở lời mời…";
        _txtServer.ReadOnly = false;
        _authentication.Enabled = true;
        _serverPin.Text = _known?.Find(_txtServer.Text.Trim(), (int)_port.Value)?.Pin ?? "";
        _notice.Text = "";
        UpdateGuide();
    }

    private void ToggleDetails(bool show)
    {
        if (_detailHeight == 0) _detailHeight = _authentication.Height - _copy.Top;
        _portLabel.Visible = _port.Visible = show;
        _myPin.Visible = _myPinLabel.Visible = _copy.Visible = _serverPin.Visible = _pinLabel.Visible = show;
        int height = ClientSize.Height;
        int target = _copy.Top + (show ? _detailHeight : 0);
        ClientSize = new Size(ClientSize.Width, height + target - _authentication.Height);
    }

    private void UpdateGuide()
    {
        // Lần đầu tên gợi ý có thể được lưu làm bí danh. Không ghi đè bí danh khi kết nối lại.
        bool paired = _serverPin.TextLength > 0 && _invite == null;
        _nameLabel.Text = paired ? "Tên máy" : "Tên gợi ý";
        _txtName.ReadOnly = paired;
        if (paired) _txtName.Text = Environment.MachineName;
        _pairAgain.Visible = paired;
        string port = _port.Value == NetworkProtocol.TcpPort ? "" : $"Cổng {_port.Value} • ";
        _guide.Text = _invite != null ? $"Lời mời dùng một lần • {_invite.Host}:{_invite.Port} • Bấm Kết nối để chia sẻ." :
            port + (_serverPin.TextLength == 0
                ? "Mở lời mời hoặc nhập IP rồi bấm Kết nối để so mã với Server."
                : "Bấm Kết nối để xác thực tự động. Ghép lại nếu quyền đã bị thu hồi.");
    }

    private void CopyPin()
    {
        try { Clipboard.SetText(_myPin.Text); _notice.Text = "Đã sao chép mã thiết bị. Gửi cho quản trị viên qua kênh tin cậy."; }
        catch (System.Runtime.InteropServices.ExternalException) { _myPin.SelectAll(); _myPin.Focus(); }
    }

    private async Task<bool> ConfirmAsync(string code, CancellationToken token)
    {
        _confirm = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _notice.Text = $"Mã xác minh    {code}    •    Chỉ xác nhận nếu Server hiện cùng mã.";
        AcceptButton = null;
        _login.Text = "Xác nhận";
        _login.Enabled = true;
        return await _confirm.Task.WaitAsync(token);
    }

    private async Task SubmitAsync()
    {
        if (_confirm != null)
        {
            _confirm.TrySetResult(true);
            _login.Enabled = false;
            _notice.Text = "Đã xác nhận. Đang chờ Server duyệt cùng mã…";
            return;
        }
        if (_pairing != null || _identity == null) return;
        string name = _txtName.Text.Trim();
        string server = _txtServer.Text.Trim();
        string pin = _serverPin.Text.Trim().ToUpperInvariant();
        if (name.Length == 0) name = Environment.MachineName;
        if (!SecureChannel.TextOk(name, 48))
        {
            _notice.Text = "Nhập tên gợi ý từ 1 đến 48 ký tự.";
            _txtName.Focus();
            return;
        }
        if (Uri.CheckHostName(server) is not (UriHostNameType.Dns or UriHostNameType.IPv4))
        {
            _notice.Text = "Nhập IPv4 hoặc tên máy chủ hợp lệ.";
            _txtServer.Focus();
            return;
        }
        if (pin.Length == 0 || _invite != null)
        {
            _openInvite.Enabled = _login.Enabled = _authentication.Enabled = _txtName.Enabled = _txtServer.Enabled = false;
            _notice.Text = _invite != null ? "Đang xác minh lời mời…" : "Đang gửi yêu cầu ghép nối…";
            using var pending = new CancellationTokenSource();
            _pairing = pending;
            try
            {
                pin = _invite != null
                    ? await ServerPairing.RedeemAsync(_invite, name, _identity, pending.Token)
                    : await ServerPairing.RequestAsync(server, (int)_port.Value, name, _identity, ConfirmAsync, pending.Token);
                if (_leaving) return;
                try { _known?.Remember(server, (int)_port.Value, pin); }
                catch (Exception) { MessageBox.Show(this, "Đã ghép nhưng chưa lưu được chứng chỉ cho lần sau."); }
            }
            catch (Exception)
            {
                if (!_leaving) _notice.Text = _invite != null
                    ? "Không thể xác minh. Kiểm tra mạng hoặc xin lời mời mới nếu đã dùng hay hết 2 phút."
                    : "Không ghép được. Kiểm tra IP, cổng và Mở ghép nối ở tab Bảo mật của Server.";
                return;
            }
            finally
            {
                _pairing = null;
                _confirm = null;
                if (!_leaving)
                {
                    AcceptButton = _login;
                    _login.Text = "Kết nối";
                    _openInvite.Enabled = _login.Enabled = _txtName.Enabled = _txtServer.Enabled = true;
                    _authentication.Enabled = _invite == null;
                }
            }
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

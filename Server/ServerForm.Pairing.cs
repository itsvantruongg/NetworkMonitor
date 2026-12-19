namespace NetworkMonitor;

public partial class ServerForm
{
    private PairingWindow.Request? _displayed;
    private bool _wasOpen;
    private bool _hadInvite;

    private void ConfigurePairing()
    {
        _invite.Enabled = false;
        _invite.Click += (_, _) => SaveInvite();
        _showPins.CheckedChanged += (_, _) => ShowManualPairing(_showPins.Checked);
        ShowManualPairing(false);
        _pairToggle.Enabled = false;
        _pairToggle.Click += (_, _) =>
        {
            if (_server.PairingWindow.IsOpen)
            {
                _server.PairingWindow.Close();
                _securityStatus.Text = "Đã đóng ghép nối.";
            }
            else OpenPairing();
            RefreshPairing();
        };
        _pairYes.Click += (_, _) => DecidePairing(true);
        _pairNo.Click += (_, _) => DecidePairing(false);
    }

    private void ShowManualPairing(bool show)
    {
        _invite.Visible = _pairToggle.Visible = _peerName.Visible = _peerLabel.Visible =
            _pairYes.Visible = _pairNo.Visible = _trustGrid_pin.Visible = show;
        _trustFilter.PlaceholderText = show ? "Tìm tên hoặc mã SHA-256" : "Tìm tên hoặc IP";
        _pinHeading.Visible = _serverPin.Visible = _copyPin.Visible =
            _peerPinLabel.Visible = _peerPin.Visible = _approve.Visible = show;
        int height = (show ? _approve.Bottom : _securityStatus.Bottom) + _pairing.Padding.Bottom + 5;
        int delta = height - _pairing.Height;
        _pairing.Height = height;
        _securityEndpoint.Top += delta;
        _securitySplit.SetBounds(_securitySplit.Left, _securitySplit.Top + delta,
            _securitySplit.Width, _securitySplit.Height - delta);
    }

    private void SaveInvite()
    {
        if (_activeEndpoint is not { } endpoint || _identity == null) return;
        using var dialog = new SaveFileDialog
        {
            Filter = PairingInvite.Filter, DefaultExt = "nminvite", RestoreDirectory = true,
            FileName = $"NetworkMonitor-{DateTime.Now:HHmmss}.nminvite",
            Title = "Lời mời dùng một lần trong 2 phút • Chỉ gửi riêng cho người nhận"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK || !_server.IsRunning || _closing ||
            _activeEndpoint != endpoint) return;
        var window = _server.PairingWindow;
        if (!string.Equals(Path.GetExtension(dialog.FileName), ".nminvite", StringComparison.OrdinalIgnoreCase))
        {
            _securityStatus.Text = "Lưu lời mời với đuôi .nminvite.";
            return;
        }
        try
        {
            var invite = window.Issue(endpoint.Ip, (int)_port.Value, DeviceCertificate.Pin(_identity));
            try { File.WriteAllText(dialog.FileName, invite.Encode()); }
            catch { window.Close(); throw; }
            _securityStatus.Text = System.Net.IPAddress.IsLoopback(endpoint.Ip)
                ? "Lời mời chỉ dùng trên máy này. Để thử hai máy, chọn IP LAN hoặc Radmin ở tab Client."
                : "Gửi tệp riêng cho Client. Người mở tệp và kết nối trước sẽ được duyệt tự động.";
            _server.Log("Đã tạo lời mời dùng một lần trong 2 phút.", AuditKind.Access);
        }
        catch (Exception ex) { _securityStatus.Text = $"Không tạo được lời mời. {ex.Message}"; }
        RefreshPairing();
    }

    private void OpenPairing()
    {
        if (!_server.IsRunning || _closing) return;
        try
        {
            _server.PairingWindow.Open();
            _securityStatus.Text = "Tạo lời mời hoặc nhập IP tại Client rồi đối chiếu mã trên hai máy.";
            _server.Log("Cho phép yêu cầu ghép nối trong 2 phút.", AuditKind.Access);
        }
        catch (InvalidOperationException ex) { _securityStatus.Text = ex.Message; }
    }

    private void DecidePairing(bool accept)
    {
        if (_displayed == null || !_server.PairingWindow.Decide(_displayed, accept, _peerName.Text)) return;
        _securityStatus.Text = accept ? $"Mã {_displayed.Code} • Đang chờ Client xác nhận." : "Đã từ chối.";
        _pairYes.Enabled = false;
        if (accept) _peerName.Clear();
        RefreshPairing();
    }

    private void RefreshPairing()
    {
        var window = _server.PairingWindow;
        var current = window.Current;
        bool invite = window.HasInvite;
        _showPins.Enabled = !window.IsOpen;
        _peerName.Enabled = !invite;
        _pairToggle.Enabled = _server.IsRunning && !_closing && !_switching;
        _invite.Enabled = _pairToggle.Enabled && current == null && !invite;
        _pairToggle.Text = invite ? $"Hủy lời mời ({window.SecondsLeft} s)" :
            window.IsOpen ? $"Đóng ghép nối ({window.SecondsLeft} s)" : "Mở ghép nối (2 phút)";
        if (_displayed != current)
        {
            if (current != null)
                _securityStatus.Text = $"Mã   {current.Code}    •    {current.Address}    •    {current.Name}";
            else if (_displayed != null && _trust?.Find(_displayed.Pin) != null)
                _securityStatus.Text = "Đã ghép nối. Client có thể gửi số liệu qua phiên TLS.";
            else if (_displayed != null)
                _securityStatus.Text = "Yêu cầu đã kết thúc hoặc bị từ chối.";
            _displayed = current;
        }
        else if (_wasOpen && !window.IsOpen && _displayed == null)
            _securityStatus.Text = _hadInvite ? "Lời mời đã dùng hoặc hết hiệu lực. Xem danh sách bên dưới." : "Đã đóng ghép nối.";
        _hadInvite = invite;
        _wasOpen = window.IsOpen;
        _pairNo.Enabled = current != null && window.IsOpen;
        _pairYes.Enabled = _pairNo.Enabled && !current!.Accepted.Task.IsCompleted;
        _approve.Enabled = _trust != null && current == null && !invite;
        _peerPin.Enabled = current == null;
    }
}

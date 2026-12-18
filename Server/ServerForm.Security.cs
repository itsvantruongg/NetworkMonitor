using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;

namespace NetworkMonitor;

public partial class ServerForm
{
    private X509Certificate2? _identity;
    private TrustedClients? _trust;
    private bool _switching;
    private EndpointChoice? _activeEndpoint;
    private IPNetwork? _activeScope;
    private readonly List<AuditEntry> _entries = new();
    private bool _revoking;

    private sealed record EndpointChoice(string Id, string Name, IPAddress Ip, int Prefix)
    {
        public override string ToString() => $"{Name}  ·  {Ip}";
    }

    private static IEnumerable<EndpointChoice> Endpoints()
    {
        yield return new("loopback", "Chỉ máy này", IPAddress.Loopback, 32);
        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces()
                     .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback))
        foreach (var addr in nic.GetIPProperties().UnicastAddresses)
        {
            if (addr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && !IPAddress.IsLoopback(addr.Address))
                yield return new(nic.Id, nic.Name, addr.Address, addr.PrefixLength);
        }
    }

    private void ReloadEndpoints()
    {
        if (_server.HasListener) return;
        var previous = _bind.SelectedItem as EndpointChoice;
        string source = _allowed.Text;
        _bind.Items.Clear();
        try { foreach (var item in Endpoints()) _bind.Items.Add(item); }
        catch (Exception ex) { _server.Log($"Không thể đọc card mạng • {ex.Message}"); }
        if (previous != null && _bind.Items.Contains(previous))
        {
            _bind.SelectedItem = previous;
            _allowed.Text = source;
        }
        else if (_bind.Items.Count > 0) _bind.SelectedIndex = 0;
    }

    private void SelectSource()
    {
        if (_bind.SelectedItem is not EndpointChoice item) return;
        _allowed.Text = IPAddress.IsLoopback(item.Ip) ? "127.0.0.1" : "";
        _allowed.ReadOnly = IPAddress.IsLoopback(item.Ip);
        _allowed.PlaceholderText = $"IPv4 Client hoặc mạng /{item.Prefix}";
    }

    internal static IPNetwork ParseScope(IPAddress local, int prefix, string value)
    {
        if (!value.Contains('/')) value += "/32";
        if (!IPNetwork.TryParse(value, out var network) || network.PrefixLength < 8 ||
            network.BaseAddress.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            throw new ArgumentException("Nhập IPv4 của Client hoặc mạng CIDR hợp lệ, ví dụ 192.168.1.0/24.");
        var bytes = local.GetAddressBytes();
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] &= (byte)(255 << Math.Clamp(8 * (i + 1) - prefix, 0, 8));
        var subnet = new IPNetwork(new IPAddress(bytes), prefix);
        if (network.PrefixLength < prefix || !subnet.Contains(network.BaseAddress))
            throw new ArgumentException("Chỉ nhận nguồn thuộc mạng con của card được chọn.");
        return network;
    }

    private void LoadSecurity()
    {
        ReloadEndpoints();
        try
        {
            _trust = new TrustedClients(Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData), "NetworkMonitor", "Server"));
            _identity = DeviceCertificate.Load(true);
            _serverPin.Text = DeviceCertificate.Pin(_identity);
            ShowTrust();
            _server.Log($"Chứng chỉ máy chủ có hiệu lực đến {_identity.NotAfter:dd/MM/yyyy}");
        }
        catch (Exception ex)
        {
            _trust = null;
            _start.Enabled = _approve.Enabled = _revoke.Enabled = _copyPin.Enabled = false;
            _securityStatus.Text = $"Không thể bật nhận Client • {ex.Message}";
            _server.Log(_securityStatus.Text);
        }
    }

    private async Task ToggleServerAsync(bool endpointLost = false)
    {
        if (_switching || _identity == null || _trust == null) return;
        _switching = true;
        _start.Enabled = false;
        try
        {
            if (_server.HasListener)
            {
                if (!endpointLost && MessageBox.Show(this,
                    "Dừng Server và đóng tất cả phiên Client đang kết nối? Hotspot vẫn hoạt động độc lập.",
                    "Dừng Server", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                await _server.StopAsync();
                _activeScope = null;
                _activeEndpoint = null;
            }
            else
            {
                if (_bind.SelectedItem is not EndpointChoice item || !Endpoints().Contains(item))
                    throw new InvalidOperationException("Địa chỉ đã thay đổi. Hãy làm mới card mạng.");
                if (_trust.List().Length == 0)
                {
                    _tabs.SelectedTab = _securityTab;
                    _securityStatus.Text = "Phê duyệt ít nhất một mã Client trước khi bật tiếp nhận.";
                    _peerName.Focus();
                    return;
                }
                var scope = ParseScope(item.Ip, item.Prefix, _allowed.Text.Trim());
                if (!IPAddress.IsLoopback(item.Ip) &&
                    MessageBox.Show(this, $"Nhận Client đã duyệt trên {item} tại cổng {_port.Value} từ {scope}?\nChỉ đồng ý nếu đây là mạng tin cậy. Chỉ dùng ngoại lệ TCP giới hạn theo IP. Không cấp quyền Public cho toàn bộ ứng dụng.",
                        "Xác nhận phạm vi truy cập", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                _server.Start(item.Ip, (int)_port.Value, scope, _identity, _trust);
                _activeEndpoint = item;
                _activeScope = scope;
            }
        }
        catch (Exception ex)
        {
            _server.Log($"Không thể đổi trạng thái • {ex.Message}");
            MessageBox.Show(this, ex.Message, "Kết nối Client", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _switching = false;
            _start.Enabled = !_closing;
            _bind.Enabled = _port.Enabled = _allowed.Enabled = _reloadIps.Enabled = !_server.HasListener;
            _start.Text = _server.HasListener ? "Dừng Server" : "Khởi động Server";
            _lblServerStatus.Text = _server.IsRunning
                ? $"TLS • {_activeEndpoint?.Name} • {_activeEndpoint?.Ip}:{_port.Value} • Nguồn {_activeScope}" : "Server chưa chạy.";
            RefreshDashboard();
        }
    }

    private void CheckEndpoint()
    {
        if (_switching || _closing || _activeEndpoint == null) return;
        try
        {
            if (_server.IsRunning && Endpoints().Contains(_activeEndpoint)) return;
        }
        catch (NetworkInformationException) { }
        _server.Log("Dừng an toàn vì địa chỉ lắng nghe không còn khả dụng.");
        _ = ToggleServerAsync(endpointLost: true);
    }

    private void ShowTrust()
    {
        string expiry = _identity == null ? "—" : _identity.NotAfter.ToString("dd/MM/yyyy HH:mm");
        _securityEndpoint.Text = $"{_lblServerStatus.Text}    •    Hạn chứng chỉ Server  {expiry}";
        if (_trust == null) return;
        string term = _trustFilter.Text.Trim();
        var all = _trust.List();
        var rows = new List<MonitorRow>();
        foreach (var (pin, info) in all)
        {
            var online = _clients.FirstOrDefault(c => c.ClientId == pin);
            if (_trustMode.SelectedIndex == 1 && online == null || _trustMode.SelectedIndex == 2 && online != null) continue;
            if (!Matches(term, pin, info.Name, online?.IpAddress)) continue;
            rows.Add(new(pin, info.Name, online == null ? "Ngoại tuyến" : "Trực tuyến",
                info.ApprovedAt?.LocalDateTime.ToString("dd/MM/yyyy") ?? "Chưa rõ", pin));
        }
        _trusted.Show(rows);
        _trustCount.Text = $"{rows.Count}/{all.Length} thiết bị";
        UpdateRevokeButton();
    }

    private void UpdateRevokeButton() =>
        _revoke.Enabled = !_revoking && _trust != null && _trusted.SelectedKey is string;

    private void AuthorizeClient()
    {
        if (_trust == null) return;
        string pin = _peerPin.Text.Trim().ToUpperInvariant();
        string name = _peerName.Text.Trim();
        try
        {
            if (!DeviceCertificate.IsPin(pin) || pin == _serverPin.Text || name.Length == 0)
                throw new ArgumentException("Nhập tên và đúng mã SHA-256 của máy Client.");
            if (_trust.Find(pin) != null) throw new ArgumentException("Thiết bị này đã được duyệt.");
            if (MessageBox.Show(this, $"Đã đối chiếu trực tiếp mã của {name}?\n\n{pin}",
                "Phê duyệt thiết bị", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            _trust.Save(pin, name);
            _peerPin.Clear();
            _peerName.Clear();
            ShowTrust();
            _securityStatus.Text = _server.IsRunning ? $"Đã duyệt {name}."
                : $"Đã duyệt {name}. Khởi động Server tại tab Client để bắt đầu.";
            _server.Log($"Phê duyệt {name} • {pin[..12]}", AuditKind.Access);
        }
        catch (Exception ex) { _securityStatus.Text = ex.Message; }
    }

    private async Task RevokeClientAsync()
    {
        if (_trust == null || _trusted.SelectedKey is not string pin)
        {
            _securityStatus.Text = "Chọn một thiết bị trong danh sách để thu hồi.";
            return;
        }
        string? name = _trust.Find(pin);
        if (name == null || MessageBox.Show(this, $"Thu hồi quyền và đóng phiên của {name}?\n{pin}",
            "Thu hồi chứng chỉ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        _revoking = true;
        UpdateRevokeButton();
        try
        {
            await _server.RevokeAsync(_trust, pin);
            ShowTrust();
            _securityStatus.Text = $"Đã thu hồi quyền của {name}.";
            _server.Log($"Thu hồi {name} • {pin[..12]}", AuditKind.Access);
            RefreshDashboard();
        }
        catch (Exception ex) { _securityStatus.Text = ex.Message; }
        finally { _revoking = false; UpdateRevokeButton(); }
    }

    private void PumpAudit()
    {
        bool changed = false;
        for (int i = 0; i < 64 && _server.TryReadLog(out var entry); i++)
        {
            _entries.Insert(0, entry!);
            if (_entries.Count > 500) _entries.RemoveAt(500);
            changed = true;
        }
        if (changed) ShowAudit();
    }

    private void ShowAudit()
    {
        string term = _auditFilter.Text.Trim();
        var entries = _entries.Where(e => (_auditMode.SelectedIndex == 0 || (int)e.Kind == _auditMode.SelectedIndex)
            && Contains(e.ToString(), term)).ToArray();
        object? selected = _audit.SelectedItem;
        object? top = _audit.TopIndex > 0 ? _audit.Items[_audit.TopIndex] : null;
        _audit.BeginUpdate();
        try
        {
            _audit.Items.Clear();
            _audit.Items.AddRange(entries);
            if (selected != null) _audit.SelectedItem = selected;
            int index = top == null ? -1 : _audit.Items.IndexOf(top);
            if (index >= 0) _audit.TopIndex = index;
            _auditCount.Text = $"{entries.Length}/{_entries.Count} sự kiện";
        }
        finally { _audit.EndUpdate(); }
    }
}

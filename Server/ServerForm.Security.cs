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
    private string? _activeProfile;
    private readonly string _serverFolder = Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData), "NetworkMonitor", "Server");
    private string ListenerFile => Path.Combine(_serverFolder, "listener.dat");
    private readonly List<AuditEntry> _entries = new();
    private bool _revoking;

    private sealed record EndpointChoice(string Id, string Name, IPAddress Ip, int Prefix, bool Wireless = false)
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
                yield return new(nic.Id, nic.Name, addr.Address, addr.PrefixLength, nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211);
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
            throw new ArgumentException("Nhập IPv4 của Client hoặc mạng CIDR hợp lệ.");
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
            _trust = new TrustedClients(_serverFolder);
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

    private static string? NetworkProfile(EndpointChoice endpoint)
    {
        if (IPAddress.IsLoopback(endpoint.Ip)) return "loopback";
        try
        {
            if (Guid.TryParse(endpoint.Id, out var id))
            {
                var profiles = Windows.Networking.Connectivity.NetworkInformation.GetConnectionProfiles()
                    .Where(p => p.NetworkAdapter?.NetworkAdapterId == id &&
                        p.GetNetworkConnectivityLevel() != Windows.Networking.Connectivity.NetworkConnectivityLevel.None)
                    .Select(p => p.ProfileName).Where(n => !string.IsNullOrWhiteSpace(n)).Distinct().ToArray();
                if (profiles.Length == 1) return profiles[0];
            }
        }
        catch (Exception) { return null; }
        // Một số card LAN ảo không có hồ sơ WinRT. Với Wi-Fi phải nhận diện được mạng.
        return endpoint.Wireless ? null : "";
    }

    private void SaveStartupChoice()
    {
        try
        {
            if (!_autoStart.Checked)
            {
                if (File.Exists(ListenerFile)) File.Delete(ListenerFile);
                _server.Log("Đã tắt tự nhận Client khi mở ứng dụng.");
                return;
            }
            if (!_server.IsRunning || _activeEndpoint is not { } endpoint || _activeScope is not { } scope) return;
            if (_activeProfile == null) throw new InvalidOperationException("Chưa xác định được hồ sơ mạng.");
            new ListenerSettings(endpoint.Id, endpoint.Ip.ToString(), endpoint.Prefix, (int)_port.Value,
                scope.ToString(), _serverPin.Text, _activeProfile).Save(ListenerFile);
            _server.Log("Đã lưu phạm vi tự nhận Client khi mở Server.");
        }
        catch (Exception ex)
        {
            _autoStart.Checked = File.Exists(ListenerFile);
            MessageBox.Show(this, "Không cập nhật được cấu hình tự bật. " + ex.Message,
                "Tự bật khi mở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task RestoreListenerAsync()
    {
        try
        {
            var saved = ListenerSettings.Load(ListenerFile);
            if (saved == null)
            {
                _lblServerStatus.Text = "Chưa nhận Client. Chọn IP và khởi động Server ở tab Client để lưu cấu hình tự bật.";
                return;
            }
            var endpoint = _bind.Items.OfType<EndpointChoice>().FirstOrDefault(e =>
                e.Id == saved.AdapterId && e.Ip.ToString() == saved.Address && e.Prefix == saved.Prefix);
            if (endpoint == null || !saved.Matches(endpoint.Id, endpoint.Ip, endpoint.Prefix, _serverPin.Text, NetworkProfile(endpoint)))
                throw new InvalidOperationException("Card, mạng, IP hoặc chứng chỉ đã đổi. Chọn lại ở tab Client.");
            var scope = ParseScope(endpoint.Ip, endpoint.Prefix, saved.Source);
            _bind.SelectedItem = endpoint;
            _port.Value = saved.Port;
            _allowed.Text = scope.PrefixLength == 32 ? scope.BaseAddress.ToString() : scope.ToString();
            await ToggleServerAsync(restore: saved);
        }
        catch (Exception ex)
        {
            _lblServerStatus.Text = "Chưa tự nhận Client. " + ex.Message;
            _server.Log(_lblServerStatus.Text);
        }
    }

    private async Task ToggleServerAsync(bool endpointLost = false, ListenerSettings? restore = null)
    {
        if (_switching || _identity == null || _trust == null) return;
        if (restore != null && _server.HasListener) return;
        _switching = true;
        _start.Enabled = _autoStart.Enabled = false;
        string? failure = null;
        try
        {
            if (_server.HasListener)
            {
                if (!endpointLost && MessageBox.Show(this,
                    "Dừng nhận Client và đóng các phiên hiện tại? Hotspot vẫn hoạt động." +
                    (_autoStart.Checked ? "\nServer sẽ tự nhận Client khi mở lại ứng dụng." : ""),
                    "Dừng Server", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                await _server.StopAsync();
                _activeScope = null;
                _activeEndpoint = null;
                _activeProfile = null;
            }
            else
            {
                if (_bind.SelectedItem is not EndpointChoice item || !Endpoints().Contains(item))
                    throw new InvalidOperationException("Địa chỉ đã thay đổi. Hãy làm mới card mạng.");
                var scope = ParseScope(item.Ip, item.Prefix, _allowed.Text.Trim());
                var profile = NetworkProfile(item);
                if (restore != null && (!restore.Matches(item.Id, item.Ip, item.Prefix, _serverPin.Text, profile) ||
                    restore.Port != (int)_port.Value || restore.Source != scope.ToString()))
                    throw new InvalidOperationException("Cấu hình mạng đã thay đổi.");
                if (restore == null && !IPAddress.IsLoopback(item.Ip) &&
                    MessageBox.Show(this, $"Nhận Client trên {item} tại cổng {_port.Value} từ {scope}?" +
                        (_autoStart.Checked ? "\nCác lần mở ứng dụng sau sẽ dùng lại phạm vi này." : "") +
                        "\nChỉ xác nhận trên mạng tin cậy. Nếu chưa có thiết bị được duyệt, ghép nối mở trong 2 phút.",
                        "Xác nhận phạm vi truy cập", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                _server.Start(item.Ip, (int)_port.Value, scope, _identity, _trust);
                _activeEndpoint = item;
                _activeScope = scope;
                _activeProfile = profile;
                if (restore == null) SaveStartupChoice();
                if (restore == null && _trust.List().Length == 0)
                {
                    _tabs.SelectedTab = _securityTab;
                    OpenPairing();
                }
                else _securityStatus.Text = "Tạo lời mời hoặc mở ghép nối để thêm Client mới.";
            }
        }
        catch (Exception ex)
        {
            _server.Log($"Không thể đổi trạng thái • {ex.Message}");
            if (restore != null) failure = $"Chưa tự nhận Client. {ex.Message}";
            else MessageBox.Show(this, ex.Message, "Kết nối Client", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _switching = false;
            RefreshPairing();
            _start.Enabled = _autoStart.Enabled = !_closing;
            _bind.Enabled = _port.Enabled = _allowed.Enabled = _reloadIps.Enabled = !_server.HasListener;
            _start.Text = _server.HasListener ? "Dừng Server" : "Khởi động Server";
            _lblServerStatus.Text = _server.IsRunning
                ? $"TLS • {_activeEndpoint?.Name} • {_activeEndpoint?.Ip}:{_port.Value} • Nguồn {_activeScope}"
                : failure ?? "Đang đo tại máy chủ • Chưa bật nhận Client.";
            RefreshDashboard();
        }
    }

    private void CheckEndpoint()
    {
        if (_switching || _closing || _activeEndpoint == null) return;
        try
        {
            if (_server.IsRunning && Endpoints().Contains(_activeEndpoint) &&
                (_activeProfile == null || _activeProfile == NetworkProfile(_activeEndpoint))) return;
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
            string label = online?.DisplayName ?? info.Name;
            if (!Matches(term, pin, label, online?.IpAddress)) continue;
            rows.Add(new(pin, label, online == null ? "Ngoại tuyến" : "Trực tuyến",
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
            if (!DeviceCertificate.IsPin(pin) || pin == _serverPin.Text)
                throw new ArgumentException("Nhập đúng mã SHA-256 của máy Client.");
            if (name.Length == 0) name = $"Client {pin[..8]}";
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
        if (name == null || MessageBox.Show(this, $"Dừng nhận dữ liệu của {name} và yêu cầu ghép lại lần sau?\nWi-Fi và Internet vẫn hoạt động.\n{pin}",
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

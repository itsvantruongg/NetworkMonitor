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
    private NetworkLocation? _activeLocation;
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
        _allowed.Text = IPAddress.IsLoopback(item.Ip) ? "127.0.0.1" :
            Subnet(item.Ip, Math.Max(8, item.Prefix)).ToString();
        _allowed.ReadOnly = IPAddress.IsLoopback(item.Ip);
        _allowed.PlaceholderText = $"IPv4 Client hoặc mạng /{item.Prefix}";
    }

    private static IPNetwork Subnet(IPAddress local, int prefix)
    {
        var bytes = local.GetAddressBytes();
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] &= (byte)(255 << Math.Clamp(8 * (i + 1) - prefix, 0, 8));
        return new IPNetwork(new IPAddress(bytes), prefix);
    }

    internal static IPNetwork ParseScope(IPAddress local, int prefix, string value)
    {
        if (!value.Contains('/')) value += "/32";
        if (!IPNetwork.TryParse(value, out var network) || network.PrefixLength < 8 ||
            network.BaseAddress.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            throw new ArgumentException("Nhập IPv4 của Client hoặc mạng CIDR hợp lệ.");
        var subnet = Subnet(local, prefix);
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

    private void SaveStartupChoice(NetworkLocation? location)
    {
        if (!_server.IsRunning || _activeEndpoint is not { } endpoint || _activeScope is not { } scope) return;
        try
        {
            if (_activeProfile == null || (!IPAddress.IsLoopback(endpoint.Ip) && location == null))
                throw new InvalidOperationException("Windows chưa nhận diện được mạng này.");
            new ListenerSettings(endpoint.Id, endpoint.Ip.ToString(), endpoint.Prefix, (int)_port.Value,
                scope.ToString(), _serverPin.Text, _activeProfile, _automatic.Checked, location).Save(ListenerFile);
        }
        catch (Exception ex)
        {
            _securityStatus.Text = "Chỉ áp dụng cho lần mở này. " + ex.Message;
            _server.Log(_securityStatus.Text);
        }
    }

    private static bool IsPrivateLan(EndpointChoice endpoint)
    {
        var b = endpoint.Ip.GetAddressBytes();
        return endpoint.Prefix is >= 16 and <= 30 && (b[0] == 10 ||
            b[0] == 172 && b[1] is >= 16 and <= 31 || b[0] == 192 && b[1] == 168);
    }

    private async Task RestoreListenerAsync()
    {
        var choices = _bind.Items.OfType<EndpointChoice>().ToArray();
        if (choices.Length == 0) return;
        var local = choices.First(c => IPAddress.IsLoopback(c.Ip));
        try
        {
            var saved = ListenerSettings.Load(ListenerFile);
            _automatic.Checked = saved?.Automatic ?? true;
            if (saved == null)
            {
                var candidates = choices.Where(e => IsPrivateLan(e) && NetworkLocation.Read(e.Id)?.IsPrivate == true
                    && NetworkProfile(e) != null).ToArray();
                _bind.SelectedItem = candidates.Length == 1 ? candidates[0] : local;
                await ToggleServerAsync(startup: true);
                return;
            }
            var endpoint = choices.FirstOrDefault(e =>
                e.Id == saved.AdapterId && e.Ip.ToString() == saved.Address && e.Prefix == saved.Prefix);
            if (endpoint == null || !saved.Matches(endpoint.Id, endpoint.Ip, endpoint.Prefix, _serverPin.Text, NetworkProfile(endpoint)))
                throw new InvalidOperationException("Card, mạng, IP hoặc chứng chỉ đã đổi.");
            var scope = ParseScope(endpoint.Ip, endpoint.Prefix, saved.Source);
            _bind.SelectedItem = endpoint;
            _port.Value = saved.Port;
            _allowed.Text = scope.PrefixLength == 32 ? scope.BaseAddress.ToString() : scope.ToString();
            await ToggleServerAsync(startup: true, restore: saved);
        }
        catch (Exception ex)
        {
            _server.Log("Không dùng lại cấu hình • " + ex.Message);
            _bind.SelectedItem = local;
            _allowed.Text = local.Ip.ToString();
            await ToggleServerAsync(startup: true);
        }
    }

    private async Task ToggleServerAsync(bool endpointLost = false, bool startup = false, ListenerSettings? restore = null)
    {
        if (_switching || _identity == null || _trust == null || startup && _server.HasListener) return;
        _switching = true;
        _start.Enabled = _automatic.Enabled = false;
        string? failure = null;
        try
        {
            if (_server.HasListener)
            {
                if (!endpointLost && _server.GetClients().Count != 0 && MessageBox.Show(this,
                    "Tạm dừng nhận Client và đóng các phiên hiện tại? Hotspot vẫn hoạt động.",
                    "Tạm dừng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                await _server.StopAsync();
                _activeScope = null;
                _activeEndpoint = null;
                _activeProfile = null;
                _activeLocation = null;
                _securityStatus.Text = "Đã dừng nhận Client. Chọn mạng ở tab Client để tiếp tục.";
                if (endpointLost) ReloadEndpoints();
            }
            else
            {
                if (_bind.SelectedItem is not EndpointChoice item || !Endpoints().Contains(item))
                    throw new InvalidOperationException("Địa chỉ đã thay đổi. Hãy làm mới card mạng.");
                var scope = ParseScope(item.Ip, item.Prefix, _allowed.Text.Trim());
                var profile = NetworkProfile(item);
                var location = NetworkLocation.Read(item.Id);
                bool local = IPAddress.IsLoopback(item.Ip);
                if (restore != null && (!restore.Matches(item.Id, item.Ip, item.Prefix, _serverPin.Text, profile) ||
                    restore.Port != (int)_port.Value || restore.Source != scope.ToString()))
                    throw new InvalidOperationException("Cấu hình mạng đã thay đổi.");
                if (startup && !local)
                {
                    // Chỉ tự chọn LAN riêng. Mạng khác cần trùng đúng hồ sơ đã xác nhận trước đó.
                    if (location == null || profile == null || (restore?.Location is { } savedLocation
                        ? savedLocation != location : !location.IsPrivate || !IsPrivateLan(item)))
                        throw new InvalidOperationException("Cần chọn lại mạng ở tab Client.");
                }
                if (!startup && !local && MessageBox.Show(this,
                    $"Nhận Client qua {item.Ip}:{_port.Value} từ {scope}?\n" +
                    (_automatic.Checked ? "Mọi Client trong phạm vi này có thể gửi số liệu. Chỉ dùng trên mạng tin cậy."
                        : "Chỉ nhận các thiết bị đã ghép thủ công.") +
                    "\nServer sẽ nhớ lựa chọn khi nhận diện được mạng này.",
                    "Chọn mạng", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

                _server.Start(item.Ip, (int)_port.Value, scope, _identity, _trust, _automatic.Checked);
                _activeEndpoint = item;
                _activeScope = scope;
                _activeProfile = profile;
                _activeLocation = location;
                _securityStatus.Text = _automatic.Checked
                    ? "Tự nhận Client trong phạm vi đã chọn. Chọn thiết bị bên dưới để chặn hoặc bỏ chặn."
                    : "Chỉ nhận thiết bị đã ghép thủ công. Chọn Nâng cao để thêm Client.";
                if (!_automatic.Checked) _showPins.Checked = true;
                if (!startup || !local && restore?.Location == null) SaveStartupChoice(location);
            }
        }
        catch (Exception ex)
        {
            _server.Log($"Không thể đổi trạng thái • {ex.Message}");
            if (startup && _bind.SelectedItem is EndpointChoice e && !IPAddress.IsLoopback(e.Ip)) throw;
            failure = "Chưa nhận Client • " + ex.Message;
            if (!startup) MessageBox.Show(this, ex.Message, "Kết nối Client", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _switching = false;
            RefreshPairing();
            _start.Enabled = !_closing;
            _bind.Enabled = _port.Enabled = _allowed.Enabled = _automatic.Enabled = !_server.HasListener;
            _reloadIps.Text = _server.HasListener ? "Sao chép IP" : "Làm mới card mạng";
            _start.Text = _server.HasListener ? "Tạm dừng" : "Nhận Client";
            _lblServerStatus.Text = _server.IsRunning
                ? $"IP Server  {_activeEndpoint?.Ip}:{_port.Value}  •  {(_automatic.Checked ? "Tự nhận" : "Ghép thủ công")}  •  TLS  •  " +
                    (_activeEndpoint?.Id == "loopback" ? "Chỉ máy này. Dùng LAN/Radmin tại Client → Tạm dừng." : $"Nguồn {_activeScope}")
                : failure ?? "Đang đo tại máy chủ • Đã tạm dừng nhận Client.";
            RefreshDashboard();
        }
    }

    private void CheckEndpoint()
    {
        if (_switching || _closing || _activeEndpoint == null) return;
        try
        {
            if (_server.IsRunning && Endpoints().Contains(_activeEndpoint) &&
                (_activeProfile == null || _activeProfile == NetworkProfile(_activeEndpoint)) &&
                (_activeLocation == null || _activeLocation == NetworkLocation.Read(_activeEndpoint.Id))) return;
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
            if (_trustMode.SelectedIndex == 1 && online == null ||
                _trustMode.SelectedIndex == 2 && (online != null || info.Blocked) ||
                _trustMode.SelectedIndex == 3 && !info.Blocked) continue;
            string label = online?.DisplayName ?? info.Name;
            if (!Matches(term, pin, label, online?.IpAddress)) continue;
            string state = info.Blocked ? "Đã chặn" : online != null ? "Trực tuyến" :
                info.Automatic && !_automatic.Checked ? "Cần ghép" : "Ngoại tuyến";
            rows.Add(new(pin, label, state,
                info.ApprovedAt?.LocalDateTime.ToString("dd/MM/yyyy") ?? "Chưa rõ", pin));
        }
        _trusted.Show(rows);
        _trustCount.Text = $"{rows.Count}/{all.Length} thiết bị";
        UpdateRevokeButton();
    }

    private void UpdateRevokeButton()
    {
        var info = _trusted.SelectedKey is string pin ? _trust?.Get(pin) : null;
        _revoke.Enabled = !_revoking && info != null;
        _revoke.Text = info?.Blocked == true ? "Bỏ chặn thiết bị" : "Chặn thiết bị";
    }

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
                : $"Đã duyệt {name}. Bấm Nhận Client tại tab Client để bắt đầu.";
            _server.Log($"Phê duyệt {name} • {pin[..12]}", AuditKind.Access);
        }
        catch (Exception ex) { _securityStatus.Text = ex.Message; }
    }

    private async Task RevokeClientAsync()
    {
        if (_trust == null || _trusted.SelectedKey is not string pin)
        {
            _securityStatus.Text = "Chọn một thiết bị trong danh sách để chặn hoặc bỏ chặn.";
            return;
        }
        var info = _trust.Get(pin);
        if (info == null) return;
        string action = info.Blocked ? "Bỏ chặn" : "Chặn";
        if (MessageBox.Show(this, $"{action} {info.Name} trên Server?\nWi-Fi và Internet vẫn hoạt động.\n{pin}",
            action + " thiết bị", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        _revoking = true;
        UpdateRevokeButton();
        try
        {
            if (info.Blocked) _trust.SetBlocked(pin, false);
            else await _server.RevokeAsync(_trust, pin);
            _securityStatus.Text = info.Blocked ? $"Đã bỏ chặn {info.Name}. Client có thể kết nối lại." : $"Đã chặn {info.Name}.";
            _server.Log($"{action} {info.Name} • {pin[..12]}", AuditKind.Access);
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

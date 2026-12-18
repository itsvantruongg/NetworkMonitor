namespace NetworkMonitor;

public partial class ServerForm
{
    private readonly HotspotService _hotspot = new();
    private sealed record WifiVisit(Guid Id, WifiPeer Peer, DateTime First, DateTime Last);
    private readonly Dictionary<string, WifiVisit> _visits = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<WifiVisit> _departed = new();
    private WifiState? _wifi;
    private Task _wifiWork = Task.CompletedTask;
    private bool _watchWifi;
    private string? _lastWifiError;
    private int _ticks;

    private void WifiAction(WifiCommand action)
    {
        if (!_wifiWork.IsCompleted || _closing) return;
        if (action != WifiCommand.Read)
        {
            string message = action switch
            {
                WifiCommand.Enable => "Phát Wi-Fi bằng cấu hình chia sẻ hiện tại của Windows?",
                WifiCommand.Disable => "Tắt điểm phát và ngắt tất cả thiết bị Wi-Fi đang dùng điểm phát này?",
                _ => "Lưu tên và mật khẩu mới vào cấu hình Hotspot của Windows?"
            };
            _refreshWifi.Enabled = _saveWifi.Enabled = _toggleWifi.Enabled = false;
            _watchWifi = false;
            if (MessageBox.Show(this, message, "Windows Mobile Hotspot", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                _watchWifi = _wifi?.On == true;
                UpdateWifiControls();
                return;
            }
        }
        _wifiWork = UpdateWifiAsync(action);
    }

    private void UpdateWifiControls()
    {
        _refreshWifi.Enabled = true;
        _toggleWifi.Enabled = _wifi != null;
        _ssid.Enabled = _password.Enabled = _saveWifi.Enabled = _wifi is { On: false };
        _toggleWifi.Text = _wifi?.On == true ? "Tắt Hotspot" : "Bật Hotspot";
    }

    private async Task UpdateWifiAsync(WifiCommand action)
    {
        _refreshWifi.Enabled = _toggleWifi.Enabled = _saveWifi.Enabled = false;
        string name = _ssid.Text.Trim();
        string password = action == WifiCommand.Configure ? _password.Text : "";
        if (action != WifiCommand.Read) _password.Clear();
        try
        {
            var state = await Task.Run(() => _hotspot.ExecuteAsync(action, name, password));
            if (_closing) return;
            _lastWifiError = null;
            bool changed = state.On != _wifi?.On || _wifi?.Ssid != state.Ssid;
            if (changed || action == WifiCommand.Configure) _ssid.Text = state.Ssid;
            if (changed) _server.Log(state.On ? "Hotspot đang bật" : "Hotspot đang tắt", AuditKind.Wifi);
            ObserveWifi(state, DateTime.Now);
            _watchWifi = state.On;
            _wifiStatus.Text = state.On ? $"Đang phát  •  {state.Ssid}   ({state.Peers.Length}/{state.Limit})" : "Hotspot đang tắt";
            _wifiTraffic.Text = state.On ? state.Traffic : "Chức năng Hotspot hoạt động độc lập với cổng nhận Client.";
            if (!state.On || state.Peers.Length == 0)
                _wifiNotice.Text = action == WifiCommand.Configure ? "Đã lưu cấu hình Wi-Fi." : "Chưa có thiết bị đang kết nối.";
            RefreshDashboard();
        }
        catch (Exception ex)
        {
            _watchWifi = false;
            _wifi = null;
            _visits.Clear();
            RefreshDashboard();
            _wifiStatus.Text = "Hotspot chưa khả dụng";
            _wifiNotice.Text = ex.Message;
            _wifiTraffic.Text = "Kiểm tra quyền truy cập Wi-Fi và mục Mobile Hotspot trong Cài đặt Windows.";
            if (_lastWifiError != ex.Message) _server.Log($"Hotspot • {ex.Message}", AuditKind.Wifi);
            _lastWifiError = ex.Message;
        }
        finally { if (!_closing) UpdateWifiControls(); }
    }

    internal void ObserveWifi(WifiState state, DateTime now)
    {
        var active = state.Peers.Select(p => p.Mac).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var visit in _visits.Values.ToArray())
        {
            if (state.Ssid == _wifi?.Ssid && active.Contains(visit.Peer.Mac)) continue;
            _visits.Remove(visit.Peer.Mac);
            _departed.Insert(0, visit);
            if (_departed.Count > 500) _departed.RemoveAt(500);
            _server.Log($"Thiết bị rời Wi-Fi • {visit.Peer.Mac}", AuditKind.Wifi);
        }
        foreach (var peer in state.Peers)
        {
            if (_visits.TryGetValue(peer.Mac, out var previous))
                _visits[peer.Mac] = previous with { Peer = peer, Last = now };
            else
            {
                _visits.Add(peer.Mac, new(Guid.NewGuid(), peer, now, now));
                _server.Log($"Thiết bị vào Wi-Fi • {peer.Mac}", AuditKind.Wifi);
                _wifiNotice.Text = $"Thiết bị mới • {peer.Mac}   •   {now:HH:mm:ss}";
            }
        }
        _wifi = state;
    }

    private static string NormalizeMac(string? mac) =>
        (mac ?? "").Replace("-", "").Replace(":", "").ToUpperInvariant();

    internal static ClientSnapshot? Match(WifiPeer peer, IReadOnlyList<ClientSnapshot> clients)
    {
        // Chỉ đối chiếu để hiển thị. Quyền của Client luôn gắn với chứng chỉ TLS.
        string mac = NormalizeMac(peer.Mac);
        if (mac.Length != 12 || !mac.All(char.IsAsciiHexDigit)) return null;
        var found = clients.Where(c => c.Telemetry != null && NormalizeMac(c.Telemetry.MacAddress) == mac &&
            (peer.Ip == "—" || peer.Ip == c.IpAddress)).Take(2).ToArray();
        return found.Length == 1 ? found[0] : null;
    }

    private void RefreshOverview(IReadOnlyList<ClientSnapshot> clients)
    {
        var merged = new Dictionary<string, WifiPeer>();
        var devices = new List<MonitorRow>();
        var wifi = new List<MonitorRow>();
        string search = _overviewFilter.Text.Trim();
        string wifiSearch = _wifiFilter.Text.Trim();
        int mode = _overviewMode.SelectedIndex;
        int wifiMode = _wifiMode.SelectedIndex;
        int total = clients.Count, inMode = 0;
        void ShowVisit(WifiVisit visit, bool here, ClientSnapshot? client)
        {
            if (here && wifiMode == 1 || !here && wifiMode == 0) return;
            inMode++;
            var p = visit.Peer;
            if (!Matches(wifiSearch, p.Name, p.Ip, p.Mac, client?.MachineName)) return;
            wifi.Add(new(visit.Id, p.Name, p.Ip, p.Mac, here ? "Đang kết nối" : "Đã rời",
                visit.First.ToString("HH:mm:ss"), visit.Last.ToString("HH:mm:ss"),
                Duration((here ? DateTime.Now : visit.Last) - visit.First), client?.MachineName ?? "—"));
        }

        foreach (var visit in _visits.Values)
        {
            var peer = visit.Peer;
            var client = Match(peer, clients);
            if (client != null && !merged.TryAdd(client.ClientId, peer)) client = null;
            ShowVisit(visit, true, client);
            if (client != null) continue;
            total++;
            if (mode != 1 && Matches(search, peer.Name, peer.Ip, peer.Mac, "Hotspot", "Wi-Fi"))
                devices.Add(new(visit.Id, peer.Name, peer.Ip, "Hotspot", "—", "—", "—", visit.First.ToString("HH:mm:ss")));
        }
        foreach (var old in _departed) ShowVisit(old, false, null);
        foreach (var client in clients)
        {
            var sample = client.Telemetry;
            bool joined = merged.TryGetValue(client.ClientId, out var peer);
            if (mode == 3 || mode == 2 && !joined) continue;
            string kind = joined ? "Client + Wi-Fi" : "Client";
            if (!Matches(search, client.MachineName, client.ReportedName, client.IpAddress, sample?.LocalIp,
                sample?.MacAddress, kind, peer?.Name, joined ? "Hotspot" : null)) continue;
            devices.Add(new(client.SessionId, client.MachineName, client.IpAddress, kind, "Đã xác thực",
                sample != null ? FormatHelper.FormatSpeed(sample.DownloadBytesPerSecond) : "—",
                sample != null ? FormatHelper.FormatSpeed(sample.UploadBytesPerSecond) : "—",
                client.ConnectedAt.ToString("HH:mm:ss")));
        }
        _overview.Show(devices);
        _wireless.Show(wifi);
        _exportOverview.Enabled = devices.Count > 0;
        _overviewCount.Text = $"{devices.Count}/{total} thiết bị";
        _wifiCount.Text = $"{wifi.Count}/{inMode} lượt";
        _lblDeviceCount.Text = total.ToString();
        _overviewNote.Text = total == 0
            ? "Duyệt mã ở Bảo mật rồi khởi động Server trong Client, hoặc vào Hotspot để xem thiết bị Wi-Fi."
            : $"Client đã xác thực  {clients.Count}     •     Wi-Fi  {_wifi?.Peers.Length.ToString() ?? "chưa đọc"}     •     Tổng lưu lượng chỉ tính từ Client. Dấu — biểu thị chưa có số đo.";
    }
}

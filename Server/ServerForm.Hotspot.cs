namespace NetworkMonitor;

public partial class ServerForm
{
    private readonly HotspotService _hotspot = new();
    private sealed record WifiVisit(Guid Id, WifiPeer Peer, DateTime First, DateTime Last, string Ssid, string Band)
    {
        public int Observations { get; set; }
        public Queue<(double Seconds, int Devices)> History { get; } = new();
    }
    private readonly Dictionary<string, WifiVisit> _visits = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<WifiVisit> _departed = new();
    private WifiState? _wifi;
    private readonly Dictionary<Guid, WifiLink> _wifiLinks = new();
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
            if (!state.On || state.Peers.Length == 0)
                _wifiNotice.Text = action == WifiCommand.Configure ? "Đã lưu cấu hình Wi-Fi." : "Chưa có thiết bị đang kết nối.";
            RefreshDashboard();
        }
        catch (Exception ex)
        {
            _watchWifi = false;
            _wifi = null;
            _visits.Clear();
            ResetWifiSeries();
            RefreshDashboard();
            _wifiStatus.Text = "Hotspot chưa khả dụng";
            _wifiTotals.Enabled = false;
            _wifiNotice.Text = ex.Message;
            _wifiTraffic.Text = "Kiểm tra quyền truy cập Wi-Fi và mục Mobile Hotspot trong Cài đặt Windows.";
            if (_lastWifiError != ex.Message) _server.Log($"Hotspot • {ex.Message}", AuditKind.Wifi);
            _lastWifiError = ex.Message;
        }
        finally { if (!_closing) UpdateWifiControls(); }
    }

    internal void ObserveWifi(WifiState state, DateTime now)
    {
        if (!state.On || _wifi?.Ssid != state.Ssid) ResetWifiSeries();
        _wifiTotals.Enabled = state.On;
        _wifiTraffic.Text = state.Traffic;
        if (_wifi?.Rate?.Id != state.Rate?.Id || state.DeviceTraffic == null) _wifiRates.Reset();
        if (state.DeviceTraffic is { } rate) _wifiRates.AddBandwidth(rate);
        if (state.On)
        {
            _wifiCounts.Enqueue(state.Peers.Length);
            if (_wifiCounts.Count > 900) _wifiCounts.Dequeue();
        }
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
                _visits.Add(peer.Mac, new(Guid.NewGuid(), peer, now, now, state.Ssid, state.Band));
                _server.Log($"Thiết bị vào Wi-Fi • {peer.Mac}", AuditKind.Wifi);
                _wifiNotice.Text = $"Thiết bị mới • {peer.Mac} • {now:HH:mm:ss}    |    Dấu — là chưa có số đo riêng từ Client khớp IP và MAC.";
            }
        }
        foreach (var visit in _visits.Values)
        {
            visit.Observations++;
            visit.History.Enqueue(((now - visit.First).TotalSeconds, state.Peers.Length));
            if (visit.History.Count > 900) visit.History.Dequeue();
        }
        _wifi = state;
    }

    private void LinkWifiClients(IReadOnlyList<ClientSnapshot> clients)
    {
        _wifiLinks.Clear();
        var candidates = _visits.Values.Select(v => (v.Id, Link: WifiLink.Find(v.Peer, clients)))
            .Where(m => m.Link != null).GroupBy(m => m.Link!.Client.SessionId);
        foreach (var matches in candidates)
        {
            if (matches.Count() != 1) continue;
            var match = matches.First();
            _wifiLinks.Add(match.Id, match.Link!);
        }
    }

    private void RefreshOverview(IReadOnlyList<ClientSnapshot> clients)
    {
        LinkWifiClients(clients);
        var merged = new Dictionary<Guid, WifiPeer>();
        var devices = new List<MonitorRow>();
        var wifi = new List<MonitorRow>();
        string search = _overviewFilter.Text.Trim();
        string wifiSearch = _wifiFilter.Text.Trim();
        int mode = _overviewMode.SelectedIndex;
        int wifiMode = _wifiMode.SelectedIndex;
        int total = clients.Count, inMode = 0;
        void ShowVisit(WifiVisit visit, bool here, WifiLink? link)
        {
            if (here && wifiMode == 1 || !here && wifiMode == 0) return;
            inMode++;
            var p = visit.Peer;
            if (!Matches(wifiSearch, p.Name, p.Addresses, p.Mac, link?.Client.DisplayName, link?.Name)) return;
            wifi.Add(new(visit.Id, p.Name, p.Addresses.Length > 0 ? p.Addresses : "—", p.Mac, here ? "Đang kết nối" : "Đã rời",
                visit.First.ToString("HH:mm:ss"), visit.Last.ToString("HH:mm:ss"),
                Duration((here ? DateTime.Now : visit.Last) - visit.First), link?.Client.DisplayName ?? (here ? "Chưa khớp" : "—"),
                link == null ? "—" : FormatHelper.FormatSpeed(link.Download),
                link == null ? "—" : FormatHelper.FormatSpeed(link.Upload)));
        }

        foreach (var visit in _visits.Values)
        {
            var peer = visit.Peer;
            var link = _wifiLinks.GetValueOrDefault(visit.Id);
            ShowVisit(visit, true, link);
            if (link != null)
            {
                merged.Add(link.Client.SessionId, peer);
                continue;
            }
            total++;
            if (mode != 1 && Matches(search, peer.Name, peer.Addresses, peer.Mac, "Hotspot", "Wi-Fi"))
                devices.Add(new(visit.Id, peer.Name, peer.Ip == "—" ? peer.Ipv6 : peer.Ip,
                    "Hotspot", "—", "—", "—", visit.First.ToString("HH:mm:ss"), "—"));
        }
        foreach (var old in _departed) ShowVisit(old, false, null);
        foreach (var client in clients)
        {
            var sample = client.Telemetry;
            bool joined = merged.TryGetValue(client.SessionId, out var peer);
            if (mode == 3 || mode == 2 && !joined) continue;
            string kind = joined ? "Client + Hotspot" : "Client";
            if (!Matches(search, client.MachineName, client.ReportedName, client.IpAddress, sample?.LocalIp,
                sample?.MacAddress, sample?.AdapterName, kind, peer?.Name, peer?.Addresses, peer?.Mac, joined ? "Wi-Fi" : null)) continue;
            if (sample?.Timestamp == default(DateTime)) sample = null;
            devices.Add(new(client.SessionId, client.DisplayName, client.IpAddress, kind,
                _trust?.Get(client.ClientId)?.Automatic == true ? "Tự nhận" : "Đã ghép",
                sample != null ? FormatHelper.FormatSpeed(sample.DownloadBytesPerSecond) : "—",
                sample != null ? FormatHelper.FormatSpeed(sample.UploadBytesPerSecond) : "—",
                client.ConnectedAt.ToString("HH:mm:ss"), sample?.AdapterName ?? "—"));
        }
        _appCount.Text = clients.Count.ToString("N0");
        ShowHotspotSummary();
        _overview.Show(devices);
        _wireless.Show(wifi, selectFirst: true);
        _exportOverview.Enabled = devices.Count > 0;
        _overviewCount.Text = $"{devices.Count}/{total} thiết bị";
        _wifiCount.Text = $"{wifi.Count}/{inMode} lượt";
        _overviewNote.Text = total == 0
            ? "Chưa có thiết bị trong danh sách. Dấu — cho biết chưa có số đo."
            : $"{merged.Count} thiết bị thuộc cả hai nhóm   •   Tốc độ từng máy theo card chính của Client. Dấu — là chưa có số đo.";
    }

    private void ShowHotspotSummary()
    {
        var wifi = _wifi;
        var rate = wifi?.DeviceTraffic;
        _hotspotDownload.Text = rate.HasValue ? FormatHelper.FormatSpeed(rate.Value.DownloadBps) : "—";
        _hotspotUpload.Text = rate.HasValue ? FormatHelper.FormatSpeed(rate.Value.UploadBps) : "—";
        if (wifi == null)
        {
            _wifiStateValue.Text = _lastWifiError == null ? "Đang đọc…" : "Chưa đọc được";
            _hotspotCount.Text = "—";
            _hotspotOverview.Text = _lastWifiError == null ? "Đang đọc điểm phát Wi-Fi…" : "Xem chi tiết lỗi trong tab Hotspot.";
            return;
        }
        _wifiStateValue.Text = wifi.On ? "Đang phát" : "Đã tắt";
        uint count = wifi.On ? wifi.ReportedCount ?? (uint)wifi.Peers.Length : 0;
        _hotspotCount.Text = $"{count} / {wifi.Limit}";
        string detail = $"SSID  {wifi.Ssid}    •    {BandText(wifi.Band)}";
        if (wifi.On && !rate.HasValue)
            detail += wifi.Rate == null ? "    •    Chưa có số đo" : "    •    Đang lấy mẫu…";
        _hotspotOverview.Text = detail;
    }
}

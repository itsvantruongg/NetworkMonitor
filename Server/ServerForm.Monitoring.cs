namespace NetworkMonitor;

public partial class ServerForm
{
    private sealed record ClientChoice(Guid Session, string Caption)
    {
        public override string ToString() => Caption;
    }

    private static bool Contains(string value, string term) =>
        value.Contains(term, StringComparison.OrdinalIgnoreCase);

    private static bool Matches(string term, params string?[] fields) =>
        term.Length == 0 || fields.Any(s => s != null && Contains(s, term));

    private static void Options(ComboBox box, params string[] items)
    {
        box.AccessibleName = items[0];
        box.Items.AddRange(items);
        box.SelectedIndex = 0;
    }

    private static void Filter(TextBox search, Button clear, Action refresh, params ComboBox[] choices)
    {
        bool clearing = false;
        void Changed(object? sender, EventArgs e)
        {
            if (clearing) return;
            clear.Enabled = search.TextLength > 0 || choices.Any(c => c.SelectedIndex > 0);
            refresh();
        }
        search.TextChanged += Changed;
        foreach (var box in choices) box.SelectedIndexChanged += Changed;
        clear.Enabled = false;
        clear.Click += (_, _) =>
        {
            clearing = true;
            search.Clear();
            foreach (var box in choices) box.SelectedIndex = 0;
            clearing = false;
            Changed(null, EventArgs.Empty);
            search.Focus();
        };
    }

    private void ConfigureFilters()
    {
        Options(_overviewMode, "Mọi kết nối", "Có Client", "Qua Hotspot", "Chỉ Hotspot");
        Options(_wifiMode, "Đang kết nối", "Đã rời", "Tất cả trong phiên");
        Options(_trustMode, "Tất cả", "Trực tuyến", "Ngoại tuyến");
        Options(_auditMode, "Mọi sự kiện", "Phiên Client", "Quyền truy cập", "Hotspot", "Máy chủ");
        Options(_connectionProtocol, "TCP / UDP", "TCP", "UDP", "TCPv6", "UDPv6");
        Options(_connectionState, "Mọi trạng thái", "ESTABLISHED", "LISTEN", "TIME_WAIT", "CLOSE_WAIT",
            "SYN_SENT", "SYN_RCVD", "FIN_WAIT1", "FIN_WAIT2", "CLOSING", "LAST_ACK", "CLOSED",
            "DELETE_TCB", "UNKNOWN", "UDP (–)");
        Options(_cmbScanStatus, "Tất cả", "Đang mở", "Đã đóng", "Bị lọc");
        Filter(_overviewFilter, _clearOverview, () => RefreshOverview(_clients), _overviewMode);
        Filter(_wifiFilter, _clearWifi, () => RefreshOverview(_clients), _wifiMode);
        Filter(_deviceFilter, _clearDevice, RefreshDevices);
        Filter(_connectionFilter, _clearConnection, ApplyConnectionFilters, _connectionProtocol, _connectionState);
        Filter(_trustFilter, _clearTrust, ShowTrust, _trustMode);
        Filter(_auditFilter, _clearAudit, ShowAudit, _auditMode);
        Filter(_txtScanFilter, _clearScan, ApplyScanFilters, _cmbScanStatus);

        _devices.SortBy(_devicesGrid_download, r => Device(r)?.DownloadBytesPerSecond ?? -1);
        _devices.SortBy(_devicesGrid_upload, r => Device(r)?.UploadBytesPerSecond ?? -1);
        _devices.SortBy(_devicesGrid_ping, r => Device(r)?.PingMs ?? -1);
        _devices.SortBy(_devicesGrid_connections, r => Device(r)?.ConnectionCount ?? -1);
        _overview.SortBy(_overviewGrid_down, r => Device(r)?.DownloadBytesPerSecond ?? -1);
        _overview.SortBy(_overviewGrid_up, r => Device(r)?.UploadBytesPerSecond ?? -1);
        _trusted.SortBy(_trustGrid_approved, r => DateTime.TryParseExact((string)r.Cells[_trustGrid_approved.Index],
            "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None,
            out var date) ? date : DateTime.MinValue);
        _scan.SortBy(_scanGrid_latency, r => ((PortScanItem)r.Key).LatencyMs);
        ClientTelemetry? Device(MonitorRow r) => _clients.FirstOrDefault(c => Equals(c.SessionId, r.Key))?.Telemetry;

        _devicesGrid.CurrentCellChanged += (_, _) =>
        {
            if (_refreshing || _devices.Updating || _devices.SelectedKey is not Guid session) return;
            _preferredSession = session;
            SelectDevice();
        };
        _statsClient.SelectionChangeCommitted += (_, _) =>
        {
            if (_statsClient.SelectedItem is not ClientChoice choice) return;
            _preferredSession = choice.Session;
            if (!_devices.Rows.Any(row => Equals(row.Key, choice.Session))) _deviceFilter.Clear();
            RefreshDevices();
            if (_devicesGrid.CurrentRow is { } current) _devicesGrid.FirstDisplayedScrollingRowIndex = current.Index;
        };
        _clientDetails.SelectedIndexChanged += (_, _) =>
        {
            if (_clientDetails.SelectedTab == _networkTab) ShowNetworkDetails();
        };
        _trustGrid.CurrentCellChanged += (_, _) => UpdateRevokeButton();
        _disconnect.Enabled = _exportConnections.Enabled = _exportAllConnections.Enabled = false;
        _exportScan.Enabled = _exportAllScan.Enabled = _exportOverview.Enabled = _revoke.Enabled = false;
    }

    private void RefreshDevices()
    {
        string term = _deviceFilter.Text.Trim();
        var rows = new List<MonitorRow>();
        foreach (var client in _clients)
        {
            var t = client.Telemetry;
            if (!Matches(term, client.MachineName, client.ReportedName, client.UserName, client.IpAddress,
                    t?.LocalIp, t?.MacAddress, t?.AdapterName, t?.AdapterDescription)) continue;
            rows.Add(new(client.SessionId, client.MachineName, client.UserName, client.IpAddress,
                t?.AdapterName ?? "Đang chờ", t == null ? "—" : FormatHelper.FormatSpeed(t.DownloadBytesPerSecond),
                t == null ? "—" : FormatHelper.FormatSpeed(t.UploadBytesPerSecond),
                t?.ConnectionCount?.ToString() ?? "—", Ping(t), client.LastSeen.ToString("HH:mm:ss")));
        }

        if (_clients.Count == 0) _preferredSession = null;
        _devices.Show(rows, _preferredSession, selectFirst: _preferredSession == null);
        _deviceCount.Text = $"{rows.Count}/{_clients.Count} Client";
        _exportAllConnections.Enabled = _clients.Any(c => c.Telemetry?.Published != null);
        SelectDevice();
    }

    private void SelectDevice()
    {
        var selected = _devices.SelectedKey as Guid?;
        bool changed = _selectedClient?.SessionId != selected;
        _selectedClient = _clients.FirstOrDefault(c => c.SessionId == selected);
        if (selected.HasValue) _preferredSession = selected;
        _disconnect.Enabled = _selectedClient != null;
        var t = _selectedClient?.Telemetry;
        _lblSelectedInfo.Text = _selectedClient == null ? "Chọn Client để xem thông tin mạng và kết nối."
            : $"{_selectedClient.MachineName}    •    IP phiên đến Server  {_selectedClient.IpAddress}    •    IP card đo  {t?.LocalIp ?? "—"}    •    MAC  {t?.MacAddress ?? "—"}";

        var choices = _clients.Select(c => new ClientChoice(c.SessionId, $"{c.MachineName} ({c.IpAddress})")).ToArray();
        if (!_statsClient.Items.Cast<ClientChoice>().SequenceEqual(choices))
        {
            _statsClient.Items.Clear();
            _statsClient.Items.AddRange(choices);
        }
        int selectedIndex = Array.FindIndex(choices, c => c.Session == selected);
        if (!_statsClient.DroppedDown && _statsClient.SelectedIndex != selectedIndex)
            _statsClient.SelectedIndex = selectedIndex;
        _statsClient.Enabled = choices.Length > 0;

        if (changed || !ReferenceEquals(_shownSample?.Connections, t?.Connections)) ApplyConnectionFilters();
        else UpdateConnectionCount();
        _shownSample = t;
        if (_tabs.SelectedTab == _statsTab) RefreshStatisticsTab();
        if (_tabs.SelectedTab == _clientTab && _clientDetails.SelectedTab == _networkTab) ShowNetworkDetails();
    }

    private static string Ping(ClientTelemetry? t) => t == null || t.PingTimestamp == default
        ? "—" : t.PingMs < 0 ? "Timeout" : $"{t.PingMs} ms";

    private void ApplyConnectionFilters()
    {
        var rows = new List<MonitorRow>();
        string term = _connectionFilter.Text.Trim();
        string state = _connectionState.SelectedIndex == _connectionState.Items.Count - 1 ? "-" : _connectionState.Text;
        string protocol = _connectionProtocol.Text;
        if (_selectedClient?.Telemetry is { } sample)
        {
            foreach (var c in sample.Connections)
            {
                if (_connectionProtocol.SelectedIndex > 0 && !c.Protocol.StartsWith(protocol, StringComparison.OrdinalIgnoreCase)) continue;
                if (_connectionState.SelectedIndex > 0 && c.State != state) continue;
                string local = FormatEndpoint(c.LocalAddress, c.LocalPort);
                string remote = FormatEndpoint(c.RemoteAddress, c.RemotePort);
                if (!Matches(term, c.ProcessName, c.ProcessId.ToString(), local, remote, c.Protocol, c.State)) continue;
                var key = (_selectedClient.SessionId, c.ProcessId, c.Protocol, local, remote);
                rows.Add(new(key, c.ProcessName, c.ProcessId, c.Protocol, local, remote, c.State));
            }
        }
        _connections.Show(rows.OrderBy(r => (string)r.Cells[_connectionsGrid_process.Index]).ToList());
        _exportConnections.Enabled = rows.Count > 0;
        UpdateConnectionCount();
    }

    private void UpdateConnectionCount()
    {
        var t = _selectedClient?.Telemetry;
        string text = t?.Published is { } capture
            ? $"Hiện {_connections.Rows.Count}/{t.Connections.Count} kết nối    •    Mẫu lúc {capture.CapturedAt:HH:mm:ss}"
            : "Chưa có bảng kết nối.";
        if (t?.Published is { } shown && shown.Total > t.Connections.Count)
            text += $"    •    Giới hạn {t.Connections.Count}/{shown.Total} dòng";
        if (t?.Page is { } page)
            text += $"    •    Đang nhận {page.Offset}/{Math.Min(NetworkProtocol.MaxConnections, page.Total)} dòng mới";
        _connectionCount.Text = text;
    }

    private void ShowNetworkDetails()
    {
        var rows = new List<MonitorRow>();
        void Add(string label, string value) => rows.Add(new(label, label, value));
        if (_selectedClient is { } c)
        {
            Add("Tên quản lý", c.MachineName);
            Add("Tên do Client gửi", c.ReportedName);
            Add("Tài khoản", c.UserName);
            Add("IP phiên đến Server", c.IpAddress);
            Add("Kết nối từ", c.ConnectedAt.ToString("dd/MM/yyyy HH:mm:ss"));
            Add("Thời gian kết nối", Duration(DateTime.Now - c.ConnectedAt));
            Add("Server nhận lần cuối", c.LastSeen.ToString("HH:mm:ss"));
            if (c.Telemetry is { } t)
            {
                Add("Card đang đo", t.AdapterName);
                Add("Mô tả card", t.AdapterDescription);
                Add("IP card đo", t.LocalIp);
                Add("Subnet mask", t.SubnetMask);
                Add("Gateway", t.Gateway);
                Add("DNS IPv4", t.Dns);
                Add("Địa chỉ MAC", t.MacAddress);
                Add("Tốc độ liên kết", t.LinkSpeedBits > 0 ? FormatHelper.FormatBits(t.LinkSpeedBits) : "—");
                Add("Client đo lúc", t.Timestamp.ToString("dd/MM/yyyy HH:mm:ss"));
                Add("Tổng tải xuống / lên", $"{FormatHelper.FormatSize(t.TotalDownloadedBytes)} / {FormatHelper.FormatSize(t.TotalUploadedBytes)}");
                Add("Ping gần nhất", t.PingTimestamp == default ? "—" : $"{Ping(t)} ({t.PingTimestamp:HH:mm:ss})");
                Add("Số cổng TCP LISTEN", t.ListeningPortCount is int ports && ports > NetworkProtocol.MaxPorts
                    ? $"{ports} (đã nhận {NetworkProtocol.MaxPorts} cổng)" : t.ListeningPortCount?.ToString() ?? "—");
                if (t.Published is { } page)
                {
                    var items = t.Connections;
                    Add("Bảng kết nối", $"{page.CapturedAt:HH:mm:ss} • {items.Count}/{page.Total} dòng");
                    Add("PID có kết nối", items.Select(r => r.ProcessId).Distinct().Count().ToString());
                    Add("TCP / UDP", $"{items.Count(r => r.Protocol.StartsWith("TCP"))} / {items.Count(r => r.Protocol.StartsWith("UDP"))}");
                    Add("Dòng TCP LISTEN", items.Count(r => r.State == "LISTEN").ToString());
                }
            }
        }
        _network.Show(rows);
        DrawSelectedChart(_selectedClient?.ClientId);
    }

    private static string Duration(TimeSpan elapsed) =>
        $"{Math.Max(0, (int)elapsed.TotalHours):00}:{elapsed:mm\\:ss}";
}

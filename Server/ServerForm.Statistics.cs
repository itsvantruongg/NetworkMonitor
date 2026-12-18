namespace NetworkMonitor;

public partial class ServerForm
{
    private readonly AdapterSampler _localSampler = new();
    private readonly Dictionary<(Guid Session, string Key), StatisticsService> _cardHistory = new();
    private readonly StatisticsService _wifiRates = new(900);
    private readonly Queue<double> _wifiCounts = new();
    private readonly Guid _wifiId = Guid.NewGuid();
    private Guid? _sourceOverride;
    private Guid? _lastSource;
    private Task _localWork = Task.CompletedTask;
    private AdapterSample[] _localCards = [];
    private string? _localDefault;
    private string? _localCardChoice;
    private List<NetworkConnectionItem>? _localConnections;
    private long _nextLocalDetails;
    private sealed record CardChoice(string? Key, string Caption)
    {
        public override string ToString() => Caption;
    }

    private void ConfigureSources()
    {
        _statsClient.SelectionChangeCommitted += (_, _) =>
        {
            if (_statsClient.SelectedItem is not ClientChoice choice) return;
            bool isClient = _clients.Any(c => c.SessionId == choice.Session);
            _sourceOverride = isClient ? null : choice.Session;
            if (isClient)
            {
                _preferredSession = choice.Session;
                if (!_devices.Rows.Any(row => Equals(row.Key, choice.Session))) _deviceFilter.Clear();
                RefreshDevices();
                if (_devicesGrid.CurrentRow is { } current) _devicesGrid.FirstDisplayedScrollingRowIndex = current.Index;
            }
            RefreshStatisticsTab();
        };
        _statsAdapter.SelectionChangeCommitted += (_, _) =>
        {
            if ((_statsClient.SelectedItem as ClientChoice)?.Session == Guid.Empty)
            {
                _localCardChoice = (_statsAdapter.SelectedItem as CardChoice)?.Key;
                ShowServerRates();
                _nextLocalDetails = 0;
            }
            RefreshStatisticsTab();
        };
        _wifiDetails.Click += (_, _) => OpenWifiStatistics(_wireless.SelectedKey);
        _wifiTotals.Click += (_, _) => OpenWifiStatistics(_wifiId);
        _wifiGrid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) OpenWifiStatistics(_wireless.SelectedKey); };
        _overviewGrid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0 || _overview.SelectedKey is not Guid id) return;
            if (_clients.Any(c => c.SessionId == id))
            {
                _sourceOverride = null;
                _preferredSession = id;
                _deviceFilter.Clear();
                RefreshDevices();
                _tabs.SelectedTab = _statsTab;
            }
            else OpenWifiStatistics(id);
        };
    }

    private void OpenWifiStatistics(object? id)
    {
        _sourceOverride = id is Guid key ? key : _wifiId;
        RefreshSourceChoices();
        _tabs.SelectedTab = _statsTab;
        RefreshStatisticsTab();
    }

    private void StartLocalMeasurement()
    {
        if (!_closing && _localWork.IsCompleted) _localWork = MeasureLocalAsync();
    }

    private async Task MeasureLocalAsync()
    {
        // Đọc TCP/UDP độc lập với việc có card mạng hoặc ping được gateway.
        var activity = RequestActivityAsync();
        try
        {
            var result = await Task.Run(() =>
            {
                var items = NetworkInfoService.GetAllAdapters();
                var primary = AdapterSampler.Preferred(items);
                var cards = _localSampler.Measure(items);
                return (cards, preferred: cards.FirstOrDefault(c => c.Name == primary?.Name)?.Key);
            });
            if (_closing) return;
            ObserveLocalCards(result.cards, result.preferred);
            if (Environment.TickCount64 < _nextLocalDetails) return;
            _nextLocalDetails = Environment.TickCount64 + 5000;
            var current = SelectedLocalCard;
            if (current != null && current.Gateway != "N/A")
            {
                long ping = await NetworkInfoService.PingHostAsync(current.Gateway, 900);
                if (!_closing && _cardHistory.TryGetValue((Guid.Empty, current.Key), out var history)) history.AddPing(ping);
            }
        }
        catch (Exception ex)
        {
            if (_closing) return;
            _localCards = [];
            UpdateCards(Guid.Empty, _localCards);
            ShowServerRates();
            _localOverview.Text = $"Chưa đọc được card mạng • {ex.Message}";
        }
        finally { await activity; }
    }

    private AdapterSample? SelectedLocalCard =>
        _localCards.FirstOrDefault(c => c.Key == (_localCardChoice ?? _localDefault));

    internal void ObserveLocalCards(AdapterSample[] cards, string? preferred)
    {
        _localCards = cards;
        _localDefault = preferred ?? cards.FirstOrDefault()?.Key;
        if (!cards.Any(c => c.Key == _localCardChoice)) _localCardChoice = null;
        UpdateCards(Guid.Empty, cards);
        ShowServerRates();
    }

    private void ShowServerRates()
    {
        var card = SelectedLocalCard;
        // Mẫu đầu chỉ là mốc bộ đếm. Chờ mẫu tiếp theo để phân biệt chưa đo được với 0 B/s.
        bool ready = card != null && _cardHistory.TryGetValue((Guid.Empty, card.Key), out var history)
            && history.Bandwidth.Count >= 2;
        _serverDownload.Text = ready ? FormatHelper.FormatSpeed(card!.Reading.DownloadBps) : "—";
        _serverUpload.Text = ready ? FormatHelper.FormatSpeed(card!.Reading.UploadBps) : "—";
        _localOverview.Text = card == null ? "Không có card mạng đang hoạt động"
            : $"Card đo  {card.Name}    •    IP  {card.Ip}" + (ready ? "" : "    •    Đang lấy mẫu…");
    }

    internal void ShowServerConnections(List<NetworkConnectionItem>? connections)
    {
        _localConnections = connections;
        _serverConnectionCount.Text = connections?.Count.ToString("N0") ?? "—";
    }

    private void UpdateCards(Guid session, AdapterSample[] cards)
    {
        foreach (var key in _cardHistory.Keys.Where(k => k.Session == session && !cards.Any(a => a.Key == k.Key)).ToList())
            _cardHistory.Remove(key);
        foreach (var card in cards)
        {
            var key = (session, card.Key);
            if (!_cardHistory.TryGetValue(key, out var history)) _cardHistory[key] = history = new(300);
            var prior = history.Bandwidth.LastOrDefault();
            var next = card.Reading;
            if (prior.Time == next.Time) continue;
            if (prior.Time > next.Time || next.TotalDownloadedBytes < prior.TotalDownloadedBytes ||
                next.TotalUploadedBytes < prior.TotalUploadedBytes) history.Reset();
            history.AddBandwidth(next);
        }
    }

    private void UpdateAdapterHistories(IReadOnlyList<ClientSnapshot> clients)
    {
        foreach (var key in _cardHistory.Keys.Where(k => k.Session != Guid.Empty && clients.All(c => c.SessionId != k.Session)).ToList())
            _cardHistory.Remove(key);
        foreach (var c in clients) UpdateCards(c.SessionId, c.Telemetry?.OtherAdapters ?? []);
    }

    private static void FillChoices<T>(ComboBox box, List<T> choices, int index) where T : class
    {
        if (box.DroppedDown) return;
        if (!box.Items.Cast<T>().SequenceEqual(choices))
        {
            box.BeginUpdate();
            box.Items.Clear();
            box.Items.AddRange(choices.ToArray());
            box.EndUpdate();
        }
        if (box.SelectedIndex != index) box.SelectedIndex = index;
    }

    private void RefreshSourceChoices()
    {
        var choices = _clients.Select(c => new ClientChoice(c.SessionId, $"Client • {c.DisplayName} • {c.IpAddress}")).ToList();
        choices.Add(new(Guid.Empty, "Máy chủ (máy này)"));
        choices.Add(new(_wifiId, "Hotspot • Toàn điểm phát"));
        foreach (var visit in _visits.Values.Concat(_departed.Where(v => v.Id == _sourceOverride)))
        {
            var peer = visit.Peer;
            string address = peer.Ip == "—" ? peer.Mac : peer.Ip;
            string status = _visits.ContainsValue(visit) ? "Wi-Fi" : "Đã rời";
            choices.Add(new(visit.Id, $"{status} • {peer.Name} ({address})"));
        }
        if (_sourceOverride.HasValue && choices.All(c => c.Session != _sourceOverride)) _sourceOverride = null;
        Guid session = _sourceOverride ?? _selectedClient?.SessionId ?? Guid.Empty;
        FillChoices(_statsClient, choices, choices.FindIndex(c => c.Session == session));
    }

    private void RefreshStatisticsTab()
    {
        if (_statsClient.SelectedItem is not ClientChoice choice) return;
        var id = choice.Session;
        var client = _clients.FirstOrDefault(c => c.SessionId == id);
        var t = client?.Telemetry;
        var cards = id == Guid.Empty ? _localCards : t?.OtherAdapters ?? [];
        var selectedKey = id == Guid.Empty ? _localCardChoice :
            _lastSource == id ? (_statsAdapter.SelectedItem as CardChoice)?.Key : null;
        _lastSource = id;
        var options = cards.Select(a => new CardChoice(a.Key, $"{a.Name} ({a.Ip})")).ToList();
        bool wifi = id != Guid.Empty && client == null;
        string first = wifi ? "Windows Mobile Hotspot" : id == Guid.Empty
            ? "Tự động • " + (_localCards.FirstOrDefault(a => a.Key == _localDefault)?.Name ?? "Đang chờ")
            : "Chính • " + (t?.AdapterName ?? "Đang chờ");
        options.Insert(0, new(null, first));
        FillChoices(_statsAdapter, options, Math.Max(0, options.FindIndex(a => a.Key == selectedKey)));
        _statsAdapter.Enabled = options.Count > 1;
        var rows = new List<MonitorRow>();
        void Metric(string key, object? value) => rows.Add(new(key, key, value ?? "—"));
        _statsBandwidthPlot.Plot.Clear();
        _statsPingPlot.Plot.Clear();
        foreach (var plot in new[] { _statsBandwidthPlot.Plot, _statsPingPlot.Plot })
        {
            plot.HideLegend();
            plot.XLabel("");
            plot.YLabel("");
            plot.Axes.SetLimits(0, 1, 0, 1);
            plot.Axes.Left.TickGenerator = new ScottPlot.TickGenerators.NumericAutomatic();
        }
        _statsGroup.Text = "Thống kê trong phiên";
        _bandwidthHistory.Text = "Băng thông";
        _pingHistory.Text = "Ping";
        if (wifi) WifiStatistics(id, Metric);
        else
        {
            var a = cards.FirstOrDefault(x => x.Key == (selectedKey ?? (id == Guid.Empty ? _localDefault : null)));
            var history = a == null ? (client == null ? null : _statisticsByClient.GetValueOrDefault(client.ClientId))
                : _cardHistory.GetValueOrDefault((id, a.Key));
            if (history != null)
            {
                string card = a?.Name ?? t?.AdapterName ?? "—";
                string ip = a?.Ip ?? t?.LocalIp ?? "—";
                string gateway = a?.Gateway ?? t?.Gateway ?? "—";
                string mode = id == Guid.Empty ? "Máy chủ" : a != null ? "Card phụ của Client" :
                    t?.Automatic == true ? "Card chính tự động" : t?.Automatic == false ? "Card chính chọn tay" : "Card chính";
                bool otherRoute = t?.RouteIp != null && ip != t.RouteIp;
                _lblStatsClient.Text = $"{mode} • {card} • {ip}    |    " + (otherRoute
                    ? $"Đường ra Internet qua IP khác ({t!.RouteIp}). Chỉ đo card đã chọn."
                    : "Lưu lượng riêng của card. TCP/UDP tính trên toàn máy.");
                BandwidthStatistics(history, Metric);
                Metric("Card đo", card);
                Metric("Nguồn đo tốc độ", a != null ? "IPStatistics" : t?.CounterSource);
                if (client != null) Metric("IP ra Internet", t?.RouteIp);
                Metric("IP / Subnet mask", ip + " / " + (a?.Mask ?? t?.SubnetMask));
                Metric("Gateway", gateway);
                Metric("DNS", a?.Dns ?? t?.Dns);
                Metric("MAC", a?.Mac ?? t?.MacAddress);
                Metric("Mô tả", a?.Description ?? t?.AdapterDescription);
                long speed = a?.Speed ?? t?.LinkSpeedBits ?? 0;
                Metric("Tốc độ liên kết", speed > 0 ? FormatHelper.FormatBits(speed) : "—");
                Metric("TCP/UDP toàn máy", client == null ? _localConnections?.Count : t?.ConnectionCount);
                Metric("Cổng TCP LISTEN", client == null ? _localConnections?.Where(row =>
                    row.Protocol.StartsWith("TCP") && row.State == "LISTEN").Select(row => row.LocalPort).Distinct().Count() : t?.ListeningPortCount);
                if (a != null && client != null) _pingHistory.Text = "Card phụ • Client chỉ gửi ping của card chính";
                else
                {
                    _pingHistory.Text = gateway == "N/A" && client == null ? "Chưa có gateway để đo ping"
                        : $"Ping tới {(gateway == "N/A" ? "8.8.8.8" : gateway)}";
                    PingStatistics(history, Metric);
                }
            }
            else
            {
                _lblStatsClient.Text = "Đang chờ thông tin card mạng…";
                Metric("Trạng thái", "Chưa có số đo");
            }
        }
        _stats.Show(rows);
        _statsGrid.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders);
        _statsBandwidthPlot.Refresh();
        _statsPingPlot.Refresh();
    }

    private void BandwidthStatistics(StatisticsService history, Action<string, object?> metric, bool wifi = false)
    {
        var summary = history.GetSummary();
        var last = history.Bandwidth.LastOrDefault();
        metric("Khoảng thời gian đo", Duration(summary.Duration));
        metric("Số mẫu băng thông", summary.SampleCount);
        if (summary.SampleCount > history.Bandwidth.Count)
            metric("Biểu đồ gần nhất", $"{history.Bandwidth.Count} mẫu");
        string download = wifi ? "Tải xuống" : "Nhận";
        string upload = wifi ? "Tải lên" : "Gửi";
        if (wifi)
        {
            metric("Tải xuống hiện tại", FormatHelper.FormatSpeed(last.DownloadBps));
            metric("Tải lên hiện tại", FormatHelper.FormatSpeed(last.UploadBps));
            metric("Đã tải xuống trong phiên", FormatHelper.FormatSize(last.TotalDownloadedBytes));
            metric("Đã tải lên trong phiên", FormatHelper.FormatSize(last.TotalUploadedBytes));
        }
        else
        {
            metric("Nhận / gửi hiện tại", FormatHelper.FormatSpeed(last.DownloadBps) + " / " + FormatHelper.FormatSpeed(last.UploadBps));
            metric("Tổng nhận / gửi phiên", FormatHelper.FormatSize(last.TotalDownloadedBytes) + " / " + FormatHelper.FormatSize(last.TotalUploadedBytes));
        }
        metric($"{download} trung bình", FormatHelper.FormatSpeed(summary.DownloadAvg));
        metric($"{download} cao nhất", FormatHelper.FormatSpeed(summary.DownloadMax));
        metric($"{upload} trung bình", FormatHelper.FormatSpeed(summary.UploadAvg));
        metric($"{upload} cao nhất", FormatHelper.FormatSpeed(summary.UploadMax));
        metric("Cập nhật mẫu", last.Time.ToString("HH:mm:ss"));
        if (history.Bandwidth.Count == 0) return;
        var plot = _statsBandwidthPlot.Plot;
        var down = plot.Add.Signal(history.Bandwidth.Select(b => b.DownloadBps / 1024.0).ToArray());
        down.LegendText = download;
        down.Color = ScottPlot.Color.FromHex("#0078D7");
        var up = plot.Add.Signal(history.Bandwidth.Select(b => b.UploadBps / 1024.0).ToArray());
        up.LegendText = upload;
        up.Color = ScottPlot.Color.FromHex("#107C41");
        plot.ShowLegend(ScottPlot.Alignment.UpperRight);
        plot.XLabel("Mẫu đo");
        plot.YLabel("KB/s");
        plot.Axes.AutoScale();
    }

    private void PingStatistics(StatisticsService history, Action<string, object?> metric)
    {
        var summary = history.GetSummary();
        metric("Ping gửi / nhận", $"{summary.PingSent} / {summary.PingReceived}");
        metric("Tỷ lệ mất gói", summary.PingSent > 0 ? $"{summary.PacketLossPercent:F1}%" : "—");
        metric("Ping nhỏ / TB / lớn", summary.PingAvg.HasValue ? $"{summary.PingMin} / {summary.PingAvg:F1} / {summary.PingMax} ms" : "—");
        metric("Độ dao động (Jitter)", summary.Jitter.HasValue ? $"{summary.Jitter:F1} ms" : "—");
        Series(_statsPingPlot, history.Pings.Where(p => p >= 0).Select(p => (double)p), "ms", "Lần ping thành công");
    }

    private static void Series(ScottPlot.WinForms.FormsPlot view, IEnumerable<double> values, string unit, string axis)
    {
        var plot = view.Plot;
        plot.HideLegend();
        plot.XLabel(axis);
        plot.YLabel(unit);
        var data = values.ToArray();
        if (data.Length == 0) return;
        if (unit == "Thiết bị") plot.Axes.Left.TickGenerator = new ScottPlot.TickGenerators.NumericFixedInterval(1);
        var series = plot.Add.Signal(data);
        series.MarkerSize = data.Length <= 60 ? 5 : 0;
        plot.Axes.AutoScale();
    }

    private void ResetWifiSeries()
    {
        _wifiRates.Reset();
        _wifiCounts.Clear();
    }

    private static string BandText(string? band) => band switch
    {
        "TwoPointFourGigahertz" => "2,4 GHz",
        "FiveGigahertz" => "5 GHz",
        "SixGigahertz" => "6 GHz",
        "Auto" => "Tự động",
        _ => band ?? "—"
    };

    private void WifiStatistics(Guid id, Action<string, object?> metric)
    {
        if (id == _wifiId)
        {
            _statsGroup.Text = "Toàn điểm phát Wi-Fi";
            _lblStatsClient.Text = _wifi is { On: true } ? "Toàn Hotspot • Tải xuống là dữ liệu các thiết bị nhận. Tải lên là dữ liệu các thiết bị gửi."
                : _wifi == null ? _lastWifiError ?? "Đang đọc Hotspot…" : "Hotspot đang tắt.";
            _bandwidthHistory.Text = "Tổng lưu lượng trên card phát";
            _pingHistory.Text = "Số thiết bị kết nối Hotspot";
            metric("Trạng thái", _wifi == null ? "Chưa đọc được" : _wifi.On ? "Đang phát" : "Đã tắt");
            metric("Tên mạng", _wifi?.Ssid);
            metric("Băng tần cấu hình", BandText(_wifi?.Band));
            metric("Mạng chia sẻ", _wifi?.Upstream);
            metric("Thiết bị / giới hạn", _wifi == null ? "—" : $"{_wifi.ReportedCount ?? (uint)_visits.Count} / {_wifi.Limit}");
            metric("Card phát", _wifi?.Rate?.Adapter);
            metric("IPv4 card phát", _wifi?.Rate?.Ip);
            metric("Có số đo từ app", $"{_wifiLinks.Count}/{_visits.Count} thiết bị");
            metric("Chặn Internet từng máy", "API Hotspot hiện tại không hỗ trợ");
            if (_wifiRates.Bandwidth.Count > 0)
            {
                metric("Phạm vi", "Toàn card phát, gồm cả lưu lượng nội bộ");
                BandwidthStatistics(_wifiRates, metric, wifi: true);
            }
            else
            {
                _bandwidthHistory.Text = "Chưa có mẫu từ card phát";
                metric("Lưu lượng", _wifi?.On == true ? _wifi.Traffic : "—");
            }
            Series(_statsPingPlot, _wifiCounts, "Thiết bị", "Mẫu quan sát");
            return;
        }

        var visit = _visits.Values.FirstOrDefault(v => v.Id == id);
        bool active = visit != null;
        visit ??= _departed.FirstOrDefault(v => v.Id == id);
        if (visit == null) { _lblStatsClient.Text = "Lượt theo dõi đã hết hạn."; return; }
        var peer = visit.Peer;
        var link = active ? _wifiLinks.GetValueOrDefault(id) : null;
        _statsGroup.Text = "Thiết bị qua Hotspot";
        _lblStatsClient.Text = link == null ? "Chưa có số đo riêng cho thiết bị này. Chọn Hotspot • Toàn điểm phát để xem tổng."
            : $"Client {link.Client.DisplayName} • Card {link.Name} • Số đo của ứng dụng trong phiên đo của card.";
        metric("Tên thiết bị", peer.Name);
        metric("Trạng thái", active ? "Đang kết nối" : "Đã rời");
        metric("Địa chỉ MAC", peer.Mac);
        metric("Địa chỉ IPv4", peer.Ip);
        if (peer.AdditionalIps != "—") metric("IPv4 khác", peer.AdditionalIps);
        metric("Địa chỉ IPv6", peer.Ipv6);
        metric("Tên mạng", visit.Ssid);
        metric("Băng tần cấu hình", BandText(visit.Band));
        metric("Phát hiện", visit.First.ToString("dd/MM HH:mm:ss"));
        metric("Lần cuối thấy", visit.Last.ToString("dd/MM HH:mm:ss"));
        metric("Thời gian quan sát", Duration(visit.Last - visit.First));
        metric("Số lần quan sát", visit.Observations);
        metric("Lượt cùng MAC đã ghi", _departed.Concat(_visits.Values).Count(x => x.Peer.Mac == peer.Mac));
        metric("Client trùng thông tin", link?.Client.DisplayName ?? "Chưa có dữ liệu Client khớp");
        metric("Chặn Internet từng máy", "API Hotspot hiện tại không hỗ trợ");
        _pingHistory.Text = "Số thiết bị trên toàn Hotspot trong cùng thời gian";
        Series(_statsPingPlot, visit.History.Select(h => (double)h.Devices), "Thiết bị", "Lần quan sát");
        if (link != null)
        {
            var history = link.Secondary is { } card
                ? _cardHistory.GetValueOrDefault((link.Client.SessionId, card.Key))
                : _statisticsByClient.GetValueOrDefault(link.Client.ClientId);
            metric("Card đo", link.Name);
            metric("Lưu lượng cá nhân", "Ứng dụng Client • toàn card, có thể gồm cả thời gian trước khi vào Wi-Fi");
            _bandwidthHistory.Text = "Băng thông card Wi-Fi do Client báo";
            if (history != null) BandwidthStatistics(history, metric, wifi: true);
        }
        else
        {
            metric("Lưu lượng cá nhân", "API Hotspot không cung cấp số byte từng máy");
            _bandwidthHistory.Text = "Thời gian đã quan sát thiết bị trong lượt này";
            Series(_statsBandwidthPlot, visit.History.Select(h => h.Seconds), "Giây", "Lần quan sát");
        }
    }
}

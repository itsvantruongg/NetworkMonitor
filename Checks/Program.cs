extern alias client;

using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using NetworkMonitor;
using Client = client::NetworkMonitor;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Contains("--ui"))
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Render(new Client.LoginDialog());
            Render(new Client.ClientForm());
            Render(new ServerForm());
            return;
        }
        if (args.Contains("--wifi-read"))
        {
            var state = new HotspotService().ExecuteAsync(WifiCommand.Read, "", "").GetAwaiter().GetResult();
            Console.WriteLine($"Hotspot active={state.On}, clients={state.Peers.Length}, limit={state.Limit}");
            return;
        }
        RunAsync().GetAwaiter().GetResult();
    }

    private static void Check(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException(label);
        Console.WriteLine("OK  " + label);
    }

    private static async Task WaitFor(Func<bool> condition, string label)
    {
        for (int i = 0; i < 100 && !condition(); i++) await Task.Delay(50);
        Check(condition(), label);
    }

    private static X509Certificate2 TempCertificate(bool server)
    {
        using var cert = DeviceCertificate.Create(server, "LocalCheck");
        return new X509Certificate2(cert.Export(X509ContentType.Pkcs12));
    }

    private static async Task RunAsync()
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(40));
        using var host = TempCertificate(true);
        using var peer = TempCertificate(false);
        using var other = TempCertificate(false);
        string pin = DeviceCertificate.Pin(peer);
        var root = Path.Combine(AppContext.BaseDirectory, "Checks-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string oldPin = new string('A', 64);
        File.WriteAllText(Path.Combine(root, "allowed.json"),
            System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, string> { [oldPin] = "Old" }));
        var trust = new TrustedClients(root);
        Check(trust.Find(oldPin) == "Old" && trust.List().Single().Value.ApprovedAt == null,
            "old approvals load without inventing dates");
        trust.Save(pin, "Approved");
        var saved = new TrustedClients(root);
        Check(saved.Find(pin) == "Approved" && saved.Find(oldPin) == "Old"
            && saved.List().Single(k => k.Key == pin).Value.ApprovedAt != null, "trust list and approval dates persist");
        TestPages();
        Check(!DeviceCertificate.ValidFor(peer, true, DateTime.Now) &&
            !DeviceCertificate.ValidFor(peer, false, DateTime.Now.AddYears(2)), "role and expiry enforced");
        Check(!SecureChannel.Valid(new ClientTelemetry { Connections = null! }) &&
            !SecureChannel.Valid(new ClientTelemetry { DownloadBytesPerSecond = -1 }), "invalid telemetry rejected");
        var header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, SecureChannel.MaximumBytes + 1);
        try
        {
            await SecureChannel.ReadAsync(new MemoryStream(header), deadline.Token);
            throw new InvalidOperationException("oversize");
        }
        catch (InvalidDataException) { Check(true, "size rejected before payload allocation"); }
        var peerInfo = new WifiPeer("Example", "192.0.2.1", "02:00:00:00:00:AA");
        var online = new ClientSnapshot
        {
            IpAddress = "192.0.2.1",
            Telemetry = new ClientTelemetry { MacAddress = "02-00-00-00-00-aa" }
        };
        Check(ServerForm.Match(peerInfo, new[] { online }) == online, "merge matching Wi-Fi record");
        Check(ServerForm.Match(peerInfo with { Ip = "192.0.2.2" }, new[] { online }) == null &&
            ServerForm.Match(peerInfo, new[] { online, online }) == null, "ambiguous peers kept separate");
        var restricted = ServerForm.ParseScope(IPAddress.Parse("192.0.2.1"), 24, "192.0.2.30");
        Check(restricted.Contains(IPAddress.Parse("192.0.2.30")) &&
            !restricted.Contains(IPAddress.Parse("192.0.2.31")), "single authorized address");
        try
        {
            ServerForm.ParseScope(IPAddress.Parse("192.0.2.1"), 24, "192.0.3.0/24");
            throw new InvalidOperationException("foreign scope");
        }
        catch (ArgumentException) { Check(true, "foreign subnet rejected"); }
        var local = IPAddress.Loopback;
        var source = ServerForm.ParseScope(local, 32, "127.0.0.1");
        try { ServerForm.ParseScope(local, 32, "0.0.0.0/0"); throw new InvalidOperationException("scope"); }
        catch (ArgumentException) { Check(true, "overbroad source rejected"); }
        var picker = new TcpListener(local, 0);
        picker.Start();
        int port = ((IPEndPoint)picker.LocalEndpoint).Port;
        picker.Stop();
        await using var server = new NetworkServer();
        Check(!server.HasListener, "server starts offline");
        server.Start(local, port, source, host, trust);
        var capture = ClientSample(1, 673);
        Task Connect(X509Certificate2 cert, string? hostPin = null, CancellationToken? end = null) =>
            new Client.ClientConnectionService().RunAsync(
                new Client.LoginInfo("Untrusted name", "127.0.0.1", port, hostPin ?? DeviceCertificate.Pin(host)),
                cert, () => cert == peer ? capture : new Client.ClientTelemetry { PingMs = 9 }, Console.WriteLine, end ?? deadline.Token);
        try
        {
            await Connect(peer, new string('0', 64)).WaitAsync(TimeSpan.FromSeconds(5));
            Check(server.GetClients().Count == 0, "wrong server pin");
            using var unauthorized = new CancellationTokenSource(1500);
            await Connect(other, end: unauthorized.Token);
            Check(server.GetClients().Count == 0, "unapproved client");
            var first = Connect(peer);
            await WaitFor(() => server.GetClients().FirstOrDefault()?.Telemetry?.PingMs == 7, "approved telemetry");
            await WaitFor(() => server.GetClients().Single().Telemetry?.Connections.Count == 673, "673 connections sent over TLS");
            var original = server.GetClients().Single();
            Check(original.Telemetry!.Connections.Last().ProcessId == 672 && original.Telemetry.Dns == "192.0.2.53" &&
                original.Telemetry.SubnetMask == "255.255.255.0", "last page, DNS and mask");
            Check(original.MachineName == "Approved" && original.ReportedName == "Untrusted name" && original.ClientId == pin, "identity from certificate");
            await Connect(peer).WaitAsync(TimeSpan.FromSeconds(4));
            Check(server.GetClients().Single().SessionId == original.SessionId, "duplicate session rejected");
            await server.DisconnectAsync(pin, original.SessionId);
            await first.WaitAsync(TimeSpan.FromSeconds(4));
            var next = Connect(peer);
            await WaitFor(() => server.GetClients().Count == 1, "reconnect");
            await server.DisconnectAsync(pin, original.SessionId);
            Check(server.GetClients().Count == 1, "stale command cannot close replacement");
            trust.Save(DeviceCertificate.Pin(other), "Other");
            using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var second = Connect(other, end: stop.Token);
            await WaitFor(() => server.GetClients().Count == 2, "parallel devices");
            await server.RevokeAsync(trust, pin);
            await next.WaitAsync(TimeSpan.FromSeconds(4));
            Check(server.GetClients().Single().MachineName == "Other" && new TrustedClients(root).Find(pin) == null,
                "revocation isolated and persisted");
            using var pending = new TcpClient();
            await pending.ConnectAsync(local, port, deadline.Token);
            await server.StopAsync().WaitAsync(TimeSpan.FromSeconds(4));
            stop.Cancel();
            await second;
            Check(!server.HasListener && server.GetClients().Count == 0, "shutdown drains active and pending sessions");
            server.Start(local, port, source, host, trust);
            await server.StopAsync();
            Check(true, "listener released and restarted");
            server.Start(local, port, source, host, trust);
            using var rejected = new CancellationTokenSource(1500);
            await Connect(peer, end: rejected.Token);
            Check(server.GetClients().Count == 0, "revoked client refused after restart");
            await server.StopAsync();
        }
        finally
        {
            deadline.Cancel();
            await server.StopAsync();
            File.Delete(Path.Combine(root, "allowed.json"));
            Directory.Delete(root);
        }
    }

    private static Client.ClientTelemetry ClientSample(long sequence, int count) => new()
    {
        Published = new(sequence, 0, count, DateTime.Now),
        ConnectionCount = count, Dns = "192.0.2.53", SubnetMask = "255.255.255.0", PingMs = 7,
        Connections = Enumerable.Range(0, count).Select(i => new Client.NetworkConnectionItem
            { ProcessId = i, ProcessName = $"Test{sequence}", LocalPort = 1234 }).ToList()
    };

    private static void TestPages()
    {
        var sender = new Client.ConnectionPageSender();
        var receiver = new ConnectionAssembler();
        ClientTelemetry Read(Client.ClientTelemetry sample)
        {
            var packet = new Client.NetworkPacket { Type = "Telemetry", Telemetry = sender.Next(sample) };
            var bytes = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(packet, Client.NetworkProtocol.JsonOptions);
            var data = System.Text.Json.JsonSerializer.Deserialize<NetworkPacket>(bytes, NetworkProtocol.JsonOptions)!.Telemetry!;
            if (bytes.Length > SecureChannel.MaximumBytes || !SecureChannel.Valid(data)) throw new InvalidDataException();
            return data;
        }

        var maximal = ClientSample(1, NetworkProtocol.PageSize) with
        {
            Dns = new string('ộ', 512), AdapterDescription = new string('ộ', 512),
            ListeningPortCount = NetworkProtocol.MaxPorts, TcpListeningPorts = Enumerable.Range(50000, NetworkProtocol.MaxPorts).ToList()
        };
        foreach (var item in maximal.Connections)
        {
            item.ProcessName = new string('ộ', 256);
            item.Protocol = new string('ộ', 12);
            item.State = new string('ộ', 32);
            item.LocalAddress = item.RemoteAddress = new string('ộ', 64);
        }
        var page = new Client.ConnectionPageSender().Next(maximal);
        Check(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(
            new Client.NetworkPacket { Type = "Telemetry", Telemetry = page },
            Client.NetworkProtocol.JsonOptions).Length <= SecureChannel.MaximumBytes,
            "escaped Unicode page with port inventory fits frame limit");

        var first = ClientSample(1, 10);
        var second = ClientSample(2, 501);
        var empty = ClientSample(3, 0);
        var prior = receiver.Accept(Read(first));
        var pending = Read(second);
        var updating = receiver.Accept(pending);
        Check(updating.Connections.Count == 10 && updating.Page?.Offset == NetworkProtocol.PageSize,
            "only publish complete snapshots");
        Check(!SecureChannel.Valid(pending with { Page = pending.Page! with { Offset = int.MaxValue } })
            && !SecureChannel.Valid(pending with { Dns = new string('x', 513) }), "metadata bounds");
        foreach (var bad in new[] { pending, pending with { Page = pending.Page! with { Offset = 320 } },
                     pending with { Page = pending.Page! with { Offset = 160, Sequence = 9 } } })
        {
            try { receiver.Accept(bad); throw new InvalidOperationException("out of order"); }
            catch (InvalidDataException) { }
        }
        Check(true, "duplicate, skipped and interleaved pages rejected");
        while (sender.HasMore) updating = receiver.Accept(Read(empty));
        Check(updating.Connections.Count == 501 && updating.Connections.All(r => r.ProcessName == "Test2") &&
            prior.Connections.Count == 10, "new captures cannot mix with a pending table");
        Check(receiver.Accept(Read(empty)).Published?.Total == 0 && receiver.Accept(Read(empty)).Connections.Count == 0,
            "empty table clears old results and survives heartbeat");
        var many = ClientSample(4, NetworkProtocol.MaxConnections + 17);
        do { updating = receiver.Accept(Read(many)); } while (sender.HasMore);
        Check(updating.Connections.Count == NetworkProtocol.MaxConnections && updating.Published?.Total == many.ConnectionCount,
            "bounded table with true total");
        Check(receiver.Accept(Read(new())).Published == null, "unavailable measurement clears prior rows");
    }

    private static void Render(Form form)
    {
        using (form)
        {
            var tabs = form.Controls.Find("_tabs", true).FirstOrDefault() as TabControl;
            if (tabs != null) Check(tabs.TabPages.Count == 6, "six admin tabs");
            // Chỉ kết xuất cây giao diện, không kích hoạt Shown của ứng dụng thật.
            using var preview = new Form
            {
                ClientSize = form.ClientSize, Font = form.Font, ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual, Location = new Point(-12000, -12000), Opacity = 0
            };
            using var layout = new Panel { Size = form.ClientSize, Dock = DockStyle.Fill };
            layout.SuspendLayout();
            layout.Controls.AddRange(form.Controls.Cast<Control>().ToArray());
            preview.Controls.Add(layout);
            layout.ResumeLayout(true);
            preview.Show();
            preview.PerformLayout();
            if (form is ServerForm server) TestMonitoring(server, layout, tabs!);
            for (int i = 0; i < (tabs?.TabCount ?? 1); i++)
            {
                if (tabs != null) tabs.SelectedIndex = i;
                Application.DoEvents();
                using var image = new Bitmap(layout.Width, layout.Height);
                layout.DrawToBitmap(image, layout.ClientRectangle);
                Check(layout.Width > 500 && layout.Height > 300 && Usable(layout), $"layout {form.Name}/{i}");
                string file = Path.Combine(AppContext.BaseDirectory, $"{form.Name}-{i}.png");
                image.Save(file, System.Drawing.Imaging.ImageFormat.Png);
                Console.WriteLine(file);
            }
            if (form is Client.LoginDialog)
            {
                string sample = string.Concat(Enumerable.Repeat("0123456789ABCDEF", 4));
                foreach (string field in new[] { "_myPin", "_serverPin" })
                {
                    var box = (TextBox)layout.Controls.Find(field, true).Single();
                    int width = TextRenderer.MeasureText(sample, box.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
                    Check(width + 6 <= box.ClientSize.Width, $"64-character fingerprint {field} ({width} / {box.ClientSize.Width})");
                }
                return;
            }
            var minimum = new Size(form.MinimumSize.Width - form.Width + form.ClientSize.Width,
                form.MinimumSize.Height - form.Height + form.ClientSize.Height);
            foreach (var size in new[] { new Size(1080, 600), minimum, new Size(1600, 960) })
            {
                preview.ClientSize = size;
                for (int i = 0; i < (tabs?.TabCount ?? 1); i++)
                {
                    if (tabs != null) tabs.SelectedIndex = i;
                    Application.DoEvents();
                    Check(Usable(layout), $"{size.Width}x{size.Height} {form.Name}/{i}");
                    if (i == 1 && form is ServerForm)
                    {
                        var details = (TabControl)layout.Controls.Find("_clientDetails", true).Single();
                        details.SelectedIndex = 1;
                        Application.DoEvents();
                        Check(Usable(layout), $"network details {size.Width}x{size.Height}");
                        details.SelectedIndex = 0;
                    }
                }
            }
        }
    }

    private static void TestMonitoring(ServerForm server, Panel layout, TabControl tabs)
    {
        T Find<T>(string name) where T : Control => (T)layout.Controls.Find(name, true).Single();
        var overview = Find<DataGridView>("_overviewGrid");
        var data = new ClientTelemetry
        {
            LocalIp = "192.0.2.5", AdapterName = "Wi-Fi", Dns = "192.0.2.53", AdapterDescription = "Card test",
            ConnectionCount = 650, Published = new(1, 0, 650, DateTime.Now),
            Connections = Enumerable.Range(1, 650).Select(i => new NetworkConnectionItem
            {
                ProcessName = i == 650 ? "=Demo" : "Process", ProcessId = i, LocalAddress = "192.0.2.5",
                LocalPort = i + 1000, RemoteAddress = i == 650 ? "2001:db8::1" : "192.0.2.50",
                RemotePort = 443, Protocol = i == 650 ? "TCPv6" : "UDP", State = i == 650 ? "ESTABLISHED" : "-"
            }).ToList()
        };
        var a = new ClientSnapshot
        {
            MachineName = "Máy A, bàn 1", UserName = "Alice", IpAddress = "192.0.2.1", SessionId = Guid.NewGuid(),
            ClientId = new string('A', 64), Telemetry = data, ConnectedAt = DateTime.Now, LastSeen = DateTime.Now
        };
        var b = new ClientSnapshot { MachineName = "=demo", UserName = "Bob", IpAddress = "192.0.2.2",
            ClientId = new string('B', 64), SessionId = Guid.NewGuid(), ConnectedAt = DateTime.Now, LastSeen = DateTime.Now };
        void Refresh() => server.UpdateDashboard([a, b]);
        Refresh();
        string[] exported = ServerForm.OverviewRows(overview);
        Check(exported.Length == 3 && exported[1].StartsWith("\"Máy A, bàn 1\",") &&
            exported[2].StartsWith("\"'=demo\","), "overview CSV, quoting and formula protection");
        Find<TextBox>("_overviewFilter").Text = "BÀN";
        Refresh();
        Check(overview.RowCount == 1 && ServerForm.OverviewRows(overview).Length == 2 &&
            Find<Label>("_lblDeviceCount").Text == "2", "filtered overview export leaves totals intact");
        Find<Button>("_clearOverview").PerformClick();

        tabs.SelectedIndex = 1;
        Refresh();
        var devices = Find<DataGridView>("_devicesGrid");
        var rows = Find<DataGridView>("_connectionsGrid");
        devices.CurrentCell = devices[0, 0];
        Check(rows.RowCount == 650 && Find<Label>("_lblSelectedInfo").Text.Contains("192.0.2.5"),
            "connection totals and separate adapter IP");
        rows.CurrentCell = rows[1, 99];
        rows.FirstDisplayedScrollingRowIndex = 95;
        var updated = new ClientSnapshot
        {
            MachineName = a.MachineName, SessionId = a.SessionId, ClientId = a.ClientId, UserName = a.UserName,
            IpAddress = a.IpAddress, Telemetry = data with { Connections = data.Connections.ToList() },
            ConnectedAt = a.ConnectedAt, LastSeen = DateTime.Now
        };
        server.UpdateDashboard([b, updated]);
        Check(rows.CurrentCellAddress.Y == 99 && rows.FirstDisplayedScrollingRowIndex == 95 && devices.CurrentCellAddress.Y == 1, "selection and scroll retained");
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        void SortByPid() => typeof(DataGridView).GetMethod("OnColumnHeaderMouseClick", flags)!.Invoke(rows,
            [new DataGridViewCellMouseEventArgs(1, -1, 0, 0, new MouseEventArgs(MouseButtons.Left, 1, 0, 0, 0))]);
        int pid = (int)rows.CurrentCell!.Value!;
        SortByPid();
        SortByPid();
        Refresh();
        Check((int)rows[1, 0].Value! == 650 && (int)rows.CurrentCell!.Value! == pid,
            "PID sorted numerically with selection retained across refresh");
        var search = Find<TextBox>("_connectionFilter");
        search.Text = "dEMo";
        Find<ComboBox>("_connectionProtocol").SelectedIndex = 1;
        Find<ComboBox>("_connectionState").SelectedIndex = 1;
        Refresh();
        Check(rows.RowCount == 1 && server.SelectedConnectionRows().Length == 2 &&
            server.SelectedConnectionRows()[1].Contains("'=Demo") && server.SelectedConnectionRows()[1].Contains("[2001:db8::1]:443"),
            "filtered CSV follows process, TCPv6, state and IPv6 endpoint");
        search.Text = "1650";
        Check(rows.RowCount == 1, "local port filter");
        search.Text = "no match";
        Check(rows.RowCount == 0 && !Find<Button>("_exportConnections").Enabled, "empty filter disables export");
        Find<Button>("_clearConnection").PerformClick();
        Check(rows.RowCount == 650, "reset all connection filters");
        Find<TextBox>("_deviceFilter").Text = "bob";
        Refresh();
        Check(devices.RowCount == 1 && !Find<Button>("_disconnect").Enabled && rows.RowCount == 0,
            "filter cannot redirect a disconnect");
        Find<Button>("_clearDevice").PerformClick();
        Check(rows.RowCount == 650, "restore preferred session after clearing filter");
        void Capture(string name)
        {
            Application.DoEvents();
            using var image = new Bitmap(layout.Width, layout.Height);
            layout.DrawToBitmap(image, layout.ClientRectangle);
            image.Save(Path.Combine(AppContext.BaseDirectory, name + ".png"), System.Drawing.Imaging.ImageFormat.Png);
        }
        Capture("Client-connections-sample");
        var details = Find<TabControl>("_clientDetails");
        details.SelectedIndex = 1;
        Check(Find<DataGridView>("_networkGrid").RowCount > 15 && Usable(layout), "adapter details and chart");
        Capture("Client-network-sample");
        details.SelectedIndex = 0;

        tabs.SelectedIndex = 2;
        var guest = new WifiPeer("Phone", "192.0.2.9", "02:00:00:00:00:99");
        var state = new WifiState(true, "Test", 8, [guest], "");
        server.ObserveWifi(state, DateTime.Now.AddSeconds(-5));
        Refresh();
        Find<TextBox>("_wifiFilter").Text = "00:99";
        Check(Find<DataGridView>("_wifiGrid").RowCount == 1, "hotspot MAC search");
        server.ObserveWifi(state with { Peers = [] }, DateTime.Now);
        Refresh();
        Check(Find<DataGridView>("_wifiGrid").RowCount == 0, "hotspot departure clears active table");
        Find<ComboBox>("_wifiMode").SelectedIndex = 1;
        Check(Find<DataGridView>("_wifiGrid").RowCount == 1 && overview.RowCount == 2, "history excluded from online totals");
        Find<Button>("_clearWifi").PerformClick();
        tabs.SelectedIndex = 3;
        Refresh();
        var switched = new ClientSnapshot
        {
            ClientId = a.ClientId, SessionId = a.SessionId, IpAddress = a.IpAddress,
            MachineName = a.MachineName, ConnectedAt = a.ConnectedAt, LastSeen = DateTime.Now,
            Telemetry = data with { AdapterName = "VPN", Timestamp = data.Timestamp.AddSeconds(1) }
        };
        server.UpdateDashboard([switched, b]);
        Check((int)Find<DataGridView>("_statsGrid")[1, 1].Value! == 1, "adapter change resets statistics");
        var picker = Find<ComboBox>("_statsClient");
        picker.SelectedIndex = 1;
        typeof(ComboBox).GetMethod("OnSelectionChangeCommitted", flags)!.Invoke(picker, [EventArgs.Empty]);
        Check(devices.CurrentCellAddress.Y == 1 && rows.RowCount == 0,
            "statistics picker selects the same Client in both tabs");
        tabs.SelectedIndex = 4;
        var inventory = (List<PortScanItem>)typeof(ServerForm).GetField("_lastScanResults", flags)!.GetValue(server)!;
        inventory.Add(new() { Port = 1010, Service = "Example", Status = PortStatus.Open });
        inventory.Add(new() { Port = 1011, Service = "Other", Status = PortStatus.Closed });
        Find<TextBox>("_txtScanFilter").Text = "exam";
        Check(server.PortRows(false).Length == 2 && server.PortRows(true).Length == 3, "port CSV scopes");
        Find<ComboBox>("_cmbScanStatus").SelectedIndex = 2;
        Check(!Find<Button>("_exportScan").Enabled && Find<Button>("_exportAllScan").Enabled, "port status filter");
        inventory.Clear();
        Find<Button>("_clearScan").PerformClick();

        tabs.SelectedIndex = 5;
        var root = Path.Combine(AppContext.BaseDirectory, "UI-" + Guid.NewGuid().ToString("N"));
        var trust = new TrustedClients(root);
        try
        {
            trust.Save(a.ClientId, a.MachineName);
            trust.Save(new string('C', 64), "Offline");
            typeof(ServerForm).GetField("_trust", flags)!.SetValue(server, trust);
            Refresh();
            var approved = Find<DataGridView>("_trustGrid");
            Find<ComboBox>("_trustMode").SelectedIndex = 1;
            Check(approved.RowCount == 1 && (string)approved[3, 0].Value! == a.ClientId, "online approvals");
            approved.CurrentCell = approved[0, 0];
            Find<TextBox>("_trustFilter").Text = "CCCCCC";
            Check(approved.RowCount == 0 && !Find<Button>("_revoke").Enabled, "hidden approval cannot be revoked");
            Find<ComboBox>("_trustMode").SelectedIndex = 2;
            Check(approved.RowCount == 1 && (string)approved[0, 0].Value! == "Offline", "pin search and offline filter");
            Find<Button>("_clearTrust").PerformClick();
        }
        finally
        {
            File.Delete(Path.Combine(root, "allowed.json"));
            Directory.Delete(root);
        }
        Find<ComboBox>("_auditMode").SelectedIndex = 3;
        Find<TextBox>("_auditFilter").Text = "rời";
        Check(Find<ListBox>("_audit").Items.Count == 1, "audit filters by event and keyword");
        Find<Button>("_clearAudit").PerformClick();
        tabs.SelectedIndex = 0;
    }

    private static bool Usable(Control parent)
    {
        var visible = parent.Controls.Cast<Control>().Where(c => c.Visible).ToArray();
        foreach (Control c in visible)
        {
            var overlap = visible.FirstOrDefault(other => other != c && other.Bounds.IntersectsWith(c.Bounds));
            bool cropped = c.Left < 0 || c.Top < 0 || c.Right > parent.ClientSize.Width + 2 ||
                c.Bottom > parent.ClientSize.Height + 2;
            bool small = c is Button or ComboBox or NumericUpDown or TextBox && (c.Height < 18 || c.Width < 42);
            if (overlap != null || cropped || small)
            {
                Console.WriteLine($"{c.Name} {c.Bounds} in {parent.Name} {parent.ClientRectangle}, overlap {overlap?.Name}");
                return false;
            }
            if (c is Panel or GroupBox or SplitContainer or TabControl or TabPage && !Usable(c)) return false;
        }
        return true;
    }
}

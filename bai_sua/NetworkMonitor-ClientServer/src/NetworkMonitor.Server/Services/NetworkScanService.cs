using System.Collections.Concurrent;
using System.Threading;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace NetworkMonitor.Server.Services;

public sealed record ScanPortResult(int Port, string State, long LatencyMs);

/// <summary>LAN discovery and per-device TCP scan. Use only on networks you administer or have permission to assess.</summary>
public static class NetworkScanService
{
    private static readonly int[] CommonPorts = { 20, 21, 22, 23, 25, 53, 80, 110, 135, 139, 143, 443, 445, 993, 995, 1433, 3306, 3389, 5432, 8080, 8443 };

    public static async Task<List<string>> DiscoverLanAsync(CancellationToken cancellationToken = default)
    {
        var activeAdapters = NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback).ToList();
        string? routeIp = null;
        try
        {
            using var routeSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            routeSocket.Connect("8.8.8.8", 53);
            routeIp = (routeSocket.LocalEndPoint as IPEndPoint)?.Address.ToString();
        }
        catch { }
        var adapter = activeAdapters.FirstOrDefault(n => n.GetIPProperties().UnicastAddresses.Any(u => u.Address.ToString() == routeIp))
            ?? activeAdapters.FirstOrDefault(n => n.GetIPProperties().GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork))
            ?? activeAdapters.FirstOrDefault();
        var local = adapter?.GetIPProperties().UnicastAddresses
            .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a.Address));
        if (local == null || local.IPv4Mask == null) return new List<string>();

        byte[] ip = local.Address.GetAddressBytes();
        byte[] mask = local.IPv4Mask.GetAddressBytes();
        if (!mask.SequenceEqual(new byte[] { 255, 255, 255, 0 })) return new List<string>(); // deliberately limited to IPv4 /24
        string prefix = $"{ip[0]}.{ip[1]}.{ip[2]}";
        var found = new ConcurrentBag<string>();
        using var semaphore = new SemaphoreSlim(40);
        var tasks = Enumerable.Range(1, 254).Where(last => last != ip[3]).Select(async last =>
        {
            await semaphore.WaitAsync(cancellationToken);
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync($"{prefix}.{last}", 350);
                if (reply.Status == IPStatus.Success) found.Add($"{prefix}.{last}");
            }
            catch { }
            finally { semaphore.Release(); }
        });
        await Task.WhenAll(tasks);
        return found.OrderBy(x => x, StringComparer.Ordinal).ToList();
    }

    public static Task<List<ScanPortResult>> ScanCommonPortsAsync(string host, CancellationToken cancellationToken = default) =>
        Task.Run(() => ScanWithThreads(host, cancellationToken), cancellationToken);

    private static List<ScanPortResult> ScanWithThreads(string host, CancellationToken cancellationToken)
    {
        IPAddress address;
        try
        {
            address = IPAddress.TryParse(host, out var parsed) ? parsed! :
                Dns.GetHostAddresses(host).First(a => a.AddressFamily == AddressFamily.InterNetwork);
        }
        catch { return new List<ScanPortResult>(); }

        var queue = new ConcurrentQueue<int>(CommonPorts);
        var results = new ConcurrentBag<ScanPortResult>();
        int workerCount = Math.Min(32, CommonPorts.Length);
        var workers = new Thread[workerCount];
        for (int i = 0; i < workerCount; i++)
        {
            workers[i] = new Thread(() =>
            {
                while (!cancellationToken.IsCancellationRequested && queue.TryDequeue(out int port))
                {
                    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                    using var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                    try
                    {
                        IAsyncResult connect = socket.BeginConnect(new IPEndPoint(address, port), null, null);
                        using var waitHandle = connect.AsyncWaitHandle;
                        if (!waitHandle.WaitOne(900))
                        {
                            socket.Close();
                            results.Add(new ScanPortResult(port, "Filtered", 900));
                            continue;
                        }
                        try
                        {
                            socket.EndConnect(connect);
                            stopwatch.Stop();
                            results.Add(new ScanPortResult(port, "Open", stopwatch.ElapsedMilliseconds));
                        }
                        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionRefused)
                        {
                            stopwatch.Stop();
                            results.Add(new ScanPortResult(port, "Closed", stopwatch.ElapsedMilliseconds));
                        }
                        catch
                        {
                            stopwatch.Stop();
                            results.Add(new ScanPortResult(port, "Filtered", stopwatch.ElapsedMilliseconds));
                        }
                    }
                    catch
                    {
                        stopwatch.Stop();
                        results.Add(new ScanPortResult(port, "Filtered", stopwatch.ElapsedMilliseconds));
                    }
                }
            }) { IsBackground = true, Name = $"PortScanWorker-{i + 1}" };
            workers[i].Start();
        }
        foreach (var worker in workers) worker.Join();
        return results.OrderBy(r => r.Port).ToList();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace NetworkMonitor
{
    // Doc thong tin card mang, ping va IP public (Tab Tong quan).
    public static class NetworkInfoService
    {
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(3) };

        public static List<NetworkAdapterItem> GetAllAdapters()
        {
            var list = new List<NetworkAdapterItem>();

            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                    continue;

                var item = new NetworkAdapterItem
                {
                    Name = ni.Name,
                    Description = ni.Description,
                    Id = ni.Id,
                    NetworkType = ni.NetworkInterfaceType,
                    Status = ni.OperationalStatus,
                    SpeedBits = ni.Speed,
                    MacAddress = string.Join(":", ni.GetPhysicalAddress().GetAddressBytes().Select(b => b.ToString("X2")))
                };

                var ipProps = ni.GetIPProperties();
                var unicast = ipProps.UnicastAddresses
                    .FirstOrDefault(u => u.Address.AddressFamily == AddressFamily.InterNetwork);
                if (unicast != null)
                {
                    item.IpAddress = unicast.Address.ToString();
                    item.SubnetMask = unicast.IPv4Mask?.ToString() ?? "N/A";
                }

                var gw = ipProps.GatewayAddresses
                    .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork);
                if (gw != null)
                    item.Gateway = gw.Address.ToString();

                var dnsList = ipProps.DnsAddresses
                    .Where(d => d.AddressFamily == AddressFamily.InterNetwork)
                    .Select(d => d.ToString())
                    .ToList();
                if (dnsList.Count > 0)
                    item.Dns = string.Join(", ", dnsList);

                list.Add(item);
            }

            return list;
        }

        // IP cuc bo ma Windows dung de ra Internet (theo bang dinh tuyen).
        // "Connect" mot socket UDP khong gui goi tin nao, chi de he dieu hanh chon card mang.
        public static string? GetDefaultRouteIp()
        {
            try
            {
                using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                socket.Connect("8.8.8.8", 53);
                return (socket.LocalEndPoint as System.Net.IPEndPoint)?.Address.ToString();
            }
            catch (SocketException)
            {
                return null; // khong co mang
            }
        }

        // Tra ve thoi gian khu hoi (ms), hoac -1 neu that bai / het thoi gian cho.
        public static async Task<long> PingHostAsync(string host, int timeout = 1000)
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(host, timeout);
                return reply.Status == IPStatus.Success ? reply.RoundtripTime : -1;
            }
            catch (PingException)
            {
                return -1;
            }
        }

        public static async Task<string> GetPublicIpAsync()
        {
            try
            {
                var ip = await Http.GetStringAsync("https://api.ipify.org");
                return ip.Trim();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return "Offline / Timeout";
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetworkMonitor
{
    public class NetworkAdapterItem
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public NetworkInterfaceType NetworkType { get; set; }
        public OperationalStatus Status { get; set; }
        public string IpAddress { get; set; } = "N/A";
        public string SubnetMask { get; set; } = "N/A";
        public string Gateway { get; set; } = "N/A";
        public string Dns { get; set; } = "N/A";
        public string MacAddress { get; set; } = "N/A";
        public long SpeedBits { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Status})";
        }
    }

    public class NetworkConnectionItem
    {
        public string Protocol { get; set; } = "TCP";
        public string ProcessName { get; set; } = "Unknown";
        public int ProcessId { get; set; }
        public string LocalAddress { get; set; } = string.Empty;
        public int LocalPort { get; set; }
        public string RemoteAddress { get; set; } = string.Empty;
        public int RemotePort { get; set; }
        public string State { get; set; } = string.Empty;
    }

    public class PortScanItem
    {
        public int Port { get; set; }
        public string Service { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public long LatencyMs { get; set; }
    }

    public static class NetworkService
    {
        public static List<NetworkAdapterItem> GetAllAdapters()
        {
            var list = new List<NetworkAdapterItem>();
            try
            {
                var interfaces = NetworkInterface.GetAllNetworkInterfaces();
                foreach (var ni in interfaces)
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
                    {
                        item.Gateway = gw.Address.ToString();
                    }

                    var dnsList = ipProps.DnsAddresses
                        .Where(d => d.AddressFamily == AddressFamily.InterNetwork)
                        .Select(d => d.ToString())
                        .ToList();
                    if (dnsList.Count > 0)
                    {
                        item.Dns = string.Join(", ", dnsList);
                    }

                    list.Add(item);
                }
            }
            catch
            {
                // Ignore any system inspection errors
            }

            return list;
        }

        public static async Task<long> PingHostAsync(string host, int timeout = 1000)
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(host, timeout);
                if (reply.Status == IPStatus.Success)
                {
                    return reply.RoundtripTime;
                }
            }
            catch
            {
                // Host unreachable or timeout
            }
            return -1;
        }

        public static async Task<string> GetPublicIpAsync()
        {
            try
            {
                using var client = new System.Net.Http.HttpClient();
                client.Timeout = TimeSpan.FromSeconds(3);
                var ip = await client.GetStringAsync("https://api.ipify.org");
                return ip.Trim();
            }
            catch
            {
                return "Offline / Timeout";
            }
        }

        public static void ExportToCsv(DataGridView dgv, string filePath)
        {
            var sb = new StringBuilder();
            var visibleCols = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();

            // Header
            var headers = visibleCols.Select(c => $"\"{c.HeaderText.Replace("\"", "\"\"")}\"");
            sb.AppendLine(string.Join(",", headers));

            // Rows
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                var cells = visibleCols.Select(c =>
                {
                    var val = row.Cells[c.Index].Value?.ToString() ?? "";
                    return $"\"{val.Replace("\"", "\"\"")}\"";
                });
                sb.AppendLine(string.Join(",", cells));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }

    public class PortScanner
    {
        private static readonly Dictionary<int, string> CommonPorts = new Dictionary<int, string>
        {
            { 20, "FTP Data" }, { 21, "FTP Control" }, { 22, "SSH" }, { 23, "Telnet" },
            { 25, "SMTP" }, { 53, "DNS" }, { 80, "HTTP" }, { 110, "POP3" },
            { 135, "RPC" }, { 139, "NetBIOS" }, { 143, "IMAP" }, { 443, "HTTPS" },
            { 445, "SMB" }, { 993, "IMAPS" }, { 995, "POP3S" }, { 1433, "MSSQL" },
            { 1521, "Oracle" }, { 3306, "MySQL" }, { 3389, "RDP" }, { 5432, "PostgreSQL" },
            { 6379, "Redis" }, { 8080, "HTTP-Proxy" }, { 8443, "HTTPS-Alt" }, { 27017, "MongoDB" }
        };

        public static string GetServiceName(int port)
        {
            if (CommonPorts.TryGetValue(port, out var service))
                return service;
            return "Custom";
        }

        public static async Task<PortScanItem> ScanPortAsync(string host, int port, int timeoutMs = 800, CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();
            var result = new PortScanItem
            {
                Port = port,
                Service = GetServiceName(port),
                Status = "Closed",
                LatencyMs = -1
            };

            try
            {
                using var client = new TcpClient();
                var connectTask = client.ConnectAsync(host, port);
                var delayTask = Task.Delay(timeoutMs, ct);

                var completed = await Task.WhenAny(connectTask, delayTask);
                if (completed == connectTask && client.Connected)
                {
                    sw.Stop();
                    result.Status = "Open";
                    result.LatencyMs = sw.ElapsedMilliseconds;
                }
            }
            catch
            {
                result.Status = "Closed";
            }

            return result;
        }
    }

    public static class ProcessConnectionHelper
    {
        [DllImport("iphlpapi.dll", SetLastError = true)]
        private static extern uint GetExtendedTcpTable(
            IntPtr pTcpTable,
            ref int pdwSize,
            bool bOrder,
            int ulAf,
            TcpTableClass tableClass,
            uint reserved = 0);

        [DllImport("iphlpapi.dll", SetLastError = true)]
        private static extern uint GetExtendedUdpTable(
            IntPtr pUdpTable,
            ref int pdwSize,
            bool bOrder,
            int ulAf,
            UdpTableClass tableClass,
            uint reserved = 0);

        private enum TcpTableClass
        {
            TcpTableBasicListener,
            TcpTableBasicConnections,
            TcpTableBasicAll,
            TcpTableOwnerPidListener,
            TcpTableOwnerPidConnections,
            TcpTableOwnerPidAll
        }

        private enum UdpTableClass
        {
            UdpTableBasic,
            UdpTableOwnerPid,
            UdpTableOwnerModule
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MIB_TCPROW_OWNER_PID
        {
            public uint state;
            public uint localAddr;
            public byte localPort1;
            public byte localPort2;
            public byte localPort3;
            public byte localPort4;
            public uint remoteAddr;
            public byte remotePort1;
            public byte remotePort2;
            public byte remotePort3;
            public byte remotePort4;
            public uint owningPid;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MIB_UDPROW_OWNER_PID
        {
            public uint localAddr;
            public byte localPort1;
            public byte localPort2;
            public byte localPort3;
            public byte localPort4;
            public uint owningPid;
        }

        public static List<NetworkConnectionItem> GetAllConnections()
        {
            var results = new List<NetworkConnectionItem>();
            var procCache = new Dictionary<int, string>();

            string GetProcName(int pid)
            {
                if (!procCache.TryGetValue(pid, out var pName))
                {
                    try
                    {
                        if (pid == 0) pName = "System Idle";
                        else if (pid == 4) pName = "System";
                        else
                        {
                            using var p = Process.GetProcessById(pid);
                            pName = p.ProcessName;
                        }
                    }
                    catch
                    {
                        pName = "Unknown";
                    }
                    procCache[pid] = pName;
                }
                return pName;
            }

            const int AF_INET = 2; // IPv4

            // 1. Get TCP Connections
            int tcpBufferSize = 0;
            GetExtendedTcpTable(IntPtr.Zero, ref tcpBufferSize, true, AF_INET, TcpTableClass.TcpTableOwnerPidAll);
            if (tcpBufferSize > 0)
            {
                IntPtr tcpTablePtr = Marshal.AllocHGlobal(tcpBufferSize);
                try
                {
                    if (GetExtendedTcpTable(tcpTablePtr, ref tcpBufferSize, true, AF_INET, TcpTableClass.TcpTableOwnerPidAll) == 0)
                    {
                        int rowCount = Marshal.ReadInt32(tcpTablePtr);
                        IntPtr rowPtr = IntPtr.Add(tcpTablePtr, 4);

                        for (int i = 0; i < rowCount; i++)
                        {
                            var row = Marshal.PtrToStructure<MIB_TCPROW_OWNER_PID>(rowPtr);
                            int pid = (int)row.owningPid;

                            int localPort = (row.localPort1 << 8) + row.localPort2;
                            int remotePort = (row.remotePort1 << 8) + row.remotePort2;

                            var localIp = new IPAddress(row.localAddr).ToString();
                            var remoteIp = new IPAddress(row.remoteAddr).ToString();

                            results.Add(new NetworkConnectionItem
                            {
                                Protocol = "TCP",
                                ProcessId = pid,
                                ProcessName = GetProcName(pid),
                                LocalAddress = localIp,
                                LocalPort = localPort,
                                RemoteAddress = remoteIp,
                                RemotePort = remotePort,
                                State = GetTcpStateString(row.state)
                            });

                            rowPtr = IntPtr.Add(rowPtr, Marshal.SizeOf<MIB_TCPROW_OWNER_PID>());
                        }
                    }
                }
                catch { }
                finally
                {
                    Marshal.FreeHGlobal(tcpTablePtr);
                }
            }

            // 2. Get UDP Endpoints
            int udpBufferSize = 0;
            GetExtendedUdpTable(IntPtr.Zero, ref udpBufferSize, true, AF_INET, UdpTableClass.UdpTableOwnerPid);
            if (udpBufferSize > 0)
            {
                IntPtr udpTablePtr = Marshal.AllocHGlobal(udpBufferSize);
                try
                {
                    if (GetExtendedUdpTable(udpTablePtr, ref udpBufferSize, true, AF_INET, UdpTableClass.UdpTableOwnerPid) == 0)
                    {
                        int rowCount = Marshal.ReadInt32(udpTablePtr);
                        IntPtr rowPtr = IntPtr.Add(udpTablePtr, 4);

                        for (int i = 0; i < rowCount; i++)
                        {
                            var row = Marshal.PtrToStructure<MIB_UDPROW_OWNER_PID>(rowPtr);
                            int pid = (int)row.owningPid;
                            int localPort = (row.localPort1 << 8) + row.localPort2;
                            var localIp = new IPAddress(row.localAddr).ToString();

                            results.Add(new NetworkConnectionItem
                            {
                                Protocol = "UDP",
                                ProcessId = pid,
                                ProcessName = GetProcName(pid),
                                LocalAddress = localIp,
                                LocalPort = localPort,
                                RemoteAddress = "*",
                                RemotePort = 0,
                                State = "LISTENING"
                            });

                            rowPtr = IntPtr.Add(rowPtr, Marshal.SizeOf<MIB_UDPROW_OWNER_PID>());
                        }
                    }
                }
                catch { }
                finally
                {
                    Marshal.FreeHGlobal(udpTablePtr);
                }
            }

            return results;
        }

        private static string GetTcpStateString(uint state)
        {
            return state switch
            {
                1 => "CLOSED",
                2 => "LISTEN",
                3 => "SYN_SENT",
                4 => "SYN_RCVD",
                5 => "ESTABLISHED",
                6 => "FIN_WAIT1",
                7 => "FIN_WAIT2",
                8 => "CLOSE_WAIT",
                9 => "CLOSING",
                10 => "LAST_ACK",
                11 => "TIME_WAIT",
                12 => "DELETE_TCB",
                _ => "UNKNOWN"
            };
        }
    }
}

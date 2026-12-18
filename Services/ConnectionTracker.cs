using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;

namespace NetworkMonitor
{
    // Doc bang ket noi TCP/UDP (IPv4 + IPv6) cua Windows qua iphlpapi.dll (Tab Ket noi).
    // Tuong duong lenh "netstat -ano".
    public static class ConnectionTracker
    {
        [DllImport("iphlpapi.dll", SetLastError = true)]
        private static extern uint GetExtendedTcpTable(IntPtr pTcpTable, ref int pdwSize, bool bOrder, int ulAf, int tableClass, uint reserved = 0);

        [DllImport("iphlpapi.dll", SetLastError = true)]
        private static extern uint GetExtendedUdpTable(IntPtr pUdpTable, ref int pdwSize, bool bOrder, int ulAf, int tableClass, uint reserved = 0);

        private const int AF_INET = 2;
        private const int AF_INET6 = 23;
        private const int TCP_TABLE_OWNER_PID_ALL = 5;
        private const int UDP_TABLE_OWNER_PID = 1;
        private const uint NO_ERROR = 0;
        private const uint ERROR_INSUFFICIENT_BUFFER = 122;

        // Kich thuoc 1 dong (byte) theo dinh nghia MIB_*ROW_OWNER_PID trong iphlpapi.h
        private const int Tcp4RowSize = 24;  // state, localAddr, localPort, remoteAddr, remotePort, pid
        private const int Tcp6RowSize = 56;  // localAddr[16], scope, localPort, remoteAddr[16], scope, remotePort, state, pid
        private const int Udp4RowSize = 12;  // localAddr, localPort, pid
        private const int Udp6RowSize = 28;  // localAddr[16], scope, localPort, pid

        public static List<NetworkConnectionItem> GetAllConnections()
        {
            var results = new List<NetworkConnectionItem>();
            var procNames = new Dictionary<int, string>();

            string GetProcName(int pid)
            {
                if (procNames.TryGetValue(pid, out var name)) return name;
                if (pid == 0) name = "System Idle";
                else if (pid == 4) name = "System";
                else
                {
                    try
                    {
                        using var p = Process.GetProcessById(pid);
                        name = p.ProcessName;
                    }
                    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception or NotSupportedException)
                    {
                        name = "Unknown"; // tien trinh vua thoat hoac khong du quyen doc
                    }
                }
                procNames[pid] = name;
                return name;
            }

            ReadTable(isTcp: true, AF_INET, Tcp4RowSize, (buf, off) =>
                results.Add(new NetworkConnectionItem
                {
                    Protocol = "TCP",
                    State = GetTcpStateString((uint)Marshal.ReadInt32(buf, off)),
                    LocalAddress = ReadIPv4(buf, off + 4),
                    LocalPort = ReadPort(buf, off + 8),
                    RemoteAddress = ReadIPv4(buf, off + 12),
                    RemotePort = ReadPort(buf, off + 16),
                    ProcessId = Marshal.ReadInt32(buf, off + 20),
                }));

            ReadTable(isTcp: true, AF_INET6, Tcp6RowSize, (buf, off) =>
                results.Add(new NetworkConnectionItem
                {
                    Protocol = "TCPv6",
                    LocalAddress = ReadIPv6(buf, off, Marshal.ReadInt32(buf, off + 16)),
                    LocalPort = ReadPort(buf, off + 20),
                    RemoteAddress = ReadIPv6(buf, off + 24, Marshal.ReadInt32(buf, off + 40)),
                    RemotePort = ReadPort(buf, off + 44),
                    State = GetTcpStateString((uint)Marshal.ReadInt32(buf, off + 48)),
                    ProcessId = Marshal.ReadInt32(buf, off + 52),
                }));

            // UDP khong co ket noi va khong co trang thai: chi la cong cuc bo dang mo de nhan du lieu.
            ReadTable(isTcp: false, AF_INET, Udp4RowSize, (buf, off) =>
                results.Add(new NetworkConnectionItem
                {
                    Protocol = "UDP",
                    LocalAddress = ReadIPv4(buf, off),
                    LocalPort = ReadPort(buf, off + 4),
                    ProcessId = Marshal.ReadInt32(buf, off + 8),
                    RemoteAddress = "*",
                    State = "-",
                }));

            ReadTable(isTcp: false, AF_INET6, Udp6RowSize, (buf, off) =>
                results.Add(new NetworkConnectionItem
                {
                    Protocol = "UDPv6",
                    LocalAddress = ReadIPv6(buf, off, Marshal.ReadInt32(buf, off + 16)),
                    LocalPort = ReadPort(buf, off + 20),
                    ProcessId = Marshal.ReadInt32(buf, off + 24),
                    RemoteAddress = "*",
                    State = "-",
                }));

            foreach (var c in results)
                c.ProcessName = GetProcName(c.ProcessId);

            return results;
        }

        // Goi API lay bang; neu bang lon len giua 2 lan goi (ERROR_INSUFFICIENT_BUFFER) thi cap lai bo dem va thu lai.
        private static void ReadTable(bool isTcp, int family, int rowSize, Action<IntPtr, int> readRow)
        {
            int size = 0;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                IntPtr buffer = size > 0 ? Marshal.AllocHGlobal(size) : IntPtr.Zero;
                try
                {
                    uint result = isTcp
                        ? GetExtendedTcpTable(buffer, ref size, true, family, TCP_TABLE_OWNER_PID_ALL)
                        : GetExtendedUdpTable(buffer, ref size, true, family, UDP_TABLE_OWNER_PID);

                    if (result == ERROR_INSUFFICIENT_BUFFER)
                        continue; // size da duoc API cap nhat -> cap lai bo dem

                    if (result != NO_ERROR)
                        throw new Win32Exception((int)result);

                    int rowCount = Marshal.ReadInt32(buffer);
                    for (int i = 0; i < rowCount; i++)
                        readRow(buffer, 4 + i * rowSize);
                    return;
                }
                finally
                {
                    if (buffer != IntPtr.Zero) Marshal.FreeHGlobal(buffer);
                }
            }

            throw new InvalidOperationException("Khong doc duoc bang ket noi: bang thay doi lien tuc.");
        }

        private static string ReadIPv4(IntPtr buf, int offset)
        {
            var bytes = new byte[4];
            Marshal.Copy(IntPtr.Add(buf, offset), bytes, 0, 4);
            return new IPAddress(bytes).ToString();
        }

        private static string ReadIPv6(IntPtr buf, int offset, int scopeId)
        {
            var bytes = new byte[16];
            Marshal.Copy(IntPtr.Add(buf, offset), bytes, 0, 16);
            return new IPAddress(bytes, scopeId).ToString();
        }

        // Port nam o 2 byte dau cua DWORD, theo thu tu byte mang (big-endian).
        private static int ReadPort(IntPtr buf, int offset)
        {
            return (Marshal.ReadByte(buf, offset) << 8) | Marshal.ReadByte(buf, offset + 1);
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

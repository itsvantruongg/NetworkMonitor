using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Diagnostics.Tracing.Parsers;
using Microsoft.Diagnostics.Tracing.Parsers.Kernel;
using Microsoft.Diagnostics.Tracing.Session;

namespace NetworkMonitor
{
    public class ProcessNetworkUsage
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; } = "Unknown";
        public double DownloadSpeedBps { get; set; }
        public double UploadSpeedBps { get; set; }
        public long TotalBytesDownloaded { get; set; }
        public long TotalBytesUploaded { get; set; }
    }

    public class ProcessNetworkMonitor : IDisposable
    {
        private TraceEventSession? _session;
        private Thread? _listenThread;
        private bool _isRunning;
        private readonly ConcurrentDictionary<int, ProcessStats> _stats = new();
        private DateTime _lastCalculationTime = DateTime.UtcNow;

        private class ProcessStats
        {
            public long BytesRecvInterval;
            public long BytesSentInterval;
            public long TotalBytesRecv;
            public long TotalBytesSent;
            public double CurrentRecvRate;
            public double CurrentSentRate;
        }

        public bool IsRunning => _isRunning;

        public bool Start()
        {
            if (_isRunning) return true;

            try
            {
                // TraceEventSession.KernelSessionName requires Administrator
                if (TraceEventSession.IsElevated() != true)
                {
                    return false;
                }

                _session = new TraceEventSession(KernelTraceEventParser.KernelSessionName)
                {
                    StopOnDispose = true
                };

                _session.EnableKernelProvider(KernelTraceEventParser.Keywords.NetworkTCPIP);

                _session.Source.Kernel.TcpIpRecv += data => OnDataRecv(data.ProcessID, data.size);
                _session.Source.Kernel.TcpIpRecvIPV6 += data => OnDataRecv(data.ProcessID, data.size);
                _session.Source.Kernel.UdpIpRecv += data => OnDataRecv(data.ProcessID, data.size);
                _session.Source.Kernel.UdpIpRecvIPV6 += data => OnDataRecv(data.ProcessID, data.size);

                _session.Source.Kernel.TcpIpSend += data => OnDataSent(data.ProcessID, data.size);
                _session.Source.Kernel.TcpIpSendIPV6 += data => OnDataSent(data.ProcessID, data.size);
                _session.Source.Kernel.UdpIpSend += data => OnDataSent(data.ProcessID, data.size);
                _session.Source.Kernel.UdpIpSendIPV6 += data => OnDataSent(data.ProcessID, data.size);

                _listenThread = new Thread(() =>
                {
                    try
                    {
                        _session.Source.Process();
                    }
                    catch
                    {
                        // Session ended or disposed
                    }
                })
                {
                    IsBackground = true,
                    Priority = ThreadPriority.AboveNormal
                };

                _listenThread.Start();
                _isRunning = true;
                _lastCalculationTime = DateTime.UtcNow;
                return true;
            }
            catch
            {
                Stop();
                return false;
            }
        }

        private void OnDataRecv(int pid, int size)
        {
            if (pid <= 0 || size <= 0) return;
            var stat = _stats.GetOrAdd(pid, _ => new ProcessStats());
            Interlocked.Add(ref stat.BytesRecvInterval, size);
            Interlocked.Add(ref stat.TotalBytesRecv, size);
        }

        private void OnDataSent(int pid, int size)
        {
            if (pid <= 0 || size <= 0) return;
            var stat = _stats.GetOrAdd(pid, _ => new ProcessStats());
            Interlocked.Add(ref stat.BytesSentInterval, size);
            Interlocked.Add(ref stat.TotalBytesSent, size);
        }

        public List<ProcessNetworkUsage> GetProcessUsages()
        {
            var now = DateTime.UtcNow;
            double elapsed = (now - _lastCalculationTime).TotalSeconds;
            if (elapsed <= 0) elapsed = 1.0;
            _lastCalculationTime = now;

            var list = new List<ProcessNetworkUsage>();
            var procNames = new Dictionary<int, string>();

            foreach (var kvp in _stats)
            {
                int pid = kvp.Key;
                var stat = kvp.Value;

                long rx = Interlocked.Exchange(ref stat.BytesRecvInterval, 0);
                long tx = Interlocked.Exchange(ref stat.BytesSentInterval, 0);

                stat.CurrentRecvRate = rx / elapsed;
                stat.CurrentSentRate = tx / elapsed;

                // Only include processes that have transferred data or are actively transmitting
                if (stat.TotalBytesRecv > 0 || stat.TotalBytesSent > 0)
                {
                    if (!procNames.TryGetValue(pid, out var pName))
                    {
                        try
                        {
                            if (pid == 4) pName = "System";
                            else
                            {
                                using var p = Process.GetProcessById(pid);
                                pName = p.ProcessName;
                            }
                        }
                        catch
                        {
                            pName = "Closed Process";
                        }
                        procNames[pid] = pName;
                    }

                    list.Add(new ProcessNetworkUsage
                    {
                        ProcessId = pid,
                        ProcessName = pName,
                        DownloadSpeedBps = stat.CurrentRecvRate,
                        UploadSpeedBps = stat.CurrentSentRate,
                        TotalBytesDownloaded = stat.TotalBytesRecv,
                        TotalBytesUploaded = stat.TotalBytesSent
                    });
                }
            }

            // Return ordered by current total speed descending
            return list.OrderByDescending(p => p.DownloadSpeedBps + p.UploadSpeedBps).ToList();
        }

        public void Stop()
        {
            _isRunning = false;
            try
            {
                _session?.Dispose();
                _session = null;
            }
            catch { }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}


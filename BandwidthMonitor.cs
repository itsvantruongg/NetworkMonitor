using System;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;

namespace NetworkMonitor
{
    public class BandwidthMonitor : IDisposable
    {
        private PerformanceCounter? _bytesReceivedCounter;
        private PerformanceCounter? _bytesSentCounter;
        private string? _currentInstanceName;

        // Fallback using NetworkInterface IP statistics if PerformanceCounter instance name does not match
        private NetworkInterface? _fallbackInterface;
        private long _lastBytesReceived;
        private long _lastBytesSent;
        private DateTime _lastTime;

        public bool IsInitialized { get; private set; }

        public bool Initialize(string adapterDescription, string adapterName)
        {
            DisposeCounters();

            try
            {
                var category = new PerformanceCounterCategory("Network Interface");
                var instanceNames = category.GetInstanceNames();

                // Windows PerformanceCounter instance names usually sanitize characters like '(' or '#'
                string? matchedInstance = null;
                foreach (var inst in instanceNames)
                {
                    // Check if instance matches adapter description or name
                    string cleanDesc = adapterDescription.Replace('(', '[').Replace(')', ']').Replace('/', '_');
                    if (inst.Equals(cleanDesc, StringComparison.OrdinalIgnoreCase) ||
                        inst.StartsWith(cleanDesc, StringComparison.OrdinalIgnoreCase) ||
                        inst.IndexOf(adapterName, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        matchedInstance = inst;
                        break;
                    }
                }

                if (matchedInstance == null && instanceNames.Length > 0)
                {
                    // Find first instance that contains parts of description
                    matchedInstance = instanceNames.FirstOrDefault(i => 
                        adapterDescription.Split(' ').Any(word => word.Length > 3 && i.Contains(word, StringComparison.OrdinalIgnoreCase)));
                }

                if (matchedInstance != null)
                {
                    _currentInstanceName = matchedInstance;
                    _bytesReceivedCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", matchedInstance);
                    _bytesSentCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", matchedInstance);

                    // First read initializes the counter
                    _bytesReceivedCounter.NextValue();
                    _bytesSentCounter.NextValue();
                    IsInitialized = true;
                    return true;
                }
            }
            catch
            {
                // PerformanceCounter may require elevated privileges or fail on some instances
            }

            // Fallback to NetworkInterface statistics
            var nics = NetworkInterface.GetAllNetworkInterfaces();
            _fallbackInterface = nics.FirstOrDefault(n => n.Name == adapterName || n.Description == adapterDescription);

            if (_fallbackInterface != null)
            {
                var stats = _fallbackInterface.GetIPStatistics();
                _lastBytesReceived = stats.BytesReceived;
                _lastBytesSent = stats.BytesSent;
                _lastTime = DateTime.UtcNow;
                IsInitialized = true;
                return true;
            }

            IsInitialized = false;
            return false;
        }

        public (double downloadSpeedBps, double uploadSpeedBps) GetSpeed()
        {
            if (!IsInitialized)
                return (0, 0);

            // 1. Try PerformanceCounter first
            if (_bytesReceivedCounter != null && _bytesSentCounter != null)
            {
                try
                {
                    float rx = _bytesReceivedCounter.NextValue();
                    float tx = _bytesSentCounter.NextValue();
                    return (rx, tx);
                }
                catch
                {
                    // If counter fails, switch to fallback
                }
            }

            // 2. Fallback calculation via NetworkInterface
            if (_fallbackInterface != null)
            {
                try
                {
                    var now = DateTime.UtcNow;
                    var elapsed = (now - _lastTime).TotalSeconds;
                    if (elapsed <= 0) return (0, 0);

                    var stats = _fallbackInterface.GetIPStatistics();
                    long currentRx = stats.BytesReceived;
                    long currentTx = stats.BytesSent;

                    double rxSpeed = Math.Max(0, (currentRx - _lastBytesReceived) / elapsed);
                    double txSpeed = Math.Max(0, (currentTx - _lastBytesSent) / elapsed);

                    _lastBytesReceived = currentRx;
                    _lastBytesSent = currentTx;
                    _lastTime = now;

                    return (rxSpeed, txSpeed);
                }
                catch
                {
                    return (0, 0);
                }
            }

            return (0, 0);
        }

        private void DisposeCounters()
        {
            _bytesReceivedCounter?.Dispose();
            _bytesReceivedCounter = null;
            _bytesSentCounter?.Dispose();
            _bytesSentCounter = null;
            _fallbackInterface = null;
            IsInitialized = false;
        }

        public void Dispose()
        {
            DisposeCounters();
        }
    }
}

namespace NetworkMonitor
{
    // Dinh dang don vi dung chung cho moi tab.
    // Byte dung he 1024 (KB, MB); bit dung he 1000 (Kbps, Mbps) giong Task Manager.
    public static class FormatHelper
    {
        public static string FormatSpeed(double bytesPerSec)
        {
            return bytesPerSec switch
            {
                >= 1024 * 1024 => $"{bytesPerSec / (1024 * 1024):F2} MB/s",
                >= 1024 => $"{bytesPerSec / 1024:F2} KB/s",
                _ => $"{bytesPerSec:F0} B/s"
            };
        }

        public static string FormatBits(double bitsPerSec)
        {
            return bitsPerSec switch
            {
                >= 1_000_000_000 => $"{bitsPerSec / 1_000_000_000:F1} Gbps",
                >= 1_000_000 => $"{bitsPerSec / 1_000_000:F1} Mbps",
                >= 1_000 => $"{bitsPerSec / 1_000:F0} Kbps",
                _ => $"{bitsPerSec:F0} bps"
            };
        }

        public static string FormatSize(double bytes)
        {
            return bytes switch
            {
                >= 1024L * 1024 * 1024 => $"{bytes / (1024 * 1024 * 1024):F2} GB",
                >= 1024 * 1024 => $"{bytes / (1024 * 1024):F2} MB",
                >= 1024 => $"{bytes / 1024:F2} KB",
                _ => $"{bytes:F0} B"
            };
        }
    }
}

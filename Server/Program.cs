namespace NetworkMonitor;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var guard = new Mutex(true, @"Local\NetworkMonitor.Server." +
            System.Security.Principal.WindowsIdentity.GetCurrent().User?.Value, out bool first);
        if (!first)
        {
            MessageBox.Show("Máy chủ đã chạy trong phiên Windows này.", "Network Monitor");
            return;
        }
        try { Application.Run(new ServerForm()); }
        finally { guard.ReleaseMutex(); }
    }
}

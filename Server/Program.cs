namespace NetworkMonitor;

/// <summary>Điểm khởi chạy độc lập của Server; mở thẳng giao diện quản trị, không yêu cầu đăng nhập.</summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new ServerForm());
    }
}

namespace NetworkMonitor;

/// <summary>Điểm khởi chạy độc lập của Client; sau khi Server ngắt phiên, quay lại màn đăng nhập.</summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        string defaultName = Environment.MachineName;
        string defaultServer = "127.0.0.1";

        while (true)
        {
            using var login = new LoginDialog(defaultName, defaultServer);
            if (login.ShowDialog() != DialogResult.OK || login.Result == null)
                return;

            defaultName = login.Result.DisplayName;
            defaultServer = login.Result.ServerAddress;

            var clientForm = new ClientForm(login.Result);
            Application.Run(clientForm);
            if (!clientForm.ShouldReturnToLogin)
                return;
        }
    }
}

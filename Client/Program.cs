namespace NetworkMonitor;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            using var identity = DeviceCertificate.Load(false);
            LoginInfo? previous = null;
            while (true)
            {
                using var login = new LoginDialog(previous, identity);
                if (login.ShowDialog() != DialogResult.OK || login.Result == null) return;
                previous = login.Result;
                using var client = new ClientForm(previous, identity);
                Application.Run(client);
                if (!client.ShouldReturnToLogin) return;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể chạy Client", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

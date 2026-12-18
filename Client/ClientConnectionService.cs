using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace NetworkMonitor;

internal sealed class ClientConnectionService
{
    private const int RetrySeconds = 15;

    public async Task RunAsync(LoginInfo login, X509Certificate2 identity,
        Func<ClientTelemetry> snapshot, Action<string> status, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                status("Đang xác thực máy chủ…");
                using var tcp = new TcpClient();
                using var auth = CancellationTokenSource.CreateLinkedTokenSource(token);
                auth.CancelAfter(TimeSpan.FromSeconds(10));
                await tcp.ConnectAsync(login.ServerAddress, login.Port, auth.Token);
                using var tls = new SslStream(tcp.GetStream());
                await tls.AuthenticateAsClientAsync(SecureChannel.ForClient(identity, login.ServerPin), auth.Token);
                if (!tls.IsMutuallyAuthenticated) throw new AuthenticationException();
                await SecureChannel.WriteAsync(tls, new()
                {
                    Type = "Hello", MachineName = Environment.MachineName, UserName = Environment.UserName
                }, auth.Token);
                var response = await SecureChannel.ReadAsync(tls, auth.Token);
                if (response.Type != "Welcome")
                {
                    status("Phiên bị từ chối. Kiểm tra máy đã đăng nhập hoặc mã ghép nối.");
                    return;
                }
                status($"Đã kết nối • {login.ServerAddress}:{login.Port} • TLS hai chiều");
                bool revoked = await ShareAsync(tls, snapshot, token);
                status(revoked
                    ? "Đã thu hồi quyền. Vẫn đo tại máy này. Chọn Đổi máy chủ và ghép lại khi được phép."
                    : "Đã ngắt phiên giám sát. Vẫn đo tại máy này. Chọn Đổi máy chủ để kết nối lại.");
                return;
            }
            catch (Exception) when (token.IsCancellationRequested) { return; }
            catch (AuthenticationException)
            {
                status("Xác thực thất bại. Đối chiếu mã hai bên, sau đó kết nối lại.");
                return;
            }
            catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException)
            {
                status($"Chưa kết nối. Kiểm tra phê duyệt và mạng • Thử lại sau {RetrySeconds} giây.");
            }
            catch (Exception ex)
            {
                status($"Đã dừng chia sẻ • {ex.GetType().Name}");
                return;
            }
            try { await Task.Delay(TimeSpan.FromSeconds(RetrySeconds), token); }
            catch (OperationCanceledException) { return; }
        }
    }

    private static async Task<bool> ShareAsync(SslStream tls, Func<ClientTelemetry> snapshot, CancellationToken token)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        var pages = new ConnectionPageSender();
        var command = SecureChannel.ReadAsync(tls, stop.Token, Timeout.Infinite);
        try
        {
            while (!command.IsCompleted)
            {
                await SecureChannel.WriteAsync(tls, new() { Type = "Telemetry", Telemetry = pages.Next(snapshot()) }, stop.Token);
                var next = Task.Delay(pages.HasMore ? 400 : 1000, stop.Token);
                if (await Task.WhenAny(command, next) == command) break;
                await next;
            }
            return (await command).Type switch
            {
                "Disconnect" => false,
                "Revoked" => true,
                _ => throw new InvalidDataException()
            };
        }
        finally
        {
            stop.Cancel();
            try { await command; } catch (Exception) when (stop.IsCancellationRequested) { }
        }
    }
}

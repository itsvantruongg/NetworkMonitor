using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace NetworkMonitor;

internal sealed class ClientConnectionService
{
    private const int RetrySeconds = 15;

    private static string Rejection(string type) => type switch
    {
        "Blocked" => "Server đã chặn thiết bị này. Vẫn đo tại máy này.",
        "Full" => "Danh sách thiết bị của Server đã đầy.",
        "ManualRequired" => "Server yêu cầu ghép thủ công. Chọn Đổi máy chủ → Nâng cao.",
        "Rejected" => "Thiết bị đã có phiên kết nối trên Server.",
        _ => "Server không hỗ trợ kết nối nhanh. Kiểm tra phiên bản hoặc chọn Nâng cao."
    };

    public async Task RunAsync(LoginInfo login, X509Certificate2 identity,
        Func<ClientTelemetry> snapshot, Action<string> status, CancellationToken token, KnownServers? known = null)
    {
        string pin = login.ServerPin;
        if (pin.Length == 0)
        {
            try
            {
                known ??= KnownServers.OpenDefault();
                pin = known.Find(login.ServerAddress, login.Port)?.Pin ?? "";
            }
            catch (Exception)
            {
                status("Không đọc được máy chủ đã lưu. Chọn Đổi máy chủ → Nâng cao để xác minh.");
                return;
            }
        }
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
                var options = pin.Length == 0 ? SecureChannel.ForFirstContact(identity) : SecureChannel.ForClient(identity, pin);
                await tls.AuthenticateAsClientAsync(options, auth.Token);
                if (!tls.IsMutuallyAuthenticated || tls.RemoteCertificate == null) throw new AuthenticationException();
                if (pin.Length == 0)
                {
                    await Pairing.SendAsync(tls, "Connect", null, auth.Token);
                    var ready = await SecureChannel.ReadAsync(tls, auth.Token, limit: Pairing.PacketLimit);
                    if (ready.Type != "Ready" || ready.MachineName != "" || ready.UserName != "" ||
                        ready.PairData != null || ready.Telemetry != null)
                    {
                        status(Rejection(ready.Type));
                        return;
                    }
                    pin = DeviceCertificate.Pin(tls.RemoteCertificate);
                    try { known!.Remember(login.ServerAddress, login.Port, pin); }
                    catch (Exception)
                    {
                        status("Không lưu được chứng chỉ Server. Đã dừng trước khi chia sẻ.");
                        return;
                    }
                }
                await SecureChannel.WriteAsync(tls, new()
                {
                    Type = "Hello", MachineName = Environment.MachineName, UserName = Environment.UserName
                }, auth.Token);
                var response = await SecureChannel.ReadAsync(tls, auth.Token, limit: Pairing.PacketLimit);
                if (response.Type != "Welcome")
                {
                    status(Rejection(response.Type));
                    return;
                }
                status($"Đã kết nối • {login.ServerAddress}:{login.Port} • TLS hai chiều");
                bool revoked = await ShareAsync(tls, snapshot, token);
                status(revoked
                    ? "Server đã chặn thiết bị này. Vẫn đo tại máy này."
                    : "Đã ngắt phiên giám sát. Vẫn đo tại máy này. Chọn Đổi máy chủ để kết nối lại.");
                return;
            }
            catch (Exception) when (token.IsCancellationRequested) { return; }
            catch (AuthenticationException)
            {
                status("Không xác minh được Server. Kiểm tra IP hoặc chọn Đổi máy chủ → Nâng cao để ghép lại.");
                return;
            }
            catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException)
            {
                status($"Chưa kết nối. Kiểm tra IP, mạng và Server • Thử lại sau {RetrySeconds} giây.");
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

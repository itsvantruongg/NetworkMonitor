using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NetworkMonitor;

/// <summary>Client kết nối tới IP Server đã nhập, gửi telemetry và nhận lệnh ngắt phiên.</summary>
public sealed class ClientConnectionService
{
    private readonly string _clientId = ClientIdentity.GetOrCreate();
    public string ClientId => _clientId;

    public async Task RunAsync(
        string serverAddress,
        string displayName,
        Func<ClientTelemetry> telemetryProvider,
        Action<string> statusChanged,
        Action<bool> reportingChanged,
        Action<string> serverDisconnected,
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                statusChanged($"Đang kết nối tới Server {serverAddress}...");
                IPAddress[] addresses;
                if (IPAddress.TryParse(serverAddress, out var parsed))
                    addresses = new[] { parsed };
                else
                    addresses = await Dns.GetHostAddressesAsync(serverAddress, cancellationToken);

                Exception? lastError = null;
                bool connected = false;
                foreach (var address in addresses)
                {
                    using var tcp = new TcpClient(address.AddressFamily) { NoDelay = true };
                    try
                    {
                        using var connectTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                        connectTimeout.CancelAfter(TimeSpan.FromSeconds(5));
                        await tcp.ConnectAsync(new IPEndPoint(address, NetworkProtocol.TcpPort), connectTimeout.Token);

                        using var stream = tcp.GetStream();
                        using var reader = new StreamReader(stream, Encoding.UTF8, false, 16 * 1024, leaveOpen: true);
                        using var writer = new StreamWriter(stream, new UTF8Encoding(false), 16 * 1024, leaveOpen: true) { AutoFlush = true };

                        await writer.WriteLineAsync(NetworkProtocol.Serialize(new NetworkPacket
                        {
                            Type = "Hello",
                            ClientId = _clientId,
                            MachineName = displayName,
                            UserName = Environment.UserName
                        }));

                        string? responseLine = await reader.ReadLineAsync(cancellationToken);
                        NetworkPacket? response = responseLine == null ? null : NetworkProtocol.Deserialize(responseLine);
                        if (response?.Type == "Disconnect")
                        {
                            reportingChanged(false);
                            serverDisconnected(response.Message);
                            return;
                        }
                        if (response?.Type != "Welcome")
                        {
                            statusChanged(response?.Message ?? "Server không phản hồi hợp lệ.");
                            lastError = new IOException(response?.Message ?? "Server rejected the connection.");
                            break;
                        }

                        connected = true;
                        statusChanged($"Đã kết nối Server {address}.");
                        reportingChanged(true);
                        using var connectionCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                        using var writeLock = new SemaphoreSlim(1, 1);
                        int disconnectedByServer = 0;
                        Task receiveTask = ReceiveCommandsAsync(
                            reader,
                            writer,
                            writeLock,
                            _clientId,
                            message =>
                            {
                                Interlocked.Exchange(ref disconnectedByServer, 1);
                                reportingChanged(false);
                                serverDisconnected(message);
                                connectionCts.Cancel();
                            },
                            connectionCts.Token);

                        try
                        {
                            while (!connectionCts.IsCancellationRequested)
                            {
                                var packet = new NetworkPacket
                                {
                                    Type = "Telemetry",
                                    ClientId = _clientId,
                                    Telemetry = telemetryProvider()
                                };
                                await WritePacketAsync(writer, writeLock, packet, connectionCts.Token);
                                await Task.Delay(1000, connectionCts.Token);
                            }
                        }
                        catch (OperationCanceledException) { }
                        catch (IOException) { }
                        finally
                        {
                            connectionCts.Cancel();
                            try { await receiveTask; } catch { }
                            reportingChanged(false);
                        }

                        if (Volatile.Read(ref disconnectedByServer) == 1)
                            return;

                        lastError = new IOException("Kết nối tới Server đã đóng.");
                        break;
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex) when (ex is SocketException or IOException or ObjectDisposedException or OperationCanceledException)
                    {
                        lastError = ex;
                    }
                }

                if (!connected)
                    statusChanged($"Chưa kết nối được Server. {lastError?.Message ?? "Đang thử lại..."}");
                else
                    statusChanged("Mất kết nối Server. Đang tự động kết nối lại...");

                reportingChanged(false);
                await Task.Delay(2500, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                statusChanged($"Không thể kết nối Server: {ex.Message}. Đang thử lại...");
                reportingChanged(false);
                try { await Task.Delay(2500, cancellationToken); }
                catch (OperationCanceledException) { break; }
            }
        }
    }

    private static async Task WritePacketAsync(
        StreamWriter writer,
        SemaphoreSlim writeLock,
        NetworkPacket packet,
        CancellationToken cancellationToken)
    {
        await writeLock.WaitAsync(cancellationToken);
        try
        {
            await writer.WriteLineAsync(NetworkProtocol.Serialize(packet));
        }
        finally
        {
            writeLock.Release();
        }
    }

    private static async Task ReceiveCommandsAsync(
        StreamReader reader,
        StreamWriter writer,
        SemaphoreSlim writeLock,
        string clientId,
        Action<string> serverDisconnected,
        CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                string? line = await reader.ReadLineAsync(cancellationToken);
                if (line == null) break;
                NetworkPacket? packet = NetworkProtocol.Deserialize(line);
                if (packet?.Type == "Disconnect")
                {
                    string message = string.IsNullOrWhiteSpace(packet.Message)
                        ? "Phiên Client đã bị ngắt bởi quản trị viên Server."
                        : packet.Message;

                    // Xác nhận lệnh ngắt với Server trước khi Client đóng socket.
                    // Ghi có khóa đồng bộ để không đè lên gói Telemetry đang gửi.
                    try
                    {
                        await WritePacketAsync(writer, writeLock, new NetworkPacket
                        {
                            Type = "DisconnectAck",
                            ClientId = clientId
                        }, CancellationToken.None);
                    }
                    catch (IOException) { }
                    catch (ObjectDisposedException) { }
                    catch (SocketException) { }

                    serverDisconnected(message);
                    break;
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }
        catch (ObjectDisposedException) { }
        catch (SocketException) { }
    }
}

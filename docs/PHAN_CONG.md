# Phân công và kiến trúc – Network Monitor Tool (Client / Server)

## 1. Phạm vi phiên bản hiện tại

Ứng dụng gồm **hai project Windows Forms độc lập trong cùng Solution** (`NetworkMonitor.sln`):

- `NetworkMonitor.Server`: mở trực tiếp giao diện quản trị, **không yêu cầu đăng nhập**; nhận telemetry, quản lý Client, thống kê/biểu đồ, chọn thiết bị, quét TCP port và ngắt phiên.
- `NetworkMonitor.Client`: project duy nhất có màn hình đăng nhập; người dùng nhập tên máy và IP Server; không có lựa chọn Admin/Người dùng, không cần mật khẩu hoặc mã kết nối.

Hai project có `Program.cs`, `.csproj` và Form riêng. Không có project thứ ba. Màn hình kết nối nằm trong project Client. Hai project dùng chung `ActivityView` và `StatisticsView` qua thư mục `Views` trong Solution Explorer.

## 2. Phân chia thư mục

| Thành phần | File | Trách nhiệm |
|---|---|---|
| Solution | `NetworkMonitor.sln` | Chứa đúng hai project Server và Client |
| Server project | `Server/NetworkMonitor.Server.csproj`, `Server/Program.cs` | Khởi chạy thẳng `ServerForm`, không yêu cầu đăng nhập |
| Client project | `Client/NetworkMonitor.Client.csproj`, `Client/Program.cs` | Hiện màn hình kết nối rồi mở `ClientForm` |
| Login Client | `Client/LoginDialog.cs` | Nhập tên hiển thị và địa chỉ Server |
| Models | `Models/NetworkModels.cs` | DTO telemetry, snapshot, adapter và port scan |
| Giao thức | `Shared/NetworkProtocol.cs` | Packet JSON gửi trên TCP |
| Nhận diện Client | `Shared/ClientIdentity.cs` | Giữ Client ID ổn định qua các lần đăng nhập |
| Client UI | `Client/ClientForm.cs` | Tổng quan, thống kê, tiến trình và cổng của máy hiện tại |
| Client kết nối | `Client/ClientConnectionService.cs` | Kết nối IP Server, gửi telemetry, nhận lệnh Disconnect và tự thử lại khi mạng lỗi |
| Server network | `Server/NetworkServer.cs` | TCP Listener, quản lý phiên, nhận telemetry và ngắt Client |
| Server UI | `Server/ServerForm.cs` | Bảng chọn thiết bị, chi tiết kết nối, thống kê, biểu đồ và quét port |
| Đo băng thông | `Services/BandwidthMonitor.cs` | PerformanceCounter và IPStatistics dự phòng |
| Đọc kết nối | `Services/ConnectionTracker.cs` | Đọc bảng TCP/UDP của Windows và PID trên máy đang chạy ứng dụng |
| Quét Port | `Services/PortScanner.cs` | Đọc cổng TCP LISTEN cục bộ và hỗ trợ Server kiểm tra Client cũ |
| Thống kê | `Services/StatisticsService.cs` | Trung bình, cao nhất, tổng dữ liệu, Ping, mất gói và Jitter |

## 3. Luồng hoạt động

1. Người quản trị chạy `NetworkMonitor.Server`; Server mở thẳng giao diện quản trị và lắng nghe TCP port `45888`. Thanh trạng thái hiển thị IP LAN của máy Server.
2. Người dùng chạy `NetworkMonitor.Client`; màn hình kết nối có Tên hiển thị, IP máy chủ, Kết nối và Thoát.
3. Client gửi packet `Hello` gồm Client ID ổn định, tên hiển thị và tài khoản Windows.
4. Server chấp nhận phiên và trả packet `Welcome`; Client gửi telemetry mỗi giây.
5. Server cập nhật danh sách. Người dùng click vào một dòng để chọn thiết bị; dòng chọn được tô xanh. Chi tiết, biểu đồ và thống kê được cập nhật đúng Client được chọn.
6. Bấm **Ngắt theo dõi** và xác nhận để gửi `Disconnect` tới Client đang chọn. Client dừng gửi dữ liệu và tiếp tục đo cục bộ.
7. Khi Server tắt đột ngột hoặc mạng gián đoạn, Client giữ giao diện và tự thử kết nối lại đến IP đã nhập.
8. Ở **Tiến trình & cổng**, chọn thiết bị. Máy cục bộ đọc bảng TCP LISTEN của Windows. Với Client từ xa, Server ưu tiên danh sách cổng riêng mà Client gửi.

## 4. Giao thức packet

Dữ liệu TCP là JSON phân tách theo dòng (newline-delimited JSON):

| Type | Hướng truyền | Ý nghĩa |
|---|---|---|
| `Hello` | Client → Server | Khai báo Client ID, tên máy và tài khoản |
| `Welcome` | Server → Client | Chấp nhận phiên giám sát |
| `Telemetry` | Client → Server | Gửi băng thông, thông tin card mạng, Ping và metadata TCP/UDP |
| `Disconnect` | Server → Client | Yêu cầu dừng gửi dữ liệu về Server |
| `Rejected` | Server → Client | Từ chối kết nối trùng Client ID đang hoạt động |
| `Goodbye` | Client → Server | Packet kết thúc phiên dự kiến (dành cho mở rộng) |

## 5. Quyền hạn và giới hạn kỹ thuật

- Server không có đăng nhập trong phiên bản này; cần triển khai trong mạng LAN tin cậy và không mở cổng ra Internet công cộng.
- Client chỉ đọc thông tin cục bộ của chính máy đang chạy Client. Cùng kết nối Wi-Fi không giúp Server tự đọc được tiến trình của thiết bị khác.
- Server xem metadata do Client gửi: tiến trình, PID, giao thức và endpoint. Ứng dụng không đọc nội dung trang web, tin nhắn, mật khẩu hoặc giải mã HTTPS.
- UDP trên Windows có thể chỉ cung cấp endpoint cục bộ; không đảm bảo liệt kê IP/port đích của từng datagram.
- Lệnh Disconnect chỉ đóng phiên giám sát TCP, không tắt Wi-Fi hay chặn Internet.
- Danh sách tiến trình đầy đủ chỉ có trên máy cục bộ. Với Client từ xa, Server nhận tối đa 300 dòng TCP/UDP mỗi mẫu cùng danh sách cổng TCP LISTEN riêng.

## 6. Cổng mạng và build

- TCP `45888`: Client kết nối, gửi telemetry và nhận lệnh quản trị.
- Cho phép TCP `45888` qua Windows Defender Firewall trong profile Private.
- Yêu cầu Visual Studio 2022 workload **.NET desktop development** và .NET 8 SDK.

```powershell
dotnet restore .\NetworkMonitor.sln
dotnet build .\NetworkMonitor.sln -c Release
```

```powershell
dotnet run --project .\Server\NetworkMonitor.Server.csproj
dotnet run --project .\Client\NetworkMonitor.Client.csproj
```

## 7. Checklist kiểm thử

| # | Kịch bản | Kết quả mong đợi |
|---|---|---|
| 1 | Build Solution | Hai project Server và Client build thành công |
| 2 | Mở Server | Hiện trực tiếp giao diện quản trị, không xuất hiện đăng nhập |
| 3 | Mở Client | Hiện đăng nhập có Tên máy và IP Server; không có lựa chọn Admin |
| 4 | Client nhập đúng IP LAN | Client xuất hiện trong bảng thiết bị trên Server |
| 5 | Chạy thêm Client khác | Server hiển thị các dòng Client riêng biệt |
| 6 | Click các dòng thiết bị khác nhau | Dòng được tô xanh; chi tiết kết nối, biểu đồ và thống kê đổi theo Client tương ứng |
| 7 | Bấm Quét Port thiết bị đã chọn | Kết quả thuộc đúng thiết bị và khoảng cổng đã chọn |
| 8 | Ngắt Client đã chọn | Chỉ Client tương ứng dừng gửi dữ liệu, cửa sổ và phép đo cục bộ vẫn hoạt động |
| 9 | Mở lại Client và kết nối cùng tên/IP | Server nhận lại Client thành phiên mới |
| 10 | Tắt Server rồi mở lại | Client tự thử kết nối lại khi Server sẵn sàng |

Mở Designer của từng form và hai UserControl theo [hướng dẫn giao diện](../README.md) để kiểm tra việc kéo thả và lưu lại bố cục.

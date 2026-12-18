# Network Monitor

[Tổng quan đề tài giám sát mạng, chức năng, công nghệ, bảo mật và hướng dẫn kiểm thử](docs/GIAM_SAT_MANG.md)

Mở `NetworkMonitor.sln` bằng Visual Studio với workload **.NET desktop development**, .NET 8 SDK và Windows 10 build 19041 trở lên. Solution dùng hai project trong `Server/` và `Client/`. Các tệp Form1 và project cũ ở thư mục gốc nằm ngoài solution.

## Chỉnh bằng WinForms Designer

Build solution một lần. Chọn file sau trong Solution Explorer rồi nhấn **Shift + F7** hoặc **View Designer**.

| Màn hình | File mở bằng Designer | Nội dung |
|---|---|---|
| Quản trị | `Server/ServerForm.cs` | Tổng quan, Client, Hotspot, Thống kê, Quét cổng, Bảo mật |
| Kết nối | `Client/LoginDialog.cs` | Mã thiết bị, máy chủ, cổng và xác nhận chia sẻ |
| Người dùng | `Client/ClientForm.cs` | Chọn card mạng, tốc độ, tổng lưu lượng, ping và biểu đồ |

Để chỉnh **Hotspot** hoặc **Bảo mật**, mở **View Designer** của `ServerForm.cs` rồi bấm vào tên tab trên form. Các file `ServerForm.Hotspot.cs`, `ServerForm.Security.cs` và `ServerForm.Monitoring.cs` chứa mã xử lý của cùng form. Dùng **F7** để xem mã.

Mỗi form có `.Designer.cs` và `.resx` cùng tên. Dùng **View → Other Windows → Document Outline** để chọn GroupBox, thẻ hoặc biểu đồ ScottPlot. Kéo trực tiếp control để đổi vị trí và kích thước, hoặc sửa Location, Size và Anchor trong Properties. Kéo vạch chia của SplitContainer để thay đổi tỷ lệ bảng và biểu đồ. Giữ tên control được mã xử lý sự kiện tham chiếu. Label trạng thái và số đo thay đổi khi chạy.

## Ghép nối hai máy

1. Mở Server và Client. Khi khởi động Server, dịch vụ TCP đang tắt. Hai ứng dụng tạo chứng chỉ riêng trong kho chứng chỉ cá nhân của tài khoản Windows.
2. Ở màn hình kết nối Client, sao chép mã thiết bị. Trên Server, mở **Bảo mật**, đặt tên quản lý, dán mã vào ô bên phải. So sánh đủ 64 ký tự với mã trên thiết bị rồi **Phê duyệt**.
3. Sao chép mã máy chủ ở tab **Bảo mật** về ô **Mã máy chủ** của Client. Đối chiếu hai mã bằng kênh đã tin cậy. Mã là dấu vân tay SHA-256 của chứng chỉ. Khóa riêng được giữ trên từng máy.
4. Mở tab **Client** của Server. Để thử trên một máy, giữ `127.0.0.1` ở cả hai ứng dụng. Dùng LAN thì chọn IPv4 của card cần nhận kết nối và nhập IP của Client, hoặc một mạng con CIDR tin cậy. Ô nguồn để trống sẽ bị từ chối. Ví dụ với Server `192.168.1.10/24`, có thể nhập riêng `192.168.1.20`.
5. Chọn **Khởi động Server**, nhập đúng IPv4 và cổng máy chủ trên Client, bấm **Kết nối**. Cổng TCP mặc định là `45888`. Cập nhật cả Client và Server cùng bản để hai bên dùng cùng giao thức TLS hai chiều và định dạng phân trang.
6. Chọn dòng thiết bị ở **Client** để xem kết nối hoặc chuyển sang **Thống kê**. **Ngắt phiên Client** kết thúc một phiên và giữ đo cục bộ. **Dừng Server** đóng tất cả các phiên Client sau xác nhận. **Thu hồi quyền truy cập** trong tab **Bảo mật** đồng thời gỡ quyền kết nối lại. **Đổi máy chủ** trên Client đưa người dùng về form ghép nối.

Danh sách được duyệt nằm ở `%LOCALAPPDATA%\NetworkMonitor\Server\allowed.json`. Chứng chỉ có hạn một năm. Khi chứng chỉ đổi, đối chiếu mã mới và thu hồi mã cũ. Không gửi file khóa cho bên khác. Chỉ cho người quản trị tin cậy truy cập tài khoản Windows chạy Server. Nhật ký giao diện giữ tối đa 500 dòng trong phiên.

## Theo dõi và lọc dữ liệu

Gõ vào ô **Tìm** để lọc ngay, bấm **Xóa lọc** để khôi phục danh sách. Bấm tiêu đề cột danh sách để đổi thứ tự. Số đầu trong bộ đếm là số dòng đang hiện. Các số tổng trên **Tổng quan** luôn tính cả thiết bị đã lọc ẩn.

| Tab | Thông tin và thao tác |
|---|---|
| Tổng quan | Tìm tên, IP, MAC hoặc loại kết nối. Lọc máy có Client, qua Hotspot hoặc chỉ dùng Hotspot. |
| Client | Tìm tên quản lý, tên do Client gửi, tài khoản, IP, MAC hoặc card. Nếu bộ lọc ẩn máy đã chọn, chọn lại một dòng trước khi ngắt phiên. |
| Kết nối TCP/UDP | Bảng của toàn máy Client. Tìm tiến trình, PID, IP hoặc cổng ở hai đầu. Có thể kết hợp giao thức và trạng thái. TCP và UDP bao gồm cả IPv6. |
| Chi tiết mạng và băng thông | Phân biệt IP phiên đến Server với IP card đo trên Client. Xem DNS IPv4, subnet mask, gateway, MAC, tốc độ liên kết, ping, số PID có kết nối và biểu đồ. |
| Thống kê | Chọn trực tiếp máy đang kết nối. Thống kê dùng các mẫu đang lưu, tối đa 3.600 mẫu mỗi loại. Biểu đồ và thống kê bắt đầu lại khi đổi card hoặc đổi phiên. |
| Hotspot | Tìm tên, IP hoặc MAC. Có thể xem tối đa 500 lượt đã rời trong phiên chạy Server. Thời điểm cuối là lần quan sát gần nhất. |
| Quét cổng | Lọc kết quả theo tên, IP, dịch vụ, cổng và trạng thái. |
| Bảo mật | Xem phạm vi lắng nghe và hạn chứng chỉ Server. Tìm tên, mã SHA-256, trạng thái trực tuyến. Lọc nhật ký theo từ khóa, giờ hiển thị và loại sự kiện. Ngày duyệt của dữ liệu cũ được ghi là “Chưa rõ”. |

Client đo lại danh sách kết nối khoảng mỗi 5 lần lấy mẫu. Server chỉ thay bảng khi nhận đủ các trang của lần đo tiếp theo. Trong lúc chờ, dòng dưới bảng cho biết giờ lấy mẫu đang xem và tiến độ nhận bảng mới. Mỗi lần đo truyền tối đa **8.192 dòng kết nối** và **4.096 cổng TCP LISTEN**. Khi vượt giới hạn, Server hiển thị tổng số do Client báo và cảnh báo dữ liệu bị giới hạn. Bộ lọc, số PID và CSV chỉ dựa trên các dòng đã nhận.

**CSV đang hiện** xuất các dòng theo bộ lọc và thứ tự đang xem. Trong tab Client, nút này chỉ xuất kết nối của máy đã chọn. **CSV kết nối mọi Client** ghi riêng từng máy có bảng kết nối vào thư mục được chọn, bỏ qua bộ lọc. Trong tab Quét cổng, **CSV tất cả** lấy toàn bộ kết quả của lượt quét.

## Hotspot và giới hạn quan sát

Tab **Hotspot** đọc trạng thái điểm phát của Windows khi mở. Có thể bật hoặc tắt điểm phát sau xác nhận. Để đổi tên và mật khẩu, tắt điểm phát, nhập tên và mật khẩu mới rồi chọn **Lưu cấu hình**. Hành động này thay đổi cấu hình Mobile Hotspot của Windows. Đóng ứng dụng giữ trạng thái điểm phát hiện tại.

Khi điểm phát hoạt động, Server cập nhật danh sách khoảng bốn giây một lần. Thời gian hiển thị tính từ lúc ứng dụng phát hiện thiết bị. IP và tên phụ thuộc dữ liệu Windows trả về. Chỉ báo tốc độ chung nếu xác định được đúng một card Wi-Fi Direct khớp với IP thiết bị. Số đo trên card có thể gồm cả lưu lượng nội bộ.

Không cần mở TCP cho điện thoại chỉ dùng Wi-Fi. Ứng dụng chưa đo riêng lưu lượng, chặn Internet hoặc giới hạn tốc độ của từng thiết bị không cài Client. Dấu “—” biểu thị thiếu dữ liệu. Đối chiếu IP và MAC chỉ hỗ trợ gộp dòng, không cấp quyền. Thiết bị đổi MAC, sử dụng nhiều card hoặc thiếu thông tin có thể xuất hiện riêng.

Radmin VPN tạo một mạng ảo. Với máy chỉ tham gia Radmin, xem thành viên trong ứng dụng Radmin. Muốn có thống kê nội bộ, máy đó cần chạy Client đã ghép nối. Server không tự chọn card VPN.

## Tường lửa

Thử trên cùng máy hoặc chỉ dùng tab Hotspot thì không cần cấp quyền nhận TCP bên ngoài. Giữ tường lửa bật. Không mở cổng trên router, không cấp quyền Public rộng cho toàn bộ ứng dụng. Không bấm cho phép trên mọi mạng nếu Windows hỏi.

Nếu cần nhận qua LAN, có thể chạy thủ công script sau bằng PowerShell quản trị từ thư mục dự án, sau khi thay hai IP bằng đúng địa chỉ của mình. Bản xem trước không đổi cấu hình.

```powershell
.\tools\Allow-TrustedClient.ps1 -ServerIP 192.168.1.10 -ClientIP 192.168.1.20 -Configuration Debug -Port 45888 -WhatIf
```

Sau khi đối chiếu đường dẫn EXE, địa chỉ, cổng, card và profile, bỏ `-WhatIf` để yêu cầu Windows xác nhận. Chỉ cho phép một IPv4 nguồn trên đúng card. Chọn `-Configuration Release` khi chạy bản Release. Quy tắc tồn tại sau khi thoát. Có thể vô hiệu hóa quy tắc theo tên được in ra trong **Windows Defender Firewall with Advanced Security → Inbound Rules**. Quy tắc chặn hiện có có thể được ưu tiên hơn quy tắc cho phép.

`tools/Disable-LegacyServerRules.ps1` chỉ vô hiệu hóa ngoại lệ Public tự tạo của bản Debug cũ tại `Server/bin/Debug/net8.0-windows/NetworkMonitor.Server.exe`. Cả hai script đều hỗ trợ `-WhatIf`, không được gọi bởi Client hay Server.

## Build và kiểm thử

```powershell
dotnet build NetworkMonitor.sln -c Release
dotnet run --project Checks/NetworkMonitor.Checks.csproj
dotnet run --project Checks/NetworkMonitor.Checks.csproj -- --ui
dotnet run --project Checks/NetworkMonitor.Checks.csproj -- --wifi-read
```

Bộ kiểm thử riêng dùng localhost và chứng chỉ tạm. Chế độ `--ui` kết xuất các màn hình vào thư mục output của Checks mà không mở dịch vụ thật. Chế độ `--wifi-read` chỉ đọc trạng thái và số thiết bị. Xem [kiến trúc và checklist](docs/PHAN_CONG.md).

# Phân công Network Monitor

## Thành phần

| Trách nhiệm | Nơi chỉnh sửa |
|---|---|
| Bố cục giao diện | Mở ServerForm, ClientForm hoặc LoginDialog bằng WinForms Designer. Mỗi form có Designer và resx riêng. |
| Trạng thái, biểu đồ, CSV và kiểm kê cổng | Server/ServerForm.cs |
| Bảng dữ liệu, bộ lọc, sắp xếp, chọn phiên | Shared/MonitorTable.cs, Server/ServerForm.Monitoring.cs |
| Chia và ghép các trang kết nối | Client/ConnectionPageSender.cs, Server/ConnectionAssembler.cs |
| Phê duyệt và ghép nối | Shared/Pairing.cs, Client/ServerPairing.cs, Server/PairingWindow.cs, Server/ServerForm.Pairing.cs |
| Thu hồi, giới hạn IPv4 | Server/ServerForm.Security.cs, Server/TrustedClients.cs |
| Thống kê đa nguồn | Server/ServerForm.Statistics.cs, Shared/AdapterSampler.cs |
| Tiến trình, PID và cổng của máy chủ và các Client | Server/ServerForm.Activity.cs, Shared/LocalActivity.cs, Services/ConnectionTracker.cs |
| Hotspot Windows, số liệu card phát và đối chiếu card Client | Server/HotspotService.cs, Server/ServerForm.Hotspot.cs, Server/WifiLink.cs |
| Tiếp nhận phiên và hủy tác vụ | Server/NetworkServer.cs |
| Đo dữ liệu và kết nối lại | Client/ClientForm.cs, Client/ClientConnectionService.cs |
| Định dạng bản tin, xác thực chứng chỉ | Shared/NetworkProtocol.cs, Shared/DeviceCertificate.cs, Shared/SecureChannel.cs |
| Truy vấn card, kết nối, thống kê | Services/ |

## Vòng đời kết nối

1. Server đo cục bộ và đọc Hotspot độc lập với TCP. Quản trị viên chọn địa chỉ lắng nghe và phạm vi IP nguồn khi muốn nhận Client. Tạo lời mời một lần có hiệu lực 2 phút để Client mở tệp và bấm Kết nối. Khi không dùng tệp, có thể xác nhận mã ngắn trên cả hai máy hoặc duyệt thủ công đủ dấu vân tay. Khi đổi chứng chỉ, cần xác minh lại. Dừng dịch vụ khi địa chỉ lắng nghe không còn khả dụng. `Server/ListenerSettings.cs` lưu phạm vi đã xác nhận cho tùy chọn tự bật. `Shared/BandwidthChart.cs` vẽ cùng cửa sổ 60 mẫu thực ở Client và Server.
2. Hai bên xác minh chứng chỉ, vai trò, thời hạn và mã SHA-256 qua TLS 1.2 hoặc 1.3. Client gửi Hello sau khi xác thực. Server lấy định danh từ chứng chỉ và nhãn quản lý do quản trị viên đặt. Tên máy và tài khoản Windows là thông tin tự khai.
3. Server từ chối phiên trùng. Sau Welcome, Client gửi Telemetry xấp xỉ mỗi giây. Bản tin JSON UTF-8 có tiền tố 4 byte độ dài theo thứ tự byte mạng, giới hạn 512 KiB. Mỗi khung chứa tối đa 160 dòng kết nối và 4.096 cổng lắng nghe. Khi còn trang, Client chờ 400 ms sau khi ghi mỗi lần. Mỗi phiên có bộ đệm riêng, tối đa 8.192 dòng cho một lần chụp. Server kiểm tra mã lần chụp, vị trí, tổng dòng, thời điểm lấy mẫu và hạn 60 giây. Bảng đã công bố được giữ nguyên đến khi đủ số dòng trong giới hạn hoặc khi Client báo mất dữ liệu. Số tổng hiện tại có thể mới hơn bảng đang xem. Chỉ xem bảng cổng do Client đã xác thực gửi. Khi thiếu dữ liệu, chờ lần đo tiếp theo.
4. Server xử lý tối đa 32 kết nối kể cả bắt tay, 8 lần thử mỗi 10 giây trên một IP, 4 bản tin mỗi giây mỗi phiên. Thời hạn xác thực và Hello là 8 giây. Mỗi lần đọc mẫu có thời hạn 12 giây. Mỗi phiên giữ mẫu mới nhất. Hàng đợi nhật ký có giới hạn. Giao diện duyệt mẫu theo nhịp riêng nên số điểm đo có thể ít hơn số bản tin.
5. Ngắt phiên Client dùng mã phiên cụ thể. Thu hồi ghi lại danh sách được phép và chấm dứt phiên đang hoạt động. Khi mất đường truyền, Client chờ cố định 15 giây sau mỗi lần thất bại rồi thử lại. Khi nhận Disconnect hoặc Revoked, Client chỉ tiếp tục đo cục bộ.
6. Số liệu do Client cung cấp có thể sai. Xác thực chứng chỉ xác nhận bên truyền dữ liệu. Cần kiểm chứng riêng độ chính xác của số đo khi sử dụng để ra quyết định.

## Giới hạn

Quản trị diễn ra trong phiên Windows cục bộ. Phần mềm không cung cấp điều khiển máy từ xa. Ngắt phiên Client không cắt Internet. Khả năng đo riêng, giới hạn tốc độ và chặn từng thiết bị không cài app cần kiểm chứng tại thành phần chuyển tiếp mạng. API danh sách Hotspot không trả về bộ đếm byte riêng cho từng thiết bị.

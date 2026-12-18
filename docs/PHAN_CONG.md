# Phân công và kiểm thử Network Monitor

## Thành phần

| Trách nhiệm | Nơi chỉnh sửa |
|---|---|
| Bố cục giao diện | Mở ServerForm, ClientForm hoặc LoginDialog bằng WinForms Designer. Mỗi form có Designer và resx riêng. |
| Trạng thái, biểu đồ, CSV và kiểm kê cổng | Server/ServerForm.cs |
| Bảng dữ liệu, bộ lọc, sắp xếp, chọn phiên | Server/MonitorTable.cs, Server/ServerForm.Monitoring.cs |
| Chia và ghép các trang kết nối | Client/ConnectionPageSender.cs, Server/ConnectionAssembler.cs |
| Phê duyệt, thu hồi, giới hạn IPv4 | Server/ServerForm.Security.cs, Server/TrustedClients.cs |
| Hotspot Windows và số liệu card phát | Server/HotspotService.cs, Server/ServerForm.Hotspot.cs |
| Tiếp nhận phiên và hủy tác vụ | Server/NetworkServer.cs |
| Đo dữ liệu và kết nối lại | Client/ClientForm.cs, Client/ClientConnectionService.cs |
| Định dạng bản tin, xác thực chứng chỉ | Shared/NetworkProtocol.cs, Shared/DeviceCertificate.cs, Shared/SecureChannel.cs |
| Truy vấn card, kết nối, thống kê | Services/ |
| Kiểm thử độc lập | Checks/Program.cs |

## Vòng đời kết nối

1. Quản trị viên duyệt trước dấu vân tay chứng chỉ Client và chọn phạm vi nhận. Server chỉ nhận trên một IPv4. Dừng dịch vụ nếu card đã chọn không còn địa chỉ đó.
2. Hai bên xác minh chứng chỉ, vai trò, thời hạn và mã SHA-256 qua TLS 1.2 hoặc 1.3. Client gửi Hello sau khi xác thực. Server lấy định danh từ chứng chỉ và nhãn quản lý do quản trị viên đặt. Tên máy và tài khoản Windows là thông tin tự khai.
3. Server từ chối phiên trùng. Sau Welcome, Client gửi Telemetry xấp xỉ mỗi giây. Bản tin JSON UTF-8 có tiền tố 4 byte độ dài theo thứ tự byte mạng, giới hạn 512 KiB. Mỗi khung chứa tối đa 160 dòng kết nối và 4.096 cổng lắng nghe. Khi còn trang, Client chờ 400 ms sau khi ghi mỗi lần. Mỗi phiên có bộ đệm riêng, tối đa 8.192 dòng cho một lần chụp. Server kiểm tra mã lần chụp, vị trí, tổng dòng, thời điểm lấy mẫu và hạn 60 giây. Bảng đã công bố được giữ nguyên đến khi đủ số dòng trong giới hạn hoặc khi Client báo mất dữ liệu. Số tổng hiện tại có thể mới hơn bảng đang xem. Chỉ xem bảng cổng do Client đã xác thực gửi. Khi thiếu dữ liệu, chờ lần đo tiếp theo.
4. Server xử lý tối đa 32 kết nối kể cả bắt tay, 8 lần thử mỗi 10 giây trên một IP, 4 bản tin mỗi giây mỗi phiên. Thời hạn xác thực và Hello là 8 giây. Mỗi lần đọc mẫu có thời hạn 12 giây. Mỗi phiên giữ mẫu mới nhất. Hàng đợi nhật ký có giới hạn. Giao diện duyệt mẫu theo nhịp riêng nên số điểm đo có thể ít hơn số bản tin.
5. Ngắt phiên Client dùng mã phiên cụ thể. Thu hồi ghi lại danh sách được phép và chấm dứt phiên đang hoạt động. Khi mất đường truyền, Client tự thử lại với khoảng chờ tăng dần. Khi nhận Disconnect, Client chỉ tiếp tục đo cục bộ.
6. Số liệu do Client cung cấp có thể sai. Xác thực chứng chỉ xác nhận bên truyền dữ liệu. Cần kiểm chứng riêng độ chính xác của số đo khi sử dụng để ra quyết định.

## Kiểm thử tự động

Dự án Checks kiểm tra việc đọc danh sách duyệt cũ, giới hạn bản tin, trang thiếu hoặc sai thứ tự, ghép bảng khi có mẫu mới và truyền 673 dòng qua TLS trên localhost. Chế độ `--ui` dùng dữ liệu giả lập để kiểm tra lọc, sắp xếp, giữ lựa chọn, CSV, đồng bộ máy giữa hai tab, lịch sử Hotspot và bố cục ở nhiều kích thước. Không bật điểm phát trong các bài thử này.

## Kiểm thử bổ sung trên thiết bị thật

- Mở từng form trong Visual Studio Designer và thử thay đổi bố cục. Kiểm tra hiển thị tại mức DPI của máy đích.
- Ghép hai máy trên mạng thử nghiệm, chọn IP nguồn cụ thể. Kiểm tra truy cập bị từ chối ngoài phạm vi và sau khi thu hồi.
- Theo dõi biểu đồ, đổi card, ngắt mạng rồi kết nối lại. Kiểm tra Client cũ không ghi đè phiên mới, thao tác ngắt một máy không ảnh hưởng máy còn lại.
- Chạy Hotspot độc lập trên phần cứng hỗ trợ. Kết nối điện thoại thử nghiệm, đối chiếu số thiết bị với Windows, thời gian phát hiện, rời mạng và địa chỉ riêng tư. Kiểm tra cổng ứng dụng vẫn đóng.
- Chạy kết hợp với một máy có Client đang dùng chính Hotspot. Kiểm tra thiết bị được gộp khi đủ thông tin, mỗi mẫu chỉ được cộng một lần. Không quy số liệu cả card cho từng IP.
- Thử chờ, dừng, khởi động lại và đóng cửa sổ khi có tác vụ. Kiểm tra mức sử dụng CPU và bộ nhớ trong thời gian dài trước khi triển khai thực tế.

## Giới hạn

Quản trị diễn ra trong phiên Windows cục bộ. Phần mềm không cung cấp điều khiển máy từ xa. Ngắt phiên Client không cắt Internet. Khả năng đo riêng, giới hạn tốc độ và chặn từng thiết bị không cài app cần kiểm chứng tại thành phần chuyển tiếp mạng. API danh sách Hotspot không trả về bộ đếm byte riêng cho từng thiết bị.

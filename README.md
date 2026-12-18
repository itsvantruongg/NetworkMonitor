# Network Monitor - Client / Server

## Các thay đổi phía Server

- Bỏ tiêu đề lớn trong giao diện; tên cửa sổ đổi thành `Network Monitor - Server`.
- Đổi tab `Thiết bị & Thống kê` thành `Tổng quan`.
- Bỏ nhóm 4 nút thao tác cũ. Nút `Ngắt kết nối` nằm trực tiếp trên từng dòng máy khách.
- Nút `Làm mới` được thu nhỏ và đặt cạnh tiêu đề `Danh sách máy khách`.
- Nút `Xuất CSV` đặt cạnh khu vực `Kết nối TCP/UDP`; khi xuất sẽ tạo một file CSV riêng cho từng máy khách trong thư mục đã chọn.
- Tab `Quét cổng` có danh sách chọn thiết bị (bao gồm `localhost` và các máy khách đang kết nối), lọc theo từ khóa/trạng thái và file CSV được đặt tên theo thiết bị đang quét.
- Với cổng tùy chỉnh trên `localhost`, tên dịch vụ hiển thị `localhost` thay cho `Custom`.
- Quét cổng dùng `ConnectAsync` bất đồng bộ kết hợp `Parallel.ForEachAsync`; nút `Dừng` hủy các kết nối đang chờ, không chặn luồng giao diện bằng `.GetAwaiter().GetResult()`. Lỗi phát sinh trong lúc hủy được xử lý để không làm thoát ứng dụng.
- Tab `Quét cổng` có nút `Xuất CSV` riêng. File CSV được đặt tên theo thiết bị/IP và chứa tên thiết bị, IP, cổng, tên dịch vụ, trạng thái và độ trễ. Khi dừng giữa chừng, vẫn có thể xuất các kết quả đã thu thập. Không dùng kéo-thả.
- Nút `Làm mới thiết bị` được mở rộng chiều ngang để hiển thị đầy đủ nội dung.
- Khi chọn `localhost`, Server đọc trực tiếp các cổng TCP đang `LISTEN` trên máy Server. Khi chọn máy Client, Client gửi riêng danh sách cổng TCP `LISTEN` thực tế của chính nó qua telemetry; Server lọc danh sách theo khoảng cổng đã chọn. Nếu Client cũ chưa gửi dữ liệu cổng, Server dùng TCP Connect scan dự phòng.
- Dải quét mặc định là `1-10000`, bao gồm các ví dụ cổng `3001` và `1443`. Cổng `1443` được nhận diện là `MSSQL`; cổng `3001` hiển thị `localhost`. Chỉ liệt kê/quét cổng TCP, không phải UDP.
- Khi Server chủ động ngắt phiên, Client không đóng cửa sổ giám sát. Kênh gửi telemetry dừng nhưng `BandwidthMonitor` và timer trên Client tiếp tục đọc tốc độ/tổng lưu lượng của card mạng tại máy Client.

## Mở project

Mở `NetworkMonitor.sln` bằng Visual Studio 2022/2026 có hỗ trợ .NET 8, sau đó Build Solution và chạy project Server/Client theo nhu cầu.

> Ghi chú: Môi trường tạo bản chỉnh sửa này không có .NET SDK/Visual Studio nên chưa thể chạy build thực tế. Cần build lại trên Windows trước khi nộp/chạy.

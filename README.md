# Network Monitor – Ứng dụng giám sát mạng Client/Server

Mở `NetworkMonitor.sln` bằng Visual Studio có .NET 8 và workload **.NET desktop development**. Build Solution trước khi mở Designer để Visual Studio nạp được các control dùng chung.

## Chạy thử

1. Chạy `NetworkMonitor.Server`. Thanh trạng thái cho biết địa chỉ IP và cổng TCP của Server.
2. Chạy `NetworkMonitor.Client`, nhập tên hiển thị và địa chỉ máy chủ rồi bấm **Kết nối**. Dùng `127.0.0.1` khi chạy cùng máy. Trên máy khác, nhập IP hoặc tên của máy chạy Server.
3. Chọn một Client ở **Tổng quan** để xem biểu đồ và kết nối TCP/UDP. **Ngắt theo dõi** kết thúc phiên gửi dữ liệu của Client được chọn. Client vẫn đo cục bộ.

Bản này dùng JSON qua TCP 45888, chưa có xác thực bằng mật khẩu hoặc TLS. Chỉ dùng trong mạng thử nghiệm tin cậy.

## Chỉnh giao diện bằng kéo thả

Trong Solution Explorer, chọn file rồi nhấn **Shift + F7**. Chỉnh vị trí, kích thước, thuộc tính và cột bảng trong Designer. Với `TableLayoutPanel`, dùng **Edit Rows and Columns** để thay đổi kích thước hàng và cột. Dùng `Anchor` và `Dock` để điều chỉnh cách các control co giãn.

| Phần muốn chỉnh | File trong Solution Explorer |
|---|---|
| Tổng quan Server, chọn Client, nút ngắt theo dõi và xuất CSV | `NetworkMonitor.Server → ServerForm.cs` |
| Tổng quan Client, chọn card mạng, nút thoát | `NetworkMonitor.Client → ClientForm.cs` |
| Hộp kết nối Client | `NetworkMonitor.Client → LoginDialog.cs` |
| Bảng và biểu đồ thống kê | `Views → StatisticsView.cs` |
| Tiến trình, kết nối TCP/UDP, quét cổng và bộ lọc | `Views → ActivityView.cs` |

Hai mục trong `Views` liên kết đến cùng file vật lý trong `Shared`. Chỉnh ở một project sẽ áp dụng cho cả hai. Để sửa nút hoặc cột bên trong một mục, mở trực tiếp file của mục đó. Các giá trị đo và đường biểu đồ được cập nhật khi chạy.

## Đọc số liệu

- **Tổng quan → Máy chủ (máy này)** hiển thị card và IP đang đo, tốc độ và tổng dung lượng tải xuống, tải lên, ping gateway và số dòng TCP/UDP toàn máy. Bấm **Xem thống kê** để mở biểu đồ Server hoặc đổi card mạng. Các số đo này có cả khi chưa có Client kết nối. Dấu `—` nghĩa là chưa có số đo.
- **Các Client đang kết nối** chỉ cộng số liệu do các Client báo về. Ô tìm kiếm chỉ lọc bảng. Nút CSV ở danh sách xuất mỗi Client một file. Nút CSV trong phần chi tiết chỉ xuất kết nối của máy đang chọn.
- **Thống kê** hiển thị tốc độ, tổng dữ liệu từ khi đo, ping, mất gói và jitter. Biểu đồ băng thông giữ tối đa 3.600 mẫu. TCP/UDP tính trên toàn máy.
- Trên Server, chọn **Thống kê → Thiết bị → Máy chủ (máy này)** để xem số liệu ngay cả khi chưa có Client. **Card mạng** mặc định chọn tự động theo đường ra Internet. Bạn có thể chọn card cụ thể. Server đo lưu lượng của card đó và ping gateway nếu có. Đổi qua lại giữa Server và Client giữ nguyên lịch sử. Đổi sang card khác bắt đầu lượt đo mới. Khi xem Client, ô card mạng hiển thị card mà Client đang đo.
- **Tiến trình & cổng** mặc định hiển thị máy đang chạy ứng dụng. Chọn tiến trình rồi bấm **Xem kết nối** để lọc theo PID. Dùng **Xóa lọc** để quay lại danh sách đầy đủ.
- **Quét cổng** đọc các cổng TCP đang lắng nghe trong khoảng đã chọn, mặc định từ 1 đến 10.000. Tên dịch vụ chỉ là gợi ý theo số cổng. Cột tiến trình và PID dựa trên thông tin Windows cung cấp.
- Khi chọn Client từ xa trên Server, bảng tiến trình chỉ có PID từ tối đa 300 dòng TCP/UDP mỗi mẫu. Danh sách cổng TCP LISTEN được gửi riêng. Dấu `—` ở cột tiến trình nghĩa là chưa có thông tin chủ sở hữu. Với Client cũ thiếu danh sách LISTEN, Server có thể dùng cơ chế kiểm tra TCP trực tiếp hiện có.

Xem thêm [Kiến trúc và các tình huống kiểm thử](docs/PHAN_CONG.md).

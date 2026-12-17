# Network Monitor Tool – Client / Server

Ứng dụng C# Windows Forms (.NET 8) gồm **hai project độc lập trong cùng một Solution** (`NetworkMonitor.sln`):

- `NetworkMonitor.Server`: mở thẳng giao diện quản trị, **không yêu cầu đăng nhập**. Server quản lý thiết bị Client, xem metadata kết nối, thống kê/biểu đồ, quét TCP port và ngắt phiên.
- `NetworkMonitor.Client`: là project duy nhất có màn hình đăng nhập. Người dùng nhập tên máy và IP Server; không có lựa chọn Admin/Người dùng, không cần mật khẩu hoặc mã kết nối.


## Sửa lỗi cột cuối bảng bị che khi thu nhỏ

- Đã bỏ chế độ cố định cột (`Frozen`) ở bảng thiết bị và các bảng Server; tất cả cột cùng co giãn theo vùng hiển thị.
- Mỗi bảng tự tính lại `MinimumWidth` theo chiều rộng thực tế, thay vì giữ ngưỡng cứng khiến cột ngoài cùng bị đẩy ra ngoài.
- Các cột vẫn dùng chế độ `Fill` để phân bổ phần chiều rộng còn lại theo tỷ lệ.
- Chỉ cần cuộn ngang khi cửa sổ nhỏ hơn mức tối thiểu có thể đọc được; ở kích thước cửa sổ tối thiểu được hỗ trợ, cột cuối vẫn nằm trong vùng bảng.

## Cập nhật giao diện máy chủ

- Thanh thao tác ở tab **Thiết bị & Thống kê** được bố trí thành các ô riêng bằng `TableLayoutPanel`; thông tin thiết bị đang chọn nằm ở hàng thứ hai. Các nút không còn phụ thuộc vào một hàng `FlowLayoutPanel` cố định nên hạn chế chồng lấn khi thay đổi kích thước cửa sổ.
- Thanh công cụ ở tab **Quét cổng** tách nút thao tác và trạng thái thành hai hàng; vùng nút có thể tự xuống dòng và cuộn khi không đủ chiều rộng.
- Nhãn, thông báo, tiêu đề biểu đồ và các chỉ số hiển thị đã được chuẩn hóa sang tiếng Việt: **máy khách**, **máy chủ**, **tải xuống**, **tải lên**, **cổng**, **thời gian chờ**. Các thuật ngữ kỹ thuật phổ biến như TCP, UDP, IP, Ping, PID và CSV được giữ nguyên.

## 1. Cấu trúc

```text
NetworkMonitor-main/
├── NetworkMonitor.sln
├── Client/
│   ├── NetworkMonitor.Client.csproj
│   ├── Program.cs
│   ├── ClientForm.cs
│   └── ClientConnectionService.cs
├── Server/
│   ├── NetworkMonitor.Server.csproj
│   ├── Program.cs
│   ├── ServerForm.cs
│   └── NetworkServer.cs
├── Models/
├── Shared/
│   ├── LoginDialog.cs         # Chỉ Client sử dụng
│   ├── NetworkProtocol.cs
│   ├── ClientIdentity.cs
│   ├── FormatHelper.cs
│   └── CsvExporter.cs
├── Services/
└── app.manifest
```

Chỉ có hai project trong Solution. `LoginDialog.cs` được link vào project Client, không được biên dịch trong project Server.

## 2. Màn hình Client đăng nhập

Khi chạy Client, màn hình đăng nhập chỉ có:

- **Tên máy**: mặc định là tên Windows hiện tại, có thể chỉnh sửa.
- **IP Server**: mặc định `127.0.0.1` để thử trên cùng máy. Khi dùng máy khác, nhập IPv4 LAN của máy Server, ví dụ `192.168.1.10`.
- Nút Đăng nhập và Thoát. Không có lựa chọn vai trò Admin, không cần mật khẩu hoặc mã ghép nối.

Khi Server chủ động ngắt phiên, Client quay lại màn hình đăng nhập và có thể đăng nhập lại bằng cùng tên/IP. Nếu Server tạm thời mất mạng hoặc khởi động lại ngoài dự kiến, Client tự thử kết nối lại đến IP đã nhập.

## 3. Chức năng Client

- Có danh sách chọn card mạng ngay trên giao diện Client; không cố định Wi-Fi, Ethernet hay tên adapter nào.
- Mặc định `Tự động (card đang dùng Internet)`: ứng dụng xác định adapter theo default route của Windows và tự đổi khi đường mạng mặc định thay đổi.
- Có thể chọn thủ công bất kỳ card Wi-Fi/Ethernet/adapter khả dụng nào trong danh sách. Danh sách được làm mới định kỳ; nếu card bị tháo khỏi Windows, Client quay lại chế độ tự động.
- Khi đổi card, tốc độ, tổng dữ liệu, thông tin IP/Gateway/MAC và biểu đồ được khởi tạo lại theo card mới; telemetry gửi về Server cũng dùng adapter đang chọn.
- Đo tốc độ Download/Upload, tổng dữ liệu và Ping (ưu tiên ping Gateway của card đang chọn).
- Biểu đồ tốc độ truyền dữ liệu 60 giây gần nhất.
- Gửi telemetry và metadata kết nối TCP/UDP của chính máy Client về Server.
- Chỉ giám sát máy đang chạy Client; không có quét port hoặc chức năng quản trị máy khác.

## 4. Chức năng Server

- Chạy trực tiếp `ServerForm`, không hiện màn hình đăng nhập.
- Bảng danh sách Client đang kết nối, gồm tên máy, tài khoản Windows, IP, card mạng, Download/Upload, số kết nối và Ping.
- Click vào bất kỳ ô nào của một dòng để chọn cả thiết bị. Dòng được chọn được tô xanh rõ ràng; lựa chọn được giữ ổn định trong lúc dữ liệu tự làm mới mỗi giây.
- Khi chọn thiết bị, Server hiển thị chi tiết kết nối TCP/UDP, biểu đồ băng thông và thống kê của đúng thiết bị đó.
- Nút `Quét Port thiết bị đã chọn` quét đúng IP của dòng đang chọn.
- Nút `Ngắt kết nối Client` đưa đúng Client về màn hình đăng nhập. Client có thể đăng nhập lại ngay.
- Thanh trạng thái hiển thị IP LAN của Server để nhập vào màn hình đăng nhập Client.

Ngắt phiên chỉ đóng kết nối giám sát TCP giữa Client và Server, không tắt Wi-Fi hay chặn Internet trên máy Client.

## 5. Giao thức và cổng mạng

- TCP `45888`: Client gửi telemetry và nhận lệnh quản trị.
- Server lắng nghe trên tất cả giao diện mạng (`0.0.0.0`).
- Client kết nối trực tiếp bằng IP Server đã nhập. Không cần mã kết nối hoặc UDP Broadcast.
- Cho phép TCP `45888` qua Windows Defender Firewall trên profile Private. Không mở cổng ra Internet công cộng.

## 6. Build và chạy

Yêu cầu Visual Studio 2022 (workload **.NET desktop development**) và .NET 8 SDK.

```powershell
dotnet restore .\NetworkMonitor.sln
dotnet build .\NetworkMonitor.sln -c Release
```

Mở Server (không đăng nhập):

```powershell
dotnet run --project .\Server\NetworkMonitor.Server.csproj
```

Mở Client (có đăng nhập):

```powershell
dotnet run --project .\Client\NetworkMonitor.Client.csproj
```

Chạy Server trước, đọc IP LAN trên thanh trạng thái Server. Trên máy Client, nhập tên máy và IP LAN Server rồi bấm Đăng nhập. Để thử cả hai trên một máy, Client nhập `127.0.0.1`.

## 7. Giới hạn và lưu ý

- Muốn Server nhận metadata tiến trình/port của thiết bị, thiết bị đó phải chạy ứng dụng Client. Chỉ tham gia cùng Wi-Fi không đủ để đọc tiến trình của máy khác.
- Metadata gửi về gồm tên tiến trình, PID, giao thức và endpoint mà Windows cung cấp. Ứng dụng không đọc nội dung trang web, tin nhắn hoặc giải mã HTTPS.
- Bảng UDP của Windows có thể chỉ cung cấp endpoint cục bộ; không phải mọi kết nối UDP đều có địa chỉ đích.
- Quét port là TCP connect scan đối với IP Client được chọn; chỉ quét thiết bị bạn sở hữu hoặc được phép kiểm thử.
- Ứng dụng chưa tự bật Mobile Hotspot/Internet Connection Sharing. Nếu Server cần phát mạng Wi-Fi, bật tính năng chia sẻ mạng trong Windows trước.

## 8. Kiểm thử đề xuất

1. Chạy Server; xác nhận giao diện quản trị mở thẳng, không xuất hiện đăng nhập.
2. Chạy Client; xác nhận màn đăng nhập chỉ có Tên máy, IP Server, Đăng nhập và Thoát, không có lựa chọn Admin.
3. Nhập đúng IP LAN Server; xác nhận Client xuất hiện trong bảng thiết bị.
4. Trên Client, mở danh sách Card mạng; thử chọn Wi-Fi, Ethernet hoặc adapter khác. Xác nhận IP/Gateway/MAC, tốc độ và biểu đồ đổi theo card.
5. Chọn `Tự động (card đang dùng Internet)`, sau đó chuyển mạng mặc định của Windows; xác nhận Client tự chuyển adapter theo default route.
6. Chạy thêm Client thứ hai; click từng dòng trên Server và xác nhận dòng được tô chọn, thông tin/biểu đồ thay đổi đúng thiết bị.
7. Chọn một dòng rồi quét port; xác nhận IP mục tiêu khớp thiết bị đang chọn.
8. Chọn một dòng rồi ngắt kết nối; xác nhận đúng Client quay lại đăng nhập và có thể đăng nhập lại.
9. Tắt Server tạm thời rồi mở lại; xác nhận Client tự thử kết nối lại.

## Giao diện co giãn theo kích thước cửa sổ

- Cả Server và Client sử dụng bố cục `TableLayoutPanel` với các hàng/cột theo tỷ lệ phần trăm để vùng nội dung tự giãn khi phóng to hoặc thu nhỏ.
- Các nút thao tác được neo hoặc đặt trong ô bố cục `Dock = Fill`; cỡ chữ và khoảng đệm nút được điều chỉnh theo chiều rộng thực tế.
- Kích thước cửa sổ tối thiểu: Server 720 × 540; Client 760 × 540. Các vùng chính được chia bằng layout theo tỷ lệ để giữ nút và nội dung trong vùng hiển thị.


## Cập nhật giao diện co giãn (Responsive UI)

- Server và Client sử dụng `TableLayoutPanel` với hàng cố định cho phần tiêu đề/thẻ thông tin và hàng `Percent 100%` cho vùng nội dung còn lại.
- Các nút thao tác được đặt trong ô layout và dùng `Dock = Fill`; cỡ chữ thay đổi theo chiều rộng thực tế.
- Tab Quét cổng dùng ba nút cân bằng ở hàng riêng; thanh tiến trình và trạng thái nằm ở hàng dưới để tránh đè chữ.
- Các vùng biểu đồ và bảng dữ liệu co giãn theo kích thước cửa sổ; cửa sổ vẫn có kích thước tối thiểu để bảo đảm nội dung có thể đọc được.

### Bảng thiết bị và thanh cuộn trên Server

Các bảng dùng chiều rộng cột ưu tiên cố định để giữ chữ dễ đọc. Khi cửa sổ không đủ rộng, thanh cuộn ngang xuất hiện để xem các cột phía bên phải; khi có nhiều dòng thiết bị/kết nối, thanh cuộn dọc xuất hiện để xem các dòng tiếp theo. Không sử dụng cột `Frozen`, tránh cột cuối bị che khi thay đổi kích thước cửa sổ.

## Cập nhật bố cục và thanh cuộn (bản mới)

- Server dùng bố cục co giãn theo `TableLayoutPanel`; các nút được đặt trong các ô phần trăm và tự điều chỉnh cỡ chữ theo kích thước thực của nút. Nhãn nút được rút gọn để không bị che ở cửa sổ nhỏ; mô tả đầy đủ có trong tooltip.
- Kích thước cửa sổ tối thiểu của Server là 700 × 500. Các `SplitContainer` được giảm `Panel1MinSize`/`Panel2MinSize` để không ép nội dung tràn khỏi cửa sổ.
- Các bảng trên Server bật `ScrollBars.Both`. Nếu có nhiều máy khách, bảng danh sách tự xuất hiện thanh cuộn dọc; khi cửa sổ hẹp, thanh cuộn ngang cho phép xem các cột còn lại.
- Cột giữ chiều rộng đọc được khi thiếu không gian; khi bảng rộng hơn tổng chiều rộng ưu tiên, phần trống được chia theo tỷ lệ cho các cột. Không ép tất cả cột xuống vài pixel, tránh làm cột cuối bị che.
- Tab Quét cổng dùng ba nút cân bằng ở hàng riêng, thanh tiến trình và trạng thái nằm ở hàng dưới để không đè lên các nút.
- Client cũng tự căn cỡ chữ nút Đăng xuất theo kích thước thực tế của nút.

Lưu ý: thanh cuộn dọc của `DataGridView` chỉ xuất hiện khi số dòng vượt quá chiều cao hiện có; thanh cuộn ngang chỉ xuất hiện khi tổng chiều rộng các cột vượt vùng xem.

## Bố cục khi thu nhỏ cửa sổ Server

- Các tab Thiết bị, Thống kê và Quét cổng có vùng cuộn dọc riêng. Khi cửa sổ nhỏ, người dùng cuộn trong tab để truy cập phần nội dung phía dưới thay vì bị cắt mất.
- Các nút quản trị được đặt ở đầu tab Thiết bị để dễ truy cập khi cửa sổ ở kích thước nhỏ.
- Các bảng dữ liệu có thanh cuộn dọc và ngang; khi có nhiều máy khách hoặc nhiều cột, có thể cuộn để xem toàn bộ dữ liệu.
- Khi cửa sổ lớn, nội dung trong các tab tự giãn theo diện tích còn lại.

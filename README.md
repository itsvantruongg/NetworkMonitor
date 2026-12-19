# Network Monitor

[Tổng quan đề tài giám sát mạng, chức năng, công nghệ, bảo mật và cách sử dụng](docs/GIAM_SAT_MANG.md)

Mở `NetworkMonitor.sln` bằng Visual Studio 2022 với workload **.NET desktop development**, .NET 8 SDK và Windows 10 build 19041 trở lên. Solution dùng hai project trong `Server/` và `Client/`. Các tệp Form1 và project cũ ở thư mục gốc nằm ngoài solution.

## Client cho Windows x64

Tải [NetworkMonitor.Client.exe](https://github.com/itsvantruongg/NetworkMonitor/releases/latest/download/NetworkMonitor.Client.exe) cho Windows x64. Tệp đã kèm .NET 8. Để kết nối nhanh bằng IP, dùng Client và Server cùng phiên bản 1.2.0. Có thể đối chiếu mã SHA-256 của tệp với [SHA256SUMS.txt](https://github.com/itsvantruongg/NetworkMonitor/releases/latest/download/SHA256SUMS.txt).

## Chỉnh bằng WinForms Designer

Build solution một lần. Chọn file sau trong Solution Explorer rồi nhấn **Shift + F7** hoặc **View Designer**.

| Màn hình | File mở bằng Designer | Nội dung |
|---|---|---|
| Quản trị | `Server/ServerForm.cs` | Tổng quan, Client, Hotspot, Thống kê, Tiến trình & cổng, Quản lý truy cập |
| Kết nối | `Client/LoginDialog.cs` | Nhập IP để kết nối, mở Nâng cao khi cần ghép thủ công |
| Tiến trình & cổng | `Server/ServerForm.cs` | Chỉnh các tab con ngay trong Designer của Server |
| Người dùng | `Client/ClientForm.cs` | Tổng quan, Tiến trình, Cổng và kết nối |

Để chỉnh **Hotspot** hoặc **Quản lý truy cập**, mở **View Designer** của `ServerForm.cs` rồi bấm vào tên tab trên form. Các file `ServerForm.Hotspot.cs`, `ServerForm.Security.cs`, `ServerForm.Monitoring.cs` và `ServerForm.Activity.cs` chứa mã xử lý của cùng form. Dùng **F7** để xem mã.

Mỗi form có `.Designer.cs` và `.resx` cùng tên. Dùng **View → Other Windows → Document Outline** để chọn GroupBox, thẻ hoặc biểu đồ ScottPlot. Kéo trực tiếp control để đổi vị trí và kích thước, hoặc sửa Location, Size và Anchor trong Properties. Kéo vạch chia của SplitContainer để thay đổi tỷ lệ bảng và biểu đồ. Giữ tên control được mã xử lý sự kiện tham chiếu. Label trạng thái và số đo thay đổi khi chạy.

## Kết nối bằng IP

1. Mở Server và xem **IP Server** ở thanh trạng thái. Server tự lắng nghe trên cổng TCP `45888` mặc định. Ở tab **Client**, bấm **Sao chép IP** để lấy địa chỉ.
2. Nếu thấy `127.0.0.1`, chỉ kết nối được trên cùng máy. Để dùng LAN hoặc Radmin, vào **Client → Tạm dừng**, chọn card của Server, kiểm tra IP hoặc mạng nguồn được điền sẵn và bấm **Nhận Client**. Giữ **Tự nhận Client mới** nếu bạn tin các máy trong phạm vi này.
3. Trên Client, nhập **IP máy chủ**, đọc thông tin chia sẻ và bấm **Kết nối**. Client lấy tên Windows, tự lưu chứng chỉ Server theo địa chỉ và cổng vào `%LOCALAPPDATA%\NetworkMonitor\Client\servers.dat`. Lần sau chỉ cần bấm **Kết nối**.
4. Chọn từng máy trong **Client** hoặc **Thống kê** để xem số đo. **Ngắt phiên Client** kết thúc phiên hiện tại. **Quản lý truy cập → Chặn thiết bị** đóng phiên và chặn kết nối lại bằng chứng chỉ đó cho đến khi **Bỏ chặn thiết bị**. Wi-Fi vẫn hoạt động.

Khi chưa có cấu hình, Server tự chọn nếu có đúng một mạng LAN riêng phù hợp. Nếu không xác định được mạng hoặc cấu hình cũ đã thay đổi, Server thử mở trên `127.0.0.1`. Khi mở lại, Server dùng phạm vi đã lưu nếu thông tin mạng còn khớp. Đóng ứng dụng sẽ dừng nhận kết nối. Ứng dụng không tự đổi quy tắc tường lửa.

Khi lỗi mạng, Client đợi **15 giây** rồi thử lại. Client dừng thử khi bị ngắt, bị chặn, bị từ chối hoặc không xác minh được chứng chỉ. **Đổi máy chủ** đưa người dùng về màn hình nhập IP.

### Khi cần kiểm tra danh tính từ lần đầu

Kết nối nhanh dùng TLS và tin chứng chỉ nhận được lần đầu. Nhập sai IP có thể gửi số liệu nhầm máy. Máy trong phạm vi có thể tự đăng ký và báo số liệu sai. Chặn chỉ áp dụng cho chứng chỉ đã chọn.

Để giới hạn ở thiết bị được duyệt, vào **Client → Tạm dừng**, bỏ chọn **Tự nhận Client mới** rồi bấm **Nhận Client**. Trên Server mở **Quản lý truy cập → Nâng cao**. Trên Client mở **Nâng cao** để dùng lời mời, so mã hai máy, ghép lại khi chứng chỉ thay đổi hoặc chỉnh cổng. [Xem hướng dẫn chi tiết](docs/GIAM_SAT_MANG.md).

Danh sách thiết bị và trạng thái chặn nằm ở `%LOCALAPPDATA%\NetworkMonitor\Server\allowed.json`. Chứng chỉ có hạn một năm. Khi chứng chỉ đổi, đối chiếu mã mới và chặn mã cũ. Không gửi file khóa cho bên khác. Chỉ cho người quản trị tin cậy truy cập tài khoản Windows chạy Server. Nhật ký giao diện giữ tối đa 500 dòng trong phiên. Bí danh lưu theo chứng chỉ. Khi thiết bị trực tuyến, Server hiển thị **Tên đã lưu (tên máy Windows)** nếu hai tên khác nhau.

## Tra cứu trên Client

- **Tổng quan** hiển thị tốc độ tải xuống và tải lên trên card đang chọn theo byte/giây và bit/giây. **Tổng phiên** bên dưới mỗi tốc độ là dung lượng tích lũy theo chiều đó. Ping hiển thị địa chỉ đích và thời điểm đo riêng.

- **Tiến trình** hiển thị tên, PID và số cổng hoặc kết nối của mỗi tiến trình Windows đọc được, kể cả khi không dùng mạng. Chọn một dòng rồi bấm **Xem kết nối** để lọc đúng PID. Danh sách tiến trình đầy đủ chỉ hiện tại Client. Server nhận các dòng TCP/UDP kèm PID và tên tiến trình theo cơ chế chia sẻ hiện có.
- **Cổng và kết nối** đọc cổng cục bộ trên tất cả card và localhost. Chọn TCP đang lắng nghe, UDP hoặc tất cả kết nối. Để tìm một cổng localhost, nhập cùng số cổng vào cả hai ô, chọn TCP đang lắng nghe rồi bấm **Quét lại**. Thao tác này chỉ đọc bảng của Windows. Khả năng truy cập từ máy khác còn phụ thuộc địa chỉ lắng nghe và tường lửa.

## Theo dõi và lọc dữ liệu

Gõ vào ô **Tìm** để lọc ngay, bấm **Xóa lọc** để khôi phục danh sách. Bấm tiêu đề cột danh sách để đổi thứ tự. Số đầu trong bộ đếm là số dòng đang hiện. Các số tổng trên **Tổng quan** luôn tính cả thiết bị đã lọc ẩn.

| Tab | Thông tin và thao tác |
|---|---|
| Tổng quan | Tìm tên, IP, MAC hoặc loại kết nối. Lọc máy có Client, qua Hotspot hoặc chỉ dùng Hotspot. |
| Client | Tìm tên quản lý, tên do Client gửi, tài khoản, IP, MAC hoặc card. Nếu bộ lọc ẩn máy đã chọn, chọn lại một dòng trước khi ngắt phiên. |
| Kết nối TCP/UDP | Bảng của toàn máy Client. Tìm tiến trình, PID, IP hoặc cổng ở hai đầu. Có thể kết hợp giao thức và trạng thái. TCP và UDP bao gồm cả IPv6. |
| Chi tiết mạng và băng thông | Phân biệt IP phiên đến Server với IP card đo trên Client. Xem DNS IPv4, subnet mask, gateway, MAC, tốc độ liên kết, ping, số PID có kết nối và biểu đồ. |
| Thống kê | **Nguồn** gồm máy chủ, Client, toàn Hotspot và từng thiết bị Wi-Fi. **Card đo** chọn riêng một card, không thay đổi đường truyền của máy. |
| Hotspot | Bên trên bảng có tốc độ và dung lượng toàn điểm phát. Bấm **Thống kê toàn Hotspot** để xem biểu đồ. Tìm theo tên, IP hoặc MAC. Chọn dòng và bấm **Thống kê thiết bị** hoặc bấm đúp. Chuyển sang **Đã rời** để xem tối đa 500 lượt cũ trong phiên. |
| Tiến trình & cổng → Tiến trình | Mặc định xem các tiến trình Windows đọc được trên Server. Chọn một tiến trình có TCP/UDP rồi bấm **Xem kết nối** để lọc theo đúng máy và PID. |
| Tiến trình & cổng → Kết nối TCP/UDP | Chọn Máy chủ, một Client hoặc Tất cả Client. Mục **Tất cả** trong bộ lọc giao thức gồm TCP, UDP, IPv4 và IPv6. Bấm **Xóa lọc** để bỏ cả từ khóa và trạng thái. Tìm theo tên, IP, cổng, `localhost` hoặc PID chính xác bằng tiền tố `pid:`. Client chỉ báo tiến trình có dòng TCP/UDP. |
| Tiến trình & cổng → Quét cổng | Chọn một máy và khoảng cổng TCP. Xem địa chỉ lắng nghe, tên tiến trình và PID khi có dữ liệu. Cột **Dịch vụ gợi ý** chỉ tra theo số cổng. |
| Quản lý truy cập | Xem phạm vi lắng nghe và hạn chứng chỉ Server. Tìm tên, mã SHA-256, trạng thái trực tuyến. Lọc nhật ký theo từ khóa, giờ hiển thị và loại sự kiện. Ngày ghi nhận của dữ liệu cũ được ghi là “Chưa rõ”. |

Client đo lại danh sách kết nối khoảng mỗi 5 lần lấy mẫu. Server chỉ thay bảng khi nhận đủ các trang của lần đo tiếp theo. Trong lúc chờ, dòng dưới bảng cho biết giờ lấy mẫu đang xem và tiến độ nhận bảng mới. Mỗi lần đo truyền tối đa **8.192 dòng kết nối** và **4.096 cổng TCP LISTEN**. Khi vượt giới hạn, Server hiển thị tổng số do Client báo và cảnh báo dữ liệu bị giới hạn. Bộ lọc, số PID và CSV chỉ dựa trên các dòng đã nhận.

**CSV đang hiện** xuất các dòng theo bộ lọc và thứ tự đang xem. Trong tab Client, nút này chỉ xuất kết nối của máy đã chọn. **CSV kết nối mọi Client** ghi riêng từng máy có bảng kết nối vào thư mục được chọn, bỏ qua bộ lọc. Trong tab Quét cổng, **CSV tất cả** lấy toàn bộ kết quả của lượt quét.

### Cách đọc các nguồn đo

- **Máy chủ và Client** hiển thị số Client trực tuyến, tốc độ tải xuống và tải lên trên card máy chủ đang chọn cùng số dòng TCP/UDP toàn máy chủ. Chọn card tại **Thống kê → Máy chủ (máy này) → Card đo**. Để xem từng Client, nhấp đúp vào dòng của máy trên Tổng quan hoặc chọn tên máy trong Thống kê.
- **Hotspot của máy chủ** hiển thị trạng thái, số thiết bị so với giới hạn, tên mạng, băng tần cấu hình và tổng tốc độ theo phía thiết bị Wi-Fi. Tải xuống là dữ liệu card phát gửi tới các thiết bị. Tải lên là dữ liệu card phát nhận từ chúng. Tổng này gồm cả lưu lượng nội bộ trên card phát.
- Một máy vừa chạy Client vừa dùng Hotspot được tính trong cả hai nhóm. Khi khớp duy nhất IPv4 và MAC, máy đó chỉ có một dòng **Client + Hotspot** trong bảng. Tốc độ từng dòng lấy từ card chính của Client. Dấu `—` chỉ số đo chưa có, còn `0 B/s` là tốc độ đã đo bằng 0.
- Cột **Xác thực** hiển thị **Tự nhận** cho Client đăng ký tự động, **Đã ghép** cho Client được duyệt thủ công và `—` cho máy chỉ dùng Hotspot.
- Đổi tốc độ liên kết Wi-Fi, gateway hay DNS giữ nguyên phiên đo trên cùng card và IP. Biểu đồ nhanh giữ 60 mẫu thực gần nhất. Thống kê tổng hợp số mẫu, thời gian, trung bình, cực đại và ping từ đầu phiên đo dù biểu đồ đã cuộn.
- Tự động ưu tiên card định tuyến ra Internet. Khi đổi card xem ở Server, Client vẫn đo card chính do người dùng chọn và gửi thêm số đo từ tối đa 32 card hoạt động khác. Bảng TCP/UDP tính toàn máy. Ping Client chỉ gắn với card chính. Máy chủ đo ping tới gateway của card cục bộ được chọn nếu có gateway.
- Máy chủ tự đo khi mở, độc lập với cổng tiếp nhận và quyền duyệt Client. Đóng cửa sổ Client kết thúc chia sẻ. Không có tự khởi động cùng Windows hay dịch vụ chạy ngầm.

## Hotspot và giới hạn quan sát

Tab **Hotspot** đọc trạng thái điểm phát của Windows khi mở. Có thể bật hoặc tắt điểm phát sau xác nhận. Để đổi tên và mật khẩu, tắt điểm phát, nhập tên và mật khẩu mới rồi chọn **Lưu cấu hình**. Hành động này thay đổi cấu hình Mobile Hotspot của Windows. Đóng ứng dụng giữ trạng thái điểm phát hiện tại.

Khi phát Wi-Fi, Server cập nhật khoảng 4 giây một lần. Trong **Thống kê → Wi-Fi**, xem tên, MAC, IPv4, IPv6 nếu Windows cung cấp, thời điểm đầu và cuối, thời gian quan sát và biểu đồ theo lượt. **Hotspot • Toàn điểm phát** hiển thị SSID, cấu hình băng tần, mạng chia sẻ, số máy, giới hạn và biểu đồ. Tốc độ, tổng byte gửi/nhận chỉ có khi xác định được duy nhất một card Wi-Fi Direct khớp IP thiết bị và đã lấy ít nhất hai mẫu. Có thể gồm lưu lượng nội bộ.

Không cần mở TCP cho điện thoại chỉ dùng Wi-Fi. Ứng dụng chưa đo riêng lưu lượng, chặn Internet hoặc giới hạn tốc độ của từng thiết bị không cài Client. Dấu “—” biểu thị thiếu dữ liệu. Đối chiếu IP và MAC chỉ hỗ trợ gộp dòng, không cấp quyền. Thiết bị đổi MAC, sử dụng nhiều card hoặc thiếu thông tin có thể xuất hiện riêng.

Khi Wi-Fi khớp duy nhất cả IPv4 và MAC của một card Client, **Tải xuống (app)** và **Tải lên (app)** hiển thị tốc độ trên chính card đó. Dòng thiết bị trên **Tổng quan** vẫn dùng card chính của Client. Nếu Client gửi dữ liệu qua Radmin, IP phiên có thể khác IP Wi-Fi. Client và Server hiển thị cảnh báo khi card đo khác tuyến Internet được Windows chọn. Xem [kết quả đối chiếu Hotspot và WFP](docs/GIAM_SAT_MANG.md#7-khả-năng-đo-và-chặn-riêng-từng-thiết-bị-hotspot).

Radmin VPN tạo một mạng ảo. Với máy chỉ tham gia Radmin, xem thành viên trong ứng dụng Radmin. Muốn có thống kê nội bộ, máy đó cần chạy Client kết nối tới IP Radmin của Server.

## Tường lửa

Thử trên cùng máy hoặc chỉ dùng tab Hotspot thì không cần cấp quyền nhận TCP bên ngoài. Giữ tường lửa bật. Không mở cổng trên router, không cấp quyền Public rộng cho toàn bộ ứng dụng. Không bấm cho phép trên mọi mạng nếu Windows hỏi.

Nếu cần nhận qua LAN, có thể chạy thủ công script sau bằng PowerShell quản trị từ thư mục dự án, và nhập hai địa chỉ IP khi được hỏi. Bản xem trước không đổi cấu hình.

```powershell
.\tools\Allow-TrustedClient.ps1 -ServerIP (Read-Host "IPv4 Server") -ClientIP (Read-Host "IPv4 Client") -Configuration Debug -Port 45888 -WhatIf
```

Sau khi đối chiếu đường dẫn EXE, địa chỉ, cổng, card và profile, bỏ `-WhatIf` để yêu cầu Windows xác nhận. Chỉ cho phép một IPv4 nguồn trên đúng card. Chọn `-Configuration Release` khi chạy bản Release. Quy tắc tồn tại sau khi thoát. Có thể vô hiệu hóa quy tắc theo tên được in ra trong **Windows Defender Firewall with Advanced Security → Inbound Rules**. Quy tắc chặn hiện có có thể được ưu tiên hơn quy tắc cho phép.

`tools/Disable-LegacyServerRules.ps1` chỉ vô hiệu hóa ngoại lệ Public tự tạo của bản Debug cũ tại `Server/bin/Debug/net8.0-windows/NetworkMonitor.Server.exe`. Cả hai script đều hỗ trợ `-WhatIf`, không được gọi bởi Client hay Server.

## Biên dịch

```powershell
dotnet build NetworkMonitor.sln -c Release
dotnet publish Client/NetworkMonitor.Client.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o artifacts/client
```

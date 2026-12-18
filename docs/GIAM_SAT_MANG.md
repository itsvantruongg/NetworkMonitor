# Đề tài “Xây dựng ứng dụng giám sát mạng trên Windows theo mô hình Client–Server kết hợp Mobile Hotspot”

**Tên ứng dụng** — Network Monitor

[Mục đích](#1-mục-đích-sử-dụng-và-hiệu-quả-thực-tế) · [Chức năng](#2-chức-năng-và-cách-đọc-số-liệu) · [Công nghệ](#3-công-nghệ-sử-dụng) · [Bảo mật](#4-bảo-mật-và-quản-lý-quyền-truy-cập) · [Cách sử dụng](#5-hướng-dẫn-cài-đặt-và-sử-dụng) · [Kiểm thử](#6-hướng-dẫn-kiểm-thử-và-tiêu-chí-đạt)

Network Monitor giúp người quản trị trả lời ba câu hỏi thường gặp khi kiểm tra mạng. Máy nào đang kết nối? Lưu lượng và độ trễ của từng máy thay đổi ra sao? Tiến trình nào đang sử dụng địa chỉ và cổng cần kiểm tra?

Ứng dụng có hai nguồn dữ liệu. Máy Windows cài **Client** có thể chia sẻ số đo và danh sách kết nối với **Server** sau khi ghép nối. Với điện thoại hoặc máy tính chỉ dùng Wi-Fi do Server phát, ứng dụng đọc danh sách thiết bị từ **Windows Mobile Hotspot**. Người quản trị có thể dùng từng nguồn riêng hoặc xem chung ở tab **Tổng quan**.

## 1. Mục đích sử dụng và hiệu quả thực tế

| Tình huống | Cách sử dụng | Kết quả có thể khai thác |
|---|---|---|
| Một máy trong phòng thực hành báo mạng chậm | Chọn máy, so sánh biểu đồ tải xuống, tải lên và ping trong cùng khoảng thời gian | Khoanh vùng thời điểm có lưu lượng cao hoặc độ trễ tăng để kiểm tra tiếp |
| Cần biết ứng dụng nào đang kết nối tới một địa chỉ | Lọc theo IP, cổng hoặc PID trong bảng TCP/UDP | Đối chiếu tên tiến trình, hai đầu kết nối và trạng thái tại lần đo gần nhất |
| Cần kiểm kê cổng trên máy được quản lý | Chọn Server hoặc Client đã xác thực ở tab **Quét cổng** | Xem danh sách cổng TCP đang lắng nghe trong khoảng đã chọn |
| Máy quản trị đang phát Wi-Fi cho điện thoại | Xem danh sách đang kết nối và các lượt đã rời trong tab **Hotspot** | Đối chiếu thiết bị, thời điểm phát hiện và lần quan sát cuối |
| Cần lưu bằng chứng cho một lần kiểm tra | Lọc bảng rồi xuất CSV | Lưu danh sách có liên quan để so sánh hoặc đính kèm báo cáo |

### Chọn mô hình phù hợp

| Khả năng | Có cài Client trên Windows | Chỉ kết nối vào Hotspot của Server |
|---|---|---|
| Điều kiện | Client được duyệt và kết nối được tới địa chỉ Server | Máy chạy Server hỗ trợ Mobile Hotspot và thiết bị đang dùng điểm phát đó |
| Định danh | Tên quản lý, tên Client tự khai, tài khoản Windows, IP phiên, mã chứng chỉ | MAC, IP và tên nếu Windows cung cấp |
| Đo lưu lượng | Tốc độ và tổng số byte của card mạng được chọn trên từng Client | Tốc độ chung của card phát khi xác định được đúng card |
| Chất lượng và tiến trình | Ping, thống kê, PID, TCP/UDP và cổng TCP lắng nghe | Không có số liệu ping, tiến trình hay lưu lượng riêng từng thiết bị |
| Cổng ứng dụng | TCP `45888` mặc định, có thể đổi đồng bộ hai phía | Có thể để dịch vụ nhận Client tắt |

**Trường hợp Radmin VPN.** Người chạy `NetworkMonitor.Server` và bật nhận kết nối là quản trị viên của ứng dụng. Các máy chạy `NetworkMonitor.Client` gửi số đo về địa chỉ VPN của máy đó. Việc cùng tham gia một mạng Radmin không cung cấp cho Network Monitor số liệu nội bộ của các máy chưa cài Client.

## 2. Chức năng và cách đọc số liệu

### Phía người dùng

Màn hình **Kết nối máy chủ** cho phép nhập tên hiển thị, địa chỉ Server, cổng và mã máy chủ. Sau khi kết nối, người dùng có thể chọn card mạng tự động hoặc cố định, xem IP, subnet mask, gateway, DNS IPv4, MAC, tốc độ liên kết, nguồn đo, ping và biểu đồ 60 mẫu gần nhất. Nút **Đổi máy chủ** đưa người dùng về màn hình ghép nối.

### Phía quản trị viên

| Tab | Thao tác chính | Điểm cần lưu ý |
|---|---|---|
| **Tổng quan** | Xem và lọc thiết bị theo tên, IP, MAC, loại kết nối. Xuất danh sách đang hiện | Tổng tải lên, tải xuống và số kết nối lấy từ các Client. Lọc danh sách giữ nguyên các số tổng |
| **Client** | Chọn card lắng nghe, giới hạn nguồn, khởi động hoặc dừng Server, chọn máy để xem chi tiết | **IP phiên** là IP Server nhìn thấy. **IP card đo** là địa chỉ của card Client đang theo dõi. Hai IP có thể khác khi dùng VPN |
| **Hotspot** | Xem trạng thái, bật hoặc tắt điểm phát, đổi tên và mật khẩu, lọc thiết bị theo MAC, tên, IP | Khi đang phát, ứng dụng đọc lại khoảng 4 giây một lần. Lịch sử giữ tối đa 500 lượt rời mạng trong phiên chạy ứng dụng |
| **Thống kê** | Chọn Client, xem tốc độ trung bình và cao nhất, tổng dung lượng, ping, tỷ lệ mất gói và jitter | Lưu tối đa 3.600 mẫu mỗi loại. Thống kê bắt đầu lại khi nhận diện đổi card hoặc đổi phiên |
| **Quét cổng** | Chọn máy và khoảng cổng rồi bấm **Bắt đầu**. Có thể lọc, dừng và xuất kết quả | Với Client, Server dùng bảng TCP LISTEN do máy đó gửi. Một cổng có trạng thái LISTEN chưa chứng minh máy khác truy cập được qua tường lửa |
| **Bảo mật** | Xem mã, hạn chứng chỉ Server, phạm vi nhận, thiết bị được duyệt, trạng thái trực tuyến và nhật ký | Thiết bị đã duyệt có thể đang ngoại tuyến. Nhật ký giữ tối đa 500 sự kiện trong phiên |

### Đọc bảng kết nối và biểu đồ

- **Phạm vi đo.** Biểu đồ băng thông phản ánh card đã chọn. Bảng TCP/UDP liệt kê kết nối của toàn máy. Có thể tra tiến trình theo PID nhưng chưa có số byte riêng cho từng tiến trình.
- **Nhịp đo.** Client đặt bộ hẹn giờ khoảng một giây. Cứ khoảng 5 nhịp đo, Client thực hiện ping và đọc lại bảng kết nối. Các tác vụ chậm có thể làm khoảng cách giữa hai mẫu dài hơn.
- **Đích ping.** Client ưu tiên gateway của card. Khi thiếu gateway, ứng dụng thử `8.8.8.8` với thời gian chờ một giây. Vì vậy số ping hiển thị có thể khác độ trễ từ Client đến Server.
- **Tỷ lệ mất gói** ở tab Thống kê là phần trăm số lần ping không nhận được phản hồi. **Jitter** là trung bình trị tuyệt đối của chênh lệch giữa các lần ping thành công liên tiếp. Ví dụ, ba lần phản hồi 10, 14 và 12 ms cho jitter 3 ms.
- **Dung lượng.** Client tính tổng từ khi khởi tạo phép đo trên card. Tab **Thống kê** tính chênh lệch bộ đếm giữa mẫu đầu và cuối trong khoảng đang lưu. Hai giá trị có thể khác nhau.

Trong **Client → Kết nối TCP/UDP toàn máy**, nhập tên tiến trình, PID, IP hoặc cổng vào ô **Tìm**, kết hợp với giao thức và trạng thái. Bấm tiêu đề cột để sắp xếp hoặc **Xóa lọc** để xem lại danh sách. Ví dụ, `12/650` nghĩa là có 12 dòng khớp bộ lọc trong 650 dòng đã nhận. Nếu bộ lọc ẩn máy đang chọn, hãy chọn lại máy trước khi ngắt phiên.

**CSV đang hiện** xuất các dòng theo bộ lọc và thứ tự hiện tại. **CSV kết nối mọi Client** ghi mỗi máy có bảng kết nối vào một tệp riêng, bỏ qua bộ lọc. **CSV tất cả** ở tab Quét cổng xuất toàn bộ kết quả đã thu được của lượt đó.

## 3. Công nghệ sử dụng

| Công nghệ | Vai trò trong đề tài |
|---|---|
| C#, .NET 8, Windows Forms | Xây dựng hai ứng dụng Windows. Bố cục nằm trong các tệp `.Designer.cs`, có thể chỉnh bằng Visual Studio |
| ScottPlot.WinForms 5.1.59 | Vẽ biểu đồ băng thông và độ trễ theo mẫu |
| `NetworkInterface`, `PerformanceCounter` và `IPStatistics` | Đọc thông tin card và bộ đếm byte. Khi thiếu bộ đếm tốc độ, ứng dụng tính từ số byte thay đổi chia cho thời gian thực tế |
| Windows IP Helper API qua `iphlpapi.dll` | Đọc bảng TCP, UDP cho IPv4 và IPv6 trên Client, đối chiếu PID với tiến trình |
| `Ping` của .NET | Đo thời gian khứ hồi và ghi nhận lần chờ quá hạn |
| Windows Runtime và `NetworkOperatorTetheringManager` | Đọc trạng thái, quản lý điểm phát Windows và lấy danh sách thiết bị kết nối |
| TCP, `SslStream`, `System.Text.Json` | Truyền bản tin JSON UTF-8 qua kênh TLS. Mỗi bản tin có tiền tố độ dài 4 byte |
| `async/await`, `CancellationToken`, `Channel` và bộ hẹn giờ WinForms | Tách tác vụ mạng khỏi giao diện, hủy tác vụ theo phiên, chuyển nhật ký qua hàng đợi có giới hạn |
| JSON cục bộ và CSV UTF-8 | Lưu danh sách được duyệt và xuất báo cáo. Biểu đồ, nhật ký và lịch sử Hotspot nằm trong bộ nhớ của phiên chạy |

**Vì sao dùng TCP 45888 và JSON?** Client cần một địa chỉ và cổng thống nhất để chủ động kết nối tới Server. Dự án chọn `45888` làm giá trị mặc định. TCP mang luồng dữ liệu, JSON quy định cách biểu diễn các trường số đo, còn TLS bảo vệ kênh truyền. Có thể dùng một cổng trống khác trong khoảng `1024–65535` nếu cập nhật cả hai ứng dụng và quy tắc tường lửa liên quan.

**Cách truyền bảng lớn.** Client chia một lần chụp thành các trang tối đa 160 dòng. Mỗi phiên có bộ đệm riêng. Trong lúc nhận trang mới, Server vẫn hiển thị bảng hoàn chỉnh trước đó kèm giờ lấy mẫu và tiến độ. Vì vậy số tổng mới nhất đôi khi khác số dòng đang xem. Mỗi lần đo truyền tối đa **8.192 dòng kết nối** và **4.096 cổng TCP LISTEN**. Khi có cảnh báo giới hạn, bộ lọc và CSV chỉ bao phủ phần đã nhận.

## 4. Bảo mật và quản lý quyền truy cập

### 4.1. Xác thực hai chiều

1. Mỗi vai trò tạo chứng chỉ X.509 tự ký riêng bằng RSA 3072 bit, có hiệu lực khoảng một năm. Chứng chỉ và khóa riêng được quản lý trong kho cá nhân của tài khoản Windows hiện tại.
2. Hai bên trao đổi **dấu vân tay SHA-256** gồm 64 ký tự thập lục phân. Người quản trị đối chiếu trực tiếp hoặc qua một kênh đã tin cậy trước khi duyệt. Chỉ trao đổi mã hiển thị, giữ khóa riêng trên máy sở hữu.
3. Khi bắt tay TLS, Client đối chiếu mã của Server. Server kiểm tra mã Client trong danh sách được phép. Hai phía còn kiểm tra vai trò và thời hạn chứng chỉ. Dự án cho phép TLS 1.2 và 1.3, yêu cầu xác thực hai chiều trước khi nhận số đo. Xem [mã xác thực của dự án](../Shared/SecureChannel.cs) và [cơ chế xác thực của SslStream trên Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/system.net.security.sslstream.authenticateasclient).
4. Server lấy định danh thiết bị từ chứng chỉ và tạo mã phiên mới cho mỗi lần kết nối. Tên hiển thị, IP, MAC và tài khoản do Client báo chỉ hỗ trợ nhận biết thiết bị. Khi chứng chỉ thay đổi, đối chiếu mã mới và loại bỏ quyền của mã cũ.

### 4.2. Giới hạn mạng và tường lửa

Khi mở ứng dụng Server, dịch vụ TCP đang tắt. Lựa chọn mặc định `127.0.0.1` chỉ dùng cho kết nối trên cùng máy. Khi thử qua mạng, quản trị viên chọn một IPv4 cụ thể và khai báo IP nguồn hoặc mạng con CIDR thuộc card đó. Server kiểm tra định kỳ và dừng dịch vụ khi địa chỉ lắng nghe không còn khả dụng.

Nếu Windows hỏi quyền truy cập mạng, hộp thoại đó liên quan đến quy tắc tường lửa cho ứng dụng. Việc cho phép kết nối đến làm tăng phạm vi máy có thể tiếp cận dịch vụ. Muốn nhận số đo, ứng dụng vẫn yêu cầu Client vượt qua kiểm tra địa chỉ và xác thực chứng chỉ.

- Khi thử trên cùng máy hoặc chỉ xem Hotspot, giữ dịch vụ nhận kết nối bên ngoài ở trạng thái tắt.
- Khi dùng LAN hoặc VPN, giữ tường lửa hoạt động. Nếu cần ngoại lệ, giới hạn theo đúng chương trình Server, card mạng, hồ sơ mạng, địa chỉ hai đầu và cổng TCP. Tránh cấp quyền rộng trên mạng Public hoặc chuyển tiếp cổng từ Internet vào máy thử.
- Quy tắc chặn có thể được ưu tiên hơn quy tắc cho phép. Xem [hướng dẫn Windows Firewall của Microsoft](https://learn.microsoft.com/en-us/windows/security/operating-system-security/network-security/windows-firewall/rules) và [cách xem trước quy tắc của dự án](../README.md#tường-lửa).

### 4.3. Bảo vệ từng phiên và dữ liệu

| Cơ chế | Cách áp dụng |
|---|---|
| Tách phiên | Mỗi chứng chỉ chỉ có một phiên hoạt động. Lệnh ngắt kiểm tra cả mã thiết bị và mã phiên để tránh đóng nhầm phiên vừa kết nối lại |
| Phân quyền | Thao tác duyệt, thu hồi và quản lý Hotspot thực hiện trên máy Server. Giao thức không cung cấp chức năng chạy lệnh tùy ý trên máy khác |
| Giới hạn tải | Tối đa 32 kết nối kể cả đang bắt tay, 8 lần thử mỗi IP trong cửa sổ 10 giây và 4 bản tin mỗi phiên trong cửa sổ một giây |
| Kiểm tra bản tin | Giới hạn 512 KiB mỗi bản tin, kiểm tra độ dài trước khi cấp phát, kiểu dữ liệu, phạm vi giá trị và thứ tự các trang |
| Thời hạn xử lý | Server dành tối đa 8 giây cho xác thực và bản tin chào, 12 giây cho mỗi lần đọc số đo và 60 giây để ghép bảng |
| Quản lý quyền | Danh sách tối đa 128 chứng chỉ tại `%LOCALAPPDATA%\NetworkMonitor\Server\allowed.json`. Thu hồi sẽ gỡ mã và đóng phiên tương ứng |

**Giới hạn bảo mật.** Quyền quản trị tại chỗ phụ thuộc vào quyền sử dụng tài khoản Windows chạy Server. Ứng dụng chưa có lớp đăng nhập quản trị riêng. Xác thực chứng chỉ giúp xác định bên gửi, còn tính chính xác của số đo phụ thuộc vào máy Client. Chỉ giám sát thiết bị được phép, thông báo cho người dùng về dữ liệu chia sẻ và giới hạn quyền đọc tệp CSV vì tệp có thể chứa tên máy, IP, tiến trình và cổng.

## 5. Hướng dẫn cài đặt và sử dụng

### 5.1. Chuẩn bị

Dùng Windows 10 build 19041 trở lên hoặc Windows 11, .NET 8 SDK và Visual Studio có workload **.NET desktop development** nếu cần chỉnh giao diện. Chạy Client và Server từ cùng phiên bản mã nguồn.

Mở **`NetworkMonitor.sln`**. Solution sử dụng hai dự án trong thư mục `Server` và `Client`. Tệp `NetworkMonitor.csproj` ở thư mục gốc thuộc phiên bản cũ.

Từ thư mục chứa solution, chạy PowerShell để khôi phục thư viện và biên dịch.

```powershell
dotnet restore NetworkMonitor.sln
dotnet build NetworkMonitor.sln -c Debug --no-restore
```

Mở hai cửa sổ PowerShell tại cùng thư mục. Chạy lệnh thứ nhất ở cửa sổ dành cho Server và lệnh thứ hai ở cửa sổ dành cho Client.

```powershell
dotnet run --project Server/NetworkMonitor.Server.csproj --no-build
dotnet run --project Client/NetworkMonitor.Client.csproj --no-build
```

### 5.2. Ghép nối lần đầu trên một máy

| Bước | Nơi thao tác | Việc cần làm |
|---|---|---|
| 1 | Client | Giữ địa chỉ `127.0.0.1` và cổng `45888`. Nhập tên hiển thị, sao chép **Mã Client** |
| 2 | Server → Bảo mật | Nhập **Tên quản lý**, dán vào ô **Mã Client**, đối chiếu đủ 64 ký tự rồi chọn **Phê duyệt**. Nếu mã đã có, kiểm tra lại dòng tương ứng |
| 3 | Server → Bảo mật | Sao chép **Mã máy chủ**. Trên Client, dán vào ô cùng tên và đối chiếu mã |
| 4 | Server → Client | Chọn **Chỉ máy này** với IP `127.0.0.1`. Kiểm tra cổng và nguồn được phép rồi chọn **Khởi động Server** |
| 5 | Client | Bấm **Kết nối**. Chờ thông báo kết nối TLS thành công, sau đó chọn card muốn theo dõi |
| 6 | Server | Chọn máy trong tab **Client**. Xem **Kết nối TCP/UDP toàn máy**, **Chi tiết mạng và băng thông** và **Thống kê** |

Để chỉnh giao diện, chọn `Server/ServerForm.cs` trong Solution Explorer, nhấn **Shift + F7** rồi bấm tab cần chỉnh. Các tệp `ServerForm.Hotspot.cs`, `ServerForm.Security.cs` và `ServerForm.Monitoring.cs` chứa mã xử lý chung của form. Phía Client có hai màn hình kéo thả tại `Client/LoginDialog.cs` và `Client/ClientForm.cs`.

### 5.3. Ghép hai máy qua LAN hoặc Radmin VPN

Chạy Server trên máy A và Client trên máy B. Trao đổi mã chứng chỉ như mục 5.2. Thay địa chỉ thử trên cùng máy bằng địa chỉ thật của hai máy trên cùng mạng con.

| Trường cấu hình | Ví dụ LAN | Qua Radmin VPN |
|---|---|---|
| Card và IPv4 lắng nghe trên A | Card LAN của A có IP `192.168.1.10` | Card Radmin có IP VPN của A |
| IPv4 nguồn được phép trên A | `192.168.1.20` của B | IP VPN của B |
| Máy chủ nhập trên B | `192.168.1.10` | IP VPN của A |
| Cổng TCP | Cùng cổng ở A và B | Cùng cổng ở A và B |

Trên A, xác nhận phạm vi rồi khởi động Server. Trên B, bấm **Kết nối**. Muốn đo lưu lượng qua VPN, chọn card Radmin trên Client. Muốn xem lưu lượng qua Wi-Fi hoặc Ethernet, chọn card tương ứng. Đối chiếu hai trường **IP phiên** và **IP card đo** trên A.

### 5.4. Theo dõi điện thoại qua Hotspot

1. Trên máy có kết nối Internet và hỗ trợ Mobile Hotspot, mở **Server → Hotspot → Làm mới**. Có thể giữ dịch vụ nhận Client ở trạng thái tắt.
2. Nếu cần đổi cấu hình, tắt điểm phát trước. Nhập tên Wi-Fi dài 1–32 byte và mật khẩu gồm 8–63 ký tự ASCII in được, bấm **Lưu cấu hình** rồi xác nhận. Thao tác này thay đổi cấu hình Hotspot của Windows.
3. Nếu điểm phát đang tắt, chọn **Bật Hotspot** rồi xác nhận. Kết nối điện thoại vào đúng Wi-Fi của máy Server.
4. Chờ một vài lần cập nhật. Tìm điện thoại theo tên, IP hoặc MAC. Ngắt Wi-Fi trên điện thoại và chuyển bộ lọc sang **Đã rời** để kiểm tra lịch sử.
5. Nếu chỉ bật để thử, chọn **Tắt Hotspot** sau khi hoàn tất. Đóng ứng dụng giữ nguyên trạng thái điểm phát của Windows.

Tên và IP có thể thiếu tùy thông tin Windows cung cấp. MAC riêng tư có thể thay đổi giữa các lần kết nối. Việc đối chiếu MAC và IP giữa Client và Hotspot chỉ dùng để gộp dòng trên giao diện.

### 5.5. Kết thúc theo dõi

| Thao tác | Hiệu lực |
|---|---|
| **Ngắt phiên Client** | Đóng phiên đã chọn. Client tiếp tục đo cục bộ và vẫn có quyền kết nối lại |
| **Thu hồi quyền truy cập** | Xóa quyền của chứng chỉ và đóng phiên đang hoạt động. Cần được duyệt lại để kết nối |
| **Dừng Server** | Đóng tất cả phiên Client và ngừng lắng nghe TCP. Điểm phát Wi-Fi hoạt động độc lập |
| **Tắt Hotspot** | Dừng phát Wi-Fi và ngắt các thiết bị đang dùng điểm phát đó |

## 6. Hướng dẫn kiểm thử và tiêu chí đạt

### 6.1. Kiểm thử tự động

Từ thư mục gốc, chạy lần lượt các lệnh sau. Dự án `Checks` nằm ngoài solution nên lệnh đầu tiên chạy dự án kiểm thử sẽ tự khôi phục và biên dịch các thành phần cần thiết.

```powershell
dotnet build NetworkMonitor.sln -c Release
dotnet run --project Checks/NetworkMonitor.Checks.csproj
dotnet run --project Checks/NetworkMonitor.Checks.csproj -- --ui
dotnet run --project Checks/NetworkMonitor.Checks.csproj -- --wifi-read
```

| Lệnh | Tiêu chí kiểm tra |
|---|---|
| Build Release | Cả Client và Server biên dịch thành công |
| Checks mặc định | In các dòng `OK` và kết thúc với mã 0. Thử trên localhost bằng chứng chỉ tạm, kiểm tra ghép trang, truyền 673 dòng qua TLS, từ chối chứng chỉ sai, ngắt đúng phiên và thu hồi quyền |
| `--ui` | Dùng dữ liệu giả lập trong cửa sổ ẩn. Kiểm tra 6 tab quản trị, bảng 650 dòng, lọc, sắp xếp, giữ vị trí cuộn, CSV và bố cục ở nhiều kích thước. Ảnh nằm trong `Checks/bin/Debug/net8.0-windows10.0.19041.0/` |
| `--wifi-read` | Chỉ đọc trạng thái Hotspot, số máy và giới hạn thiết bị. Nếu máy hỗ trợ, kết quả dạng `Hotspot active=False, clients=0, limit=8` là một ví dụ hợp lệ khi điểm phát tắt. Giới hạn thực tế tùy máy |

**Kết quả kiểm chứng ngày 18/12/2026 với SDK 8.0.400.** Bản Release biên dịch với 0 lỗi và 0 cảnh báo. Checks mặc định có 33 kiểm tra đạt, chế độ `--ui` có 58 kiểm tra đạt. Các kết quả này chưa xác nhận kết nối giữa hai máy thật qua LAN/Radmin, điện thoại dùng Hotspot hoặc thao tác kéo thả trực tiếp trong Visual Studio.

### 6.2. Kịch bản thử thủ công

| Mã | Thao tác | Kết quả mong đợi |
|---|---|---|
| T01 | Ghép nối trên cùng máy theo mục 5.2 rồi chờ ít nhất một lần cập nhật bảng kết nối | Server hiện đúng tên quản lý, IP phiên và thời điểm nhận dữ liệu |
| T02 | Trên Client, chọn đúng card Internet rồi tải một tệp thử được phép. Dừng tải và xem biểu đồ | Tốc độ trên card thay đổi theo hoạt động. Tổng tải xuống tăng trong khoảng đo |
| T03 | Ở bảng kết nối, lấy PID của một dòng đang hiện, nhập PID vào ô tìm, lọc giao thức rồi xuất **CSV đang hiện** | Tệp chứa tiêu đề và các dòng khớp bộ lọc lúc bấm xuất. **Xóa lọc** khôi phục bảng |
| T04 | Khi Server đang chạy trên localhost, vào **Quét cổng**, chọn `localhost`, nhập cả hai đầu khoảng bằng cổng Server đang dùng rồi bấm **Bắt đầu** | Bảng có cổng TCP đang lắng nghe của ứng dụng. Không cần kiểm tra máy ngoài phạm vi quản lý |
| T05 | Trên Client thử nghiệm, đổi một ký tự của mã Server thành ký tự hex khác, thử kết nối rồi khôi phục mã đúng | Với mã sai, Server không ghi nhận phiên chia sẻ hợp lệ. Với mã đúng và quyền còn hiệu lực, Client kết nối được |
| T06 | Kết nối hai Client có chứng chỉ riêng. Ngắt một phiên, kết nối lại rồi thu hồi mã của máy đó | Máy còn lại vẫn cập nhật. Máy bị thu hồi không kết nối lại được cho đến khi duyệt lại |
| T07 | Thử qua LAN hoặc Radmin theo mục 5.3. Đổi card đo trên Client khi vẫn giữ đường truyền đến Server | IP phiên phản ánh đường kết nối, thông tin card và biểu đồ chuyển sang nguồn đo mới |
| T08 | Thử điện thoại theo mục 5.4 khi dịch vụ TCP của Server đang tắt | Thiết bị xuất hiện trong danh sách Wi-Fi, sau khi rời chỉ còn trong lịch sử. Không có số liệu tiến trình của điện thoại |
| T09 | Mở Designer của `ServerForm.cs`, chọn **Hotspot** rồi **Bảo mật** | Hai tab đều có các nhóm điều khiển tương ứng trong cùng form |

### 6.3. Khi chưa thấy dữ liệu

- **Không kết nối được giữa hai máy.** Kiểm tra Server đã khởi động, IP lắng nghe, IP nguồn được phép, cổng hai bên, mã chứng chỉ và nhật ký **Bảo mật**. Địa chỉ `127.0.0.1` trên máy B trỏ về chính B.
- **Đã kết nối nhưng danh sách trống.** Chọn đúng Client, xóa bộ lọc, xem giờ lấy mẫu và tiến độ nhận trang. Kiểm tra card đang hoạt động trên Client.
- **Hotspot thiếu số đo.** Bấm **Làm mới** và kiểm tra Mobile Hotspot trong Windows. Dấu “—” biểu thị thiếu thông tin. Ứng dụng chưa hỗ trợ đo riêng, giới hạn tốc độ hoặc chặn Internet cho từng thiết bị không cài Client.

Xem thêm [hướng dẫn vận hành dự án](../README.md), [phân công thành phần](PHAN_CONG.md) và [mã kiểm thử](../Checks/Program.cs).

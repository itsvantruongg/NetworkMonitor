# Đề tài “Xây dựng ứng dụng giám sát và quản lý mạng theo mô hình Hybrid Client–Server trên Windows”

**Tên ứng dụng** — Network Monitor

[Mục đích](#1-mục-đích-sử-dụng-và-hiệu-quả-thực-tế) · [Chức năng](#2-chức-năng-và-cách-đọc-số-liệu) · [Công nghệ](#3-công-nghệ-sử-dụng) · [Bảo mật](#4-bảo-mật-và-quản-lý-quyền-truy-cập) · [Cách sử dụng](#5-hướng-dẫn-cài-đặt-và-sử-dụng)

Network Monitor giúp người quản trị trả lời ba câu hỏi thường gặp khi kiểm tra mạng. Máy nào đang kết nối? Lưu lượng và độ trễ của từng máy thay đổi ra sao? Tiến trình nào đang sử dụng địa chỉ và cổng cần kiểm tra?

Ứng dụng tách ba nguồn dữ liệu. Server đo trên chính máy chủ ngay khi mở, độc lập với dịch vụ TCP. Máy Windows cài **Client** có thể chia sẻ số đo và danh sách kết nối với **Server** khi người dùng bấm **Kết nối**. Với điện thoại hoặc máy tính chỉ dùng Wi-Fi do Server phát, ứng dụng đọc danh sách thiết bị từ **Windows Mobile Hotspot**. Người quản trị có thể dùng từng nguồn riêng hoặc xem chung ở tab **Tổng quan**.

## 1. Mục đích sử dụng và hiệu quả thực tế

| Tình huống | Cách sử dụng | Kết quả có thể khai thác |
|---|---|---|
| Một máy trong phòng thực hành báo mạng chậm | Chọn máy, so sánh biểu đồ tải xuống, tải lên và ping trong cùng khoảng thời gian | Khoanh vùng thời điểm có lưu lượng cao hoặc độ trễ tăng để kiểm tra tiếp |
| Cần biết ứng dụng nào đang kết nối tới một địa chỉ | Lọc theo IP, cổng hoặc PID trong bảng TCP/UDP | Đối chiếu tên tiến trình, hai đầu kết nối và trạng thái tại lần đo gần nhất |
| Cần kiểm kê cổng trên máy được quản lý | Mở **Tiến trình & cổng → Quét cổng**, chọn Server hoặc Client đã xác thực | Xem danh sách cổng TCP đang lắng nghe trong khoảng đã chọn |
| Máy quản trị đang phát Wi-Fi cho điện thoại | Xem danh sách đang kết nối và các lượt đã rời trong tab **Hotspot** | Đối chiếu thiết bị, thời điểm phát hiện và lần quan sát cuối |
| Cần lưu bằng chứng cho một lần kiểm tra | Lọc bảng rồi xuất CSV | Lưu danh sách có liên quan để so sánh hoặc đính kèm báo cáo |

### Chọn mô hình phù hợp

| Khả năng | Có cài Client trên Windows | Chỉ kết nối vào Hotspot của Server |
|---|---|---|
| Điều kiện | Client nằm trong phạm vi Server tiếp nhận và có thể kết nối tới địa chỉ Server | Máy chạy Server hỗ trợ Mobile Hotspot và thiết bị đang dùng điểm phát đó |
| Định danh | Tên máy hoặc bí danh tùy chọn, tên Client tự khai, tài khoản Windows, IP phiên, chứng chỉ | MAC, tên, IPv4 và IPv6 nếu Windows cung cấp |
| Đo lưu lượng | Một card chính cho Tổng quan, xem riêng các card khác tại Thống kê | Nhận và gửi của toàn card phát nếu nhận diện được, thời gian quan sát riêng của từng máy |
| Chất lượng và tiến trình | Ping, thống kê, PID, TCP/UDP và cổng TCP lắng nghe | Không có số liệu ping, tiến trình hay lưu lượng riêng từng thiết bị |
| Cổng ứng dụng | TCP `45888` mặc định, có thể đổi đồng bộ hai phía | Có thể để dịch vụ nhận Client tắt |

**Trường hợp Radmin VPN.** Người chạy `NetworkMonitor.Server` và bật nhận kết nối là quản trị viên của ứng dụng. Các máy chạy `NetworkMonitor.Client` gửi số đo về địa chỉ VPN của máy đó. Việc cùng tham gia một mạng Radmin không cung cấp cho Network Monitor số liệu nội bộ của các máy chưa cài Client.

## 2. Chức năng và cách đọc số liệu

### Phía người dùng

Người dùng nhập IP máy chủ, kiểm tra dữ liệu sẽ chia sẻ rồi bấm **Kết nối**. Client tự lấy tên máy Windows. Mục **Nâng cao** chứa cổng, lời mời, tùy chọn so mã và mã SHA-256. Sau khi kết nối, người dùng có thể chọn card mạng tự động hoặc cố định, xem IP, subnet mask, gateway, DNS IPv4, MAC, tốc độ liên kết, nguồn đo, ping và biểu đồ 60 mẫu gần nhất. Nút **Đổi máy chủ** đưa người dùng về màn hình nhập IP.

**Tổng quan trên Client** hiển thị tốc độ hiện tại theo byte/giây và bit/giây, cùng tổng dung lượng đã tải xuống và tải lên từ đầu phiên đo của card. Tổng dung lượng vẫn tăng khi biểu đồ đã cuộn qua 60 mẫu. Đổi card, địa chỉ IP hoặc MAC bắt đầu phiên đo mới. Cột Ping có địa chỉ đích và giờ đo gần nhất. Dấu `—` là chưa có số đo, còn **Không phản hồi** là lần ping vừa rồi không nhận được phản hồi thành công.

**Tiến trình** liệt kê tên và PID mà Windows cho phép đọc khi mở tab. Mỗi dòng cho biết số cổng TCP lắng nghe, số kết nối TCP đã thiết lập và số cổng UDP của tiến trình. Một cổng TCP lắng nghe cả IPv4 và IPv6 được tính một lần cho cùng PID. Chọn dòng và bấm **Xem kết nối** hoặc nhấp đúp để chuyển sang bảng đã lọc theo PID. Tiến trình không dùng mạng vẫn xuất hiện tại Client. Server chỉ nhận tên và PID gắn với các dòng TCP/UDP. Ứng dụng không gửi danh sách tiến trình riêng, mã nguồn hoặc nội dung HTTP.

**Cổng và kết nối** lọc theo cổng cục bộ từ 1 đến 65535, tính cả hai đầu. Bảng mặc định hiện TCP đang lắng nghe. Có thể chọn cổng UDP hoặc tất cả kết nối TCP/UDP. Ô tìm hỗ trợ tên, IP, cổng, trạng thái, `pid:321` cho đúng PID 321 và `localhost` cho địa chỉ loopback. Nếu ứng dụng lắng nghe trên mọi địa chỉ, hãy lọc theo số cổng để thấy cả `0.0.0.0` hoặc `::`. **Quét lại** đọc bảng Windows trên máy này. Không gửi gói tin dò cổng, không kiểm tra truy cập từ máy khác. Các bảng tự cập nhật khoảng 5 giây một lần.

Server ghi nhận tên máy khi tự nhận Client mới. Quản trị viên có thể đặt bí danh khi ghép thủ công. Server lưu bí danh theo chứng chỉ trong `%LOCALAPPDATA%\NetworkMonitor\Server\allowed.json`. Khi kết nối, Client gửi tên Windows hiện tại. Nếu tên khác, Server hiển thị **Tên đã lưu (tên máy hiện tại)**. Khi ngoại tuyến chỉ hiện tên đã lưu. Danh tính dùng để cấp quyền vẫn dựa trên chứng chỉ.

### Phía quản trị viên

| Tab | Thao tác chính | Điểm cần lưu ý |
|---|---|---|
| **Tổng quan** | Nhóm **Máy chủ và Client** có số Client trực tuyến, tốc độ card máy chủ và TCP/UDP toàn máy chủ. Nhóm **Hotspot của máy chủ** có trạng thái, số thiết bị, giới hạn và tổng tốc độ của các thiết bị Wi-Fi | Một máy có thể thuộc cả hai nhóm. Bảng gộp thành một dòng khi khớp duy nhất cả IPv4 và MAC. Lọc bảng giữ nguyên số liệu của hai nhóm |
| **Client** | Chọn card lắng nghe, sao chép IP, giới hạn nguồn, tạm dừng hoặc tiếp tục nhận Client, chọn máy để xem chi tiết | **IP phiên** là IP Server nhìn thấy. **IP card đo** là địa chỉ của card Client đang theo dõi. Hai IP có thể khác khi dùng VPN |
| **Hotspot** | Xem trạng thái, bật hoặc tắt điểm phát, đổi tên và mật khẩu, lọc thiết bị theo MAC, tên, IP | Khi đang phát, ứng dụng đọc lại khoảng 4 giây một lần. Lịch sử giữ tối đa 500 lượt rời mạng trong phiên chạy ứng dụng |
| **Thống kê** | Dùng **Nguồn** để xem Máy chủ, từng Client, toàn Hotspot hoặc một thiết bị Wi-Fi. Dùng **Card đo** để xem riêng từng card đang hoạt động | Tối đa 3.600 mẫu cho card chính Client, 300 mẫu cho mỗi card máy chủ hoặc card phụ, 900 mẫu cho biểu đồ Hotspot |
| **Tiến trình & cổng → Tiến trình** | Chọn máy chủ để xem các tiến trình Windows cho phép đọc, kể cả khi không có TCP/UDP. Lọc theo tên, PID, trạng thái hoặc localhost. Bấm **Xem kết nối** hoặc bấm đúp vào tiến trình có kết nối | Với Client, bảng chỉ gồm các PID có trong dữ liệu TCP/UDP đã gửi. Cổng LISTEN đếm các số cổng TCP khác nhau của mỗi PID |
| **Tiến trình & cổng → Kết nối TCP/UDP** | Chọn máy chủ, từng Client hoặc **Tất cả Client**. Lọc theo giao thức, trạng thái, `localhost`, tên máy, IP, cổng hoặc `pid:42` | Bảng phân biệt từng phiên khi nhiều máy có cùng PID. Nếu máy đang chọn rời mạng, hãy chọn lại thiết bị |
| **Tiến trình & cổng → Quét cổng** | Chọn một máy và khoảng cổng rồi bấm **Bắt đầu**. Có thể lọc, dừng và xuất kết quả | Địa chỉ lắng nghe, tên tiến trình và PID lấy từ bảng TCP của máy đã chọn. Dấu — cho biết thiếu dữ liệu. Dịch vụ gợi ý chỉ dựa trên số cổng. Một cổng có trạng thái LISTEN chưa chứng minh máy khác truy cập được qua tường lửa |
| **Quản lý truy cập** | Xem phạm vi tiếp nhận, thiết bị và nhật ký. Chọn một thiết bị để chặn hoặc bỏ chặn | Mục **Nâng cao** cho phép ghép thủ công. Nhật ký giữ tối đa 500 sự kiện trong phiên |

### Đọc bảng kết nối và biểu đồ

Cột **Xác thực** trong Tổng quan phân biệt **Tự nhận** với **Đã ghép** thủ công. Thiết bị chỉ dùng Wi-Fi hiện `—` trong cột này. Chặn chứng chỉ Client vẫn cho phép thiết bị dùng Hotspot.

- **Phạm vi đo.** Mỗi bảng băng thông tính theo một card. Tự động ưu tiên card được Windows định tuyến tới Internet. Trong **Thống kê**, chọn **Máy chủ (máy này) → Card đo** để đổi cả nguồn tốc độ máy chủ trên Tổng quan. Chọn card phụ của Client chỉ đổi bảng và biểu đồ của Client trong Thống kê. Client có thể báo tối đa 32 card phụ đang hoạt động. TCP/UDP, PID, tên tiến trình và các cổng thuộc toàn máy. Không cộng số liệu các card vì có thể trùng lưu lượng VPN, Hotspot hoặc loopback.
- **Chọn card.** Ứng dụng kiểm tra địa chỉ nguồn mà Windows sẽ dùng để đến `8.8.8.8`. Khi card đo khác tuyến này, Client và tab Thống kê nhắc người dùng kiểm tra. Đây có thể là lựa chọn chủ ý khi đo VPN. Địa chỉ IP phiên trên Tổng quan dùng để nhận diện đường kết nối tới Server. Cột Card đo chỉ rõ nguồn của hai cột tốc độ.
- **Chiều lưu lượng Hotspot.** Cả Tổng quan, Hotspot và Thống kê đều tính theo phía thiết bị Wi-Fi. Tải xuống là dữ liệu thiết bị nhận qua điểm phát. Tải lên là dữ liệu thiết bị gửi qua điểm phát. Tổng lưu lượng trên card phát gồm cả mạng nội bộ. Khi chưa có số đo, giao diện hiển thị `—`. Tốc độ đo được bằng 0 hiển thị `0 B/s`.
- **Nhịp đo.** Client đặt bộ hẹn giờ khoảng một giây. Cứ khoảng 5 nhịp đo, Client thực hiện ping và đọc lại bảng kết nối. Các tác vụ chậm có thể làm khoảng cách giữa hai mẫu dài hơn.
- **Đích ping.** Client ưu tiên gateway của card. Khi thiếu gateway, ứng dụng thử `8.8.8.8` với thời gian chờ một giây. Vì vậy số ping hiển thị có thể khác độ trễ từ Client đến Server. Máy chủ chỉ đo tới gateway khi card đang xem có gateway. Card phụ của Client không có chuỗi ping riêng.
- **Tỷ lệ mất gói** ở tab Thống kê là phần trăm số lần ping không nhận được phản hồi. **Jitter** là trung bình trị tuyệt đối của chênh lệch giữa các lần ping thành công liên tiếp.
- **Dung lượng và lịch sử.** Tổng byte tính từ khi bắt đầu đo trên card. Thống kê tính số mẫu, thời gian, trung bình, cực đại và ping suốt phiên đo. Các biểu đồ chỉ giữ một số mẫu gần nhất để giới hạn bộ nhớ. Thay đổi tốc độ liên kết Wi-Fi hay DNS giữ nguyên lịch sử. Khi đổi card, địa chỉ IP, MAC hoặc bắt đầu phiên khác, các số đo của hai nguồn được tách riêng. Khi Client kết nối lại, tổng byte do Client báo có thể đã bao gồm lưu lượng trước khi Server nhận phiên mới.

Trong **Client → Kết nối TCP/UDP toàn máy**, nhập tên tiến trình, PID, IP hoặc cổng vào ô **Tìm**, kết hợp với giao thức và trạng thái. Bấm tiêu đề cột để sắp xếp hoặc **Xóa lọc** để xem lại danh sách. Nếu bộ lọc ẩn máy đang chọn, hãy chọn lại máy trước khi ngắt phiên.

**CSV đang hiện** xuất các dòng theo bộ lọc và thứ tự hiện tại. **CSV kết nối mọi Client** ghi mỗi máy có bảng kết nối vào một tệp riêng, bỏ qua bộ lọc. **CSV tất cả** ở tab Quét cổng xuất toàn bộ kết quả đã thu được của lượt đó.

## 3. Công nghệ sử dụng

| Công nghệ | Vai trò trong đề tài |
|---|---|
| C#, .NET 8, Windows Forms | Xây dựng hai ứng dụng Windows. Bố cục nằm trong các tệp `.Designer.cs`, có thể chỉnh bằng Visual Studio |
| ScottPlot.WinForms 5.1.59 | Vẽ biểu đồ băng thông và độ trễ theo mẫu |
| `NetworkInterface`, `PerformanceCounter` và `IPStatistics` | Đọc thông tin card và bộ đếm byte. Khi thiếu bộ đếm tốc độ, ứng dụng tính từ số byte thay đổi chia cho thời gian thực tế |
| Windows IP Helper API qua `iphlpapi.dll` | Đọc bảng TCP, UDP cho IPv4 và IPv6 trên Server và Client, đối chiếu PID với tiến trình |
| `Ping` của .NET | Đo thời gian khứ hồi và ghi nhận lần chờ quá hạn |
| Windows Runtime và `NetworkOperatorTetheringManager` | Đọc trạng thái, quản lý điểm phát Windows và lấy danh sách thiết bị kết nối |
| TCP, `SslStream`, `System.Text.Json` | Truyền bản tin JSON UTF-8 qua kênh TLS. Mỗi bản tin có tiền tố độ dài 4 byte |
| `async/await`, `CancellationToken`, `Channel` và bộ hẹn giờ WinForms | Tách tác vụ mạng khỏi giao diện, hủy tác vụ theo phiên, chuyển nhật ký qua hàng đợi có giới hạn |
| JSON cục bộ và CSV UTF-8 | Lưu danh sách thiết bị và trạng thái chặn và xuất báo cáo. Biểu đồ, nhật ký và lịch sử Hotspot nằm trong bộ nhớ của phiên chạy |

**Vì sao dùng TCP 45888 và JSON?** Client cần một địa chỉ và cổng thống nhất để chủ động kết nối tới Server. Dự án chọn `45888` làm giá trị mặc định. TCP mang luồng dữ liệu, JSON quy định cách biểu diễn các trường số đo, còn TLS bảo vệ kênh truyền. Có thể dùng một cổng trống khác trong khoảng `1024–65535` nếu cập nhật cả hai ứng dụng và quy tắc tường lửa liên quan.

**Cách truyền bảng lớn.** Client chia một lần chụp thành các trang tối đa 160 dòng. Mỗi phiên có bộ đệm riêng. Trong lúc nhận trang mới, Server vẫn hiển thị bảng hoàn chỉnh trước đó kèm giờ lấy mẫu và tiến độ. Vì vậy số tổng mới nhất đôi khi khác số dòng đang xem. Mỗi lần đo truyền tối đa **8.192 dòng kết nối** và **4.096 cổng TCP LISTEN**. Khi có cảnh báo giới hạn, bộ lọc và CSV chỉ bao phủ phần đã nhận.

## 4. Bảo mật và quản lý quyền truy cập

### 4.1. Xác thực hai chiều

1. Mỗi vai trò tạo chứng chỉ X.509 tự ký riêng bằng RSA 3072 bit, có hiệu lực khoảng một năm. Chứng chỉ và khóa riêng được quản lý trong kho cá nhân của tài khoản Windows hiện tại.
2. Khi **Tự nhận Client mới** bật, lần đầu Client gửi yêu cầu `Connect` qua TLS. Sau khi Server trả lời `Ready`, Client lưu dấu vân tay chứng chỉ trước khi gửi tên máy và tài khoản Windows. Chỉ sau `Welcome` Client mới gửi số liệu. **Lần đầu cần kiểm tra đúng IP.** Nếu kết nối nhầm Server, dữ liệu có thể đến sai người. Mọi Client trong phạm vi cho phép có thể tự đăng ký và gửi số liệu sai.
3. Để yêu cầu phê duyệt trước khi nhận dữ liệu, ở tab **Client** bấm **Tạm dừng**, bỏ chọn **Tự nhận Client mới** rồi bấm **Nhận Client**. Thiết bị từng tự đăng ký cần ghép thủ công. Mở **Nâng cao** ở hai đầu để dùng một trong các cách sau.
   - **Tệp lời mời** chứa IPv4, cổng, dấu vân tay SHA-256 của Server và một bí mật ngẫu nhiên 256 bit. Server chỉ giữ giá trị băm của bí mật trong bộ nhớ. Client xác minh chứng chỉ Server trước khi gửi bí mật qua TLS. Server duyệt chứng chỉ của phiên đầu tiên dùng đúng bí mật và đóng lời mời trong cùng một thao tác có khóa. Tệp hết hiệu lực sau 120 giây, khi bị hủy, khi dừng Server hoặc khi đã dùng thành công. Không dùng lời mời để thay thầm chứng chỉ đã lưu.
   - **So mã** phù hợp khi không có cách chuyển tệp riêng. Client cam kết một giá trị ngẫu nhiên trước khi nhận thử thách ngẫu nhiên từ Server. Hai bên tính mã ngắn từ hai dấu vân tay và hai giá trị ngẫu nhiên rồi người dùng đối chiếu qua kênh tin cậy. Nếu mã khác, từ chối và kiểm tra lại thiết bị. Chỉ ghi nhận quyền sau khi hai bên xác nhận. Mã ngắn không phải mật khẩu và không dùng lại được. Có thể đối chiếu thủ công đủ 64 ký tự SHA-256 khi cần.
4. Từ lần sau Client đối chiếu chứng chỉ Server đã lưu. Server kiểm tra chứng chỉ bị chặn và yêu cầu đã ghép khi tắt tự nhận. Hai phía còn kiểm tra vai trò và thời hạn chứng chỉ. Dự án cho phép TLS 1.2 và 1.3, yêu cầu xác thực hai chiều trước khi nhận số đo. Xem [mã xác thực của dự án](../Shared/SecureChannel.cs) và [cơ chế xác thực của SslStream trên Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/system.net.security.sslstream.authenticateasclient).
5. Server lấy định danh thiết bị từ chứng chỉ và tạo mã phiên mới cho mỗi lần kết nối. Tên hiển thị, IP, MAC và tài khoản do Client báo chỉ hỗ trợ nhận biết thiết bị. Khi chứng chỉ thay đổi, đối chiếu mã mới và chặn mã cũ. Client lưu dấu vân tay Server theo địa chỉ và cổng bằng [Windows DPAPI](https://learn.microsoft.com/en-us/windows/win32/api/dpapi/nf-dpapi-cryptprotectdata) tại `%LOCALAPPDATA%\NetworkMonitor\Client\servers.dat`. Nếu chứng chỉ đổi, xác minh lại với quản trị viên rồi chọn **Nâng cao → Ghép lại**. Việc xác thực thất bại không tự thay chứng chỉ đã lưu.

**Bảo vệ tệp lời mời.** Người có tệp và nằm trong phạm vi IP cho phép có thể nhận quyền trước người dự định. Hãy kiểm tra nguồn gửi qua kênh tin cậy, giữ tệp riêng và xóa sau khi dùng. Nếu gửi sai, chọn **Hủy lời mời** ngay. Nếu đã bị dùng, kiểm tra danh sách và thu hồi quyền thiết bị lạ. Tệp không chứa khóa riêng. Việc cấp quyền chỉ cho phép gửi dữ liệu giám sát.

### 4.2. Giới hạn mạng và tường lửa

Server tự mở cổng nhận Client khi chạy ứng dụng. Khi chưa có cấu hình, ứng dụng dùng [Network List Manager](https://learn.microsoft.com/en-us/windows/win32/api/netlistmgr/nf-netlistmgr-inetworklistmanager-getnetworkconnections) để tìm địa chỉ IPv4 riêng với tiền tố từ `/16` đến `/30` trên mạng Windows đánh dấu Private hoặc Domain. Nếu có đúng một địa chỉ phù hợp, Server lắng nghe trên địa chỉ đó và nhận nguồn cùng mạng con. Nếu chưa xác định được mạng, Server thử dùng `127.0.0.1` cho cùng máy.

Để chuyển sang LAN hoặc Radmin, mở **Client → Tạm dừng**, chọn IP của Server, kiểm tra phạm vi đề xuất hoặc nhập IP của một Client rồi bấm **Nhận Client**. Chỉ xác nhận trên mạng tin cậy. Server lưu lựa chọn sau khi mở cổng thành công nếu nhận diện được mạng. Tệp `%LOCALAPPDATA%\NetworkMonitor\Server\listener.dat` được bảo vệ theo tài khoản Windows bằng [DPAPI](https://learn.microsoft.com/en-us/windows/win32/api/dpapi/nf-dpapi-cryptprotectdata). Khi mở lại, Server đối chiếu card, IP, độ dài tiền tố, hồ sơ mạng và chứng chỉ. Với Wi-Fi, ứng dụng cần xác định được hồ sơ mạng. Khi phù hợp, Server dùng lại cổng và phạm vi nguồn đã duyệt.

Khi địa chỉ cũ không còn, mạng đổi hoặc tệp cấu hình hỏng, Server thử dùng `127.0.0.1` và giữ cấu hình cũ để bạn kiểm tra. Nếu card hoặc hồ sơ mạng thay đổi trong khi chạy, Server dừng nhận Client. Chọn lại mạng ở tab **Client**. Đóng ứng dụng dừng tiếp nhận và kết thúc các phiên.

Nếu Windows hỏi quyền truy cập mạng, hộp thoại đó liên quan đến quy tắc tường lửa cho ứng dụng. Việc cho phép kết nối đến làm tăng phạm vi máy có thể tiếp cận dịch vụ. Muốn nhận số đo, ứng dụng vẫn yêu cầu Client vượt qua kiểm tra địa chỉ và xác thực chứng chỉ.

- Khi thử trên cùng máy hoặc chỉ xem Hotspot, giữ dịch vụ nhận kết nối bên ngoài ở trạng thái tắt.
- Khi dùng LAN hoặc VPN, giữ tường lửa hoạt động. Nếu cần ngoại lệ, giới hạn theo đúng chương trình Server, card mạng, hồ sơ mạng, địa chỉ hai đầu và cổng TCP. Tránh cấp quyền rộng trên mạng Public hoặc chuyển tiếp cổng từ Internet vào máy thử.
- Quy tắc chặn có thể được ưu tiên hơn quy tắc cho phép. Xem [hướng dẫn Windows Firewall của Microsoft](https://learn.microsoft.com/en-us/windows/security/operating-system-security/network-security/windows-firewall/rules) và [cách xem trước quy tắc của dự án](../README.md#tường-lửa).

### 4.3. Bảo vệ từng phiên và dữ liệu

| Cơ chế | Cách áp dụng |
|---|---|
| Tách phiên | Mỗi chứng chỉ chỉ có một phiên hoạt động. Lệnh ngắt kiểm tra cả mã thiết bị và mã phiên để tránh đóng nhầm phiên vừa kết nối lại |
| Phân quyền | Thao tác duyệt, chặn, bỏ chặn và quản lý Hotspot thực hiện trên máy Server. Giao thức không cung cấp chức năng chạy lệnh tùy ý trên máy khác |
| Giới hạn tải | Tối đa 32 kết nối kể cả đang bắt tay, 8 lần thử mỗi IP trong cửa sổ 10 giây và 4 bản tin mỗi phiên trong cửa sổ một giây |
| Kiểm tra bản tin | Giới hạn 512 KiB mỗi bản tin, kiểm tra độ dài trước khi cấp phát, kiểu dữ liệu, phạm vi giá trị và thứ tự các trang |
| Thời hạn xử lý | Server dành tối đa 8 giây cho xác thực và bản tin chào, 12 giây cho mỗi lần đọc số đo và 60 giây để ghép bảng |
| Quản lý quyền | Danh sách tối đa 128 chứng chỉ tại `%LOCALAPPDATA%\NetworkMonitor\Server\allowed.json`. Chặn lưu trạng thái theo chứng chỉ và đóng phiên tương ứng. Thiết bị có chứng chỉ mới sẽ được xem như Client mới |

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

### 5.2. Kết nối lần đầu trên một máy

| Bước | Nơi thao tác | Việc cần làm |
|---|---|---|
| 1 | Server → Thống kê | Chọn **Máy chủ (máy này)** để xem card mạng và kết nối cục bộ ngay cả khi chưa nhận Client |
| 2 | Server → Client | Kiểm tra **Tự nhận Client mới** đang bật. Bấm **Sao chép IP** để lấy IP đang lắng nghe |
| 3 | Client | Dán IP vào **IP máy chủ**, kiểm tra địa chỉ và bấm **Kết nối** |
| 4 | Hai bên | Kiểm tra trạng thái kết nối, tên máy và số liệu ở tab **Client** của Server |
| 6 | Server | Chọn máy trong tab **Client**. Xem **Kết nối TCP/UDP toàn máy**, **Chi tiết mạng và băng thông** và **Thống kê** |

Dòng `IP Server 127.0.0.1:45888` cho biết Server dùng TLS và chỉ lắng nghe tại cổng TCP `45888` trên địa chỉ nội bộ của chính máy này. `/32` giới hạn nguồn ở đúng IP `127.0.0.1`. Thiết bị khác trong LAN hay Radmin không thể kết nối trực tiếp ở chế độ này. Cổng trên dùng để nhận dữ liệu Client. Dự án localhost có thể chạy trên cổng khác.

**Thử ghép thủ công** bằng cách tắt **Tự nhận Client mới** theo mục 4.1. Trong **Quản lý truy cập → Nâng cao**, chọn **Tạo lời mời…** rồi chuyển tệp qua kênh riêng. Trên Client chọn **Nâng cao → Mở lời mời…**, kiểm tra địa chỉ và bấm **Kết nối**.

Nếu muốn so mã, chọn **Mở ghép nối** trên Server. Trên Client nhập IP, vào **Nâng cao** rồi chọn **So mã hai máy** hoặc **Ghép lại** nếu đã lưu chứng chỉ. Bấm **Kết nối**. So đủ 8 chữ số trong tối đa 90 giây. Nếu khớp, bấm **Xác nhận** ở Client và **Mã trùng, duyệt** ở Server.

Để chỉnh giao diện, chọn `Server/ServerForm.cs` trong Solution Explorer, nhấn **Shift + F7** rồi bấm tab cần chỉnh. Các tệp `ServerForm.Hotspot.cs`, `ServerForm.Security.cs`, `ServerForm.Monitoring.cs`, `ServerForm.Activity.cs`, `ServerForm.Pairing.cs` và `ServerForm.Statistics.cs` chứa mã xử lý chung của form. Phía Client có hai màn hình kéo thả tại `Client/LoginDialog.cs` và `Client/ClientForm.cs`.

### 5.3. Ghép hai máy qua LAN hoặc Radmin VPN

Chạy Server trên máy A và Client trên máy B. Chọn đúng địa chỉ của A trên mạng mà hai máy cùng tham gia.

| Trường cấu hình | Qua LAN | Qua Radmin VPN |
|---|---|---|
| Card và IPv4 lắng nghe trên A | IPv4 trên card LAN của A | Card Radmin có IP VPN của A |
| IPv4 nguồn được phép trên A | IPv4 trên card LAN của B | IP VPN của B |
| Máy chủ nhập trên B | IPv4 LAN của A | IP VPN của A |
| Cổng TCP | Cùng cổng ở A và B | Cùng cổng ở A và B |

Trên A, kiểm tra IP và phạm vi ở tab **Client**. Trên B, nhập IP của A ở ô **IP máy chủ**. Bấm **Kết nối**. Muốn đo lưu lượng qua VPN, chọn card Radmin trên Client. Muốn xem lưu lượng qua Wi-Fi hoặc Ethernet, chọn card tương ứng. Đối chiếu hai trường **IP phiên** và **IP card đo** trên A.

### 5.4. Theo dõi điện thoại qua Hotspot

1. Trên máy có kết nối Internet và hỗ trợ Mobile Hotspot, mở **Server → Hotspot → Làm mới**. Có thể giữ dịch vụ nhận Client ở trạng thái tắt.
2. Nếu cần đổi cấu hình, tắt điểm phát trước. Nhập tên Wi-Fi dài 1–32 byte và mật khẩu gồm 8–63 ký tự ASCII in được, bấm **Lưu cấu hình** rồi xác nhận. Thao tác này thay đổi cấu hình Hotspot của Windows.
3. Nếu điểm phát đang tắt, chọn **Bật Hotspot** rồi xác nhận. Kết nối điện thoại vào đúng Wi-Fi của máy Server.
4. Chọn điện thoại rồi bấm **Thống kê thiết bị**, hoặc bấm đúp vào dòng đó. Đọc tên, các địa chỉ do Windows trả về, thời điểm phát hiện, lần cuối, thời gian quan sát, trạng thái, số lần thấy và số lượt cùng MAC. Biểu đồ cho biết thời gian theo dõi và số máy cùng sử dụng điểm phát. Chọn **Đã rời** để xem lại lượt cũ. MAC ngẫu nhiên có thể tạo lượt mới.
5. Tốc độ và tổng dung lượng trong phiên đo nằm ngay trên danh sách thiết bị. Bấm **Thống kê toàn Hotspot** để xem SSID, băng tần cấu hình, mạng chia sẻ, số máy và giới hạn. Cần ít nhất hai mẫu liên tục trên một card Wi-Fi Direct khớp địa chỉ thiết bị để hiển thị tốc độ. [API danh sách thiết bị của Windows](https://learn.microsoft.com/en-us/uwp/api/windows.networking.networkoperators.networkoperatortetheringclient) cung cấp tên, địa chỉ mạng và MAC. Ứng dụng không chia đều tổng lưu lượng hoặc suy đoán hoạt động riêng của điện thoại.
6. Nếu chỉ bật để thử, chọn **Tắt Hotspot** sau khi hoàn tất. Đóng ứng dụng giữ nguyên trạng thái điểm phát của Windows.

Tên và IP có thể thiếu tùy thông tin Windows cung cấp. Nếu đúng một card Client khớp cả MAC và IPv4, Tổng quan gộp dòng. Tab Hotspot hiển thị **Tải xuống (app)**, **Tải lên (app)** và biểu đồ do chính card đó báo, kể cả khi Client đang dùng VPN để gửi số liệu. Biểu đồ có thể gồm mẫu trước lúc vào Wi-Fi. Thiếu IP, đổi MAC hay trùng nhiều card sẽ để riêng. Khi Client đóng hoặc chưa có card khớp, cột Client hiển thị **Chưa khớp** và hai cột tốc độ hiện dấu “—”.

### 5.5. Kết thúc theo dõi

| Thao tác | Hiệu lực |
|---|---|
| **Ngắt phiên Client** | Đóng phiên đã chọn. Client tiếp tục đo cục bộ và vẫn có quyền kết nối lại |
| **Mất kết nối mạng** | Client đợi 15 giây sau mỗi lần lỗi mạng hoặc hết thời gian chờ. Thời gian thiết lập kết nối được tính riêng. Chỉ sau khi Server chấp nhận phiên mới, Client mới tiếp tục gửi số liệu |
| **Chặn thiết bị** | Đóng phiên và chặn chứng chỉ này cho tới khi bỏ chặn. Client vẫn có thể dùng Wi-Fi và đo tại máy |
| **Tạm dừng** | Đóng các phiên và dừng nhận TCP. Mở lại ứng dụng sẽ tự khởi động bộ tiếp nhận. Hotspot hoạt động độc lập |
| **Tắt Hotspot** | Dừng phát Wi-Fi và ngắt các thiết bị đang dùng điểm phát đó |

## 6. Khi chưa thấy dữ liệu

- **Không kết nối được giữa hai máy.** Kiểm tra Server đã khởi động, IP lắng nghe, IP nguồn được phép, cổng hai bên, mã chứng chỉ và nhật ký **Quản lý truy cập**. Địa chỉ `127.0.0.1` trên máy B trỏ về chính B.
- **Đã kết nối nhưng danh sách trống.** Chọn đúng Client, xóa bộ lọc, xem giờ lấy mẫu và tiến độ nhận trang. Kiểm tra card đang hoạt động trên Client.
- **Hotspot thiếu số đo.** Bấm **Làm mới** và kiểm tra Mobile Hotspot trong Windows. Dấu “—” biểu thị thiếu thông tin. Ứng dụng chưa hỗ trợ đo riêng, giới hạn tốc độ hoặc chặn Internet cho từng thiết bị không cài Client.

## 7. Khả năng đo và chặn riêng từng thiết bị Hotspot

### Phạm vi dữ liệu của Windows

| Yêu cầu | Bằng chứng và quyết định |
|---|---|
| Đo riêng từng điện thoại | [NetworkOperatorTetheringClient](https://learn.microsoft.com/en-us/uwp/api/windows.networking.networkoperators.networkoperatortetheringclient) chỉ cung cấp HostNames và MacAddress. Bộ đếm [BytesReceived](https://learn.microsoft.com/en-us/dotnet/api/system.net.networkinformation.ipinterfacestatistics.bytesreceived) thuộc cả card phát. Giữ riêng biểu đồ toàn điểm phát và thời gian quan sát từng máy. |
| Chặn một thiết bị vào Wi-Fi | [NetworkOperatorTetheringManager](https://learn.microsoft.com/en-us/uwp/api/windows.networking.networkoperators.networkoperatortetheringmanager) cho đọc danh sách, cấu hình và bật/tắt điểm phát. Không có lệnh ngắt một thiết bị trong API đang dùng. Tắt điểm phát sẽ ngắt tất cả. |
| Tạm ngừng Internet của một máy vẫn đang kết nối Wi-Fi | [Windows Filtering Platform](https://learn.microsoft.com/en-us/windows/win32/fwp/filtering-conditions-available-at-each-filtering-layer) có lớp chuyển tiếp IPv4 và IPv6 với các điều kiện về IP và giao diện nguồn, đích. Phép [đọc thông tin lớp](https://learn.microsoft.com/en-us/windows/win32/api/fwpmu/nf-fwpmu-fwpmlayergetbykey0) cần quyền đọc. Khả năng áp dụng cho mạng chia sẻ của Windows chưa được xác minh. |


### Điều kiện để mở rộng

1. Ưu tiên nguồn dữ liệu có sẵn trên router hoặc điểm phát do quản trị viên quản lý nếu thiết bị hỗ trợ bộ đếm từng máy. Với Windows, cần kiểm chứng đường đi qua dịch vụ chia sẻ mạng trước và sau khi dịch địa chỉ. Chỉ lưu số byte và thời điểm cần thiết.
2. Đối chiếu lưu lượng nội bộ và Internet theo từng thiết bị, bao gồm IPv4, IPv6, thay đổi IP và kết nối lại.
3. Chỉ cân nhắc nút chặn khi xác định được thiết bị và đường chuyển tiếp. Kiểm tra thiết bị còn lại vẫn có Internet, có thể gỡ hạn chế ngay, không để quy tắc tồn tại khi địa chỉ được cấp lại. Phiên bản hiện tại không cài bộ lọc và không yêu cầu chạy Server bằng quyền quản trị để giám sát.

Xem thêm [hướng dẫn vận hành dự án](../README.md) và [phân công thành phần](PHAN_CONG.md).

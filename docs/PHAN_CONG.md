# Phân công nhóm – Network Monitor Tool (Đề 7)

> Đề: *Theo dõi IP, port, băng thông, tốc độ truyền dữ liệu · Công nghệ: Socket, Thread, PerformanceCounter (C#) · Mở rộng: giao diện thống kê, biểu đồ.*

Lead đã làm xong toàn bộ code trên nhánh `refactor/scope-and-fixes` và đã tự test (kết quả ở mục 6). Mỗi thành viên **đọc hiểu, code lại phần của mình theo đúng file được giao**, rồi chạy checklist nghiệm thu và chụp ảnh để đưa vào báo cáo. Code lại xong mà app vẫn đạt checklist thì xem như hoàn thành.

---

## 1. Phạm vi đã chốt

| Hạng mục | Quyết định | Lý do |
|---|---|---|
| Tab ETW (lưu lượng theo tiến trình) | **Đã bỏ** | Không có trong đề, bắt chạy bằng quyền Admin, `dotnet run` lỗi 740 |
| Ping 8.8.8.8, IP public, xuất CSV | Giữ | Gắn với IP / tốc độ / thống kê, không cần Admin |
| Socket | Port Scanner dùng `System.Net.Sockets.Socket` trực tiếp | Trước đây chỉ dùng `TcpClient` |
| Thread | Port Scanner chạy 50 `System.Threading.Thread` | Đúng từ khoá trong đề |
| Thống kê, biểu đồ | Thêm tab **Thống kê** | Trước chỉ có 1 biểu đồ |

---

## 2. Cấu trúc và luồng dữ liệu

```
Form1.Designer.cs  : toàn bộ giao diện 4 tab (kéo thả trên Visual Studio)
Form1.cs           : xử lý sự kiện, chia 4 #region theo tab
  #region Tab 1 Tổng quan ── BandwidthMonitor, NetworkInfoService
  #region Tab 2 Thống kê  ── StatisticsService   (nhận mẫu từ timer của Tab 1)
  #region Tab 3 Kết nối   ── ConnectionTracker
  #region Tab 4 Quét Port ── PortScanner
Dùng chung: Models/NetworkModels.cs, Shared/FormatHelper.cs, Shared/CsvExporter.cs
```

- **Giao diện quản lý tập trung ở Form1** và chỉ Lead sửa. Không ai khác sửa `Form1.Designer.cs`, nên không xảy ra xung đột Git trên file này.
- `Form1.cs` chỉ lo phần giao diện: đọc input, gọi Service, đổ kết quả lên control. Logic đo đạc nằm trong `Services/`.
- `Services/` không dùng control WinForms, nên chạy thử được độc lập (Lead đã test các Service bằng một chương trình console riêng).
- Mỗi giây, timer của Tab 1 vừa cập nhật Tab 1 vừa đẩy mẫu sang `StatisticsService`. Tab Thống kê và Tab Kết nối chỉ vẽ lại khi đang được chọn.

---

## 3. Bảng phân công

| Người | Tab | File sở hữu (chỉ người đó sửa) | Từ khoá đề bài cần nắm |
|---|---|---|---|
| **1 – Lead** | **Toàn bộ giao diện** + Tab 1 Tổng quan | `Form1.cs`, `Form1.Designer.cs`, `Program.cs`, `app.manifest`, `NetworkMonitor.csproj`, `README.md`, `docs/`, `Models/*`, `Shared/*`, `Services/BandwidthMonitor.cs`, `Services/NetworkInfoService.cs` | IP, băng thông, tốc độ truyền, **PerformanceCounter** |
| **2** | Tab 2 Thống kê + **Tester chính** | `Services/StatisticsService.cs` (phần giao diện: `#region Tab 2` trong `Form1.cs`) | Mở rộng: **thống kê, biểu đồ** |
| **3** | Tab 3 Kết nối | `Services/ConnectionTracker.cs` (phần giao diện: `#region Tab 3` trong `Form1.cs`) | **IP, port** của từng kết nối |
| **4** | Tab 4 Quét Port | `Services/PortScanner.cs` (phần giao diện: `#region Tab 4` trong `Form1.cs`) | **Socket, Thread**, port |

- Người 2, 3, 4 code lại Service của mình. Đồng thời đọc hiểu `#region` của tab mình trong `Form1.cs` để trình bày khi báo cáo.
- Cần đổi giao diện (thêm nút, cột, ô nhập) hoặc sửa `#region` trong `Form1.cs`: mô tả cho Lead, Lead sửa. Cần đổi Model cũng nhắn Lead. Không tự sửa file của người khác.

---

## 4. Chi tiết từng người

### Người 1 – Lead: Toàn bộ giao diện + Tab Tổng quan

**Nội dung code**
- `NetworkInfoService.GetAllAdapters()`: liệt kê card mạng qua `NetworkInterface.GetAllNetworkInterfaces()`, lấy IPv4, Subnet, Gateway, DNS, MAC, tốc độ link.
- `NetworkInfoService.GetDefaultRouteIp()`: "connect" một socket UDP tới 8.8.8.8 (không gửi gói nào) để biết Windows ra Internet qua IP nào. Từ đó chọn đúng card mặc định, tránh chọn nhầm card ảo hay VPN.
- `BandwidthMonitor`:
  - Đổi mô tả card thành tên instance của PerformanceCounter. Windows thay `(` → `[`, `)` → `]`, `#` / `/` / `\` → `_`.
  - Đọc `Bytes Received/sec` và `Bytes Sent/sec`. Lần đọc đầu luôn ra 0.
  - Card không có bộ đếm thì tính tốc độ từ chênh lệch `GetIPStatistics()`.
  - **Tổng lưu lượng = bộ đếm byte tích luỹ hiện tại trừ giá trị lúc bắt đầu.** Không cộng dồn theo timer, vì timer WinForms bị trễ nhịp.
- `#region Tab 1` trong `Form1.cs`: timer 1 giây cập nhật thẻ số, biểu đồ 60 điểm và ping (không gửi chồng khi lần ping trước chưa xong). Đồng thời đẩy mẫu sang `StatisticsService`.
- `Form1.Designer.cs`: giữ toàn bộ giao diện 4 tab. Mọi chỉnh sửa giao diện đều qua Lead.

**Câu hỏi giảng viên có thể hỏi**
- Vì sao có 2 cách đo (PerformanceCounter và IPStatistics)? Dòng "Nguồn đo" hiện gì?
- Vì sao tổng lưu lượng không tính bằng cách cộng tốc độ mỗi giây?
- Vì sao màn hình hiện cả MB/s lẫn Mbps? (1 byte = 8 bit; tốc độ link và Task Manager dùng bit.)

### Người 2: Tab Thống kê + Tester chính

**Nội dung code**
- `StatisticsService`:
  - Giữ tối đa 3600 mẫu băng thông và 3600 lần ping (khoảng 1 giờ).
  - Trung bình và giá trị lớn nhất của Download/Upload.
  - Tổng lưu lượng = bộ đếm tích luỹ của mẫu cuối trừ mẫu đầu.
  - Tỉ lệ mất gói = (số gói gửi − số gói nhận) / số gói gửi.
  - **Jitter** = trung bình độ chênh giữa 2 lần ping thành công liên tiếp.
- `#region Tab 2` trong `Form1.cs` (`RefreshStatistics`): bảng chỉ số và 2 biểu đồ ScottPlot (băng thông cả phiên, độ trễ ping). Chỉ vẽ lại khi tab đang được chọn. Tự xoá khi đổi card mạng.

**Việc test:** Người 2 chạy **toàn bộ checklist ở mục 5** sau mỗi lần nhóm gộp code. Gặp lỗi thì ghi lại: bước làm, kết quả mong đợi, kết quả thực tế, ảnh chụp. Gửi cho đúng người sở hữu file.

**Câu hỏi giảng viên có thể hỏi**
- Jitter là gì, tính như thế nào?
- Vì sao dữ liệu thống kê lấy từ phép đo của Tab Tổng quan, thay vì tab này tự đo lại?

### Người 3: Tab Kết nối

**Nội dung code**
- `ConnectionTracker` gọi `GetExtendedTcpTable` / `GetExtendedUdpTable` của `iphlpapi.dll` bằng P/Invoke, đủ 4 bảng: TCP, TCPv6, UDP, UDPv6.
- Cách gọi API:
  - Gọi lần 1 với bộ đệm rỗng để lấy kích thước, cấp bộ nhớ, rồi gọi lần 2.
  - Nếu nhận lỗi `122` (bảng lớn lên giữa 2 lần gọi) thì cấp lại bộ nhớ và **thử lại**.
- Đọc từng dòng theo offset của struct (ghi ở đầu file):
  - Port nằm ở 2 byte đầu, theo thứ tự byte mạng (big-endian).
  - IPv6 là mảng 16 byte kèm scope id.
- UDP không có kết nối và không có trạng thái, nên cột trạng thái hiện `-`.
- `#region Tab 3` trong `Form1.cs`: lọc theo tên tiến trình, IP, port, giao thức, trạng thái. Tự làm mới mỗi 3 giây, **giữ nguyên vị trí cuộn**. IPv6 hiển thị dạng `[::1]:443`.

**Câu hỏi giảng viên có thể hỏi**
- Ý nghĩa các trạng thái LISTEN, ESTABLISHED, TIME_WAIT?
- Vì sao UDP không có trạng thái?
- Vì sao `TIME_WAIT` thường có PID = 0?

### Người 4: Tab Quét Port

**Nội dung code**
- `PortScanner.ResolveAsync`: phân giải tên miền **1 lần** trước khi quét, để độ trễ đo được không bị cộng thời gian DNS.
- `PortScanner.ScanPort`:
  - Mỗi port tạo một `Socket(AddressFamily, SocketType.Stream, ProtocolType.Tcp)` rồi `ConnectAsync` có timeout.
  - Kết nối thành công → **Open**. Lỗi `ConnectionRefused` → **Closed**. Hết thời gian chờ hoặc lỗi khác → **Filtered**.
  - Dùng `SIO_TCP_INITIAL_RTO` để tắt việc gửi lại gói SYN. Mặc định Windows gửi lại SYN khi bị từ chối, nên một port đóng mất khoảng 2 giây mới báo lỗi (Lead đã đo: 2041 ms khi chưa tắt, 0–7 ms sau khi tắt). Không tắt thì port đóng sẽ bị báo nhầm thành Filtered.
- `PortScanner.Scan`: tạo 50 `Thread`, cùng lấy port từ một `ConcurrentQueue`, đếm bằng `Interlocked`. Hàm này chặn cho tới khi các Thread xong, nên giao diện gọi nó qua `Task.Run` để không bị treo.
- `#region Tab 4` trong `Form1.cs`: kết quả trả về từ Thread quét được đẩy lên giao diện bằng `BeginInvoke`. Có thanh tiến trình, nút dừng (`CancellationToken`), ô timeout và bộ đếm Mở / Đóng / Bị lọc.

**Lưu ý đạo đức:** chỉ quét `127.0.0.1` hoặc máy của nhóm. Quét máy người khác khi chưa được phép là vi phạm.

**Câu hỏi giảng viên có thể hỏi**
- Closed và Filtered khác nhau thế nào ở tầng TCP? (Closed: máy đích trả RST. Filtered: không ai trả lời.)
- Vì sao không cập nhật giao diện trực tiếp từ Thread quét?
- Dùng 50 Thread thì có rủi ro gì?

---

## 5. Checklist nghiệm thu (Người 2 chạy, ai sửa tab nào thì tự chạy phần tab đó trước khi tạo PR)

Mỗi dòng cần **1 ảnh chụp** làm bằng chứng.

| # | Tab | Cách làm | Đạt khi |
|---|---|---|---|
| 1 | Chung | `dotnet build` | 0 Error (6 cảnh báo NU1701 của ScottPlot là bình thường) |
| 2 | Chung | `dotnet run` trong PowerShell thường (không phải Admin) | App mở được, không hiện hộp thoại UAC |
| 3 | Tổng quan | Mở app | Tự chọn card đang ra Internet (không phải card VPN/ảo). IP khớp với lệnh `ipconfig` |
| 4 | Tổng quan | Tải một file lớn, mở song song Task Manager → Performance → Ethernet/Wi-Fi | Tốc độ (Mbps) lệch với Task Manager không quá khoảng 10% |
| 5 | Tổng quan | Ghi lại "Tổng lưu lượng", tải một file đã biết dung lượng (ví dụ 50 MB) | Tổng tăng khoảng bằng dung lượng file (cộng thêm vài % header) |
| 6 | Tổng quan | Đổi sang card khác trong ComboBox | Thông tin, "Nguồn đo" đổi theo; tổng lưu lượng và tab Thống kê về 0 |
| 7 | Thống kê | Để app chạy 1 phút rồi mở tab | Số mẫu khoảng 60. Ping gửi/nhận tăng dần. Download cao nhất ≥ trung bình. 2 biểu đồ có dữ liệu |
| 8 | Thống kê | Rút mạng hoặc tắt Wi-Fi khoảng 10 giây rồi cắm lại | Tỉ lệ mất gói > 0 |
| 9 | Thống kê | Nút "Xoá thống kê", "Xuất file CSV" | Bảng về 0; file CSV mở được bằng Excel |
| 10 | Kết nối | So sánh với `netstat -ano` | Các dòng LISTEN và PID khớp; có dòng TCPv6/UDPv6 |
| 11 | Kết nối | Gõ `443`, rồi gõ tên một tiến trình (ví dụ `chrome`) vào ô Lọc | Chỉ còn các dòng khớp |
| 12 | Kết nối | Cuộn xuống giữa bảng, chờ 3 giây | Bảng làm mới nhưng không nhảy về đầu |
| 13 | Quét Port | Chạy `python -m http.server 8000`, quét `127.0.0.1`, dải 7990–8010 | Port 8000 = Open, các port khác = Closed |
| 14 | Quét Port | Quét `127.0.0.1`, dải 1–1024 | Xong trong vài giây. Port mở khớp với các dòng LISTEN trên `0.0.0.0` / `127.0.0.1` trong `netstat` |
| 15 | Quét Port | Quét `192.0.2.1` (địa chỉ dành riêng để thử nghiệm, không có máy thật), dải 1–100, rồi bấm "Dừng quét" giữa chừng | Báo Filtered; dừng trong khoảng 1–2 giây; giao diện không bị treo |
| 16 | Chung | Đóng app khi đang quét port | App thoát sạch, không báo lỗi |

---

## 6. Kết quả Lead đã test (ngày 01/12/2026, máy Lead)

- `dotnet build`: 0 Error, 6 Warning (đều là NU1701 của ScottPlot).
- Test Service bằng chương trình console riêng:
  - Băng thông: tải khoảng 60 MB. `BandwidthMonitor` đọc PerformanceCounter "Killer E2600 Gigabit Ethernet Controller" ra trung bình **5.90 MB/s**, khớp với số tính độc lập từ `GetIPStatistics` (5.90 MB/s). Tổng **59.70 MB**, khớp cả hai cách.
  - Lỗi đã phát hiện và sửa: cách chọn card cũ ("card đầu tiên đang Up có gateway") chọn nhầm **Radmin VPN**. Giờ chọn theo bảng định tuyến.
  - Port: Open (4 ms), Closed (1 ms), Filtered với `192.0.2.1` (1006 ms). Quét 1–1024 trên localhost xong trong **33 ms**, port mở là 135, 445, 902, 912. Kết quả này khớp `netstat`. Port 137 báo Filtered vì Windows chặn NetBIOS trên loopback (`AccessDenied`).
  - Kết nối: đọc được TCP 90, TCPv6 12, UDP 77, UDPv6 22 dòng. Các dòng LISTEN khớp `netstat -ano`. Lưu ý: `Get-NetTCPConnection` bỏ sót 4 dòng mà `netstat` có, nên **lấy `netstat` làm chuẩn**.
  - Thống kê: dữ liệu mẫu cho ra trung bình, max, mất gói 25%, jitter 15 ms, đúng như tính tay.
- Chạy app thật bằng quyền thường, chụp đủ 4 tab: số liệu hiển thị đúng, đóng app sạch (exit code 0).
- **Chưa test** các dòng 4, 8, 13 trong checklist (cần thao tác tay: so với Task Manager, rút mạng, chạy http.server). Người 2 làm các dòng này.

---

## 7. Quy trình Git

1. Lead gộp nhánh `refactor/scope-and-fixes` vào `main` sau khi cả nhóm đọc xong file này.
2. Mỗi người tạo nhánh riêng từ `main`: `feat/dashboard`, `feat/statistics`, `feat/connections`, `feat/port-scanner`.
3. Chỉ sửa file mình sở hữu. Commit nhỏ, ghi rõ nội dung.
4. Tạo Pull Request, kèm ảnh checklist của tab mình. Lead review rồi gộp.
5. Sau mỗi lần gộp, Người 2 chạy lại toàn bộ checklist.

# Network Monitor Tool — Client / Server Edition

Đồ án C# WinForms xây dựng công cụ giám sát mạng theo mô hình **Server (Admin) – Client (Agent)**. Server nhận telemetry qua TCP Socket, theo dõi các máy trạm, lưu dữ liệu tập trung vào Microsoft SQL Server và cung cấp dashboard quản trị. Client có đăng ký/đăng nhập và chỉ hiển thị thông tin của chính máy đang chạy Agent.

## 1. Các chức năng chính

### Server — Admin Control Center

- Không có màn hình đăng nhập Server; mở ứng dụng là vào thẳng màn hình quản trị.
- TCP Listener mặc định `0.0.0.0:5055`, xử lý nhiều Client đồng thời bằng async I/O / ThreadPool.
- Xác thực tài khoản Client, gắn tài khoản với Device ID ổn định và quản lý phiên kết nối.
- Hiển thị danh sách thiết bị/Agent, Device ID, hostname, IP quan sát từ đầu TCP connection, tài khoản, trạng thái Online/Offline, CPU, RAM, Download, Upload và thời điểm cập nhật.
- Quét các host phản hồi ping trong mạng LAN `/24`; tạo bản ghi thiết bị được phát hiện.
- Chọn từng Device ID để quét các TCP port phổ biến của IP tương ứng bằng Socket; lưu kết quả tóm tắt vào Log/Event.
- Dashboard KPI, lịch sử Metric, biểu đồ lưu lượng, bảng Log, Event/Alert và màn hình cấu hình ngưỡng.
- Phát hiện port TCP mới bắt đầu lắng nghe / port ngừng lắng nghe; ước lượng tỷ lệ mất gói ICMP tới Gateway theo cửa sổ 10 lần probe; cảnh báo khi CPU, RAM hoặc tổng băng thông vượt ngưỡng; giới hạn tần suất cảnh báo theo thiết bị để tránh spam.
- Lưu tập trung tài khoản, thiết bị, metric, kết nối TCP/UDP hiện tại, kết quả quét port, log, event và cấu hình trong MSSQL.

### Client — Agent Dashboard

- Đăng ký tài khoản mới hoặc đăng nhập tài khoản đã có trên Server.
- Device ID được tạo một lần và giữ lại ở `%AppData%\\NetworkMonitorAgent\\device-id.txt`.
- Thu thập định kỳ: IP nội bộ, Gateway, MAC, CPU, RAM, Download/Upload, tổng byte, ping Gateway, TCP/UDP connection và port đang lắng nghe.
- Đo lưu lượng ưu tiên Windows `PerformanceCounter` (`Network Interface / Bytes Received/sec`, `Bytes Sent/sec`); fallback sang chênh lệch `NetworkInterface.GetIPStatistics()` khi counter không sẵn có.
- Gửi telemetry về Server mỗi 2 giây qua TCP Socket.
- Chỉ xem được dữ liệu của thiết bị đang chạy Agent; không có danh sách Client khác, Log/Event tập trung, cấu hình bảo mật hoặc chức năng quản trị Server.
- Tự thử kết nối lại khi TCP session bị gián đoạn; có thể thu nhỏ xuống System Tray và tiếp tục thu thập nền khi cửa sổ không hiển thị.
- Giao diện đăng nhập và dashboard dùng layout co giãn theo kích thước cửa sổ/DPI; các vùng nội dung tự căn chỉnh, bảng có cuộn ngang/dọc và chuỗi dài được rút gọn để không che nhãn hoặc nút.

## 2. Công nghệ

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ / UI | C#, .NET 8, Windows Forms |
| Client–Server | TCP Socket, JSON Lines, async I/O, ThreadPool |
| Thu thập băng thông | PerformanceCounter, NetworkInterface, IPGlobalProperties |
| Quét host / port | Ping, Socket, parallel workers |
| Xác thực | PBKDF2-HMAC-SHA256 + nonce/HMAC proof; không gửi mật khẩu gốc trên wire |
| Cơ sở dữ liệu | Microsoft SQL Server, Microsoft.Data.SqlClient |
| Biểu đồ | Custom WinForms drawing (không cần thư viện chart ngoài) |

## 3. Kiến trúc và luồng dữ liệu

```text
┌──────────────────────── CLIENT / AGENT ────────────────────────┐
│ Login / Register                                                │
│  └─ Device ID + local machine identity                          │
│  └─ PerformanceCounter / NetworkInterface / IPGlobalProperties  │
│  └─ Sample CPU, RAM, IP, TCP/UDP, Download/Upload, Ping          │
└────────────────────────────┬────────────────────────────────────┘
                             │ TCP Socket :5055
                             │ JSON line messages
                             ▼
┌──────────────────────── SERVER / ADMIN ────────────────────────┐
│ TcpListener → Auth → Session → Telemetry validation             │
│      ├─ Device registry / Online–Offline                        │
│      ├─ Threshold engine / Events / Logs / connection snapshots │
│      ├─ LAN discovery / Per-device TCP port scan                 │
│      └─ Dashboard / Metrics / Agent Connections / Configuration  │
└────────────────────────────┬────────────────────────────────────┘
                             │ Microsoft.Data.SqlClient
                             ▼
                    ┌───────────────────┐
                    │ NetworkMonitorDB  │
                    │ Users / Devices   │
                    │ Metrics / Logs    │
                    │ Connections / Events│
                    │ Port scans / Config│
                    └───────────────────┘
```

### Cách nhận biết thiết bị

- Mỗi Client có một `DeviceId` dạng GUID được tạo và lưu cục bộ.
- Tài khoản Client được xác thực ở Server và liên kết với Device ID.
- Server **không tin IP do Client tự khai báo**; IP hiển thị trong danh sách thiết bị được lấy từ `RemoteEndPoint` của TCP connection.
- Agent gửi metric định kỳ. Khi kết nối bị đóng, Server cập nhật thiết bị thành Offline và ghi sự kiện.
- LAN discovery bổ sung các host phản hồi Ping vào danh sách dưới dạng `LAN-<IP>`; các bản ghi này chưa phải tài khoản Agent đã đăng nhập.

## 4. Cấu trúc thư mục

```text
NetworkMonitor-ClientServer/
├── NetworkMonitor-ClientServer.sln
├── README.md
├── database/
│   └── 01_create_database.sql
├── docs/
│   ├── ARCHITECTURE.md
│   └── TEST_PLAN.md
└── src/
    ├── NetworkMonitor.Shared/
    │   ├── Protocol.cs
    │   └── CredentialCrypto.cs
    ├── NetworkMonitor.Server/
    │   ├── Data/                 # MSSQL repository + data models
    │   ├── Services/             # TCP listener, LAN discovery, port scanning
    │   ├── UI/                   # Server Admin Dashboard
    │   └── appsettings.json
    └── NetworkMonitor.Client/
        ├── Services/             # Authentication, Agent, telemetry collection
        └── UI/                   # Login/Register + Client dashboard
```

## 5. Cài đặt và chạy

### Yêu cầu

- Windows 10/11.
- Visual Studio 2022/2026 với workload **.NET desktop development** hoặc .NET 8 SDK.
- SQL Server 2019/2022 hoặc SQL Server Express; SSMS để chạy script.
- Các máy Client và Server kết nối được qua TCP port `5055`.

### Bước 1 — Tạo database

1. Mở SQL Server Management Studio.
2. Kết nối đúng SQL Server instance đang chạy trên máy Server.
3. Mở và Execute `database/01_create_database.sql`.
4. Kiểm tra database `NetworkMonitorDB` và 8 bảng: `ClientUsers`, `Devices`, `Metrics`, `DeviceConnections`, `PortScanResults`, `Logs`, `Events`, `Configurations`.

### Bước 2 — Cấu hình kết nối SQL

Mở `src/NetworkMonitor.Server/appsettings.json` và sửa `ConnectionStrings.NetworkMonitor` theo máy của bạn.

Ví dụ SQL Server mặc định dùng Windows Authentication:

```json
"NetworkMonitor": "Server=localhost;Database=NetworkMonitorDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True;Connection Timeout=5;"
```

Ví dụ SQL Server Express:

```json
"NetworkMonitor": "Server=localhost\\SQLEXPRESS;Database=NetworkMonitorDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True;Connection Timeout=5;"
```

Tài khoản Windows chạy ứng dụng Server cần quyền đọc/ghi các bảng trong database.

### Bước 3 — Chạy Server trước

Trong Visual Studio:

1. Mở `NetworkMonitor-ClientServer.sln`.
2. Restore NuGet packages.
3. Đặt `NetworkMonitor.Server` làm Startup Project và nhấn F5.
4. Kiểm tra trạng thái `LISTENING : 5055` và `MSSQL CONNECTED`.

Server không yêu cầu đăng nhập quản trị viên theo yêu cầu đề tài.

### Bước 4 — Chạy Client

1. Đặt `NetworkMonitor.Client` làm Startup Project (hoặc chạy project Client trên máy khác).
2. Nhập IP máy Server, TCP Port `5055`.
3. Client mới chọn **Tạo tài khoản**, nhập username/email/password rồi đăng ký.
4. Các lần sau chọn **Đăng nhập**.
5. Khi đăng nhập thành công, Client hiển thị dashboard của chính máy đó và bắt đầu gửi metric.

Nếu chạy Server và Client trên cùng máy, Server IP là `127.0.0.1` (Server sẽ quan sát endpoint loopback). Nếu chạy khác máy, dùng IPv4 LAN của máy Server, ví dụ `192.168.1.10`; đây là trường hợp để Server thấy đúng IP LAN của từng máy trạm.

### Bước 5 — Cho phép TCP qua Windows Firewall

Trên máy Server, mở inbound TCP port `5055` cho mạng nội bộ. Ví dụ PowerShell chạy với quyền quản trị:

```powershell
New-NetFirewallRule -DisplayName "Network Monitor Server TCP 5055" -Direction Inbound -Protocol TCP -LocalPort 5055 -Action Allow
```

Không mở port này trực tiếp ra Internet.

### Chạy bằng CLI

```powershell
dotnet restore .\NetworkMonitor-ClientServer.sln
dotnet run --project .\src\NetworkMonitor.Server\NetworkMonitor.Server.csproj
dotnet run --project .\src\NetworkMonitor.Client\NetworkMonitor.Client.csproj
```

Chạy hai lệnh `dotnet run` trong hai cửa sổ terminal riêng.

## 6. Kiểm thử nhanh

1. Chạy SQL Server và execute script tạo database.
2. Chạy Server, xác nhận `MSSQL CONNECTED` và `LISTENING : 5055`.
3. Chạy Client, đăng ký tài khoản mới.
4. Xác nhận Server xuất hiện 1 device Online với Device ID, username, IP và metric.
5. Tải một tệp trên máy Client; Download/Upload thay đổi trên Client và Server.
6. Để Client chạy một lúc; mở tab Metrics để xem lịch sử/biểu đồ và tab Agent Connections để xem endpoint TCP/UDP mới nhất theo Device ID.
7. Chọn thiết bị trên Server → `SCAN SELECTED DEVICE`; kiểm tra Log/Event và tab Port Scan History.
8. Ngắt Client hoặc đóng ứng dụng; Server phải ghi `DEVICE_OFFLINE`.
9. Chạy `SCAN LAN /24` trong mạng được phép quản trị để phát hiện các host phản hồi Ping.
10. Cấu hình ngưỡng CPU/RAM/Bandwidth thấp để kiểm thử tạo cảnh báo.
11. Kiểm tra gateway probe: khi nhiều lần ping Gateway thất bại, Server ghi event `GATEWAY_PROBE_LOSS` (ước lượng mất gói ICMP tới Gateway, không phải phân tích mọi packet của toàn mạng).

## 7. Lưu ý bảo mật và phạm vi

- PBKDF2-HMAC-SHA256 dùng salt riêng và nonce/HMAC challenge-response; mật khẩu gốc không được gửi qua TCP.
- Bản đồ án hiện dùng TCP thuần cho telemetry, không mã hóa toàn bộ payload. Chỉ chạy trong LAN tin cậy hoặc VPN; triển khai thực tế cần bọc kết nối bằng TLS và giới hạn firewall.
- Chỉ quét các thiết bị/mạng mà bạn sở hữu hoặc được phép kiểm thử. LAN discovery được giới hạn ở mạng IPv4 `/24`.
- Agent chỉ thu thập metric mạng/hệ thống và danh sách endpoint TCP/UDP; không ghi màn hình, không đọc nội dung tệp, không điều khiển máy Client từ xa.
- Client không có quyền xem Log/Event/Config, danh sách toàn mạng hoặc dữ liệu của Client khác. Những chức năng này chỉ có tại Server Admin.

## 8. Giới hạn kiểm chứng trong gói source

Source được tổ chức để build bằng .NET 8 Windows Forms. Môi trường tạo ZIP không có .NET SDK/MSBuild nên chưa thể chạy `dotnet build` hoặc kiểm thử kết nối SQL/TCP tại đây. Cần restore NuGet và build trên Windows theo hướng dẫn ở trên.

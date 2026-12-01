# Network Monitor Tool - Ung Dung Giam Sat Mang

De tai 7: Xay dung ung dung giam sat mang (Network Monitor Tool)
- Mo ta: Theo doi IP, port, bang thong, toc do truyen du lieu.
- Cong nghe: Socket, Thread, PerformanceCounter (C#).
- Mo rong: Giao dien thong ke, bieu do.

Ngon ngu & Nen tang: C# (.NET 8.0) - Windows Forms. Ung dung chay doc lap tren may local, **khong can quyen Administrator**.

Phan cong nhom va checklist kiem thu: xem [docs/PHAN_CONG.md](docs/PHAN_CONG.md).

---

## 1. Doi chieu voi de tai

| Yeu cau de tai | Duoc dap ung o dau |
|---|---|
| Theo doi IP | Tab Tong quan (IPv4, Subnet, Gateway, DNS, IP Public), Tab Ket noi (IP cuc bo / tu xa cua tung ket noi, IPv4 + IPv6) |
| Theo doi port | Tab Ket noi (port cua tung ket noi TCP/UDP), Tab Quet Port |
| Bang thong, toc do truyen du lieu | Tab Tong quan (toc do Download/Upload, tong luu luong, toc do link) |
| PerformanceCounter | `Services/BandwidthMonitor.cs` - bo dem "Network Interface / Bytes Received/sec, Bytes Sent/sec" |
| Socket | `Services/PortScanner.cs` - moi port mo 1 `System.Net.Sockets.Socket` de ket noi |
| Thread | `Services/PortScanner.cs` - quet bang nhieu `System.Threading.Thread` song song |
| Giao dien thong ke, bieu do | Tab Thong ke (bang chi so + 2 bieu do lich su), bieu do 60 giay o Tab Tong quan (ScottPlot) |

---

## 2. Cac tinh nang

### Tab 1: Tong quan (Dashboard)
- Chon card mang; mac dinh chon card ma Windows dung de ra Internet (tranh chon nham card ao / VPN).
- Hien thi IPv4, Subnet Mask, Gateway, DNS, MAC, toc do link, IP Public.
- Do toc do Download/Upload moi giay bang `PerformanceCounter`. Neu card khong co bo dem tuong ung thi dung bo dem `GetIPStatistics()`. Dong "Nguon do" cho biet dang dung cach nao.
- Toc do hien thi ca theo byte (KB/s, MB/s) va bit (Kbps, Mbps) de so sanh voi Task Manager va toc do link.
- Tong luu luong tu luc chon card: lay tu bo dem byte tich luy cua he thong (khong cong don theo timer nen khong bi sai so).
- Ping 8.8.8.8 moi giay, bieu do bang thong 60 giay.

### Tab 2: Thong ke (Statistics)
- Bang chi so trong phien (toi da 1 gio gan nhat): Download/Upload trung binh va cao nhat, tong luu luong, so ping gui/nhan, ty le mat goi, ping thap nhat / trung binh / cao nhat, jitter.
- Bieu do bang thong ca phien va bieu do do tre ping.
- Xoa thong ke, xuat bang chi so ra CSV. Doi card mang o Tab Tong quan thi thong ke tu xoa.

### Tab 3: Ket noi TCP/UDP (Connections)
- Doc bang ket noi cua Windows qua `GetExtendedTcpTable` / `GetExtendedUdpTable` (iphlpapi.dll), ca IPv4 va IPv6 - tuong duong `netstat -ano`.
- Hien thi giao thuc, tien trinh, PID, dia chi:port cuc bo / tu xa, trang thai TCP. UDP khong co trang thai nen hien "-".
- Loc theo ten tien trinh, IP, port, giao thuc, trang thai. Tu lam moi moi 3 giay (giu vi tri cuon). Xuat CSV.

### Tab 4: Quet Port (Port Scanner)
- Quet dai port TCP tren 1 host/IP bang `Socket` va 50 `Thread`.
- Phan loai: **Open** (co dich vu nghe), **Closed** (may dich tu choi), **Filtered** (khong phan hoi trong thoi gian cho - thuong do tuong lua).
- Ten mien duoc phan giai 1 lan truoc khi quet nen do tre ket noi khong bi cong thoi gian DNS.
- Cho chinh timeout, thanh tien trinh, nut dung quet, xuat CSV.
- **Chi quet may cua minh hoac may duoc phep quet.**

---

## 3. Cau truc ma nguon

```
NetworkMonitor/
├── Program.cs                  # Diem khoi dau
├── Form1.Designer.cs           # Toan bo giao dien 4 tab (keo tha tren Visual Studio)
├── Form1.cs                    # Xu ly su kien cua 4 tab (chia theo #region), goi Services
├── app.manifest                # asInvoker (khong can Admin)
├── Models/
│   └── NetworkModels.cs        # Cac lop du lieu dung chung
├── Shared/
│   ├── FormatHelper.cs         # Dinh dang B/KB/MB, bps/Mbps
│   └── CsvExporter.cs          # Xuat DataGridView ra CSV
├── Services/                   # Logic nghiep vu, khong phu thuoc giao dien
│   ├── NetworkInfoService.cs   # Card mang, ping, IP public
│   ├── BandwidthMonitor.cs     # PerformanceCounter + IPStatistics
│   ├── StatisticsService.cs    # Luu lich su, tinh trung binh / max / mat goi / jitter
│   ├── ConnectionTracker.cs    # P/Invoke bang TCP/UDP
│   └── PortScanner.cs          # Socket + Thread
└── docs/
    └── PHAN_CONG.md            # Phan cong nhom + checklist kiem thu
```

---

## 4. Cong nghe va thu vien

- .NET 8.0 Windows Desktop (net8.0-windows), Windows Forms.
- `System.Diagnostics.PerformanceCounter`, `System.Net.NetworkInformation`.
- `System.Net.Sockets.Socket`, `System.Threading.Thread`.
- `iphlpapi.dll` (`GetExtendedTcpTable`, `GetExtendedUdpTable`) qua P/Invoke.
- `ScottPlot.WinForms` 5.1.59 de ve bieu do.

---

## 5. Cai dat va chay

Yeu cau: Windows 10/11, .NET 8.0 SDK (hoac Visual Studio 2022 co workload .NET desktop development).

```powershell
dotnet run
```

Hoac mo `NetworkMonitor.sln` bang Visual Studio va nhan F5.

Ghi chu: `dotnet build` se bao 6 canh bao NU1701 do ScottPlot keo theo goi OpenTK/SkiaSharp viet cho .NET Framework; ung dung van chay binh thuong.

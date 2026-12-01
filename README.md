# Network Monitor Tool - Ung Dung Giam Sat Mang

De tai: Xay dung ung dung giam sat mang (Network Monitor Tool)
Ngon ngu & Nen tang: C# (.NET 8.0) - Windows Forms

---

## 1. Gioi thieu tong quan

Network Monitor Tool la ung dung desktop tren he dieu hanh Windows, cung cap kha nang theo doi va phan tich luu luong mang theo thoi gian thuc. Ung dung giup nguoi dung quan ly chi tiet card mang, bang thong truyen tai, thong ke ket noi TCP/UDP, theo doi luu luong cua tung tien trinh he thong bang Kernel ETW, va tich hop cong cu quet cong (Port Scanner) da luong.

---

## 2. Danh sach cac tinh nang chinh

### Tab 1: Tong quan (Dashboard)
- Doc va hien thi thong so Card mang duoc chon: Ten card, IPv4 Local, Subnet Mask, Default Gateway, DNS Server, Dia chi MAC va Toc do duong truyen (Link Speed).
- Do toc do mang thoi gian thuc: Toc do Tai xuong (Download) va Toc do Tai len (Upload) bang `PerformanceCounter` (ho tro co che fallback qua `GetIPStatistics`).
- Bieu do bang thong truc quan: Ve bieu do song cuon lien tuc 60 giay qua thu vien `ScottPlot.WinForms`.
- Cong don dung luong su dung: Tich luy tong so dung luong da Download va Upload ke tu khi mo ung dung (tu dong chuyen doi don vi B, KB, MB, GB).
- Do tre Internet & IP Public: Ping dinh ky den Google DNS (8.8.8.8) de danh gia do on dinh ket noi va lay dia chi IP Public tu dong.

### Tab 2: Tien trinh Kernel (Process Network Monitor)
- Su dung co che Event Tracing for Windows (Kernel ETW) thong qua thu vien `Microsoft.Diagnostics.Tracing.TraceEvent`.
- Bat truc tiep cac su kien gui/nhan goi tin tu nhan he dieu hanh Windows (`TcpIpRecv`, `TcpIpSend`, `UdpIpRecv`, `UdpIpSend`) cho ca IPv4 va IPv6.
- Tinh toan toc do Download/Upload (KB/s) va tong dung luong truyen tai (MB) rieng biet cua tung Process ID (PID).
- Ho tro xuat danh sach tien trinh ra file `.csv`.

### Tab 3: Ket noi TCP/UDP (Active Connections)
- Doc toan bo bang ket noi mang dang hoat dong tu Windows API qua P/Invoke (`GetExtendedTcpTable`, `GetExtendedUdpTable`).
- Hien thi chi tiet: Giao thuc (TCP / UDP), Tên tien trinh (`ProcessName`), `PID`, Dia chi cuc bo (`LocalAddress:Port`), Dia chi tu xa (`RemoteAddress:Port`), va Trang thai (`ESTABLISHED`, `LISTEN`, `TIME_WAIT`...).
- Tim kiem va loc nhanh theo ten ung dung, IP hoac giao thuc.
- Che do tu dong lam moi (Auto-refresh) moi 3 giay.
- Ho tro xuat danh sach ket noi ra file `.csv`.

### Tab 4: Quet Port (Port Scanner)
- Quet kiem tra mo/dong cac cong tren may cuc bo hoac bat ky IP/Domain nao.
- Ap dung ky thuat da luong (`Parallel.ForEach` ket hop `TcpClient`/`Socket`) giup tang toc do quet toi da ma khong gay treo giao dien UI.
- Tu dong nhan dien 24 dich vu pho bien (HTTP, HTTPS, SSH, FTP, MySQL, MSSQL, RDP, Redis, MongoDB...).
- Dieu khien tien trinh: Co thanh tien trinh (`ProgressBar`), thong bao so luong port mo, nut huy quet tuc thi qua `CancellationTokenSource`.
- Ho tro xuat ket qua quet port ra file `.csv`.

---

## 3. Cong nghe va Thu vien su dung

- **Nen tang:** .NET 8.0 Windows Desktop (net8.0-windows).
- **Giao dien:** Windows Forms.
- **Do luu luong:** `System.Diagnostics.PerformanceCounter`, `System.Net.NetworkInformation`.
- **Mang & Socket:** `System.Net.Sockets.TcpClient`, `System.Net.Sockets.Socket`.
- **Ve do thi:** `ScottPlot.WinForms` (v5.1.59).
- **Giam sat Kernel:** `Microsoft.Diagnostics.Tracing.TraceEvent` (v4.0.0).
- **Windows API P/Invoke:** `iphlpapi.dll` (`GetExtendedTcpTable`, `GetExtendedUdpTable`).

---

## 4. Cau truc thu muc ma nguon

```
NetworkMonitor/
├── .gitignore                   # Bo qua cac thu muc build (bin, obj, .vs)
├── README.md                    # Tai lieu huong dan va mo ta du an
├── app.manifest                 # Cau hinh yeu cau quyen Administrator cho Kernel ETW
├── NetworkMonitor.csproj        # File cau hinh project .NET 8 va cac PackageReference
├── NetworkMonitor.sln           # Solution Visual Studio
├── Program.cs                   # Diem khoi dau cua ung dung
├── Form1.cs                     # Giao dien va xu ly su kien chinh (4 Tabs)
├── Form1.Designer.cs            # Khoi tao cac thanh phan co ban cua Form
├── Form1.resx                   # Resource cua Form
├── BandwidthMonitor.cs          # Logic do toc do mang qua PerformanceCounter va IPStats
├── NetworkService.cs            # Doc adapter, ping, P/Invoke TCP/UDP, Port Scanner, xuat CSV
└── ProcessNetworkMonitor.cs     # Lang nghe phien Kernel ETW tinh luu luong tung PID
```

---

## 5. Huong dan cai dat va Chay ung dung

### Yeu cau he thong
- He dieu hanh: Windows 10 hoac Windows 11.
- Cai dat .NET 8.0 SDK (hoac Visual Studio 2022 ban moi nhat co .NET desktop development workload).

### Luu y ve quyen Administrator
Do ung dung co chuc nang doc luu luong mang tung tien trinh tu tang Kernel (Module 4), file `app.manifest` da duoc cau hinh yeu cau quyen Administrator. Khi khoi chay, Windows se hien thi hop thoai UAC xac nhan:
- **Chay tu Visual Studio:** Mo Visual Studio bang lua chon **Run as Administrator**, sau do mo solution `NetworkMonitor.sln` va nhan **F5**.
- **Chay truc tiep:** Vao thu muc `bin/Debug/net8.0-windows/` va chay file `NetworkMonitor.exe` (chon Yes khi Windows hoi quyen Admin).
- **Chay bang PowerShell:**
  ```powershell
  Start-Process ".\bin\Debug\net8.0-windows\NetworkMonitor.exe" -Verb RunAs
  ```


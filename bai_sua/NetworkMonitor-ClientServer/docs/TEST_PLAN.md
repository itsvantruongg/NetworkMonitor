# Test Plan — Client / Server Network Monitor

| ID | Area | Test | Expected result |
|---|---|---|---|
| TC-01 | Server | Start Server with valid MSSQL connection | UI shows LISTENING and MSSQL CONNECTED |
| TC-02 | Client registration | Register a new username with a valid email and password | Account is created; Client dashboard opens |
| TC-03 | Duplicate account | Register the same username again | Server rejects registration with a duplicate username message |
| TC-04 | Login | Login with a valid username/password | Client authenticates and connects |
| TC-05 | Login negative | Login with an invalid password | Server rejects authentication; no device session is created |
| TC-06 | Device identity | Reopen Client on the same machine | Same Device ID is reused |
| TC-07 | Device identity | Run another Client machine and register another account | Server lists a different Device ID and its observed IP |
| TC-08 | Telemetry | Wait for at least 10 samples | Metrics are inserted into MSSQL and dashboard values update |
| TC-09 | Bandwidth | Download/upload a large file from Client | Download/Upload values and chart change |
| TC-10 | Connections | Open browser/web services on Client | Client local TCP/UDP grid lists local endpoints and states |
| TC-11 | Offline | Close Client normally | Server marks device Offline and records DEVICE_OFFLINE |
| TC-12 | LAN discovery | Run LAN scan on an authorized /24 subnet | Ping-responsive hosts are added as LAN-discovered records |
| TC-13 | Port scan | Select a device and scan common TCP ports | Open/Closed/Filtered result is displayed and written to Log/Event |
| TC-14 | Threshold | Set CPU/RAM/bandwidth warning below a test device's load | Server records THRESHOLD_EXCEEDED event and alert log |
| TC-15 | Configuration | Change thresholds and restart Server | Saved MSSQL values are loaded again |
| TC-16 | Role separation | Inspect Client UI after login | Client cannot open centralized logs/events/config or other devices |
| TC-17 | Server without login | Start Server | Admin dashboard opens directly without a login dialog |
| TC-18 | Agent tray | Minimize Client dashboard | Window hides to System Tray while the Agent continues sending metrics |
| TC-19 | Database unavailable | Stop SQL Server and open Server | UI displays MSSQL OFFLINE and connection guidance |
| TC-20 | Agent connections | Wait for telemetry from an authenticated Agent | Server tab AGENT CONNECTIONS shows that Device ID's current TCP/UDP endpoints from MSSQL |
| TC-21 | Network health | Make the Client unable to reach its configured gateway during multiple samples | Server records a GATEWAY_PROBE_LOSS event when rolling ICMP probe loss reaches the alert threshold |

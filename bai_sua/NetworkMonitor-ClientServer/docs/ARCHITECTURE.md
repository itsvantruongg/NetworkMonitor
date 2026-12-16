# Architecture Notes

## Roles

**Server/Admin** is the trusted control plane. It hosts the TCP listener, validates Client accounts, tracks active sessions, records metrics/events/logs, applies alert thresholds and provides authorized LAN discovery/per-device port checks.

**Client/Agent** is a telemetry endpoint. It authenticates to Server, samples only local machine/network data and periodically sends a telemetry DTO. It has no API or UI route to read the central database or other agents.

## Protocol

Transport: TCP, port 5055 by default. Each protocol message is one UTF-8 JSON object terminated by newline.

| Message | Direction | Purpose |
|---|---|---|
| `register` | Client → Server | Create account using a PBKDF2 verifier and salt |
| `login` | Client → Server | Begin authentication |
| `auth-challenge` | Server → Client | Supplies user's salt and a fresh one-time nonce |
| `auth-proof` | Client → Server | HMAC-SHA256 proof of the derived verifier and nonce |
| `auth-result` | Server → Client | Authentication result |
| `metric` | Client → Server | Telemetry sample for the authenticated Device ID |

The server binds a TCP session to the Device ID from the initial authentication request. Subsequent metric messages must carry the same ID. The observed client IP is taken from the socket remote endpoint instead of trusting a client-supplied address.

## Database entities

- `ClientUsers`: username, email, PBKDF2 verifier and salt.
- `Devices`: stable Device ID, user, hostname, observed IP/MAC, status and last-seen time.
- `Metrics`: timestamped CPU, memory, traffic, cumulative bytes, ping and IP samples.
- `DeviceConnections`: latest TCP/UDP endpoint snapshot per Agent, replaced atomically with each telemetry sample.
- `PortScanResults`: per-device TCP port scan outcomes and latency.
- `Logs`: append-only operational/audit log.
- `Events`: device online/offline, LAN discovery, port scan, threshold and rolling ICMP gateway probe-loss events.
- `Configurations`: editable alert thresholds.

## Lifecycle

1. Server starts TCP listener and initializes database schema if not already present.
2. Client registers or performs challenge-response login.
3. Server upserts its device record and marks it Online.
4. Agent sends a metrics and current TCP/UDP endpoint snapshot every 2 seconds.
5. Server stores metrics, compares current values with alert thresholds and updates the dashboard.
6. On TCP disconnect, the device is marked Offline and the lifecycle event is recorded.

## Deliberate security boundary

Client displays only local telemetry. It does not expose database access, other device records, logs, events, alert configuration, LAN discovery or remote scan controls. Server currently has no remote command-execution or screen-streaming feature.

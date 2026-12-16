using Microsoft.Data.SqlClient;
using NetworkMonitor.Server.Services;
using NetworkMonitor.Shared;
using System.Data;

namespace NetworkMonitor.Server.Data;

/// <summary>Central MSSQL persistence for accounts, devices, metrics, logs, events and configuration.</summary>
public sealed class SqlRepository
{
    private readonly string _connectionString;
    public SqlRepository(string connectionString) => _connectionString = connectionString;

    private SqlConnection OpenConnection()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public void Initialize()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
IF OBJECT_ID('dbo.ClientUsers','U') IS NULL
BEGIN
 CREATE TABLE dbo.ClientUsers(
  UserId INT IDENTITY(1,1) PRIMARY KEY,
  Username NVARCHAR(80) NOT NULL UNIQUE,
  Email NVARCHAR(200) NOT NULL,
  PasswordHash VARBINARY(64) NOT NULL,
  PasswordSalt VARBINARY(32) NOT NULL,
  CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ClientUsers_CreatedAt DEFAULT SYSUTCDATETIME());
END;
IF OBJECT_ID('dbo.Devices','U') IS NULL
BEGIN
 CREATE TABLE dbo.Devices(
  DeviceId NVARCHAR(64) NOT NULL PRIMARY KEY,
  UserId INT NULL,
  DeviceName NVARCHAR(160) NOT NULL,
  MachineName NVARCHAR(160) NOT NULL,
  IpAddress NVARCHAR(64) NOT NULL,
  MacAddress NVARCHAR(64) NOT NULL,
  OsVersion NVARCHAR(200) NULL,
  Status NVARCHAR(20) NOT NULL,
  LastSeen DATETIME2 NULL,
  CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Devices_CreatedAt DEFAULT SYSUTCDATETIME(),
  CONSTRAINT FK_Devices_ClientUsers FOREIGN KEY(UserId) REFERENCES dbo.ClientUsers(UserId));
END;
IF OBJECT_ID('dbo.Metrics','U') IS NULL
BEGIN
 CREATE TABLE dbo.Metrics(
  MetricId BIGINT IDENTITY(1,1) PRIMARY KEY,
  DeviceId NVARCHAR(64) NOT NULL,
  SampleTime DATETIME2 NOT NULL,
  IpAddress NVARCHAR(64) NOT NULL,
  CpuPercent FLOAT NOT NULL,
  MemoryPercent FLOAT NOT NULL,
  DownloadBps FLOAT NOT NULL,
  UploadBps FLOAT NOT NULL,
  TotalReceivedBytes BIGINT NOT NULL,
  TotalSentBytes BIGINT NOT NULL,
  PingMs FLOAT NOT NULL,
  CONSTRAINT FK_Metrics_Devices FOREIGN KEY(DeviceId) REFERENCES dbo.Devices(DeviceId));
 CREATE INDEX IX_Metrics_DeviceTime ON dbo.Metrics(DeviceId, SampleTime DESC);
END;
IF OBJECT_ID('dbo.DeviceConnections','U') IS NULL
BEGIN
 CREATE TABLE dbo.DeviceConnections(
  ConnectionId BIGINT IDENTITY(1,1) PRIMARY KEY,
  DeviceId NVARCHAR(64) NOT NULL,
  Protocol NVARCHAR(8) NOT NULL,
  LocalAddress NVARCHAR(64) NOT NULL,
  LocalPort INT NOT NULL,
  RemoteAddress NVARCHAR(64) NOT NULL,
  RemotePort INT NOT NULL,
  State NVARCHAR(24) NOT NULL,
  ObservedAt DATETIME2 NOT NULL,
  CONSTRAINT FK_DeviceConnections_Devices FOREIGN KEY(DeviceId) REFERENCES dbo.Devices(DeviceId));
 CREATE INDEX IX_DeviceConnections_Device ON dbo.DeviceConnections(DeviceId, Protocol, LocalPort);
END;
IF OBJECT_ID('dbo.Events','U') IS NULL
BEGIN
 CREATE TABLE dbo.Events(
  EventId BIGINT IDENTITY(1,1) PRIMARY KEY,
  DeviceId NVARCHAR(64) NULL,
  EventType NVARCHAR(80) NOT NULL,
  Severity NVARCHAR(20) NOT NULL,
  Description NVARCHAR(1000) NOT NULL,
  CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Events_CreatedAt DEFAULT SYSUTCDATETIME());
END;
IF OBJECT_ID('dbo.Logs','U') IS NULL
BEGIN
 CREATE TABLE dbo.Logs(
  LogId BIGINT IDENTITY(1,1) PRIMARY KEY,
  DeviceId NVARCHAR(64) NULL,
  Category NVARCHAR(80) NOT NULL,
  Message NVARCHAR(1500) NOT NULL,
  CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Logs_CreatedAt DEFAULT SYSUTCDATETIME());
END;
IF OBJECT_ID('dbo.PortScanResults','U') IS NULL
BEGIN
 CREATE TABLE dbo.PortScanResults(
  ScanResultId BIGINT IDENTITY(1,1) PRIMARY KEY,
  DeviceId NVARCHAR(64) NOT NULL,
  TargetIp NVARCHAR(64) NOT NULL,
  Port INT NOT NULL,
  State NVARCHAR(20) NOT NULL,
  LatencyMs BIGINT NOT NULL,
  ScannedAt DATETIME2 NOT NULL CONSTRAINT DF_PortScanResults_ScannedAt DEFAULT SYSUTCDATETIME(),
  CONSTRAINT FK_PortScanResults_Devices FOREIGN KEY(DeviceId) REFERENCES dbo.Devices(DeviceId));
 CREATE INDEX IX_PortScanResults_ScannedAt ON dbo.PortScanResults(ScannedAt DESC);
END;
IF OBJECT_ID('dbo.Configurations','U') IS NULL
BEGIN
 CREATE TABLE dbo.Configurations(
  ConfigKey NVARCHAR(100) NOT NULL PRIMARY KEY,
  ConfigValue NVARCHAR(4000) NOT NULL,
  UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Configurations_UpdatedAt DEFAULT SYSUTCDATETIME());
END;
IF NOT EXISTS(SELECT 1 FROM dbo.Configurations WHERE ConfigKey='CpuWarningPercent')
 INSERT dbo.Configurations(ConfigKey,ConfigValue) VALUES('CpuWarningPercent','85');
IF NOT EXISTS(SELECT 1 FROM dbo.Configurations WHERE ConfigKey='MemoryWarningPercent')
 INSERT dbo.Configurations(ConfigKey,ConfigValue) VALUES('MemoryWarningPercent','90');
IF NOT EXISTS(SELECT 1 FROM dbo.Configurations WHERE ConfigKey='BandwidthWarningMbps')
 INSERT dbo.Configurations(ConfigKey,ConfigValue) VALUES('BandwidthWarningMbps','800');
";
        command.CommandTimeout = 30;
        command.ExecuteNonQuery();
    }

    public UserRecord? FindUser(string username)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("SELECT UserId,Username,Email,PasswordHash,PasswordSalt FROM dbo.ClientUsers WHERE Username=@u", connection);
        command.Parameters.Add("@u", SqlDbType.NVarChar, 80).Value = username;
        using var reader = command.ExecuteReader();
        return reader.Read() ? new UserRecord(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
            (byte[])reader[3], (byte[])reader[4]) : null;
    }

    public bool CreateUser(string username, string email, byte[] hash, byte[] salt)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("INSERT dbo.ClientUsers(Username,Email,PasswordHash,PasswordSalt) VALUES(@u,@e,@h,@s)", connection);
        command.Parameters.Add("@u", SqlDbType.NVarChar, 80).Value = username;
        command.Parameters.Add("@e", SqlDbType.NVarChar, 200).Value = email;
        command.Parameters.Add("@h", SqlDbType.VarBinary, 64).Value = hash;
        command.Parameters.Add("@s", SqlDbType.VarBinary, 32).Value = salt;
        return command.ExecuteNonQuery() == 1;
    }


    public bool IsDeviceOwnedByAnotherUser(string deviceId, string username)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(@"SELECT COUNT(1) FROM dbo.Devices d
INNER JOIN dbo.ClientUsers u ON u.UserId=d.UserId
WHERE d.DeviceId=@id AND u.Username<>@username", connection);
        command.Parameters.AddWithValue("@id", deviceId);
        command.Parameters.AddWithValue("@username", username);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public void UpsertDevice(string deviceId, string? username, string deviceName, string machineName,
        string ipAddress, string macAddress, string? osVersion, string status)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(@"
DECLARE @uid INT=(SELECT UserId FROM dbo.ClientUsers WHERE Username=@username);
IF EXISTS(SELECT 1 FROM dbo.Devices WHERE DeviceId=@id)
 UPDATE dbo.Devices SET UserId=COALESCE(@uid,UserId),DeviceName=@dn,MachineName=@mn,IpAddress=@ip,
  MacAddress=@mac,OsVersion=@os,Status=@status,LastSeen=SYSUTCDATETIME() WHERE DeviceId=@id;
ELSE
 INSERT dbo.Devices(DeviceId,UserId,DeviceName,MachineName,IpAddress,MacAddress,OsVersion,Status,LastSeen)
 VALUES(@id,@uid,@dn,@mn,@ip,@mac,@os,@status,SYSUTCDATETIME());", connection);
        command.Parameters.Add("@username", SqlDbType.NVarChar, 80).Value = (object?)username ?? DBNull.Value;
        command.Parameters.Add("@id", SqlDbType.NVarChar, 64).Value = deviceId;
        command.Parameters.Add("@dn", SqlDbType.NVarChar, 160).Value = deviceName;
        command.Parameters.Add("@mn", SqlDbType.NVarChar, 160).Value = machineName;
        command.Parameters.Add("@ip", SqlDbType.NVarChar, 64).Value = ipAddress;
        command.Parameters.Add("@mac", SqlDbType.NVarChar, 64).Value = macAddress;
        command.Parameters.Add("@os", SqlDbType.NVarChar, 200).Value = (object?)osVersion ?? DBNull.Value;
        command.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = status;
        command.ExecuteNonQuery();
    }

    public void SetDeviceStatus(string deviceId, string status)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("UPDATE dbo.Devices SET Status=@s,LastSeen=SYSUTCDATETIME() WHERE DeviceId=@id", connection);
        command.Parameters.AddWithValue("@s", status);
        command.Parameters.AddWithValue("@id", deviceId);
        command.ExecuteNonQuery();
    }

    public void SaveMetric(string deviceId, AgentMetrics metric)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        using (var insert = new SqlCommand(@"INSERT dbo.Metrics(DeviceId,SampleTime,IpAddress,CpuPercent,MemoryPercent,DownloadBps,UploadBps,
TotalReceivedBytes,TotalSentBytes,PingMs) VALUES(@id,@time,@ip,@cpu,@mem,@down,@up,@rx,@tx,@ping)", connection, transaction))
        {
            insert.Parameters.AddWithValue("@id", deviceId);
            insert.Parameters.AddWithValue("@time", metric.SampleTimeUtc);
            insert.Parameters.AddWithValue("@ip", metric.IpAddress ?? "N/A");
            insert.Parameters.AddWithValue("@cpu", metric.CpuPercent);
            insert.Parameters.AddWithValue("@mem", metric.MemoryPercent);
            insert.Parameters.AddWithValue("@down", metric.DownloadBps);
            insert.Parameters.AddWithValue("@up", metric.UploadBps);
            insert.Parameters.AddWithValue("@rx", metric.TotalReceivedBytes);
            insert.Parameters.AddWithValue("@tx", metric.TotalSentBytes);
            insert.Parameters.AddWithValue("@ping", metric.PingMs);
            insert.ExecuteNonQuery();
        }
        using (var update = new SqlCommand("UPDATE dbo.Devices SET IpAddress=@ip,MacAddress=@mac,Status='Online',LastSeen=SYSUTCDATETIME() WHERE DeviceId=@id", connection, transaction))
        {
            update.Parameters.AddWithValue("@ip", metric.IpAddress ?? "N/A");
            update.Parameters.AddWithValue("@mac", metric.MacAddress ?? "N/A");
            update.Parameters.AddWithValue("@id", deviceId);
            update.ExecuteNonQuery();
        }
        using (var deleteConnections = new SqlCommand("DELETE dbo.DeviceConnections WHERE DeviceId=@id", connection, transaction))
        {
            deleteConnections.Parameters.AddWithValue("@id", deviceId);
            deleteConnections.ExecuteNonQuery();
        }
        foreach (var snapshot in metric.Connections?.Take(100) ?? Enumerable.Empty<AgentConnectionSnapshot>())
        {
            if (snapshot.LocalPort is < 0 or > 65535 || snapshot.RemotePort is < 0 or > 65535) continue;
            using var insertConnection = new SqlCommand(@"INSERT dbo.DeviceConnections(DeviceId,Protocol,LocalAddress,LocalPort,RemoteAddress,RemotePort,State,ObservedAt)
VALUES(@id,@protocol,@localAddress,@localPort,@remoteAddress,@remotePort,@state,@observedAt)", connection, transaction);
            insertConnection.Parameters.Add("@id", SqlDbType.NVarChar, 64).Value = deviceId;
            insertConnection.Parameters.Add("@protocol", SqlDbType.NVarChar, 8).Value = (snapshot.Protocol ?? "TCP")[..Math.Min(8, (snapshot.Protocol ?? "TCP").Length)];
            insertConnection.Parameters.Add("@localAddress", SqlDbType.NVarChar, 64).Value = (snapshot.LocalAddress ?? "")[..Math.Min(64, (snapshot.LocalAddress ?? "").Length)];
            insertConnection.Parameters.Add("@localPort", SqlDbType.Int).Value = snapshot.LocalPort;
            insertConnection.Parameters.Add("@remoteAddress", SqlDbType.NVarChar, 64).Value = (snapshot.RemoteAddress ?? "")[..Math.Min(64, (snapshot.RemoteAddress ?? "").Length)];
            insertConnection.Parameters.Add("@remotePort", SqlDbType.Int).Value = snapshot.RemotePort;
            insertConnection.Parameters.Add("@state", SqlDbType.NVarChar, 24).Value = (snapshot.State ?? "")[..Math.Min(24, (snapshot.State ?? "").Length)];
            insertConnection.Parameters.Add("@observedAt", SqlDbType.DateTime2).Value = metric.SampleTimeUtc;
            insertConnection.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void AddLog(string category, string message, string? deviceId = null)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("INSERT dbo.Logs(DeviceId,Category,Message) VALUES(@id,@c,@m)", connection);
        command.Parameters.AddWithValue("@id", (object?)deviceId ?? DBNull.Value);
        command.Parameters.AddWithValue("@c", category);
        command.Parameters.AddWithValue("@m", message.Length > 1500 ? message[..1500] : message);
        command.ExecuteNonQuery();
    }

    public void AddEvent(string eventType, string severity, string description, string? deviceId = null)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("INSERT dbo.Events(DeviceId,EventType,Severity,Description) VALUES(@id,@t,@s,@d)", connection);
        command.Parameters.AddWithValue("@id", (object?)deviceId ?? DBNull.Value);
        command.Parameters.AddWithValue("@t", eventType);
        command.Parameters.AddWithValue("@s", severity);
        command.Parameters.AddWithValue("@d", description.Length > 1000 ? description[..1000] : description);
        command.ExecuteNonQuery();
    }

    public List<DeviceRow> GetDevices()
    {
        var result = new List<DeviceRow>();
        using var connection = OpenConnection();
        using var command = new SqlCommand(@"
SELECT d.DeviceId,d.DeviceName,d.MachineName,d.IpAddress,d.MacAddress,ISNULL(u.Username,'LAN discovery') Owner,
 d.Status,d.LastSeen,ISNULL(m.CpuPercent,0),ISNULL(m.MemoryPercent,0),ISNULL(m.DownloadBps,0),ISNULL(m.UploadBps,0),m.SampleTime
FROM dbo.Devices d LEFT JOIN dbo.ClientUsers u ON d.UserId=u.UserId
OUTER APPLY(SELECT TOP 1 * FROM dbo.Metrics x WHERE x.DeviceId=d.DeviceId ORDER BY x.SampleTime DESC) m
ORDER BY CASE WHEN d.Status='Online' THEN 0 ELSE 1 END,d.DeviceName", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new DeviceRow
            {
                DeviceId = reader.GetString(0), DeviceName = reader.GetString(1), MachineName = reader.GetString(2),
                IpAddress = reader.GetString(3), MacAddress = reader.GetString(4), Owner = reader.GetString(5),
                Status = reader.GetString(6), LastSeen = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                CpuPercent = reader.GetDouble(8), MemoryPercent = reader.GetDouble(9),
                DownloadBps = reader.GetDouble(10), UploadBps = reader.GetDouble(11),
                SampleTime = reader.IsDBNull(12) ? null : reader.GetDateTime(12)
            });
        }
        return result;
    }

    public List<LogRow> GetLogs(int take = 200)
    {
        var result = new List<LogRow>();
        using var connection = OpenConnection();
        using var command = new SqlCommand("SELECT TOP (@n) CreatedAt,Category,ISNULL(DeviceId,''),Message FROM dbo.Logs ORDER BY CreatedAt DESC", connection);
        command.Parameters.AddWithValue("@n", take);
        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(new LogRow { CreatedAt = reader.GetDateTime(0), Category = reader.GetString(1), DeviceId = reader.GetString(2), Message = reader.GetString(3) });
        return result;
    }

    public List<EventRow> GetEvents(int take = 200)
    {
        var result = new List<EventRow>();
        using var connection = OpenConnection();
        using var command = new SqlCommand("SELECT TOP (@n) CreatedAt,Severity,EventType,ISNULL(DeviceId,''),Description FROM dbo.Events ORDER BY CreatedAt DESC", connection);
        command.Parameters.AddWithValue("@n", take);
        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(new EventRow { CreatedAt = reader.GetDateTime(0), Severity = reader.GetString(1), EventType = reader.GetString(2), DeviceId = reader.GetString(3), Description = reader.GetString(4) });
        return result;
    }


    public void SavePortScanResults(string deviceId, string targetIp, IReadOnlyCollection<ScanPortResult> results)
    {
        if (results.Count == 0) return;
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        foreach (var result in results)
        {
            using var command = new SqlCommand(@"INSERT dbo.PortScanResults(DeviceId,TargetIp,Port,State,LatencyMs)
VALUES(@id,@ip,@port,@state,@latency)", connection, transaction);
            command.Parameters.AddWithValue("@id", deviceId);
            command.Parameters.AddWithValue("@ip", targetIp);
            command.Parameters.AddWithValue("@port", result.Port);
            command.Parameters.AddWithValue("@state", result.State);
            command.Parameters.AddWithValue("@latency", result.LatencyMs);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public List<PortScanRow> GetPortScanResults(int take = 500)
    {
        var result = new List<PortScanRow>();
        using var connection = OpenConnection();
        using var command = new SqlCommand(@"SELECT TOP (@n) s.ScannedAt,s.DeviceId,d.DeviceName,s.TargetIp,s.Port,s.State,s.LatencyMs
FROM dbo.PortScanResults s LEFT JOIN dbo.Devices d ON d.DeviceId=s.DeviceId ORDER BY s.ScannedAt DESC", connection);
        command.Parameters.AddWithValue("@n", take);
        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(new PortScanRow { ScannedAt = reader.GetDateTime(0), DeviceId = reader.GetString(1),
            DeviceName = reader.IsDBNull(2) ? "Unknown" : reader.GetString(2), TargetIp = reader.GetString(3),
            Port = reader.GetInt32(4), State = reader.GetString(5), LatencyMs = reader.GetInt64(6) });
        return result;
    }

    public List<MetricRow> GetMetrics(string deviceId, int take = 120)
    {
        var result = new List<MetricRow>();
        using var connection = OpenConnection();
        using var command = new SqlCommand("SELECT TOP (@n) SampleTime,CpuPercent,MemoryPercent,DownloadBps,UploadBps,PingMs FROM dbo.Metrics WHERE DeviceId=@id ORDER BY SampleTime DESC", connection);
        command.Parameters.AddWithValue("@n", take);
        command.Parameters.AddWithValue("@id", deviceId);
        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(new MetricRow { SampleTime = reader.GetDateTime(0), CpuPercent = reader.GetDouble(1), MemoryPercent = reader.GetDouble(2), DownloadBps = reader.GetDouble(3), UploadBps = reader.GetDouble(4), PingMs = reader.GetDouble(5) });
        result.Reverse();
        return result;
    }

    public List<ConnectionRow> GetConnections(string deviceId)
    {
        var result = new List<ConnectionRow>();
        using var connection = OpenConnection();
        using var command = new SqlCommand(@"SELECT Protocol,LocalAddress,LocalPort,RemoteAddress,RemotePort,State,ObservedAt
FROM dbo.DeviceConnections WHERE DeviceId=@id ORDER BY Protocol,LocalPort,RemotePort", connection);
        command.Parameters.Add("@id", SqlDbType.NVarChar, 64).Value = deviceId;
        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(new ConnectionRow
        {
            Protocol = reader.GetString(0), LocalAddress = reader.GetString(1), LocalPort = reader.GetInt32(2),
            RemoteAddress = reader.GetString(3), RemotePort = reader.GetInt32(4), State = reader.GetString(5), ObservedAt = reader.GetDateTime(6)
        });
        return result;
    }

    public DashboardSummary GetSummary()
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(@"SELECT
 (SELECT COUNT(*) FROM dbo.Devices WHERE Status='Online'),
 (SELECT COUNT(*) FROM dbo.Devices),
 (SELECT COUNT(*) FROM dbo.Events WHERE CreatedAt>=DATEADD(hour,-24,SYSUTCDATETIME())),
 ISNULL((SELECT AVG(DownloadBps) FROM (SELECT TOP 100 DownloadBps FROM dbo.Metrics ORDER BY SampleTime DESC) d),0),
 ISNULL((SELECT AVG(UploadBps) FROM (SELECT TOP 100 UploadBps FROM dbo.Metrics ORDER BY SampleTime DESC) u),0)", connection);
        using var reader = command.ExecuteReader();
        reader.Read();
        return new DashboardSummary(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetDouble(3), reader.GetDouble(4));
    }

    public MonitorSettings GetSettings()
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        using var connection = OpenConnection();
        using var command = new SqlCommand("SELECT ConfigKey,ConfigValue FROM dbo.Configurations", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read()) values[reader.GetString(0)] = reader.GetString(1);
        return new MonitorSettings
        {
            CpuWarningPercent = Parse(values, "CpuWarningPercent", 85),
            MemoryWarningPercent = Parse(values, "MemoryWarningPercent", 90),
            BandwidthWarningMbps = Parse(values, "BandwidthWarningMbps", 800)
        };
    }

    public void SaveSettings(MonitorSettings settings)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        foreach (var pair in new Dictionary<string, string>
        {
            ["CpuWarningPercent"] = settings.CpuWarningPercent.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["MemoryWarningPercent"] = settings.MemoryWarningPercent.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["BandwidthWarningMbps"] = settings.BandwidthWarningMbps.ToString(System.Globalization.CultureInfo.InvariantCulture)
        })
        {
            using var command = new SqlCommand(@"IF EXISTS(SELECT 1 FROM dbo.Configurations WHERE ConfigKey=@k)
 UPDATE dbo.Configurations SET ConfigValue=@v,UpdatedAt=SYSUTCDATETIME() WHERE ConfigKey=@k
ELSE INSERT dbo.Configurations(ConfigKey,ConfigValue) VALUES(@k,@v)", connection, transaction);
            command.Parameters.AddWithValue("@k", pair.Key);
            command.Parameters.AddWithValue("@v", pair.Value);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    private static double Parse(Dictionary<string, string> values, string key, double fallback) =>
        values.TryGetValue(key, out var value) && double.TryParse(value, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out var parsed) ? parsed : fallback;
}

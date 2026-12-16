/* Run this script in SQL Server Management Studio using an account allowed to create databases. */
IF DB_ID(N'NetworkMonitorDB') IS NULL
    CREATE DATABASE NetworkMonitorDB;
GO
USE NetworkMonitorDB;
GO

IF OBJECT_ID('dbo.ClientUsers','U') IS NULL
BEGIN
    CREATE TABLE dbo.ClientUsers(
        UserId INT IDENTITY(1,1) CONSTRAINT PK_ClientUsers PRIMARY KEY,
        Username NVARCHAR(80) NOT NULL CONSTRAINT UQ_ClientUsers_Username UNIQUE,
        Email NVARCHAR(200) NOT NULL,
        PasswordHash VARBINARY(64) NOT NULL,
        PasswordSalt VARBINARY(32) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ClientUsers_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END;
GO

IF OBJECT_ID('dbo.Devices','U') IS NULL
BEGIN
    CREATE TABLE dbo.Devices(
        DeviceId NVARCHAR(64) NOT NULL CONSTRAINT PK_Devices PRIMARY KEY,
        UserId INT NULL,
        DeviceName NVARCHAR(160) NOT NULL,
        MachineName NVARCHAR(160) NOT NULL,
        IpAddress NVARCHAR(64) NOT NULL,
        MacAddress NVARCHAR(64) NOT NULL,
        OsVersion NVARCHAR(200) NULL,
        Status NVARCHAR(20) NOT NULL,
        LastSeen DATETIME2 NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Devices_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Devices_ClientUsers FOREIGN KEY(UserId) REFERENCES dbo.ClientUsers(UserId)
    );
END;
GO

IF OBJECT_ID('dbo.Metrics','U') IS NULL
BEGIN
    CREATE TABLE dbo.Metrics(
        MetricId BIGINT IDENTITY(1,1) CONSTRAINT PK_Metrics PRIMARY KEY,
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
        CONSTRAINT FK_Metrics_Devices FOREIGN KEY(DeviceId) REFERENCES dbo.Devices(DeviceId)
    );
    CREATE INDEX IX_Metrics_DeviceTime ON dbo.Metrics(DeviceId, SampleTime DESC);
END;
GO

IF OBJECT_ID('dbo.DeviceConnections','U') IS NULL
BEGIN
    CREATE TABLE dbo.DeviceConnections(
        ConnectionId BIGINT IDENTITY(1,1) CONSTRAINT PK_DeviceConnections PRIMARY KEY,
        DeviceId NVARCHAR(64) NOT NULL,
        Protocol NVARCHAR(8) NOT NULL,
        LocalAddress NVARCHAR(64) NOT NULL,
        LocalPort INT NOT NULL,
        RemoteAddress NVARCHAR(64) NOT NULL,
        RemotePort INT NOT NULL,
        State NVARCHAR(24) NOT NULL,
        ObservedAt DATETIME2 NOT NULL,
        CONSTRAINT FK_DeviceConnections_Devices FOREIGN KEY(DeviceId) REFERENCES dbo.Devices(DeviceId)
    );
    CREATE INDEX IX_DeviceConnections_Device ON dbo.DeviceConnections(DeviceId, Protocol, LocalPort);
END;
GO

IF OBJECT_ID('dbo.Events','U') IS NULL
BEGIN
    CREATE TABLE dbo.Events(
        EventId BIGINT IDENTITY(1,1) CONSTRAINT PK_Events PRIMARY KEY,
        DeviceId NVARCHAR(64) NULL,
        EventType NVARCHAR(80) NOT NULL,
        Severity NVARCHAR(20) NOT NULL,
        Description NVARCHAR(1000) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Events_CreatedAt DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_Events_CreatedAt ON dbo.Events(CreatedAt DESC);
END;
GO

IF OBJECT_ID('dbo.Logs','U') IS NULL
BEGIN
    CREATE TABLE dbo.Logs(
        LogId BIGINT IDENTITY(1,1) CONSTRAINT PK_Logs PRIMARY KEY,
        DeviceId NVARCHAR(64) NULL,
        Category NVARCHAR(80) NOT NULL,
        Message NVARCHAR(1500) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Logs_CreatedAt DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_Logs_CreatedAt ON dbo.Logs(CreatedAt DESC);
END;
GO

IF OBJECT_ID('dbo.PortScanResults','U') IS NULL
BEGIN
    CREATE TABLE dbo.PortScanResults(
        ScanResultId BIGINT IDENTITY(1,1) CONSTRAINT PK_PortScanResults PRIMARY KEY,
        DeviceId NVARCHAR(64) NOT NULL,
        TargetIp NVARCHAR(64) NOT NULL,
        Port INT NOT NULL,
        State NVARCHAR(20) NOT NULL,
        LatencyMs BIGINT NOT NULL,
        ScannedAt DATETIME2 NOT NULL CONSTRAINT DF_PortScanResults_ScannedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_PortScanResults_Devices FOREIGN KEY(DeviceId) REFERENCES dbo.Devices(DeviceId)
    );
    CREATE INDEX IX_PortScanResults_ScannedAt ON dbo.PortScanResults(ScannedAt DESC);
END;
GO

IF OBJECT_ID('dbo.Configurations','U') IS NULL
BEGIN
    CREATE TABLE dbo.Configurations(
        ConfigKey NVARCHAR(100) NOT NULL CONSTRAINT PK_Configurations PRIMARY KEY,
        ConfigValue NVARCHAR(4000) NOT NULL,
        UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Configurations_UpdatedAt DEFAULT SYSUTCDATETIME()
    );
END;
GO

IF NOT EXISTS(SELECT 1 FROM dbo.Configurations WHERE ConfigKey='CpuWarningPercent')
    INSERT dbo.Configurations(ConfigKey,ConfigValue) VALUES('CpuWarningPercent','85');
IF NOT EXISTS(SELECT 1 FROM dbo.Configurations WHERE ConfigKey='MemoryWarningPercent')
    INSERT dbo.Configurations(ConfigKey,ConfigValue) VALUES('MemoryWarningPercent','90');
IF NOT EXISTS(SELECT 1 FROM dbo.Configurations WHERE ConfigKey='BandwidthWarningMbps')
    INSERT dbo.Configurations(ConfigKey,ConfigValue) VALUES('BandwidthWarningMbps','800');
GO

SELECT TABLE_SCHEMA, TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME;
GO

@echo off
cd /d "%~dp0"
dotnet run --project ".\src\NetworkMonitor.Server\NetworkMonitor.Server.csproj"
pause

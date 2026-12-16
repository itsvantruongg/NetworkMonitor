@echo off
cd /d "%~dp0"
dotnet run --project ".\src\NetworkMonitor.Client\NetworkMonitor.Client.csproj"
pause

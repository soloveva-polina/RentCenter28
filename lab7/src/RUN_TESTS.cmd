@echo off
cd /d "%~dp0"
dotnet run --project Tests/Tests.vbproj
pause

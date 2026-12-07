@echo off
cd /d "%~dp0"
dotnet pack StudyTools/StudyTools.csproj -c Release -o packages
if errorlevel 1 goto :eof
dotnet restore Demo/Demo.csproj --source "%CD%\packages" --source https://api.nuget.org/v3/index.json
if errorlevel 1 goto :eof
dotnet run --project Demo/Demo.csproj --no-restore

pause

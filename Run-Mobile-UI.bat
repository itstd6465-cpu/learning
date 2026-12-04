@echo off
echo Launching SmartPlan .NET MAUI Midterm App...
dotnet run --project "%~dp0frontend\SmartPlan.Mobile\SmartPlan.Mobile.csproj" -f net10.0-windows10.0.19041.0
pause

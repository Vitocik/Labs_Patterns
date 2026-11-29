@echo off
cd /d "%~dp0SRC"
dotnet restore
if errorlevel 1 exit /b 1
dotnet run
pause

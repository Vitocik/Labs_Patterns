@echo off
cd /d "%~dp0"
dotnet restore TrajectoryMovementLab.sln
if errorlevel 1 exit /b 1
dotnet run --project src\Presentation.Console\Presentation.Console.csproj
pause

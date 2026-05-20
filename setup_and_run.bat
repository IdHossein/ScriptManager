@echo off
chcp 65001 > nul
echo ================================================
echo       Script Manager - Setup and Run
echo ================================================
echo.

:: Check dotnet
dotnet --version > nul 2>&1
if %errorlevel% neq 0 (
    echo [!] .NET 8 SDK is not installed.
    echo.
    echo Please download and install it from:
    echo    https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    echo After installation, run this file again.
    echo.
    pause
    start https://dotnet.microsoft.com/download/dotnet/8.0
    exit /b 1
)

echo [OK] .NET SDK found:
dotnet --version
echo.

echo [*] Building Script Manager...
cd /d "%~dp0"
dotnet build -c Release --nologo -v quiet

if %errorlevel% neq 0 (
    echo.
    echo [ERROR] Build failed. Check the errors above.
    pause
    exit /b 1
)

echo.
echo [OK] Build successful! Launching...
echo.
dotnet run -c Release --no-build --project ScriptManager.csproj

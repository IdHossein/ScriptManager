@echo off
chcp 65001 > nul
set DOTNET=%LOCALAPPDATA%\Programs\dotnet\dotnet.exe
if not exist "%DOTNET%" set DOTNET=dotnet

cd /d "%~dp0"
"%DOTNET%" run -c Release --no-build --project ScriptManager.csproj

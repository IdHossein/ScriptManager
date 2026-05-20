@echo off
chcp 65001 > nul
echo Building standalone executable...
cd /d "%~dp0"

dotnet publish -c Release ^
  -r win-x64 ^
  --self-contained true ^
  -p:PublishSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true ^
  -o publish\

echo.
echo Done! Executable is in: publish\ScriptManager.exe
echo.
pause

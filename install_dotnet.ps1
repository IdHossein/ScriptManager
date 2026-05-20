# Download and install .NET 8 SDK automatically
$ErrorActionPreference = "Stop"

Write-Host "Downloading .NET 8 SDK installer..." -ForegroundColor Cyan

$url      = "https://dot.net/v1/dotnet-install.ps1"
$script   = "$env:TEMP\dotnet-install.ps1"
$dotnetDir = "$env:LOCALAPPDATA\Programs\dotnet"

# Try to download the official install script
try {
    Invoke-WebRequest -Uri $url -OutFile $script -UseBasicParsing
    Write-Host "Running installer..." -ForegroundColor Cyan
    & $script -Channel 8.0 -InstallDir $dotnetDir

    # Add to PATH for this session
    $env:PATH = "$dotnetDir;$env:PATH"

    Write-Host ""
    Write-Host "Done! .NET version: $(& "$dotnetDir\dotnet.exe" --version)" -ForegroundColor Green
    Write-Host ""
    Write-Host "Building ScriptManager..." -ForegroundColor Cyan

    Push-Location $PSScriptRoot
    & "$dotnetDir\dotnet.exe" build -c Release --nologo
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Build successful! Launching..." -ForegroundColor Green
        & "$dotnetDir\dotnet.exe" run -c Release --no-build
    }
    Pop-Location
}
catch {
    Write-Host ""
    Write-Host "Auto-install failed. Please download manually:" -ForegroundColor Yellow
    Write-Host "  https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor White
    Write-Host ""
    Write-Host "Choose: .NET 8 SDK  ->  Windows  ->  x64  ->  Installer" -ForegroundColor White
    Start-Process "https://dotnet.microsoft.com/download/dotnet/8.0"
}

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
& (Join-Path $PSScriptRoot 'build.ps1')
$isccPath = $null
$command = Get-Command ISCC.exe -ErrorAction SilentlyContinue
if ($command) { $isccPath = $command.Source }
$candidates = @(
    (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
    (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe'),
    (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe')
)
foreach ($candidate in $candidates) { if (-not $isccPath -and (Test-Path $candidate)) { $isccPath = $candidate } }
if (-not $isccPath) { throw 'Install Inno Setup 6 from https://jrsoftware.org/isdl.php then run Build-Setup.bat again.' }
& $isccPath (Join-Path $PSScriptRoot 'installer\Dictionary.iss')
if ($LASTEXITCODE -ne 0) { throw 'Installer compilation failed.' }
Write-Host 'Setup created: installer-output\Setup.exe' -ForegroundColor Green
Start-Process explorer.exe -ArgumentList ('"' + (Join-Path $PSScriptRoot 'installer-output') + '"')

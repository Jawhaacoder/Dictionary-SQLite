$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (-not [Environment]::Is64BitOperatingSystem) { throw 'Windows x64 is required.' }

# Prefer the Visual Studio MSBuild installation; dotnet SDK is the fallback.
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuildPath = $null
if (Test-Path $vswhere) {
    $msbuildPath = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
}
function Build-Project([string]$project) {
    if ($msbuildPath) {
        & $msbuildPath $project /restore /t:Build /p:Configuration=Release /nologo /verbosity:minimal
    } else {
        if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'Install Visual Studio with .NET desktop development first.' }
        & dotnet build $project -c Release --nologo
    }
    if ($LASTEXITCODE -ne 0) { throw "Build failed: $project" }
}
Build-Project '.\tests\SmokeTests.csproj'
& '.\tests\bin\Release\SmokeTests.exe' (Join-Path $PSScriptRoot 'Dictionary\dict.db')
if ($LASTEXITCODE -ne 0) { throw 'SQLite tests failed. Setup was not created.' }
Build-Project '.\Dictionary\Dictionary.csproj'
$releasePath = Join-Path $PSScriptRoot 'Dictionary\bin\Release'
$publishPath = Join-Path $PSScriptRoot 'publish'
New-Item -ItemType Directory -Force $publishPath | Out-Null
Get-ChildItem $releasePath -Force | Where-Object { $_.Name -notlike '*.db*' } | Copy-Item -Destination $publishPath -Recurse -Force
if (-not (Test-Path (Join-Path $publishPath 'dict.db'))) {
    Copy-Item '.\Dictionary\dict.db' (Join-Path $publishPath 'dict.db')
}
foreach ($required in @('dictionary.exe','System.Data.SQLite.dll','e_sqlite3.dll','dict.db')) {
    if (-not (Test-Path (Join-Path $publishPath $required))) { throw "Missing required output: $required" }
}
Copy-Item '.\THIRD_PARTY_NOTICES.txt' (Join-Path $publishPath 'THIRD_PARTY_NOTICES.txt') -Force
Write-Host 'Build + SQLite tests succeeded. Open publish\dictionary.exe.' -ForegroundColor Green

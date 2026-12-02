[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string] $Configuration = 'Release',
    [string] $DalamudLibPath = $(if ($env:DALAMUD_HOME) { $env:DALAMUD_HOME } else { Join-Path $env:APPDATA 'FFXIVSimpleLauncher/Dalamud/Injector' }),
    [string] $DotnetPath,
    [string] $GamePath
)

$ErrorActionPreference = 'Stop'
if (-not $DotnetPath) {
    $localSdk = Join-Path $env:LOCALAPPDATA 'Microsoft/dotnet/dotnet.exe'
    $DotnetPath = if (Test-Path -LiteralPath $localSdk) { $localSdk }
        else { (Get-Command dotnet -CommandType Application -ErrorAction Stop).Source }
}
$hostDll = Join-Path $DalamudLibPath 'Dalamud.dll'
if (-not (Test-Path -LiteralPath $hostDll)) { throw "Taiwan Dalamud not found: $hostDll" }
$hostVersion = [Reflection.AssemblyName]::GetAssemblyName($hostDll).Version
if ($hostVersion.Major -ne 13 -or $hostVersion -lt [version]'13.0.0.16') {
    throw "Taiwan Dalamud API 13 (13.0.0.16 or newer) is required; selected host: $hostVersion."
}
$manifest = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'AnoMech/AnoMech.json') -Raw | ConvertFrom-Json
if (-not $GamePath) {
    $settingsPath = Join-Path $env:APPDATA 'FFXIVSimpleLauncher/settings.json'
    if (Test-Path -LiteralPath $settingsPath) {
        $GamePath = (Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json).GamePath
    }
}
if ($GamePath) {
    $gameVersion = (Get-Content -LiteralPath (Join-Path $GamePath 'game/ffxivgame.ver') -Raw).Trim()
    if ($gameVersion -ne $manifest.ApplicableVersion) {
        throw "Installed TC client is $gameVersion; this port targets $($manifest.ApplicableVersion)."
    }
}
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
Push-Location -LiteralPath $PSScriptRoot
try {
    & $DotnetPath build AnoMech/AnoMech.csproj -c $Configuration "-p:DalamudLibPath=$DalamudLibPath" --nologo
    if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE." }
    Write-Host "Taiwan host: $hostVersion; target client: $($manifest.ApplicableVersion)"
    Write-Host "Plugin: $(Join-Path $PSScriptRoot "AnoMech/bin/$Configuration/AnoMech.dll")"
    if ($Configuration -eq 'Release') {
        $packageDir = Join-Path $PSScriptRoot 'artifacts'
        New-Item -ItemType Directory -Path $packageDir -Force | Out-Null
        $packagePath = Join-Path $packageDir 'AnoMech-TC.zip'
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'AnoMech/bin/Release/AnoMech/latest.zip') -Destination $packagePath -Force
        Write-Host "Package: $packagePath"
    }
} finally {
    Pop-Location
}

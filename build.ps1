[CmdletBinding()]
param(
    [switch]$TestsOnly,
    [switch]$Install,
    [string]$Configuration = 'Debug',
    [string]$TaiwuGameDir = 'C:\Program Files (x86)\Steam\steamapps\common\The Scroll Of Taiwu'
)

$ErrorActionPreference = 'Stop'
$repoRoot = $PSScriptRoot
$msbuild = 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe'

if (-not (Test-Path -LiteralPath $msbuild)) {
    throw "MSBuild was not found at $msbuild"
}

$testProject = Join-Path $repoRoot 'tests\TaiwuStory.HistoryProbe.Tests\TaiwuStory.HistoryProbe.Tests.csproj'
& $msbuild $testProject /nologo /verbosity:minimal /property:Configuration=$Configuration
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$testExe = Join-Path $repoRoot "tests\TaiwuStory.HistoryProbe.Tests\bin\$Configuration\TaiwuStory.HistoryProbe.Tests.exe"
& $testExe
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

if ($TestsOnly) {
    exit 0
}

$pluginProject = Join-Path $repoRoot 'src\TaiwuStory.HistoryProbe\TaiwuStory.HistoryProbe.csproj'
& $msbuild $pluginProject /nologo /verbosity:minimal /property:Configuration=$Configuration /property:TaiwuGameDir="$TaiwuGameDir"
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$artifactRoot = Join-Path $repoRoot 'artifacts\TaiwuStory.HistoryProbe'
$pluginDir = Join-Path $artifactRoot 'Plugins'
New-Item -ItemType Directory -Force -Path $pluginDir | Out-Null
Copy-Item -LiteralPath (Join-Path $repoRoot 'mod\Config.lua') -Destination $artifactRoot -Force
Copy-Item -LiteralPath (Join-Path $repoRoot 'mod\Settings.lua') -Destination $artifactRoot -Force
Copy-Item -LiteralPath (Join-Path $repoRoot "src\TaiwuStory.HistoryProbe\bin\$Configuration\TaiwuStory.HistoryProbe.dll") -Destination $pluginDir -Force

Write-Output "Artifact: $artifactRoot"

if ($Install) {
    $localModRoot = Join-Path $TaiwuGameDir 'Mod\TaiwuStory.HistoryProbe'
    New-Item -ItemType Directory -Force -Path $localModRoot | Out-Null
    $installedSettings = Join-Path $localModRoot 'Settings.lua'
    $settingsBackup = $null
    if (Test-Path -LiteralPath $installedSettings) {
        $settingsBackup = [System.IO.File]::ReadAllBytes($installedSettings)
    }
    Copy-Item -Path (Join-Path $artifactRoot '*') -Destination $localModRoot -Recurse -Force
    if ($null -ne $settingsBackup) {
        [System.IO.File]::WriteAllBytes($installedSettings, $settingsBackup)
    }
    Write-Output "Installed: $localModRoot"
}

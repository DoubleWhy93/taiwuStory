$ErrorActionPreference = 'Stop'

function Assert-True {
    param(
        [Parameter(Mandatory = $true)]
        [bool] $Condition,

        [Parameter(Mandatory = $true)]
        [string] $Message
    )

    if (-not $Condition) {
        throw $Message
    }
}

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$extractor = Join-Path $repositoryRoot 'research\world-npc-ai\tools\Extract-WorldNpcAi.ps1'
$gameDirectory = 'C:\Program Files (x86)\Steam\steamapps\common\The Scroll Of Taiwu'
$outputDirectory = Join-Path $env:TEMP ("TaiwuWorldNpcAiExtraction.Tests.{0}" -f $PID)

Assert-True (Test-Path -LiteralPath $extractor -PathType Leaf) "Extractor script is missing: $extractor"
Assert-True (Test-Path -LiteralPath $gameDirectory -PathType Container) "Installed game directory is missing: $gameDirectory"

try {
    & $extractor -GameDirectory $gameDirectory -OutputDirectory $outputDirectory

    $requiredFiles = @(
        'README.md',
        'evidence\assembly-manifest.json',
        'evidence\method-index.json',
        'config\planning-types.json',
        'actions\action-implementations.json',
        'extension-seams\planner-hooks.md',
        'extension-seams\goal-hooks.md',
        'extension-seams\action-hooks.md',
        'extension-seams\target-selection-hooks.md',
        'extension-seams\monthly-pipeline-hooks.md',
        'behavior-tests\baseline-scenarios.md'
    )

    foreach ($relativePath in $requiredFiles) {
        $path = Join-Path $outputDirectory $relativePath
        Assert-True (Test-Path -LiteralPath $path -PathType Leaf) "Expected extraction output is missing: $relativePath"
    }

    $manifest = Get-Content -Raw (Join-Path $outputDirectory 'evidence\assembly-manifest.json') | ConvertFrom-Json
    Assert-True ($manifest.assemblies.Count -eq 4) 'The manifest must identify the four world-AI code and configuration assemblies.'
    Assert-True (($manifest.assemblies | Where-Object { -not $_.sha256 }).Count -eq 0) 'Every source assembly must have a SHA-256 hash.'

    $methodIndex = Get-Content -Raw (Join-Path $outputDirectory 'evidence\method-index.json') | ConvertFrom-Json
    $planMethod = $methodIndex.methods | Where-Object {
        $_.type -eq 'GameData.ActionPlanning.ActionPlanner`4' -and $_.name -eq 'Plan'
    }
    Assert-True ($null -ne $planMethod) 'The method index must contain ActionPlanner.Plan.'

    $actionCatalog = Get-Content -Raw (Join-Path $outputDirectory 'actions\action-implementations.json') | ConvertFrom-Json
    Assert-True ($actionCatalog.actions.Count -ge 121) 'The action catalog must contain all known world-AI action implementations.'

    $planningTypes = Get-Content -Raw (Join-Path $outputDirectory 'config\planning-types.json') | ConvertFrom-Json
    Assert-True ($planningTypes.types.Count -gt 10) 'The configuration schema must contain the planning config and enum types.'
    Assert-True ($null -ne ($planningTypes.types | Where-Object { $_.type -eq 'Config.PlanningActionItem' })) 'PlanningActionItem must be present in the configuration schema.'
    Assert-True ($null -ne ($planningTypes.types | Where-Object { $_.type -eq 'Config.PlanningGoalItem' })) 'PlanningGoalItem must be present in the configuration schema.'

    $sourceFiles = @(Get-ChildItem -LiteralPath (Join-Path $outputDirectory 'reconstructed') -Recurse -Filter '*.cs')
    Assert-True ($sourceFiles.Count -gt 100) 'The extraction must produce readable C# for the selected world-AI types.'

    $plannerSource = Get-Content -Raw (Join-Path $outputDirectory 'reconstructed\GameData.ActionPlanning\ActionPlanner_4.cs')
    Assert-True ($plannerSource -match 'void Plan\s*\(') 'The reconstructed planner source must contain a readable Plan method.'

    Write-Output 'World NPC AI extraction tests passed.'
}
finally {
    if (Test-Path -LiteralPath $outputDirectory) {
        Remove-Item -LiteralPath $outputDirectory -Recurse -Force
    }
}

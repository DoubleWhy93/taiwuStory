[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string] $GameDirectory,

    [Parameter(Mandatory = $true)]
    [string] $OutputDirectory
)

$ErrorActionPreference = 'Stop'

function Get-AllTypes {
    param([System.Collections.IEnumerable] $Types)

    foreach ($type in $Types) {
        $type
        foreach ($nested in Get-AllTypes $type.NestedTypes) {
            $nested
        }
    }
}

function Test-SelectedGameDataType {
    param([string] $FullName)

    return $FullName.StartsWith('GameData.ActionPlanning.MonthlyAI.', [StringComparison]::Ordinal) -or
        $FullName.StartsWith('GameData.Domains.Character.Ai.', [StringComparison]::Ordinal) -or
        $FullName.StartsWith('Config.Planning', [StringComparison]::Ordinal) -or
        $FullName.StartsWith('EPlanning', [StringComparison]::Ordinal) -or
        $FullName -eq 'GameData.Domains.Character.Character' -or
        $FullName -eq 'GameData.Domains.Character.CharacterDomain' -or
        $FullName -eq 'GameData.Domains.World.WorldDomain' -or
        $FullName -match '^GameData\.Domains\.Character\.ParallelModifications\.(PeriAdvanceMonth|PrioritizedActionModification|SelectEquipmentsModification)'
}

function Get-SourceRelativePath {
    param(
        [string] $AssemblyName,
        [string] $FullName
    )

    $folder = switch ($AssemblyName) {
        'GameData.ActionPlanning' { 'GameData.ActionPlanning' }
        'GameData.ActionPlanning.ActionImpl' { 'Actions' }
        default {
            if ($FullName.StartsWith('Config.', [StringComparison]::Ordinal) -or
                $FullName.StartsWith('EPlanning', [StringComparison]::Ordinal)) {
                'Config'
            }
            elseif ($FullName -match 'ParallelModifications|WorldDomain|Character$|CharacterDomain$') {
                'MonthlyPipeline'
            }
            elseif ($FullName.StartsWith('GameData.Domains.Character.Ai.', [StringComparison]::Ordinal)) {
                'CharacterAi'
            }
            else {
                'MonthlyAI'
            }
        }
    }

    $leafName = $FullName.Substring($FullName.LastIndexOf('.') + 1)
    $leafName = $leafName -replace '`', '_' -replace '[^A-Za-z0-9_.-]', '_'
    return Join-Path $folder ($leafName + '.cs')
}

function Find-FirstExistingPath {
    param([string[]] $Paths)

    foreach ($path in $Paths) {
        if (Test-Path -LiteralPath $path -PathType Leaf) {
            return $path
        }
    }

    return $null
}

$gameRoot = (Resolve-Path -LiteralPath $GameDirectory).Path
$backendDirectory = Join-Path $gameRoot 'Backend'
$cecilPath = Join-Path $backendDirectory 'Mono.Cecil.dll'
$assemblyPaths = @(
    (Join-Path $backendDirectory 'GameData.ActionPlanning.dll'),
    (Join-Path $backendDirectory 'GameData.ActionPlanning.ActionImpl.dll'),
    (Join-Path $backendDirectory 'GameData.Shared.dll'),
    (Join-Path $backendDirectory 'GameData.dll')
)

foreach ($requiredPath in @($cecilPath) + $assemblyPaths) {
    if (-not (Test-Path -LiteralPath $requiredPath -PathType Leaf)) {
        throw "Required installed-game assembly is missing: $requiredPath"
    }
}

$decompilerPath = Find-FirstExistingPath @(
    'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\Common7\IDE\CommonExtensions\Microsoft\VBCSharp\LanguageServices\ICSharpCode.Decompiler.dll',
    'C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\Common7\IDE\CommonExtensions\Microsoft\ManagedLanguages\VBCSharp\LanguageServices\ICSharpCode.Decompiler.dll'
)
$compilerPath = Find-FirstExistingPath @(
    'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe',
    'C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\Roslyn\csc.exe'
)
$dotnetPath = (Get-Command dotnet.exe -ErrorAction SilentlyContinue).Source

if (-not $decompilerPath) {
    throw 'ICSharpCode.Decompiler.dll was not found in the supported Visual Studio installations.'
}
if (-not $compilerPath) {
    throw 'Roslyn csc.exe was not found in the supported Visual Studio installations.'
}
if (-not $dotnetPath) {
    throw 'dotnet.exe is required to host the local decompiler.'
}

$outputRoot = [IO.Path]::GetFullPath($OutputDirectory)
$directories = @(
    $outputRoot,
    (Join-Path $outputRoot 'actions'),
    (Join-Path $outputRoot 'behavior-tests'),
    (Join-Path $outputRoot 'config'),
    (Join-Path $outputRoot 'evidence'),
    (Join-Path $outputRoot 'extension-seams'),
    (Join-Path $outputRoot 'reconstructed')
)
foreach ($directory in $directories) {
    [IO.Directory]::CreateDirectory($directory) | Out-Null
}

Add-Type -Path $cecilPath

$assemblyRecords = New-Object System.Collections.Generic.List[object]
$methodRecords = New-Object System.Collections.Generic.List[object]
$actionRecords = New-Object System.Collections.Generic.List[object]
$planningTypeRecords = New-Object System.Collections.Generic.List[object]
$decompileMaps = @{}

foreach ($assemblyPath in $assemblyPaths) {
    $assembly = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($assemblyPath)
    $assemblyName = $assembly.Name.Name
    $hash = (Get-FileHash -LiteralPath $assemblyPath -Algorithm SHA256).Hash.ToLowerInvariant()
    $file = Get-Item -LiteralPath $assemblyPath
    $assemblyRecords.Add([ordered]@{
        name = $assemblyName
        path = $assemblyPath
        sha256 = $hash
        bytes = $file.Length
        version = $assembly.Name.Version.ToString()
    })

    $allTypes = @(Get-AllTypes $assembly.MainModule.Types)
    $topLevelTypes = @($allTypes | Where-Object { -not $_.IsNested -and $_.FullName -ne '<Module>' })
    $selectedTypes = switch ($assemblyName) {
        'GameData.ActionPlanning' { @($topLevelTypes) }
        'GameData.ActionPlanning.ActionImpl' {
            @($topLevelTypes | Where-Object { $_.Namespace -eq 'GameData.ActionPlanning.ActionImpl' })
        }
        'GameData.Shared' {
            @($topLevelTypes | Where-Object { Test-SelectedGameDataType $_.FullName })
        }
        'GameData' { @($topLevelTypes | Where-Object { Test-SelectedGameDataType $_.FullName }) }
        default { @() }
    }

    $mapRows = New-Object System.Collections.Generic.List[string]
    foreach ($type in $selectedTypes) {
        $relativeSourcePath = Get-SourceRelativePath $assemblyName $type.FullName
        $mapRows.Add(($type.FullName + "`t" + $relativeSourcePath))

        foreach ($candidate in @(Get-AllTypes @($type))) {
            foreach ($method in $candidate.Methods) {
                $methodRecords.Add([ordered]@{
                    assembly = $assemblyName
                    type = $candidate.FullName.Replace('/', '+')
                    name = $method.Name
                    metadataToken = ('0x{0:x8}' -f $method.MetadataToken.ToInt32())
                    returnType = $method.ReturnType.FullName
                    parameters = @($method.Parameters | ForEach-Object {
                        [ordered]@{ name = $_.Name; type = $_.ParameterType.FullName }
                    })
                    hasBody = $method.HasBody
                    rva = $method.RVA
                })
            }
        }

        if ($assemblyName -eq 'GameData.ActionPlanning.ActionImpl') {
            $interfaces = @($type.Interfaces | ForEach-Object { $_.InterfaceType.FullName })
            if ($interfaces -contains 'GameData.ActionPlanning.MonthlyAI.ICharacterActionImpl') {
                $category = if ($type.Name -match '^(GainExp|LifeSkill|Request|SocialStatus|Spend|StudyDemand|Teach|WealthDemand|Identity|Attack|Plot|Poison)') {
                    $Matches[1]
                }
                else {
                    'Special'
                }
                $actionRecords.Add([ordered]@{
                    type = $type.FullName
                    category = $category
                    metadataToken = ('0x{0:x8}' -f $type.MetadataToken.ToInt32())
                    source = Join-Path 'reconstructed' $relativeSourcePath
                })
            }
        }

        if ($assemblyName -in @('GameData', 'GameData.Shared') -and
            ($type.FullName.StartsWith('Config.Planning', [StringComparison]::Ordinal) -or
             $type.FullName.StartsWith('EPlanning', [StringComparison]::Ordinal))) {
            $planningTypeRecords.Add([ordered]@{
                type = $type.FullName
                isEnum = $type.IsEnum
                fields = @($type.Fields | Where-Object { -not $_.IsSpecialName } | ForEach-Object {
                    [ordered]@{
                        name = $_.Name
                        type = $_.FieldType.FullName
                        static = $_.IsStatic
                        constant = if ($_.HasConstant) { $_.Constant } else { $null }
                    }
                })
                properties = @($type.Properties | ForEach-Object {
                    [ordered]@{ name = $_.Name; type = $_.PropertyType.FullName }
                })
            })
        }
    }

    $decompileMaps[$assemblyPath] = $mapRows
    $assembly.Dispose()
}

[ordered]@{
    generatedAtUtc = [DateTime]::UtcNow.ToString('o')
    gameDirectory = $gameRoot
    decompiler = [ordered]@{
        path = $decompilerPath
        version = [Reflection.AssemblyName]::GetAssemblyName($decompilerPath).Version.ToString()
    }
    assemblies = $assemblyRecords
} | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $outputRoot 'evidence\assembly-manifest.json') -Encoding UTF8

[ordered]@{ methods = $methodRecords } |
    ConvertTo-Json -Depth 8 |
    Set-Content -LiteralPath (Join-Path $outputRoot 'evidence\method-index.json') -Encoding UTF8

[ordered]@{ actions = @($actionRecords | Sort-Object type) } |
    ConvertTo-Json -Depth 5 |
    Set-Content -LiteralPath (Join-Path $outputRoot 'actions\action-implementations.json') -Encoding UTF8

[ordered]@{ types = @($planningTypeRecords | Sort-Object type) } |
    ConvertTo-Json -Depth 8 |
    Set-Content -LiteralPath (Join-Path $outputRoot 'config\planning-types.json') -Encoding UTF8

$toolBuildDirectory = Join-Path $outputRoot 'evidence\.decompiler-host'
[IO.Directory]::CreateDirectory($toolBuildDirectory) | Out-Null
$hostSource = Join-Path $PSScriptRoot 'DecompilerHost.cs'
$hostExecutable = Join-Path $toolBuildDirectory 'DecompilerHost.exe'
$compilerOutput = & $compilerPath /nologo /optimize+ /target:exe "/out:$hostExecutable" $hostSource 2>&1
if ($LASTEXITCODE -ne 0) {
    throw "Could not compile the decompiler host:`n$($compilerOutput -join [Environment]::NewLine)"
}

@'
{
  "runtimeOptions": {
    "tfm": "net8.0",
    "framework": {
      "name": "Microsoft.NETCore.App",
      "version": "8.0.0"
    }
  }
}
'@ | Set-Content -LiteralPath (Join-Path $toolBuildDirectory 'DecompilerHost.runtimeconfig.json') -Encoding ASCII

$reconstructedDirectory = Join-Path $outputRoot 'reconstructed'
$mapNumber = 0
foreach ($entry in $decompileMaps.GetEnumerator()) {
    $mapNumber++
    $mapPath = Join-Path $toolBuildDirectory ("types-{0}.tsv" -f $mapNumber)
    $entry.Value | Set-Content -LiteralPath $mapPath -Encoding UTF8
    $decompilerOutput = & $dotnetPath $hostExecutable $decompilerPath $entry.Key $mapPath $reconstructedDirectory 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "Decompiler failed for $($entry.Key):`n$($decompilerOutput -join [Environment]::NewLine)"
    }
}
Remove-Item -LiteralPath $toolBuildDirectory -Recurse -Force

@'
# Scroll of Taiwu World/NPC Monthly AI Extraction

This directory is a read-only, evidence-backed reconstruction of the installed game's world/NPC monthly AI. It is research material for a future behavior-changing mod; it is not compiled into the current history probe.

For the self-contained research and standalone-mod handoff, start with [KNOWLEDGE_TRANSFER.md](KNOWLEDGE_TRANSFER.md).

## Reading order

1. `reconstructed/GameData.ActionPlanning` — generic planner, state memory, and weighted pathfinding.
2. `reconstructed/MonthlyAI` — game-specific goals, actions, sensors, and planning agent.
3. `reconstructed/MonthlyPipeline` — monthly orchestration embedded in character/world domains.
4. `reconstructed/Actions` — concrete action implementations.
5. `config/planning-types.json` — configuration schema recovered from metadata.
6. `extension-seams` — candidate backend interception points.

## Evidence rules

- C# is reconstructed by ICSharpCode.Decompiler from exact managed IL.
- `evidence/assembly-manifest.json` identifies and hashes every source assembly.
- `evidence/method-index.json` maps methods to metadata tokens and RVAs.
- Reconstructed formatting and local variable names are not original source artifacts.
- No game assembly or configuration is modified.
- New AI policy, scoring, ranking, and player-facing behavior remain intentionally undecided.
'@ | Set-Content -LiteralPath (Join-Path $outputRoot 'README.md') -Encoding UTF8

@'
# Planner hook candidates

All candidates execute in the backend process.

| Method | Role | Initial modding assessment |
|---|---|---|
| `CharacterActionPlanner.Initialize` | Loads config nodes and the fixed action-implementation assembly | Patch only when changing registration; high compatibility risk. |
| `ActionPlanner.Plan` | Builds a plan from the current goal and sensed state | Primary observation/replacement seam. Preserve state-memory initialization and random source. |
| `ActionPlanner.ReassessPlan` | Validates and optionally changes an existing plan | Safer seam for conditional intervention than replacing all planning. |
| `WeightBasedPathfinder.FindPathRecursive` | Performs weighted recursive search | Changes affect every planned goal; instrument before modifying. |
| `PlanningActionNode.GetWeight` | Applies personality and behavior weights | Narrow scoring seam, but any new policy is user-owned. |
| `CharacterGoalData.GetPriority` | Computes goal priority | Narrow goal-ranking seam; preserve timeout and replacement lifecycle. |

Before changing behavior, capture the selected goal, sensed state, candidate nodes, weights, random seed/source, resulting plan, and any replacement reason.
'@ | Set-Content -LiteralPath (Join-Path $outputRoot 'extension-seams\planner-hooks.md') -Encoding UTF8

@'
# Goal hook candidates

| Method | Role | Constraint to preserve |
|---|---|---|
| `PlanningGoalNode.TryCreate` | Invokes the configured goal creator and contains creation failures | Do not convert failed creation into a valid goal silently. |
| `CharacterGoalData.GetPriority` | Adds base priority, runtime delta, and morality/behavior priority | Any replacement formula is user-owned policy. |
| `ActionPlanningData.UpdateCurrentGoalsByPriority` | Selects primary and secondary current goals | Preserve primary/secondary state transitions and dates. |
| `ActionPlanningData.SetGoalAchieved` | Completes a goal | Preserve effects, action cleanup, and persistence mutations. |
| `ActionPlanningData.SetGoalReplaced` | Replaces an invalid, timed-out, or lower-priority goal | Preserve replacement history and interrupted actions. |
| `Character.OfflineUpdatePrioritizedGoals` | Creates high-priority relationship/event goals | Inputs include classified related-character targets and randomness. |
| `Character.OfflineUpdateCurrentGoal` | Removes invalid/time-expired goals and updates current goals | Instrument invalidation reasons before modifying selection. |

Recommended first probe: postfix observation of creation, priority, selection, achievement, and replacement. Do not alter results until baseline traces are stable.
'@ | Set-Content -LiteralPath (Join-Path $outputRoot 'extension-seams\goal-hooks.md') -Encoding UTF8

@'
# Action hook candidates

| Method | Role | Constraint to preserve |
|---|---|---|
| `PlanningActionNode.GetWeight` | Scores an action from personality and behavior configuration | Keep randomness separate from deterministic score inputs. |
| `PlanningActionNode.CreateImplementation` | Constructs the configured concrete action implementation | The stock loader accepts types from its fixed implementation assembly. |
| `Character.OfflineCreateNextAction` | Pops the next planned action, selects targets, and initializes action data | Preserve plan order, target count rules, and failed initialization behavior. |
| `ICharacterActionImpl.CheckValid` | Validates a running action | Invalid actions trigger reassessment/replacement paths. |
| `ICharacterActionImpl.MoveToTargetLocation` | Advances movement toward the action target | Preserve travel callbacks and saved action state. |
| `ICharacterActionImpl.Execute` | Runs the concrete action | Execution may emit life records, events, cooldowns, and domain mutations. |
| `ICharacterActionImpl.ApplyConfigChanges` | Applies common configured effects | Replacing execution must not accidentally skip these effects. |

Concrete implementations are catalogued in `actions/action-implementations.json` and reconstructed under `reconstructed/Actions`.
'@ | Set-Content -LiteralPath (Join-Path $outputRoot 'extension-seams\action-hooks.md') -Encoding UTF8

@'
# Target-selection hook candidates

Target selection is performed by `CharacterPlanningAgent` after the planner chooses an action node.

| Method | Role |
|---|---|
| `SelectActionTarget` | Selects one required target. |
| `SelectActionTargetGroup` | Selects required or optional multiple targets. |
| `MatchTargetCharacterByConditions` | Evaluates configured target-state conditions through sensors. |
| `GetAllActionTargets` | Builds candidates from the configured range. |
| `FilterRandomTarget` | Applies random selection. |
| `FilterMaxPriorityTarget` | Applies priority-based selection. |
| `FilterDemandTarget` | Applies request, steal, scam, or rob target rules. |
| `CheckInTargetSelectRange` | Enforces group, block, area, state, radius, or settlement range. |
| `ModifyTaiwuInteractChance` | Adjusts Taiwu's presence in candidate weighting. |

Target-policy changes can alter relationships and event frequency without changing goal or action selection. Record the full candidate set, exclusion reason, selector, range, final target, and random source before modifying this layer.
'@ | Set-Content -LiteralPath (Join-Path $outputRoot 'extension-seams\target-selection-hooks.md') -Encoding UTF8

@'
# Monthly pipeline hook candidates

The monthly simulation combines planner-driven actions with hard-coded maintenance stages. Treating all stages as planner output would be incorrect.

Key methods on `GameData.Domains.Character.Character` include:

- `PeriAdvanceMonth_UpdateGoals`
- `PeriAdvanceMonth_UpdatePrimaryGoalAndActions`
- `PeriAdvanceMonth_UpdateSecondaryGoalAndActions`
- `PeriAdvanceMonth_ExecuteFixedActions`
- `PeriAdvanceMonth_UpdateStatus`
- `PeriAdvanceMonth_SelfImprovement`
- `PeriAdvanceMonth_ActivePreparation_GetSupply`
- `PeriAdvanceMonth_ActivePreparation_CombatSkillAndItemEquipping`
- `PeriAdvanceMonth_RelationsUpdate`

The first mod probe should observe these boundaries and their recorded parallel modifications. Replacing an entire monthly method risks skipping save-state mutations, life records, domain events, cooldowns, or parallel-modification bookkeeping.
'@ | Set-Content -LiteralPath (Join-Path $outputRoot 'extension-seams\monthly-pipeline-hooks.md') -Encoding UTF8

@'
# Baseline behavior scenarios

These scenarios define observations required before changing AI behavior. They intentionally do not define the future policy.

## Planner trace

- Record character ID, date, current primary/secondary goals, sensed state, candidate actions, action weights, chosen plan, and random-source state.
- Repeat without changing save state and confirm whether the random source intentionally changes the result.

## Goal lifecycle

- Observe a newly created normal goal.
- Observe a prioritized relationship/event goal.
- Observe goal achievement, timeout, invalidation, replacement, and an unreachable goal.
- Confirm primary and secondary goal action points and saved state after each transition.

## Target selection

- Cover single, required-multiple, and optional-multiple target actions.
- Cover random, maximum-priority, request, steal, scam, rob, and close selectors where reachable.
- Record candidates rejected by conditions and range checks.

## Movement and execution

- Observe an action already at its target and one requiring travel.
- Observe interruption, character death, invalid target, and travel state changes.
- Compare life records, cooldowns, inventory/resources, relationships, and domain events before and after execution.

## Monthly non-planner stages

- Observe fixed action, prioritized action, status update, self-improvement, supply, equipment, and relationship-update stages independently.
- Confirm parallel-modification records are applied once and persist after save/reload.

## Compatibility gate

- Hash assemblies and compare metadata tokens before enabling patches on a new game build.
- Disable a hook when its target method or expected signature is absent; do not guess a replacement target.
'@ | Set-Content -LiteralPath (Join-Path $outputRoot 'behavior-tests\baseline-scenarios.md') -Encoding UTF8

Write-Output ("Extracted {0} methods, {1} actions, and {2} planning configuration types to {3}." -f
    $methodRecords.Count,
    $actionRecords.Count,
    $planningTypeRecords.Count,
    $outputRoot)

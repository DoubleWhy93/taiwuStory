# World/NPC AI Research and Mod Handoff

This document transfers the world/NPC monthly-AI research into a future standalone mod repository. All links are relative to this research directory so the directory can be copied without rewriting them.

## Scope

The research covers the installed *The Scroll of Taiwu* build targeted by the original repository (`23835427`, game version `1.0.7.0`). It covers world simulation and monthly NPC decisions, not combat-state-machine AI.

The reconstructed files are research evidence. They are not mod source and should not be compiled into a mod.

## Extraction inventory

The current extraction contains:

- 332 reconstructed C# files
- 6,161 indexed methods
- 122 concrete monthly action implementations
- 18 planning configuration/schema types
- SHA-256 evidence for four source assemblies

The source assemblies are:

- `GameData.ActionPlanning.dll`
- `GameData.ActionPlanning.ActionImpl.dll`
- `GameData.Shared.dll`
- `GameData.dll`

See [assembly-manifest.json](evidence/assembly-manifest.json) for exact installed paths, versions, sizes, hashes, and decompiler version. See [method-index.json](evidence/method-index.json) for type, method, metadata-token, signature, body, and RVA evidence.

The extraction is reproducible with [Extract-WorldNpcAi.ps1](tools/Extract-WorldNpcAi.ps1). It uses the installed game assemblies, Mono.Cecil bundled with the game, and `ICSharpCode.Decompiler.dll` bundled with Visual Studio.

## AI architecture

The game does not use an LLM. Its monthly NPC behavior combines a goal-oriented action planner with several hard-coded monthly stages.

```text
monthly character state
    |
    +-- fixed/status stages
    |     status, equipment, supplies, relationships, special events
    |
    +-- goal lifecycle
    |     create -> prioritize -> select primary/secondary -> replace/achieve
    |
    +-- planner
    |     sense state -> search action graph -> weighted random path
    |
    +-- action lifecycle
          create -> choose target -> travel -> execute phases -> persist effects
```

Important reconstructed components:

- [ActionPlanner_4.cs](reconstructed/GameData.ActionPlanning/ActionPlanner_4.cs): graph construction, planning, reachability, and plan reassessment.
- [WeightBasedPathfinder_3.cs](reconstructed/GameData.ActionPlanning/WeightBasedPathfinder_3.cs): recursive weighted search.
- [CharacterActionPlanner.cs](reconstructed/MonthlyAI/CharacterActionPlanner.cs): loads goal/action config, action implementations, and sensors.
- [CharacterPlanningAgent.cs](reconstructed/MonthlyAI/CharacterPlanningAgent.cs): target selection, prerequisite checks, state calculation, and planning context.
- [ActionPlanningData.cs](reconstructed/MonthlyAI/ActionPlanningData.cs): saved goals, current actions, primary/secondary goals, interruption, achievement, and replacement.
- [Character.cs](reconstructed/MonthlyPipeline/Character.cs): character-level monthly orchestration.
- [CharacterDomain.cs](reconstructed/MonthlyPipeline/CharacterDomain.cs): relationship storage, favorability, attack handling, cooldowns, and other domain mutations.
- [WorldDomain.cs](reconstructed/MonthlyPipeline/WorldDomain.cs): top-level monthly execution boundaries.

## Planner behavior

The planner works with configured goal and action nodes:

1. Sensors convert character/domain data into planning states.
2. A goal supplies desired state conditions.
3. Candidate actions expose preconditions and effects.
4. The pathfinder recursively searches backward/through the action graph.
5. Candidates with non-positive weight are excluded.
6. Remaining candidates are selected from a weighted random table.
7. State memory is copied, action effects are applied, and search continues.
8. A plan succeeds when all required goal states are satisfied.
9. Existing plans are reassessed when actions, targets, or state become invalid.

Goal priority is reconstructed as:

```csharp
priority = template.BasePriority
         + goal.PriorityDelta
         + template.MoralityPriority[character.GetBehaviorType()];
```

Action weight includes the configured personality dimension and behavior-type weight. See `PlanningActionNode.GetWeight` in [PlanningActionNode.cs](reconstructed/MonthlyAI/PlanningActionNode.cs).

The exact configuration schema is recorded in [planning-types.json](config/planning-types.json). The installed reference-name mappings identify actions such as “attack character,” “attack evil person,” and “attack good person,” but the populated runtime configuration rows have not yet been dumped.

## Relationship evolution

Favorability is directional. Character A's favorability toward B can differ from B's favorability toward A. Non-Taiwu favorability is clamped to `[-30000, 30000]`; Taiwu-related favorability has additional maximum rules.

Known negative changes include:

| Event | Base change |
|---|---:|
| Failed request | `-3000` |
| Failed medicine request | `-6000` |
| Broken friendship | `-8000` |
| Breakup | `-12000` |
| Severing adopted/sworn relation | `-16000` |
| Divorce | `-20000` |
| Sexual assault | `-30000` |
| Kidnapping | `-3000` |

World settings can scale favorability changes by category. The final value therefore is not always the raw base change.

During monthly relationship processing:

1. The NPC considers characters in the relevant local character set.
2. Children and some invalid/special characters are excluded.
3. `CanStartRelation_Enemy` checks that the enemy bit is absent.
4. Favorability is converted into a favorability category.
5. The category must be at or below a behavior-specific threshold from `AiRelations[0]`.
6. A personality-based start-relation roll is performed.
7. A second configured probability includes behavior compatibility, fame compatibility, sect relations, family relations, traits, and special multipliers.
8. A successful result adds enemy relation bit `32768` (`0x8000`).
9. Depending on another behavior-based roll, enmity may be mutual or directional.

Relevant methods:

- `AiHelper.Relation.CanStartRelation_Enemy` in [AiHelper.cs](reconstructed/CharacterAi/AiHelper.cs)
- `AiHelper.Relation.CheckChangeRelationTypeChance` in [AiHelper.cs](reconstructed/CharacterAi/AiHelper.cs)
- `AiHelper.Relation.GetStartOrEndRelationChance` in [AiHelper.cs](reconstructed/CharacterAi/AiHelper.cs)
- `Character.PeriAdvanceMonth_RelationsUpdate` in [Character.cs](reconstructed/MonthlyPipeline/Character.cs)
- `Character.ApplyAddRelation_Enemy` in [Character.cs](reconstructed/MonthlyPipeline/Character.cs)
- favorability mutation methods in [CharacterDomain.cs](reconstructed/MonthlyPipeline/CharacterDomain.cs)

## How NPCs attack one another

An attack is not decided inside `AttackAction`. `AttackAction` is a thin execution adapter that calls `CharacterDomain.HandleAttackAction`.

Non-infection attack routes confirmed in the extracted code include:

- configured planner actions for attacking a character, an evil person, or a good person
- revenge through [TakeRevengeAction.cs](reconstructed/Actions/TakeRevengeAction.cs)
- legendary-book competition through [ContestForLegendaryBookAction.cs](reconstructed/Actions/ContestForLegendaryBookAction.cs)
- scripted hunting of Taiwu through [HuntTaiwuAction.cs](reconstructed/Actions/HuntTaiwuAction.cs)
- some sect, identity, duel, protection, rescue, and special-event paths

There are also infection and mind/status-driven attacks. These are separate from ordinary relationship/planner logic and must not be mistaken for normal hostility.

### Revenge execution

For an active revenge action:

1. The target must still be alive.
2. A kidnapped target is not attacked.
3. The NPC chooses attack, poison, or secret harm.
4. Choice order depends on behavior type:

| Behavior | Attempt order |
|---|---|
| Upright (`刚正`) | attack, secret harm, poison |
| Kind (`仁善`) | attack, secret harm, poison |
| Neutral (`中庸`) | secret harm, poison, attack |
| Rebellious (`叛逆`) | poison, attack, secret harm |
| Egoistic (`唯我`) | poison, attack, secret harm |

5. Direct attack is excluded when `NeedToAvoidCombat(CombatType.Die)` is true.
6. Poison and secret harm require enough main attribute `4` to pay `HarmfulActionCost`.
7. Each candidate gets an independent probability roll. The base values reconstructed from current code are attack `63`, poison `60`, and secret harm `61`, plus runtime AI-action adjustment.
8. The first successful candidate is selected. All candidates can fail.

See `CharacterDomain.SelectHarmfulActionType` and `CharacterDomain.HandleAttackAction` in [CharacterDomain.cs](reconstructed/MonthlyPipeline/CharacterDomain.cs).

### Important unknown

The exact runtime rows connecting enemy/revenge goals to planner actions, prerequisites, target conditions, and weights have not been dumped. The next research probe should export:

- `AiRelations.Instance`
- `PlanningGoal.Instance`
- `PlanningAction.Instance`
- `PlanningState.Instance`

This is required to complete the exact chain:

```text
favorability/event
-> enemy relationship
-> hostile goal creation
-> goal priority
-> attack action eligibility
-> target selection
-> execution
```

## Backend mod feasibility

The installed mod loader recognizes both `FrontendPlugins` and `BackendPlugins` in `Config.lua`. This was confirmed from `ModManager.ReadModInfoFromTable` in the installed frontend `Assembly-CSharp.dll`.

The current history/story probe in the original repository is a frontend `.NET Framework 4.7.1` plugin. A monthly-AI mod should instead be a separate backend plugin/project targeting a runtime compatible with the game's .NET 8 backend assemblies.

Example standalone mod configuration shape:

```lua
return {
    Title = "Taiwu NPC AI Mod",
    Author = "your-author-id",
    Version = "0.1.0",
    Source = 0,
    GameVersion = "1.0.7.0",
    BackendPlugins = {
        [1] = "TaiwuNpcAiMod.Backend.dll",
    },
    ChangeConfig = false,
    HasArchive = false,
    NeedRestartWhenSettingChanged = true,
    DefaultSettings = { },
}
```

The example does not define the mod's policy. Policy, scoring, thresholds, and user-facing behavior remain decisions for the mod owner.

## Recommended interception strategy

Start with observation, then change one narrow decision layer.

### Phase 1: observation-only backend plugin

Log:

```text
date
NPC and state
current primary/secondary goals
candidate actions and weights
selected plan
candidate targets and exclusions
selected target
action execution/result
goal achievement/replacement reason
```

Preserve the game's random-source consumption order. Adding extra random calls changes simulation outcomes.

### Phase 2: one configurable policy change

Candidate narrow hooks:

| Hook | Appropriate use |
|---|---|
| `CharacterGoalData.GetPriority` | Change relative importance of existing goals. |
| `PlanningActionNode.GetWeight` | Change preference among already eligible actions. |
| `CharacterPlanningAgent.SelectActionTarget` | Change target choice without replacing action execution. |
| `AiHelper.Relation.CanStartRelation_Enemy` | Change when hostility becomes eligible. |
| `Character.PeriAdvanceMonth_RelationsUpdate` | Change relationship evolution. |
| `CharacterDomain.SelectHarmfulActionType` | Change attack/poison/secret-harm choice. |
| `ActionPlanner.Plan` / `ReassessPlan` | Deep planner replacement; highest compatibility risk. |

Avoid initially replacing `CharacterDomain.HandleAttackAction`. It executes a decision already made and contains combat simulation, group handling, Taiwu events, requests for protection, cooldowns, life records, and domain-state mutations.

More hook notes:

- [planner-hooks.md](extension-seams/planner-hooks.md)
- [goal-hooks.md](extension-seams/goal-hooks.md)
- [action-hooks.md](extension-seams/action-hooks.md)
- [target-selection-hooks.md](extension-seams/target-selection-hooks.md)
- [monthly-pipeline-hooks.md](extension-seams/monthly-pipeline-hooks.md)

## Correctness and compatibility risks

- Monthly simulation records parallel modifications that must be applied exactly once.
- `ActionPlanningData` is serialized into the save and contains goals, plans, current actions, and interrupted actions.
- Broad prefixes that skip original methods can omit life records, domain events, cooldowns, target cleanup, or save mutations.
- Reordering random calls changes later monthly outcomes.
- Metadata tokens and method signatures can change after game updates.
- Harmony patches should disable themselves when expected types/signatures are absent rather than guess replacement targets.
- Backend exceptions can threaten the monthly simulation or save. Observation and policy code must fail closed and preserve original behavior.

Use [baseline-scenarios.md](behavior-tests/baseline-scenarios.md) before changing behavior.

## Recommended standalone repository

```text
taiwu-ai-mod/
├── mod/
│   ├── Config.lua
│   └── Settings.lua
├── src/
│   └── TaiwuNpcAiMod.Backend/
├── tests/
└── research/
    └── world-npc-ai/       # this copied directory
```

Keep production mod code outside `research/`. The production project may reference installed game assemblies at build time, but it should not copy game assemblies into its artifact.

The current machine has the .NET 8 runtime but previously reported no installed .NET SDK. A normal backend project will need a compatible .NET SDK/build setup before implementation.

## What should be copied or committed

For a private research repository, the complete directory can be copied as requested.

For a public repository, consider committing only:

- this document and the research README
- `tools/`
- `extension-seams/`
- `behavior-tests/`
- configuration/action indexes created by the project when appropriate

Keep `reconstructed/` and raw evidence local or private. They contain mechanically reconstructed proprietary game code. The extractor can regenerate them from a user's own installed copy.

## Immediate next task

Before designing a new AI policy, implement an observation-only backend probe that dumps the four runtime configuration collections and records one NPC's monthly decision trace. That probe will close the remaining configuration gap without silently inventing attack, hostility, or relationship rules.

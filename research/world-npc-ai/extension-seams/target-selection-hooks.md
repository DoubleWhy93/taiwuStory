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

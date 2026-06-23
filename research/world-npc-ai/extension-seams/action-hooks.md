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

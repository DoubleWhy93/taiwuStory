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

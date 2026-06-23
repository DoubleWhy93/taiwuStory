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

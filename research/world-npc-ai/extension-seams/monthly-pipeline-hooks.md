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

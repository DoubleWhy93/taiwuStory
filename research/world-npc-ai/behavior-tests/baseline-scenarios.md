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

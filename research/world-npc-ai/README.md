# Scroll of Taiwu World/NPC Monthly AI Extraction

This directory is a read-only, evidence-backed reconstruction of the installed game's world/NPC monthly AI. It is research material for a future behavior-changing mod; it is not compiled into the current history probe.

For the self-contained research and standalone-mod handoff, start with [KNOWLEDGE_TRANSFER.md](KNOWLEDGE_TRANSFER.md).

## Reading order

1. `reconstructed/GameData.ActionPlanning` 鈥?generic planner, state memory, and weighted pathfinding.
2. `reconstructed/MonthlyAI` 鈥?game-specific goals, actions, sensors, and planning agent.
3. `reconstructed/MonthlyPipeline` 鈥?monthly orchestration embedded in character/world domains.
4. `reconstructed/Actions` 鈥?concrete action implementations.
5. `config/planning-types.json` 鈥?configuration schema recovered from metadata.
6. `extension-seams` 鈥?candidate backend interception points.

## Evidence rules

- C# is reconstructed by ICSharpCode.Decompiler from exact managed IL.
- `evidence/assembly-manifest.json` identifies and hashes every source assembly.
- `evidence/method-index.json` maps methods to metadata tokens and RVAs.
- Reconstructed formatting and local variable names are not original source artifacts.
- No game assembly or configuration is modified.
- New AI policy, scoring, ranking, and player-facing behavior remain intentionally undecided.

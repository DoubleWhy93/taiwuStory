# Character History Loading Probe Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a frontend Taiwu mod that loads all history or the last N game years for the character on the native history page only after an explicit button click, then writes localized records to JSONL.

**Architecture:** Pure range, aggregation, and JSON formatting logic is isolated from game APIs and tested with a dependency-free console test runner. A `TaiwuRemakePlugin` entrypoint installs Harmony patches that attach one Unity UI controller to `ViewCharacterMenuLifeRecords`; the controller presents the explicit range popup and delegates asynchronous year retrieval to a coordinator backed by `LifeRecordsController`. The coordinator observes `NotifyYearDataReady`, aggregates only the active request, and emits one JSONL batch.

**Tech Stack:** C# 7.3, .NET Framework 4.7.1, MSBuild 2022, TaiwuModdingLib, Harmony 2, Unity UI/TextMeshPro, PowerShell build script.

---

## File Structure

- `src/TaiwuStory.HistoryProbe/TaiwuStory.HistoryProbe.csproj`: legacy MSBuild project referencing the installed game assemblies through `TaiwuGameDir`.
- `src/TaiwuStory.HistoryProbe/HistoryRange.cs`: validates the all-history/last-N-years choice and returns inclusive game-month bounds.
- `src/TaiwuStory.HistoryProbe/HistoryRecord.cs`: stable extracted-record model independent of game types.
- `src/TaiwuStory.HistoryProbe/JsonLineFormatter.cs`: deterministic JSONL escaping and metadata/record/summary formatting.
- `src/TaiwuStory.HistoryProbe/HistoryLoadCoordinator.cs`: explicit request lifecycle, year aggregation, stale-result rejection, output, and completion status.
- `src/TaiwuStory.HistoryProbe/HistoryProbePanel.cs`: button, modal, validation, busy state, and completion message on the native history page.
- `src/TaiwuStory.HistoryProbe/HistoryProbePlugin.cs`: mod entrypoint and Harmony patch registration.
- `src/TaiwuStory.HistoryProbe/HistoryPagePatches.cs`: attaches/detaches the panel, tracks current character, and forwards native year-ready callbacks.
- `tests/TaiwuStory.HistoryProbe.Tests/TaiwuStory.HistoryProbe.Tests.csproj`: dependency-free console test executable.
- `tests/TaiwuStory.HistoryProbe.Tests/Program.cs`: assertion runner for range and JSONL behavior.
- `mod/Config.lua`: local-mod manifest naming the frontend DLL.
- `mod/Settings.lua`: empty settings table for the probe.
- `build.ps1`: builds tests and plugin, runs tests, and assembles `artifacts/TaiwuStory.HistoryProbe`.

### Task 1: Build and test scaffolding

**Files:** Create both project files, `tests/.../Program.cs`, `mod/Config.lua`, `mod/Settings.lua`, and `build.ps1`.

- [ ] Write a test runner that fails compilation because `HistoryRange` and `JsonLineFormatter` do not exist.
- [ ] Run `powershell -ExecutionPolicy Bypass -File .\build.ps1 -TestsOnly` and verify compilation fails on those missing types.
- [ ] Add the legacy .NET Framework 4.7.1 projects and source links so pure source files compile into both the plugin and test executable.
- [ ] Keep `TaiwuGameDir` overrideable and default it to `C:\Program Files (x86)\Steam\steamapps\common\The Scroll Of Taiwu`.

### Task 2: Range calculation

**Files:** Create `src/TaiwuStory.HistoryProbe/HistoryRange.cs`; update `tests/.../Program.cs`.

- [ ] Test all-history bounds, one-year lookback, clamping at history start, and rejection of zero/negative years.
- [ ] Run the test executable and verify the new cases fail.
- [ ] Implement `HistoryRange.All(startDate, currentDate)` and `HistoryRange.LastYears(startDate, currentDate, years)` using 12 game months per year and inclusive bounds.
- [ ] Run the tests and verify every range case passes.

### Task 3: JSONL formatting

**Files:** Create `HistoryRecord.cs` and `JsonLineFormatter.cs`; update `tests/.../Program.cs`.

- [ ] Test quotes, backslashes, CR/LF, Unicode text, optional secondary text, metadata rows, and summary rows.
- [ ] Run the tests and verify formatter cases fail.
- [ ] Implement manual deterministic JSON escaping without external packages, returning exactly one physical line per object.
- [ ] Run the tests and verify all formatter cases pass.

### Task 4: Explicit retrieval coordinator

**Files:** Create `HistoryLoadCoordinator.cs`; extend `tests/.../Program.cs` with fake request and output adapters.

- [ ] Test that construction and character-page activation issue no requests.
- [ ] Test that `StartLoad` requests only selected years, rejects a duplicate active load, ignores another character's callbacks, orders records chronologically, and produces partial-failure metadata when not all years complete.
- [ ] Run the tests and verify coordinator cases fail.
- [ ] Implement the coordinator behind small `IHistoryYearRequester` and `IHistoryProbeOutput` interfaces.
- [ ] Run the tests and verify all coordinator cases pass.

### Task 5: Taiwu integration and UI

**Files:** Create `HistoryProbePlugin.cs`, `HistoryPagePatches.cs`, and `HistoryProbePanel.cs`.

- [ ] Implement a `TaiwuRemakePlugin` entrypoint that installs one Harmony instance and removes its own patches on disposal.
- [ ] Patch `ViewCharacterMenuLifeRecords.OnInit` and `OnDisable` to attach and hide one panel; patch `UI_CharacterMenuSubPageBase.SetCharId` to update the selected character without loading.
- [ ] Patch `LifeRecordsController.NotifyYearDataReady` only to forward callbacks belonging to an explicitly active coordinator request.
- [ ] Build a small Unity UI button labeled `Load History` and a modal containing `All history`, `Last N years`, numeric input, `Load`, and `Cancel`.
- [ ] Keep `All history` selected initially; validate input before calling the coordinator; disable duplicate loads; display completion or concrete failure text.
- [ ] Use the native controller's year retrieval/rendering path and convert `LifeRecordMonthData.RecordList` entries into `HistoryRecord` values.
- [ ] Write batches as UTF-8 to `Logs/TaiwuStory_HistoryProbe.jsonl`, catching I/O failures and logging them with `UnityEngine.Debug.LogError`.

### Task 6: Packaging and verification

**Files:** Update `build.ps1` and `README.md`.

- [ ] Build the plugin against the installed assemblies and fix only concrete compiler errors caused by the current build's signatures.
- [ ] Run all console tests and require a zero exit code.
- [ ] Assemble `Config.lua`, `Settings.lua`, and `Plugins/TaiwuStory.HistoryProbe.dll` under `artifacts/TaiwuStory.HistoryProbe`.
- [ ] Document installation, enablement, manual all-history and last-N-years tests, output path, and uninstall steps.
- [ ] Inspect the artifact and confirm it contains no game DLLs, API keys, save data, or generated history output.
- [ ] Install into the game's local mod-development directory only after filesystem approval, then perform the manual in-game verification from the design spec.

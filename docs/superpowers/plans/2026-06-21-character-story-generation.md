# Character Story Generation Implementation Plan

**Goal:** Replace the history export probe UI with an in-game, current-character story flow backed by an ID-based context loader, OpenRouter, archive-scoped persistence, and a large modal reader.

**Architecture:** Keep game retrieval, prompt/network work, persistence, settings, concurrency, and IMGUI presentation separate. The first history reader consumes the fully loaded native history snapshot for the requested current character; the public context boundary remains `LoadCharacterContext(characterId, yearsBack)` so a later arbitrary-character/ReAct adapter can replace only that reader.

**Tech stack:** C# 7.3 / .NET Framework 4.7.1, TaiwuModdingLib, Harmony, Unity IMGUI, Taiwu async domain methods, Newtonsoft.Json, System.Net.Http, PowerShell/MSBuild.

---

### Task 1: Add the high-risk game-independent contracts and tests

**Files:**
- Create: `src/TaiwuStory.HistoryProbe/CharacterContext.cs`
- Create: `src/TaiwuStory.HistoryProbe/HistoryTextCleaner.cs`
- Create: `src/TaiwuStory.HistoryProbe/StoryPersistence.cs`
- Create: `src/TaiwuStory.HistoryProbe/OpenRouterRequestBuilder.cs`
- Create: `src/TaiwuStory.HistoryProbe/StoryGenerationGate.cs`
- Modify: `tests/TaiwuStory.HistoryProbe.Tests/Program.cs`
- Modify: `tests/TaiwuStory.HistoryProbe.Tests/TaiwuStory.HistoryProbe.Tests.csproj`

Add failing console tests for only the approved boundaries: archive/character path isolation, tag removal plus linked-ID extraction, atomic replacement plus preservation after failed writes, one global generation reservation, and arbitrary model passthrough with `max_tokens = 8000`. Implement small dependency-free types until those tests pass.

### Task 2: Add local settings and safe installation behavior

**Files:**
- Create: `src/TaiwuStory.HistoryProbe/ModSettingsStore.cs`
- Modify: `mod/Settings.lua`
- Modify: `mod/Config.lua`
- Modify: `build.ps1`

Read and write the two exact Lua string keys `OpenRouterApiKey` and `OpenRouterModelId`, using Lua quoted-string escaping. Derive the mod root from the plugin assembly path. Keep the key out of logs and exceptions. During `-Install`, preserve an existing installed `Settings.lua` while still packaging the empty/default artifact.

### Task 3: Implement current-character context loading

**Files:**
- Create: `src/TaiwuStory.HistoryProbe/TaiwuCharacterContextLoader.cs`
- Modify: `src/TaiwuStory.HistoryProbe/HistoryPagePatches.cs`

Use the visible history page as `IAsyncMethodRequestHandler`. Load `CharacterDisplayData` by ID, then `RelatedCharactersForRelations`, then display data for the union of direct relationship IDs. Map the already specified relationship groups and retain the native relation bit field. Read the requested history from the completed native `LifeRecord.Data`, reject mismatched IDs or a still-processing snapshot, apply the selected date range, clean markup, and preserve linked IDs. Fail the whole operation with a section-specific error if basic info, relationships, or history fails.

For the initial UI, arbitrary IDs are supported by the basic/relationship domain calls, while history requires that the requested ID is the character currently loaded on the history page. A future domain-history adapter is the only deferred part; it does not change the context contract.

### Task 4: Implement prompt construction and OpenRouter transport

**Files:**
- Create: `src/TaiwuStory.HistoryProbe/StoryPromptBuilder.cs`
- Create: `src/TaiwuStory.HistoryProbe/OpenRouterClient.cs`

Serialize the complete structured context without truncation. Add the approved grounded-story and current-language instructions. POST one chat-completions request to OpenRouter with the model value passed through exactly and `max_tokens` fixed at 8000. Parse the first nonempty assistant message. Surface provider errors without ever including the authorization header or API key.

### Task 5: Implement background generation and archive-scoped saving

**Files:**
- Create: `src/TaiwuStory.HistoryProbe/StoryGenerationManager.cs`
- Modify: `src/TaiwuStory.HistoryProbe/HistoryProbePlugin.cs`

Reserve one global generation slot, capture archive/character/range/model at start, load context, call OpenRouter, and atomically replace `Stories/<archive>/<character>.json` only on success. Keep completion state independent from modal visibility. Release the slot in `finally`; failures leave the previous file untouched.

### Task 6: Replace the probe controls with the story modal

**Files:**
- Replace: `src/TaiwuStory.HistoryProbe/HistoryProbePanel.cs`
- Modify: `src/TaiwuStory.HistoryProbe/HistoryPagePatches.cs`

Render a small `Story` button only on the active native history page. If saved content exists, open it directly. Otherwise show the range dialog with all history as default. Add a large scrollable modal with metadata, Close, Regenerate, and OpenRouter Settings. Mask the API key field. Poll manager state so a completed background request appears when the same story modal is open; report a conflicting active character for second generation attempts.

### Task 7: Package, document, and verify

**Files:**
- Modify: `src/TaiwuStory.HistoryProbe/TaiwuStory.HistoryProbe.csproj`
- Modify: `docs/INSTALL.md`
- Modify: `README.md`

Add required references and compile items, update the mod version and exact usage/settings/storage instructions, run the Release build and console tests, inspect the packaged artifact, and install it only after the game process is closed. Static verification can confirm signatures and package content; OpenRouter and in-game UI/data behavior remain explicitly manual checks.

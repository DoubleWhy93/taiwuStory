# Build, Install, Configure, and Test Taiwu Story

## Compatibility and prerequisites

The mod currently compiles against Steam build `23835427` at:

```text
C:\Program Files (x86)\Steam\steamapps\common\The Scroll Of Taiwu
```

Required locally:

- Windows PowerShell
- Visual Studio 2022 Build Tools MSBuild
- .NET Framework 4.7.1 targeting pack
- the installed game

The build downloads nothing and does not package game DLLs. Back up the save used for the first runtime test.

## Build and automated checks

Close the game, open PowerShell, and run:

```powershell
Set-Location D:\repos\taiwuStory
.\build.ps1 -Configuration Release
```

The script compiles and directly runs a small console test executable, compiles the frontend plugin against the installed game assemblies, and packages:

```text
D:\repos\taiwuStory\artifacts\TaiwuStory.HistoryProbe\
|-- Config.lua
|-- Settings.lua
`-- Plugins\TaiwuStory.HistoryProbe.dll
```

The automated tests cover only the selected high-risk game-independent boundaries:

- archive/character story-path isolation
- history tag removal and linked-character ID extraction
- atomic replacement and preservation after failure
- the single-generation lock
- arbitrary model passthrough and the 8,000-token output limit

They do not launch the game or call OpenRouter. Run only these tests with:

```powershell
.\build.ps1 -Configuration Release -TestsOnly
```

For another game location:

```powershell
.\build.ps1 -Configuration Release -TaiwuGameDir 'D:\Games\The Scroll Of Taiwu'
```

## Install or update automatically

The game must be closed. Run:

```powershell
.\build.ps1 -Configuration Release -Install
```

The destination is:

```text
<game-root>\Mod\TaiwuStory.HistoryProbe
```

Writing below `Program Files (x86)` may require an elevated PowerShell. On update, the script preserves the installed `Settings.lua` byte-for-byte so it does not erase the key or model.

## Install manually

With the game closed, copy the contents of:

```text
D:\repos\taiwuStory\artifacts\TaiwuStory.HistoryProbe
```

into:

```text
<game-root>\Mod\TaiwuStory.HistoryProbe
```

The final files must be exactly:

```text
<game-root>\Mod\TaiwuStory.HistoryProbe\Config.lua
<game-root>\Mod\TaiwuStory.HistoryProbe\Settings.lua
<game-root>\Mod\TaiwuStory.HistoryProbe\Plugins\TaiwuStory.HistoryProbe.dll
```

Do not add a second nested `TaiwuStory.HistoryProbe` directory. When updating manually, retain your existing installed `Settings.lua` instead of copying the empty artifact default over it.

Steam Workshop mods are stored separately under `steamapps\workshop\content\838350`; their absence from the local `Mod` directory is normal.

## Enable the mod

1. Start the game.
2. Open the mod-management screen.
3. Find the local/external mod named `Taiwu Story` and enable it.
4. Apply the selection and restart if requested.
5. Load the backed-up test save.

The Unity log initialization marker is:

```text
[TaiwuStory] Initialized.
```

On this machine, Unity logs are normally below `%USERPROFILE%\AppData\LocalLow\Conchship`.

## Configure OpenRouter in game

1. Open any character menu and select the native history page.
2. Wait until the native history list has finished loading.
3. Press `OpenRouter Settings` near the upper-right.
4. Enter a restricted OpenRouter API key.
5. Enter the complete OpenRouter model ID, for example a model under the `deepseek/` provider namespace.
6. Press `Save`.

The key is masked in the UI but stored as plaintext in:

```text
<game-root>\Mod\TaiwuStory.HistoryProbe\Settings.lua
```

The mod never intentionally writes the key to logs, story files, prompts saved on disk, or game saves. Treat the local file as sensitive. Model availability and exact identifiers can change; copy the desired identifier from OpenRouter rather than assuming an example remains current.

## Generate and view a story

1. Open the target character's native history page.
2. Wait for the native list to finish loading.
3. Press `Story`.
4. With no saved story, choose `All history` or `Last N years`, then press `Generate`.
5. Wait while the context is loaded and OpenRouter generates the story.
6. The large modal shows the story, model, local generation time, and selected range.

The selected interval ends at the current game date. `Last N years` is clamped to the character's earliest record. The request includes the entire selected context and sets only the output maximum to 8,000 tokens. A model context-limit failure is shown instead of silently truncating history.

Closing the modal does not cancel generation. Only one story can generate at a time; another attempt identifies the active character. Pressing `Story` later opens the saved result without a network call. `Regenerate` chooses a new range and replaces the old file only after a complete successful response.

## Local story files

The latest successful story is stored below the installed mod:

```text
<game-root>\Mod\TaiwuStory.HistoryProbe\Stories\<archive-slot>\<character-id>.json
```

Archive slots are captured from the game's frontend world-load call and are `0` through `14`. This prevents equal character IDs in different saves from sharing a story. Network, provider, context, parsing, or write failures leave the previous JSON file intact.

## Required manual verification

Compilation proves compatibility with the installed signatures, not runtime correctness. Using a backed-up save, verify:

1. `Taiwu Story` appears and enables without a Harmony error.
2. `Story` and `OpenRouter Settings` appear only on the active history page.
3. All-history generation includes sampled early, middle, and recent native events.
4. A recent-year generation excludes older events.
5. Names, basic profile, and sampled direct relationships match the game.
6. The story language matches the localized game text.
7. Closing the page during generation still produces the originating archive/character JSON.
8. A second generation attempt is rejected while one is active.
9. An invalid model reports the provider error and preserves the previous story.
10. Two archive slots with the same character ID use separate files.

The OpenRouter endpoint could not be reached from the development sandbox, so a real request is specifically part of this manual verification.

## Troubleshooting

### Mod not listed

Confirm `Config.lua` is directly inside `<game-root>\Mod\TaiwuStory.HistoryProbe`, the game was restarted, and this is the Steam library actually used to launch the game.

### Buttons missing

Confirm the mod is enabled, `[TaiwuStory] Initialized.` exists, the native history subpage is open, and the log contains no patch failure for `ViewCharacterMenuLifeRecords.OnInit`.

### History still loading

Wait for native entries and the loading indicator to finish, then retry. The mod refuses partial native history snapshots.

### Current archive slot not observed

Restart the game with the mod enabled, then load the save again. The frontend patch records the slot during `EnterNewWorld` or `LoadWorld`.

### OpenRouter request fails

Check the model ID, key restrictions/balance, internet access, and provider message shown by the mod. Context-limit errors require choosing a model with a larger input context or selecting fewer years; the mod does not truncate automatically.

### Remove the mod

Close the game and remove only:

```text
<game-root>\Mod\TaiwuStory.HistoryProbe
```

This also removes local settings and generated story JSON files. The mod does not intentionally write story data into game saves.

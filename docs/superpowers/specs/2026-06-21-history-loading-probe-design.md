# Character History Loading Probe Design

## Purpose

Prove that a frontend mod can explicitly capture a viewed character's native, in-memory history from the current game build. This probe validates history access and rendering before any OpenRouter, prompt, or story-display work begins.

## Scope

The probe adds one small `Load History` button to the existing character-history page. Opening the page does not trigger additional history requests.

Pressing the button opens a popup with two modes:

- `All history`, selected by default.
- `Last N years`, with a positive whole-number input. The interval ends at the current in-game date.

The popup has `Load` and `Cancel` actions. Only `Load` starts retrieval.

The probe does not call an LLM, store an API key, generate prose, or add the final story page.

## Installed-Game Integration

The mod is a frontend C# plugin using the game's bundled `TaiwuModdingLib` and Harmony libraries. It targets the locally installed game build `23835427`.

The relevant installed-game interfaces are:

- `ViewCharacterMenuLifeRecords.lifeRecord` for the history component owned by the visible page.
- `Record<RenderedRecordData>.Data` for the completed `TransferableRecordDataBase` snapshot.
- `LifeRecord.RenderData(...)` for converting every record into the same localized text used by the game, independent of the page's current display filter.

The implementation must use the game's domain interface rather than reading save files or scraping rendered UI labels.

## Components

### Plugin entry point

Initializes and disposes Harmony patches and owns the probe's lifetime. Disposal removes only this plugin's patches.

### History-page trigger

Adds the `Load History` button when the character-history page is constructed. It reads the character already selected by the native page. Merely opening or switching the character does not load additional years.

### Range popup

Collects either the full-history choice or a positive number of years. Invalid, empty, zero, and negative values block submission and show a validation message.

For `All history`, the start is the character's recorded birth/history start date. For `Last N years`, the start is the later of the history start date and the date N game years before the current game date. The end is always the current game date.

### Retrieval coordinator

Starts only after the player presses `Load`. It reads the native page's completed snapshot, groups records into the selected year interval, prevents a second concurrent export, and combines records in chronological order.

The coordinator keeps the retrieved data in memory only for this probe.

### Probe output

Writes UTF-8 JSON Lines to `The Scroll Of Taiwu/Logs/TaiwuStory_HistoryProbe.jsonl`. Each row contains:

- character ID
- selected character name when available
- game date
- game year
- record type
- primary rendered text
- secondary rendered text when present

Each load begins with a metadata row containing the selected range and ends with a summary row containing years requested, years completed, and records loaded. This makes partial loads distinguishable from successful empty results.

## Data Flow

1. The player opens a character's native history page. No probe request occurs.
2. The player presses `Load History`.
3. The popup defaults to `All history`; the player may instead enter `Last N years`.
4. Pressing `Load` resolves the selected character ID, history start date, and current game date.
5. The coordinator reads the completed snapshot already owned by the visible native history page.
6. Records are converted through the game's existing localization/rendering pipeline.
7. Records are sorted chronologically and written to the probe JSONL file.
8. The game displays `Loaded X records across Y years` or a concrete error message.

## Error Handling

- If no valid character is selected, do not issue a request.
- If the year count is invalid, keep the popup open and explain the accepted input.
- If a load is already running, keep the button disabled until it completes or fails.
- If the player closes or changes the character page during retrieval, discard UI updates for the stale page while allowing safe cleanup.
- If one or more requested responses fail, report a partial failure and record completed versus requested years in the summary row.
- If history is valid but empty, report zero records as success rather than treating it as an error.
- File-output failure must not crash or block the game; report the path and exception through the game log.

## Verification

Manual verification uses a save containing a character with visible history:

1. Enable the probe mod and load the save.
2. Open the character's history page and confirm no probe output is produced automatically.
3. Press `Load History`, retain `All history`, and press `Load`.
4. Confirm the completion message and JSONL summary agree on record and year counts.
5. Compare several JSONL records from early, middle, and recent years with the native history display.
6. Repeat with `Last N years` and confirm no output record predates the calculated boundary.
7. Enter invalid values and confirm no retrieval occurs.
8. Start a load and verify duplicate triggering is prevented.

The probe is successful when explicit full-history and bounded-history loads return correctly dated, localized records without automatic requests or game instability.

## Deferred Work

The following belong to later designs after this probe succeeds:

- selection and expansion of related-character context
- OpenRouter model and API-key configuration
- prompt structure and story-generation policy
- token limits, truncation, retries, and request cancellation
- generated-story storage and display UI
- Steam Workshop publication behavior

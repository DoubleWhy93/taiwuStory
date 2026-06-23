# Character Story Generation Design

## Purpose

Extend the Taiwu Story mod from a history-export probe into an in-game character story generator. The feature loads a structured character context by archive ID, character ID, and optional history window; sends that context to any user-selected OpenRouter model; saves the latest successful story; and displays it in a modal over the character menu.

The first UI integration operates on the character currently shown in the native history page. The context-loading API remains ID-based so a later ReAct agent can request other characters without redesigning the data layer.

## Scope

This feature includes:

- ID-based basic-information loading
- all direct relationships for the selected character
- all history or the last N game years
- internal information even when hidden from the player
- formatting cleanup and linked-character ID preservation
- one grounded-story OpenRouter request
- editable API key and arbitrary OpenRouter model ID
- an 8,000-token maximum output
- one latest saved story per archive and character
- an in-game modal for viewing and regenerating stories
- one active generation globally

This feature does not include:

- related characters' histories
- recursive relationship expansion
- silent history truncation
- automatic chunk summarization
- multiple concurrent generations
- a ReAct loop or tool-selection agent
- story archives or multiple versions per character

## Architecture

```text
Character history page
        |
        v
CharacterContextService.Load(characterId, yearsBack?)
|-- BasicInfoReader
|-- DirectRelationshipReader
|-- HistoryReader
`-- HistoryTextCleaner
        |
        v
CharacterContext
        |
        v
OpenRouterStoryGenerator
        |
        v
StoryRepository
Stories/<archive-id>/<character-id>.json
        |
        v
In-game Story modal
```

Each component has one responsibility. `CharacterContextService` contains no OpenRouter or UI logic. `OpenRouterStoryGenerator` receives a complete context and has no game-domain retrieval logic. `StoryRepository` handles persistence independently of generation. The modal coordinates user actions but delegates all data, network, and storage work.

## Character Context API

The reusable boundary is:

```text
LoadCharacterContext(characterId, yearsBack?) -> CharacterContext
```

`characterId` is the game's integer character ID. `yearsBack` is optional:

- omitted: include all recorded history
- positive integer: include records from N game years before the current game date through the current date

The first UI calls this function for the currently viewed character. Later code may call it for any valid ID. It is designed to become a ReAct tool without changing its return contract.

### CharacterContext

```text
CharacterContext
|-- ArchiveId
|-- CharacterId
|-- BasicInfo
|-- DirectRelationships[]
`-- History[]
```

### BasicInfo

The narrative profile includes all internally available values for:

- name
- age
- gender
- alive/dead state
- faction and rank
- location
- personality
- titles
- traits/features

Numerical combat statistics, aptitudes, equipment, inventory, and resources are excluded. The loader may use internal information that the game has not revealed to the player, so generated stories can contain spoilers.

### DirectRelationships

The loader includes every direct relationship available from the character domain, including:

- parents and children
- siblings
- spouses and lovers
- friends and enemies
- sworn siblings
- mentors and disciples

Each entry contains:

- related character ID
- related character display name
- relationship type
- relationship direction
- current or ended state when the game provides it

Only direct relationship metadata is loaded. Related characters' histories are excluded.

### History

Each history entry contains:

- game date
- game year
- record type
- localized rendered history text with visual markup removed
- referenced character IDs

The cleaner removes TextMeshPro and game display tags such as color and link markup from prose. A link such as `character_2077` is retained as structured character ID `2077` before the visual tag is removed.

The current-page implementation may reuse the complete native in-memory history snapshot once the history UI finishes loading. The general ID-based history reader may use the game's asynchronous life-record domain API for a character not currently displayed. Both paths produce the same `History` contract.

## Archive Identity

Character IDs may collide across saves. The backend exposes the slot through
`GameData.ArchiveData.Common.GetCurrArchiveId()`, but that backend assembly is not loaded in
the Unity frontend where this plugin runs. The frontend adapter therefore captures the same
archive ID argument when `GlobalOperations.EnterNewWorld` or `GlobalOperations.LoadWorld`
is invoked. The game supports archive slots `0` through `14`; the player does not enter this
value. If the mod did not observe a world-load call, story generation stops instead of guessing.

## OpenRouter Settings

The mod settings contain two editable string values:

- API key
- OpenRouter model ID

The model ID is passed through without a hard-coded provider restriction, allowing identifiers for DeepSeek, OpenAI, or other OpenRouter-hosted models.

The API key is masked when edited in the custom UI but stored as plaintext in the local mod's `Settings.lua`. The mod must never write the key to:

- Unity or game logs
- history JSONL
- character context diagnostics
- saved stories
- save files
- exception text shown to the player

Missing or blank API key/model values prevent requests and direct the player to the settings UI.

## Prompt Policy

The generator makes one OpenRouter request. It sends structured character context plus a grounded-story instruction.

The instruction requires the model to:

- write in the game's current language
- preserve known dates, events, identities, and relationships
- avoid contradicting supplied facts
- produce a coherent chronological story
- use dialogue, atmosphere, and inferred motivations when useful
- avoid presenting invented events as supplied facts

The request sets a maximum output of 8,000 tokens. It does not silently truncate the input. If the selected model rejects the complete context, the UI shows the provider's context-limit error.

## Story Persistence

Only the latest successful story is retained for each archive and character:

```text
Stories/<archive-id>/<character-id>.json
```

The saved object contains:

- archive ID
- character ID
- character name at generation time
- OpenRouter model ID
- generation timestamp
- selected history mode and date range
- generated story text

A successful regeneration writes a temporary file and atomically replaces the existing story. A context, network, provider, parsing, or file error leaves the previous story unchanged.

## In-Game UI

The native character-history page gains a `Story` button.

### No saved story

Pressing `Story` opens the history-window choice:

- `All history`, selected by default
- `Last N years`, requiring a positive whole number

The player then starts generation.

### Saved story exists

Pressing `Story` opens the saved story immediately. It does not regenerate automatically.

### Story modal

The story is shown in a large modal over the character menu. The native character menu remains visible behind it. The modal contains:

- character name
- scrollable story text
- selected model
- generation date
- selected history range
- Close button
- Regenerate button

`Regenerate` opens the history-window choice. The existing saved story remains available until the replacement succeeds.

### OpenRouter settings UI

The story flow provides access to OpenRouter settings. It contains:

- masked API-key field
- editable model-ID field
- Save and Cancel actions

Saving updates the local `Settings.lua` values used for subsequent generations.

## Background Generation and Concurrency

Closing the story modal does not cancel generation. The result is saved against the archive and character that originated the request, even if the player changes characters.

The first version permits one active generation globally. `StoryGenerationManager` tracks:

- active state
- originating archive ID
- originating character ID and name
- active task
- current phase or error

If another Generate action occurs while a task is active, the UI reports which character is being generated and does not start a second OpenRouter request. Saved stories for other characters remain viewable.

## Data Flow

1. The player opens a character's history page and presses `Story`.
2. The repository checks `archive ID + character ID` for a saved story.
3. If found, the modal displays it. No network request occurs.
4. If absent, or after `Regenerate`, the player selects all history or the last N years.
5. The global generation manager reserves the single active slot.
6. `CharacterContextService` loads basic information, every direct relationship, and the selected history.
7. Any failed context section stops the operation and identifies the failed section.
8. The cleaner removes visual markup and preserves referenced character IDs.
9. The prompt builder serializes the structured context and grounded-story instruction.
10. OpenRouter receives one request using the configured model and an 8,000-token output maximum.
11. A successful response is written atomically to the archive/character story path.
12. The global generation slot is released.
13. If the originating modal is open, it displays the story; otherwise the story appears when reopened.

## Error Handling

- Invalid character ID: stop before context loading.
- Native history still loading: ask the player to wait; do not use a partial snapshot.
- Basic information failure: stop and identify `basic information`.
- Relationship failure: stop and identify `relationships`.
- History failure: stop and identify `history`.
- Missing API key/model: send nothing and open settings guidance.
- Context too large: show the OpenRouter context error; do not truncate.
- HTTP, provider, or model failure: show safe status and response details without the API key.
- Empty model response: treat as failure.
- Story parse failure: treat as failure.
- File write failure: retain the previous story and report the target path.
- Concurrent generation attempt: show the active character and send nothing.
- Modal closed during generation: continue in the background.
- Archive or character changed during generation: store only under the originating identifiers.

## Verification

### Automated tests

Tests cover:

- archive and character storage isolation
- history tag removal
- linked character-ID extraction
- atomic successful replacement
- preservation of previous story after failure
- single global generation locking
- arbitrary model-ID passthrough and 8,000-token output configuration

Game-independent high-risk components use dependency-free console tests. Trivial data models and field mapping do not receive dedicated tests. Game adapters compile against the installed assemblies, receive static signature checks, and are verified manually in-game.

### Manual in-game verification

Using a backed-up save:

1. Configure a restricted OpenRouter key and a valid model ID.
2. Open a character with known history and relationships.
3. Generate using all history.
4. Confirm the modal language matches the game language.
5. Compare basic information, direct relationships, and sampled events with the game.
6. Confirm linked character IDs survive while visual tags do not appear in the prompt context.
7. Close the modal during a generation, then reopen it after completion.
8. Confirm the latest story opens without a new request.
9. Regenerate and confirm replacement occurs only after success.
10. Force an invalid model and confirm the previous story remains.
11. Switch archive slots and confirm a character with the same ID uses a different story file.
12. Attempt a second generation while one is active and confirm no second request occurs.

## Deferred ReAct Agent

The later ReAct agent will treat `LoadCharacterContext(characterId, yearsBack?)` as a tool. The agent may decide when to load related characters or narrower history windows, but that behavior is outside this feature. This design intentionally keeps context loading independent from the single-request generator so the future agent can reuse it unchanged.

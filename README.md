# Taiwu Story

Local *The Scroll of Taiwu* mod that builds a structured context from the character currently shown on the native history page, generates one grounded story through OpenRouter, saves the latest successful result per save slot and character, and displays it in an in-game modal.

Current scope:

- narrative basic information, all direct relationships, and all or last N years of history
- visual history tags removed while linked character IDs remain structured
- arbitrary OpenRouter model ID, including DeepSeek models
- one request with `max_tokens: 8000`; input is never silently truncated
- one active generation globally
- latest story stored at `Stories/<archive-slot>/<character-id>.json`
- API key and model editable from the history-page UI and stored locally in `Settings.lua`

The initial history adapter intentionally works only for the character currently loaded on the history page. The context service is ID-based so a later ReAct/arbitrary-character history adapter can reuse the contract.

## Build and install

```powershell
Set-Location D:\repos\taiwuStory
.\build.ps1 -Configuration Release -Install
```

Close the game before installing. The default destination is:

```text
C:\Program Files (x86)\Steam\steamapps\common\The Scroll Of Taiwu\Mod\TaiwuStory.HistoryProbe
```

The installer preserves an existing installed `Settings.lua`, so rebuilding does not erase the OpenRouter key.

See [docs/INSTALL.md](docs/INSTALL.md) for the exact mod-manager, configuration, usage, storage, test, update, and troubleshooting procedure.

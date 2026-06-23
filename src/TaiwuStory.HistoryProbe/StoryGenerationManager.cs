using System;
using System.Threading.Tasks;
using Game.Views.CharacterMenu;
using Newtonsoft.Json;

namespace TaiwuStory.HistoryProbe
{
    internal sealed class StoryGenerationStatus
    {
        public bool IsActive { get; set; }
        public int ArchiveId { get; set; }
        public int CharacterId { get; set; }
        public string CharacterName { get; set; }
        public string Phase { get; set; }
        public string Error { get; set; }
    }

    internal sealed class StoryGenerationManager
    {
        private readonly object _sync = new object();
        private readonly StoryGenerationGate _gate = new StoryGenerationGate();
        private readonly ModSettingsStore _settingsStore;
        private readonly StoryRepository _repository;
        private readonly OpenRouterClient _client = new OpenRouterClient();
        private StoryGenerationStatus _status = new StoryGenerationStatus();

        public StoryGenerationManager(ModSettingsStore settingsStore)
        {
            _settingsStore = settingsStore;
            _repository = new StoryRepository(settingsStore.ModRoot);
        }

        public StoryGenerationStatus Status
        {
            get
            {
                lock (_sync)
                {
                    return new StoryGenerationStatus
                    {
                        IsActive = _status.IsActive, ArchiveId = _status.ArchiveId,
                        CharacterId = _status.CharacterId, CharacterName = _status.CharacterName,
                        Phase = _status.Phase, Error = _status.Error
                    };
                }
            }
        }

        public bool TryStart(ViewCharacterMenuLifeRecords view, int characterId, int? yearsBack, out string error)
        {
            error = null;
            OpenRouterSettings settings = _settingsStore.Load();
            if (string.IsNullOrWhiteSpace(settings.ApiKey) || string.IsNullOrWhiteSpace(settings.ModelId))
            {
                error = "Configure the OpenRouter API key and model ID first.";
                return false;
            }

            int archiveId;
            try { archiveId = TaiwuArchiveIdentity.GetCurrentArchiveId(); }
            catch (Exception ex) { error = "Could not identify the current archive: " + ex.Message; return false; }
            string displayName = "character " + characterId;
            if (!_gate.TryAcquire(archiveId, characterId, displayName))
            {
                error = "A story is already being generated for " + _gate.ActiveCharacterName + ".";
                return false;
            }

            lock (_sync)
            {
                _status = new StoryGenerationStatus
                {
                    IsActive = true, ArchiveId = archiveId, CharacterId = characterId,
                    CharacterName = displayName, Phase = "Loading character context..."
                };
            }
            Run(view, archiveId, characterId, yearsBack, settings);
            return true;
        }

        public bool TryLoadSaved(int archiveId, int characterId, out SavedStory story)
        {
            story = null;
            if (!_repository.TryReadJson(archiveId, characterId, out string json)) return false;
            story = JsonConvert.DeserializeObject<SavedStory>(json);
            return story != null;
        }

        private async void Run(ViewCharacterMenuLifeRecords view, int archiveId, int characterId, int? yearsBack, OpenRouterSettings settings)
        {
            try
            {
                var loader = new TaiwuCharacterContextLoader(view);
                CharacterContext context = await loader.LoadCharacterContext(characterId, yearsBack);
                context.ArchiveId = archiveId;
                SetPhase("Requesting story from OpenRouter...", context.BasicInfo.Name);
                string text = await _client.GenerateStory(settings, context);
                SetPhase("Saving story...", context.BasicInfo.Name);
                var saved = new SavedStory
                {
                    ArchiveId = archiveId, CharacterId = characterId, CharacterName = context.BasicInfo.Name,
                    ModelId = settings.ModelId.Trim(), GeneratedAtUtc = DateTime.UtcNow,
                    YearsBack = yearsBack, StartDate = context.StartDate, EndDate = context.EndDate, Story = text
                };
                _repository.SaveJson(archiveId, characterId, JsonConvert.SerializeObject(saved, Formatting.Indented));
                lock (_sync) { _status.Phase = "Story saved."; _status.CharacterName = context.BasicInfo.Name; }
            }
            catch (CharacterContextLoadException ex)
            {
                SetError("Failed to load " + ex.Section + ": " + ex.Message);
            }
            catch (Exception ex)
            {
                SetError(ex.Message);
            }
            finally
            {
                lock (_sync) { _status.IsActive = false; }
                _gate.Release();
            }
        }

        private void SetPhase(string phase, string characterName)
        {
            lock (_sync) { _status.Phase = phase; _status.CharacterName = characterName; }
        }

        private void SetError(string error)
        {
            lock (_sync) { _status.Error = error; _status.Phase = "Generation failed."; }
        }
    }
}

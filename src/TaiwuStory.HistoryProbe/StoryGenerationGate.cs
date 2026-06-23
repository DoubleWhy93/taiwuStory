namespace TaiwuStory.HistoryProbe
{
    internal sealed class StoryGenerationGate
    {
        private readonly object _sync = new object();

        public bool IsActive { get; private set; }
        public int ActiveArchiveId { get; private set; } = -1;
        public int ActiveCharacterId { get; private set; } = -1;
        public string ActiveCharacterName { get; private set; }

        public bool TryAcquire(int archiveId, int characterId, string characterName)
        {
            lock (_sync)
            {
                if (IsActive)
                {
                    return false;
                }

                IsActive = true;
                ActiveArchiveId = archiveId;
                ActiveCharacterId = characterId;
                ActiveCharacterName = characterName ?? string.Empty;
                return true;
            }
        }

        public void Release()
        {
            lock (_sync)
            {
                IsActive = false;
                ActiveArchiveId = -1;
                ActiveCharacterId = -1;
                ActiveCharacterName = null;
            }
        }
    }
}

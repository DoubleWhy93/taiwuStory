using System;
using System.Collections.Generic;

namespace TaiwuStory.HistoryProbe
{
    internal sealed class CharacterContext
    {
        public int ArchiveId { get; set; }
        public int CharacterId { get; set; }
        public CharacterBasicInfo BasicInfo { get; set; }
        public List<CharacterRelationshipInfo> DirectRelationships { get; set; } = new List<CharacterRelationshipInfo>();
        public List<CharacterHistoryEntry> History { get; set; } = new List<CharacterHistoryEntry>();
        public int StartDate { get; set; }
        public int EndDate { get; set; }
        public int? YearsBack { get; set; }
    }

    internal sealed class CharacterBasicInfo
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string LifeState { get; set; }
        public string FactionAndRank { get; set; }
        public string Location { get; set; }
        public string Personality { get; set; }
        public List<string> Titles { get; set; } = new List<string>();
        public List<string> Traits { get; set; } = new List<string>();
        public List<string> DataWarnings { get; set; } = new List<string>();
    }

    internal sealed class CharacterRelationshipInfo
    {
        public int CharacterId { get; set; }
        public string Name { get; set; }
        public string RelationshipType { get; set; }
        public string Direction { get; set; }
        public string State { get; set; }
        public ushort NativeRelationType { get; set; }
    }

    internal sealed class CharacterHistoryEntry
    {
        public int Date { get; set; }
        public int Year { get; set; }
        public short RecordType { get; set; }
        public string Text { get; set; }
        public IReadOnlyList<int> ReferencedCharacterIds { get; set; }
    }

    internal sealed class SavedStory
    {
        public int ArchiveId { get; set; }
        public int CharacterId { get; set; }
        public string CharacterName { get; set; }
        public string ModelId { get; set; }
        public DateTime GeneratedAtUtc { get; set; }
        public int? YearsBack { get; set; }
        public int StartDate { get; set; }
        public int EndDate { get; set; }
        public string Story { get; set; }
    }
}

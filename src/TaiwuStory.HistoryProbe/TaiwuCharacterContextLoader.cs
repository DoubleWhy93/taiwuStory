using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Game.Views.CharacterMenu;
using GameData.Domains.Character;
using GameData.Domains.Character.Display;
using GameData.Serializer;
using HarmonyLib;
using NativeLifeRecord = Game.Components.Character.LifeRecord.LifeRecord;
using NativeRenderedRecordData = Game.Components.Character.LifeRecord.RenderedRecordData;

namespace TaiwuStory.HistoryProbe
{
    internal sealed class CharacterContextLoadException : Exception
    {
        public CharacterContextLoadException(string section, string message, Exception inner = null)
            : base(message, inner) { Section = section; }
        public string Section { get; }
    }

    internal sealed class TaiwuCharacterContextLoader
    {
        private static readonly FieldInfo LifeRecordField = AccessTools.Field(typeof(ViewCharacterMenuLifeRecords), "lifeRecord");
        private static readonly FieldInfo ProcessingField = AccessTools.Field(typeof(NativeLifeRecord), "_processing");
        private readonly ViewCharacterMenuLifeRecords _view;

        public TaiwuCharacterContextLoader(ViewCharacterMenuLifeRecords view) { _view = view; }

        public async Task<CharacterContext> LoadCharacterContext(int characterId, int? yearsBack)
        {
            if (characterId < 0) throw new ArgumentOutOfRangeException(nameof(characterId));
            if (yearsBack.HasValue && yearsBack.Value <= 0) throw new ArgumentOutOfRangeException(nameof(yearsBack));

            CharacterDisplayData display;
            CharacterBasicInfo basicInfo;
            try
            {
                try { display = await LoadDisplayData(characterId); }
                catch (Exception ex) { throw new InvalidOperationException("character-data request failed: " + ex.GetBaseException().Message, ex); }

                CharacterLocationDisplayData location;
                try { location = await LoadLocationData(characterId); }
                catch (Exception ex) { throw new InvalidOperationException("location-data request failed: " + ex.GetBaseException().Message, ex); }

                try { basicInfo = MapBasicInfo(display, location); }
                catch (Exception ex) { throw new InvalidOperationException("profile mapping failed before field-level fallback could be applied: " + DescribeException(ex), ex); }
            }
            catch (Exception ex)
            {
                throw new CharacterContextLoadException(
                    "basic information",
                    ex.Message,
                    ex);
            }

            List<CharacterRelationshipInfo> relationships;
            try { relationships = await LoadRelationships(characterId); }
            catch (Exception ex) { throw new CharacterContextLoadException("relationships", "Could not load relationships: " + DescribeException(ex), ex); }

            List<CharacterHistoryEntry> history;
            int startDate;
            int endDate;
            try { history = LoadHistory(characterId, yearsBack, out startDate, out endDate); }
            catch (Exception ex) { throw new CharacterContextLoadException("history", ex.Message, ex); }

            return new CharacterContext
            {
                ArchiveId = TaiwuArchiveIdentity.GetCurrentArchiveId(),
                CharacterId = characterId,
                BasicInfo = basicInfo,
                DirectRelationships = relationships,
                History = history,
                StartDate = startDate,
                EndDate = endDate,
                YearsBack = yearsBack
            };
        }

        private Task<CharacterDisplayData> LoadDisplayData(int characterId)
        {
            var completion = new TaskCompletionSource<CharacterDisplayData>();
            GameData.Domains.Character.CharacterDomainMethod.AsyncCall.GetCharacterDisplayDataList(
                _view, new List<int> { characterId }, (offset, pool) =>
                {
                    try
                    {
                        List<CharacterDisplayData> values = null;
                        Serializer.Deserialize(pool, offset, ref values);
                        if (values == null || values.Count != 1) throw new InvalidOperationException("Character data was empty.");
                        completion.TrySetResult(values[0]);
                    }
                    catch (Exception ex) { completion.TrySetException(ex); }
                });
            return completion.Task;
        }

        private Task<CharacterLocationDisplayData> LoadLocationData(int characterId)
        {
            var completion = new TaskCompletionSource<CharacterLocationDisplayData>();
            GameData.Domains.Character.CharacterDomainMethod.AsyncCall.GetCharacterLocationDisplayData(
                _view, characterId, (offset, pool) =>
                {
                    try
                    {
                        CharacterLocationDisplayData value = null;
                        Serializer.Deserialize(pool, offset, ref value);
                        if (value == null) throw new InvalidOperationException("Character location data was empty.");
                        completion.TrySetResult(value);
                    }
                    catch (Exception ex) { completion.TrySetException(ex); }
                });
            return completion.Task;
        }

        private Task<List<CharacterRelationshipInfo>> LoadRelationships(int characterId)
        {
            var completion = new TaskCompletionSource<List<CharacterRelationshipInfo>>();
            GameData.Domains.Character.CharacterDomainMethod.AsyncCall.GetRelatedCharactersForRelations(
                _view, characterId, (offset, pool) =>
                {
                    try
                    {
                        RelatedCharactersForRelations related = null;
                        Serializer.Deserialize(pool, offset, ref related);
                        RequestRelationshipDisplays(related, completion);
                    }
                    catch (Exception ex) { completion.TrySetException(ex); }
                });
            return completion.Task;
        }

        private void RequestRelationshipDisplays(RelatedCharactersForRelations related, TaskCompletionSource<List<CharacterRelationshipInfo>> completion)
        {
            if (related == null) throw new InvalidOperationException("Relationship data was empty.");
            var groups = RelationshipGroups(related).ToList();
            var ids = groups.SelectMany(group => group.Ids).Distinct().ToList();
            if (ids.Count == 0) { completion.TrySetResult(new List<CharacterRelationshipInfo>()); return; }

            GameData.Domains.Character.CharacterDomainMethod.AsyncCall.GetCharacterDisplayDataListForRelations(
                _view, ids, (offset, pool) =>
                {
                    try
                    {
                        List<CharacterDisplayDataForRelations> values = null;
                        Serializer.Deserialize(pool, offset, ref values);
                        if (values == null) throw new InvalidOperationException("Relationship display data was empty.");
                        var byId = values.ToDictionary(value => value.CharacterId);
                        var result = new List<CharacterRelationshipInfo>();
                        foreach (var group in groups)
                        foreach (int id in group.Ids)
                        {
                            if (!byId.TryGetValue(id, out CharacterDisplayDataForRelations value)) continue;
                            result.Add(new CharacterRelationshipInfo
                            {
                                CharacterId = id,
                                Name = SafeRelationshipName(value, id),
                                RelationshipType = group.Type,
                                Direction = ResolveDirection(group.Direction, value.RelationType),
                                State = "current relationship; related character life state " + value.LifeState,
                                NativeRelationType = value.RelationType
                            });
                        }
                        completion.TrySetResult(result);
                    }
                    catch (Exception ex) { completion.TrySetException(ex); }
                });
        }

        private List<CharacterHistoryEntry> LoadHistory(int characterId, int? yearsBack, out int startDate, out int endDate)
        {
            var lifeRecord = LifeRecordField?.GetValue(_view) as NativeLifeRecord;
            if (lifeRecord == null) throw new InvalidOperationException("The visible history component is unavailable.");
            if (ProcessingField != null && (bool)ProcessingField.GetValue(lifeRecord))
                throw new InvalidOperationException("The native history list is still loading. Wait for it to finish and try again.");
            var data = lifeRecord.Data;
            if (data == null || data.CharId != characterId)
                throw new InvalidOperationException("The requested character is not the character currently loaded on the history page.");

            endDate = data.EndDate;
            startDate = yearsBack.HasValue ? Math.Max(data.StartDate, endDate - yearsBack.Value * 12) : data.StartDate;
            int selectedStartDate = startDate;
            int selectedEndDate = endDate;
            var result = new List<CharacterHistoryEntry>();
            foreach (var record in data.Record.Where(record => record.Date >= selectedStartDate && record.Date <= selectedEndDate).OrderBy(record => record.Date))
            {
                NativeRenderedRecordData rendered = lifeRecord.RenderData(record, data);
                if (rendered == null) continue;
                CleanHistoryText cleaned = HistoryTextCleaner.Clean((rendered.Sub ?? string.Empty) + " " + (rendered.Main ?? string.Empty));
                result.Add(new CharacterHistoryEntry
                {
                    Date = record.Date,
                    Year = CommonUtils.GetYearByDate(record.Date),
                    RecordType = record.RecordType,
                    Text = cleaned.Text,
                    ReferencedCharacterIds = cleaned.ReferencedCharacterIds
                });
            }
            return result;
        }

        private static CharacterBasicInfo MapBasicInfo(CharacterDisplayData data, CharacterLocationDisplayData location)
        {
            if (data == null) throw new InvalidOperationException("Character display data was empty.");
            var warnings = new List<string>();
            return new CharacterBasicInfo
            {
                Name = MapProfileField(warnings, "name", () => DisplayName(BuildNameData(data)), FallbackCharacterName(data.CharacterId)),
                Age = MapProfileField(warnings, "age", () => data.PhysiologicalAge, 0),
                Gender = MapProfileField(warnings, "gender", () => CommonUtils.GetGenderString(CommonUtils.GetDisplayGender(data.Gender, data.PhysiologicalAge)), "unknown"),
                LifeState = MapProfileField(warnings, "life state", () => data.AliveState == 0 ? "alive" : "not alive (native state " + data.AliveState + ")", "unknown"),
                FactionAndRank = MapProfileField(warnings, "faction/rank", () => GetFactionAndRank(data), "unknown"),
                Location = MapProfileField(warnings, "location", () => CommonUtils.GetLocationName(location), "unknown"),
                Personality = MapProfileField(warnings, "personality", () => CommonUtils.GetBehaviorString(data.BehaviorType), "unknown"),
                Titles = MapOptionalProfileNames(warnings, "titles", data.TitleIds, id => Config.CharacterTitle.Instance[id].Name),
                Traits = MapOptionalProfileNames(warnings, "traits", data.FeatureIds, id => Config.CharacterFeature.Instance[id].Name),
                DataWarnings = warnings
            };
        }

        private static NameRelatedData BuildNameData(CharacterDisplayData data)
        {
            return new NameRelatedData
            {
                CharTemplateId = data.TemplateId,
                Gender = data.Gender,
                MonkType = data.MonkType,
                FullName = data.FullName,
                OrgTemplateId = data.OrgInfo.OrgTemplateId,
                OrgGrade = data.OrgInfo.Grade,
                MonasticTitle = data.MonasticTitle,
                CustomDisplayNameId = data.CustomDisplayNameId,
                NickNameId = data.NickNameId,
                ExtraNameTextTemplateId = data.ExtraNameTextTemplateId
            };
        }

        private static T MapProfileField<T>(List<string> warnings, string fieldName, Func<T> read, T fallback)
        {
            try
            {
                T value = read();
                if (value is string text && string.IsNullOrWhiteSpace(text))
                {
                    warnings.Add("basic-info field '" + fieldName + "' was empty.");
                    return fallback;
                }
                return value;
            }
            catch (Exception ex)
            {
                warnings.Add("basic-info field '" + fieldName + "' unavailable: " + DescribeException(ex));
                return fallback;
            }
        }

        private static List<string> MapOptionalProfileNames<TId>(List<string> warnings, string fieldName, IEnumerable<TId> ids, Func<TId, string> map)
        {
            var result = new List<string>();
            if (ids == null) return result;

            foreach (TId id in ids)
            {
                try
                {
                    string value = map(id);
                    if (!string.IsNullOrWhiteSpace(value)) result.Add(value);
                    else warnings.Add("basic-info field '" + fieldName + "' entry '" + id + "' was empty.");
                }
                catch (Exception ex)
                {
                    warnings.Add("basic-info field '" + fieldName + "' entry '" + id + "' unavailable: " + DescribeException(ex));
                }
            }

            return result;
        }

        private static string DisplayName(NameRelatedData data)
        {
            var name = data.GetDisplayName(false);
            return (name.Item1 ?? string.Empty) + (name.Item2 ?? string.Empty);
        }

        private static string SafeRelationshipName(CharacterDisplayDataForRelations value, int characterId)
        {
            try
            {
                string name = DisplayName(value.Main.NameData);
                return string.IsNullOrWhiteSpace(name) ? FallbackCharacterName(characterId) : name;
            }
            catch
            {
                return FallbackCharacterName(characterId);
            }
        }

        private static string FallbackCharacterName(int characterId)
        {
            return "character " + characterId;
        }

        private static string DescribeException(Exception ex)
        {
            Exception root = ex.GetBaseException();
            return string.IsNullOrEmpty(root.Message) ? root.GetType().Name : root.Message;
        }

        private static string GetFactionAndRank(CharacterDisplayData data)
        {
            Config.OrganizationItem organization = data.OrgInfo.GetOrganizationConfig();
            string organizationName = organization?.Name ?? string.Empty;
            string rank = CommonUtils.GetOrganizationGradeString(data.OrgInfo, data.CurrOrgTemplate, data.TemplateId, data.CharacterId);
            return string.IsNullOrEmpty(organizationName) ? rank : organizationName + " / " + rank;
        }

        private static string ResolveDirection(string fallback, ushort nativeRelationType)
        {
            const ushort Mentor = 2048;
            const ushort Mentee = 4096;
            if ((nativeRelationType & Mentor) != 0) return "related character is the selected character's mentor";
            if ((nativeRelationType & Mentee) != 0) return "related character is the selected character's disciple";
            return fallback;
        }

        private static IEnumerable<RelationshipGroup> RelationshipGroups(RelatedCharactersForRelations related)
        {
            yield return new RelationshipGroup("parent", "parent of selected character", related.Parents);
            yield return new RelationshipGroup("child", "child of selected character", related.Children);
            yield return new RelationshipGroup("sibling", "sibling", related.BrothersAndSisters);
            yield return new RelationshipGroup("sworn sibling", "mutual", related.SwornBrothersAndSisters);
            yield return new RelationshipGroup("spouse", "mutual", related.HusbandsAndWives);
            yield return new RelationshipGroup("mentor or disciple", "use native relation type for direction", related.Mentors);
            yield return new RelationshipGroup("friend", "mutual", related.Friends);
            yield return new RelationshipGroup("lover", "selected character adores related character", related.Adored);
            yield return new RelationshipGroup("lover", "related character adores selected character", related.RelatedAdored);
            yield return new RelationshipGroup("enemy", "selected character regards related character as enemy", related.Enemies);
            yield return new RelationshipGroup("enemy", "related character regards selected character as enemy", related.RelatedEnemies);
        }

        private sealed class RelationshipGroup
        {
            public RelationshipGroup(string type, string direction, CharacterSet set)
            {
                Type = type;
                Direction = direction;
                try { Ids = set.GetCollection() ?? new HashSet<int>(); }
                catch { Ids = new HashSet<int>(); }
            }
            public string Type { get; }
            public string Direction { get; }
            public IEnumerable<int> Ids { get; }
        }
    }

    internal static class TaiwuArchiveIdentity
    {
        private static int _currentArchiveId = -1;

        public static void Capture(int archiveId)
        {
            if (archiveId >= 0 && archiveId <= 14) _currentArchiveId = archiveId;
        }

        public static int GetCurrentArchiveId()
        {
            if (_currentArchiveId < 0) throw new InvalidOperationException("The current archive slot has not been observed yet.");
            return _currentArchiveId;
        }
    }
}

using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.CombatSkill;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class StudyDemandReadCombatSkillAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort BookItemKey = 0;

		public const ushort InternalIndex = 1;

		public const ushort AgreeToRequest = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "BookItemKey", "InternalIndex", "AgreeToRequest" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey BookItemKey;

	[SerializableGameDataField(FieldIndex = 1)]
	public byte InternalIndex;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool AgreeToRequest;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		GameData.Domains.Item.SkillBook element_SkillBooks = DomainManager.Item.GetElement_SkillBooks(args.ItemId);
		short combatSkillTemplateId = element_SkillBooks.GetCombatSkillTemplateId();
		byte item = character.GetCombatSkillBookCurrReadingInfo(element_SkillBooks).readingPage;
		if (item >= 6)
		{
			return false;
		}
		byte pageTypes = element_SkillBooks.GetPageTypes();
		sbyte outlinePageType = SkillBookStateHelper.GetOutlinePageType(pageTypes);
		sbyte direction = ((item == 0) ? outlinePageType : SkillBookStateHelper.GetNormalPageType(pageTypes, item));
		byte pageInternalIndex = CombatSkillStateHelper.GetPageInternalIndex(outlinePageType, direction, item);
		if (!DomainManager.CombatSkill.TryGetElement_CombatSkills(new CombatSkillKey(targetChar.GetId(), combatSkillTemplateId), out var element))
		{
			return false;
		}
		return CombatSkillStateHelper.IsPageRead(element.GetReadingState(), pageInternalIndex);
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		if (!DomainManager.Item.TryGetElement_SkillBooks(argGroup.ItemId, out var element))
		{
			return false;
		}
		byte item = character.GetCombatSkillBookCurrReadingInfo(element).readingPage;
		if (item >= 6)
		{
			return false;
		}
		byte pageTypes = element.GetPageTypes();
		sbyte outlinePageType = SkillBookStateHelper.GetOutlinePageType(pageTypes);
		sbyte direction = ((item == 0) ? outlinePageType : SkillBookStateHelper.GetNormalPageType(pageTypes, item));
		byte pageInternalIndex = CombatSkillStateHelper.GetPageInternalIndex(outlinePageType, direction, item);
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		sbyte percentProb = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(favorabilityType: FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(actionData.TargetCharId, character.GetId())), targetBehaviorType: targetChar.GetBehaviorType());
		BookItemKey = element.GetItemKey();
		InternalIndex = pageInternalIndex;
		AgreeToRequest = context.Random.CheckPercentProb(percentProb);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		bool flag = false;
		if (character.GetOrganizationInfo().OrgTemplateId == 16)
		{
			short taiwuVillageSettlementId = DomainManager.Taiwu.GetTaiwuVillageSettlementId();
			flag = DomainManager.Organization.GetSettlement(taiwuVillageSettlementId).GetTreasury(character.GetOrganizationInfo().Grade).Inventory.Items.ContainsKey(BookItemKey);
		}
		if (!flag)
		{
			flag = character.GetInventory().Items.ContainsKey(BookItemKey);
		}
		if (!flag)
		{
			return false;
		}
		CombatSkillKey objectId = new CombatSkillKey(character.GetId(), Config.SkillBook.Instance[BookItemKey.TemplateId].CombatSkillTemplateId);
		if (DomainManager.CombatSkill.TryGetElement_CombatSkills(objectId, out var element))
		{
			return !CombatSkillStateHelper.IsPageRead(element.GetReadingState(), InternalIndex);
		}
		return true;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = character.GetLocation();
		DomainManager.World.GetMonthlyEventCollection().AddRequestInstructionOnReadingCombatSkill(id, location, id2, (ulong)BookItemKey, CombatSkillStateHelper.GetPageId(InternalIndex) + 1, InternalIndex);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		short combatSkillTemplateId = Config.SkillBook.Instance[BookItemKey.TemplateId].CombatSkillTemplateId;
		byte pageId = CombatSkillStateHelper.GetPageId(InternalIndex);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (AgreeToRequest)
		{
			CombatSkillKey objectId = new CombatSkillKey(id, combatSkillTemplateId);
			if (!DomainManager.CombatSkill.TryGetElement_CombatSkills(objectId, out var element))
			{
				element = character.LearnNewCombatSkill(context, combatSkillTemplateId, 0);
			}
			ushort readingState = CombatSkillStateHelper.SetPageRead(element.GetReadingState(), InternalIndex);
			element.SetReadingState(readingState, context);
			character.ChangeHappiness(context, DomainManager.Item.GetBaseItem(BookItemKey).GetHappinessChange() / 2);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, DomainManager.Item.GetBaseItem(BookItemKey).GetFavorabilityChange());
			lifeRecordCollection.AddRequestInstructionOnReadingSucceed(id, currDate, id2, location, 10, BookItemKey.TemplateId, pageId + 1);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestInstructionOnReading(id2, id, (ulong)BookItemKey);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			lifeRecordCollection.AddRequestInstructionOnReadingFail(id, currDate, id2, location, 10, BookItemKey.TemplateId, pageId + 1);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestInstructionOnReading(id2, id, (ulong)BookItemKey);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 4;
		num += BookItemKey.GetSerializedSize();
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 3;
		ptr += 2;
		int num = BookItemKey.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*ptr = InternalIndex;
		ptr++;
		*ptr = (AgreeToRequest ? ((byte)1) : ((byte)0));
		ptr++;
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			ptr += BookItemKey.Deserialize(ptr);
		}
		if (num > 1)
		{
			InternalIndex = *ptr;
			ptr++;
		}
		if (num > 2)
		{
			AgreeToRequest = *ptr != 0;
			ptr++;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}

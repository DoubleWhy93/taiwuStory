using System.Collections.Generic;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class StudyDemandReadLifeSkillAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort BookItemKey = 0;

		public const ushort PageId = 1;

		public const ushort AgreeToRequest = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "BookItemKey", "PageId", "AgreeToRequest" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey BookItemKey;

	[SerializableGameDataField(FieldIndex = 1)]
	public byte PageId;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool AgreeToRequest;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		GameData.Domains.Item.SkillBook element_SkillBooks = DomainManager.Item.GetElement_SkillBooks(args.ItemId);
		short lifeSkillTemplateId = element_SkillBooks.GetLifeSkillTemplateId();
		byte item = character.GetLifeSkillBookCurrReadingInfo(element_SkillBooks).readingPage;
		if (item >= 5)
		{
			return false;
		}
		int num = targetChar.FindLearnedLifeSkillIndex(lifeSkillTemplateId);
		if (num >= 0)
		{
			return targetChar.GetLearnedLifeSkills()[num].IsPageRead(item);
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		if (!DomainManager.Item.TryGetElement_SkillBooks(argGroup.ItemId, out var element))
		{
			return false;
		}
		element.GetLifeSkillTemplateId();
		byte item = character.GetLifeSkillBookCurrReadingInfo(element).readingPage;
		if (item >= 5)
		{
			return false;
		}
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(targetChar.GetId(), character.GetId()));
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(targetChar.GetBehaviorType(), favorabilityType);
		BookItemKey = element.GetItemKey();
		PageId = item;
		AgreeToRequest = context.Random.CheckPercentProb(askForHelpRespondChance);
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
		int num = character.FindLearnedLifeSkillIndex(BookItemKey.TemplateId);
		List<GameData.Domains.Character.LifeSkillItem> learnedLifeSkills = character.GetLearnedLifeSkills();
		if (num >= 0)
		{
			return !learnedLifeSkills[num].IsPageRead(PageId);
		}
		return true;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = character.GetLocation();
		DomainManager.World.GetMonthlyEventCollection().AddRequestInstructionOnReadingLifeSkill(id, location, id2, (ulong)BookItemKey, PageId + 1);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (AgreeToRequest)
		{
			SkillBookItem skillBookItem = Config.SkillBook.Instance[BookItemKey.TemplateId];
			character.GetLearnedLifeSkills();
			int num = character.FindLearnedLifeSkillIndex(skillBookItem.LifeSkillTemplateId);
			if (num < 0)
			{
				character.LearnNewLifeSkill(context, skillBookItem.LifeSkillTemplateId, (byte)(1 << (int)PageId));
			}
			else
			{
				character.ReadLifeSkillPage(context, num, PageId);
			}
			character.ChangeHappiness(context, DomainManager.Item.GetBaseItem(BookItemKey).GetHappinessChange() / 2);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, DomainManager.Item.GetBaseItem(BookItemKey).GetFavorabilityChange());
			lifeRecordCollection.AddRequestInstructionOnReadingSucceed(id, currDate, id2, location, 10, BookItemKey.TemplateId, PageId + 1);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestInstructionOnReading(id2, id, (ulong)BookItemKey);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			lifeRecordCollection.AddRequestInstructionOnReadingFail(id, currDate, id2, location, 10, BookItemKey.TemplateId, PageId + 1);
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
		*ptr = PageId;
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
			PageId = *ptr;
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

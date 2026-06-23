using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SocialStatusHealAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Type = 0;

		public const ushort HerbAmount = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "Type", "HerbAmount" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public int Type;

	[SerializableGameDataField(FieldIndex = 1)]
	public int HerbAmount;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		CombatResources usableCombatResources = DomainManager.Character.GetUsableCombatResources(character.GetId());
		int resource = character.GetResource(5);
		foreach (EHealActionType allHealAction in Character.AllHealActions)
		{
			if (character.CalcHealAttainment(allHealAction) >= 200 && usableCombatResources.Get(allHealAction) > 0 && targetChar.NeedHealAction(allHealAction) && targetChar.CalcHealCostHerb(allHealAction) <= resource)
			{
				return true;
			}
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		int resource = character.GetResource(5);
		if (character.GetResource(5) < GlobalConfig.Instance.HealInjuryBaseHerb)
		{
			return false;
		}
		CombatResources usableCombatResources = DomainManager.Character.GetUsableCombatResources(character.GetId());
		SpanList<EHealActionType> list = stackalloc EHealActionType[4];
		foreach (EHealActionType allHealAction in Character.AllHealActions)
		{
			if (character.CalcHealAttainment(allHealAction) >= 200 && usableCombatResources.Get(allHealAction) > 0)
			{
				list.Add(allHealAction);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		CollectionUtils.Shuffle(context.Random, list);
		Character targetChar = actionData.TargetChar;
		SpanList<EHealActionType>.Enumerator enumerator2 = list.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			EHealActionType current2 = enumerator2.Current;
			if (targetChar.NeedHealAction(current2) && targetChar.CalcHealCostHerb(current2) <= resource)
			{
				Type = (int)current2;
				HerbAmount = targetChar.CalcHealCostHerb(current2);
				return true;
			}
		}
		return false;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return character.GetResource(5) >= HerbAmount;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = targetChar.GetLocation();
		switch ((EHealActionType)Type)
		{
		case EHealActionType.Healing:
			monthlyEventCollection.AddAdviseHealInjury(id, location, id2, HerbAmount);
			break;
		case EHealActionType.Detox:
			monthlyEventCollection.AddAdviseHealPoison(id, location, id2, HerbAmount);
			break;
		case EHealActionType.Breathing:
			monthlyEventCollection.AddAdviseHealDisorderOfQi(id, location, id2, HerbAmount);
			break;
		case EHealActionType.Recover:
			monthlyEventCollection.AddAdviseHealHealth(id, location, id2, HerbAmount);
			break;
		}
		CharacterDomain.AddLockMovementCharSet(character.GetId());
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		character.ChangeResource(context, 5, HerbAmount);
		DomainManager.Character.UseCombatResources(context, id, (EHealActionType)Type, 1);
		if (character.DoHealAction(context, (EHealActionType)Type, targetChar))
		{
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, targetChar, character, 3000);
		}
		lifeRecordCollection.AddCureSucceed(id, currDate, id2, location);
		int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddCure(id, id2);
		DomainManager.Information.AddSecretInformation(context, dataOffset);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 10;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 2;
		byte* num = pData + 2;
		*(int*)num = Type;
		byte* num2 = num + 4;
		*(int*)num2 = HerbAmount;
		int num3 = (int)(num2 + 4 - pData);
		if (num3 > 4)
		{
			return (num3 + 3) / 4 * 4;
		}
		return num3;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			Type = *(int*)ptr;
			ptr += 4;
		}
		if (num > 1)
		{
			HerbAmount = *(int*)ptr;
			ptr += 4;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}

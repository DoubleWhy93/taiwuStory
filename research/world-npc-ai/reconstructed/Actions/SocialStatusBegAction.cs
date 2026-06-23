using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SocialStatusBegAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Succeed = 0;

		public const ushort MoneyAmount = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "Succeed", "MoneyAmount" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public bool Succeed;

	[SerializableGameDataField(FieldIndex = 1)]
	public int MoneyAmount;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		return targetChar.GetResource(6) >= 500;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte behaviorType = character.GetBehaviorType();
		sbyte percentProb = AiHelper.GeneralActionConstants.StartBegChance[behaviorType];
		if (!context.Random.CheckPercentProb(percentProb))
		{
			return false;
		}
		sbyte behaviorType2 = actionData.TargetChar.GetBehaviorType();
		sbyte percentProb2 = AiHelper.GeneralActionConstants.BegSuccessChance[behaviorType2];
		MoneyAmount = context.Random.Next(AiHelper.GeneralActionConstants.BeggingMoneyRange[0], AiHelper.GeneralActionConstants.BeggingMoneyRange[1]);
		Succeed = context.Random.CheckPercentProb(percentProb2);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return actionData.TargetChar.GetResource(6) >= MoneyAmount;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		Location location = actionData.TargetChar.GetLocation();
		monthlyEventCollection.AddAskForMoney(id, location, actionData.TargetCharId);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		sbyte behaviorType = character.GetBehaviorType();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		if (Succeed)
		{
			character.ChangeResource(context, 6, MoneyAmount);
			targetChar.ChangeResource(context, 6, -MoneyAmount);
			short begSucceedFavorabilityChange = AiHelper.GeneralActionConstants.GetBegSucceedFavorabilityChange(context.Random, behaviorType);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, begSucceedFavorabilityChange);
			lifeRecordCollection.AddAskForMoneySucceed(id, currDate, id2, location, 6, MoneyAmount);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestGivingMoney(id2, id, MoneyAmount);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			short begFailFavorabilityChange = AiHelper.GeneralActionConstants.GetBegFailFavorabilityChange(context.Random, behaviorType);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, begFailFavorabilityChange);
			lifeRecordCollection.AddAskForMoneyFail(id, currDate, id2, location, 6, MoneyAmount);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestGivingMoney(id2, id, MoneyAmount);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 7;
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
		*num = (Succeed ? ((byte)1) : ((byte)0));
		byte* num2 = num + 1;
		*(int*)num2 = MoneyAmount;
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
			Succeed = *ptr != 0;
			ptr++;
		}
		if (num > 1)
		{
			MoneyAmount = *(int*)ptr;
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

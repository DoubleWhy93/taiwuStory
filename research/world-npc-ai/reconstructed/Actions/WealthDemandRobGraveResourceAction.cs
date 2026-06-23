using GameData.ActionPlanning.ActionImpl.Helper;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class WealthDemandRobGraveResourceAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ResourceType = 0;

		public const ushort Amount = 1;

		public const ushort Succeed = 2;

		public const ushort TargetGraveId = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "ResourceType", "Amount", "Succeed", "TargetGraveId" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte ResourceType;

	[SerializableGameDataField(FieldIndex = 1)]
	public int Amount;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool Succeed;

	[SerializableGameDataField(FieldIndex = 3)]
	public int TargetGraveId;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte resourceType = argGroup.ResourceType;
		int amount = argGroup.Amount;
		sbyte actionType = 4;
		int targetGraveId = ActionHelper.GetTargetGraveId(context, character, (Grave grave) => grave.GetResources().Get(resourceType) >= amount, 1);
		if (targetGraveId < 0)
		{
			return false;
		}
		sbyte b = AiHelper.DemandActionType.ToMainAttributeType(actionType, isSkill: false);
		if (b >= 0 && character.GetCurrMainAttribute(b) < GlobalConfig.Instance.HarmfulActionCost)
		{
			return false;
		}
		int percentProb = 7 * (100 + character.GetPersonality(6) * 5) / 35;
		ResourceType = resourceType;
		Amount = amount;
		Succeed = context.Random.CheckPercentProb(percentProb);
		TargetGraveId = targetGraveId;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		if (!DomainManager.Character.TryGetElement_Graves(TargetGraveId, out var element))
		{
			return false;
		}
		ResourceInts resources = element.GetResources();
		return resources.Get(ResourceType) >= Amount;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		Location location = character.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (id != taiwuCharId)
		{
			character.ChangeCurrMainAttribute(context, 3, -GlobalConfig.Instance.HarmfulActionCost);
		}
		if (DomainManager.Character.IsTaiwuPeople(TargetGraveId))
		{
			monthlyNotificationCollection.AddDigResource(id, location, TargetGraveId, ResourceType);
		}
		if (Succeed)
		{
			Grave element_Graves = DomainManager.Character.GetElement_Graves(TargetGraveId);
			character.ChangeResource(context, ResourceType, Amount);
			ResourceInts resources = element_Graves.GetResources();
			resources.Change(ResourceType, -Amount);
			element_Graves.SetResources(ref resources, context);
			lifeRecordCollection.AddRobResourceFromGraveSucceed(id, currDate, TargetGraveId, location, ResourceType, Amount);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddRobGraveResource(id, TargetGraveId, ResourceType);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			lifeRecordCollection.AddRobResourceFromGraveFail(id, currDate, TargetGraveId, location, ResourceType);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 12;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 4;
		byte* num = pData + 2;
		*num = (byte)ResourceType;
		byte* num2 = num + 1;
		*(int*)num2 = Amount;
		byte* num3 = num2 + 4;
		*num3 = (Succeed ? ((byte)1) : ((byte)0));
		byte* num4 = num3 + 1;
		*(int*)num4 = TargetGraveId;
		int num5 = (int)(num4 + 4 - pData);
		if (num5 > 4)
		{
			return (num5 + 3) / 4 * 4;
		}
		return num5;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			ResourceType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 1)
		{
			Amount = *(int*)ptr;
			ptr += 4;
		}
		if (num > 2)
		{
			Succeed = *ptr != 0;
			ptr++;
		}
		if (num > 3)
		{
			TargetGraveId = *(int*)ptr;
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

using System.Collections.Generic;
using System.Linq;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Information;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class LifeSkillDivinationAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort SecretInfoMetaDataId = 0;

		public const ushort Count = 1;

		public static readonly string[] FieldId2FieldName = new string[1] { "SecretInfoMetaDataId" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public SecretInformationId SecretInfoMetaDataId = SecretInformationId.Invalid;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		int id = targetChar.GetId();
		IReadOnlyCollection<SecretInformationId> readOnlyCollection = DomainManager.Information.QueryCharacterKnownSecretInformationIds(id);
		if (readOnlyCollection == null || readOnlyCollection.Count <= 0)
		{
			return false;
		}
		int id2 = character.GetId();
		IReadOnlyCollection<SecretInformationId> readOnlyCollection2 = DomainManager.Information.QueryCharacterKnownSecretInformationIds(id2);
		if (readOnlyCollection2 == null || readOnlyCollection2.Count <= 0)
		{
			return true;
		}
		foreach (SecretInformationId item in readOnlyCollection)
		{
			if (!readOnlyCollection2.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		int targetCharId = actionData.TargetCharId;
		int id = character.GetId();
		IReadOnlyCollection<SecretInformationId> readOnlyCollection = DomainManager.Information.QueryCharacterKnownSecretInformationIds(targetCharId);
		IReadOnlyCollection<SecretInformationId> readOnlyCollection2 = DomainManager.Information.QueryCharacterKnownSecretInformationIds(id);
		List<int> obj = context.AdvanceMonthRelatedData.IntList.Occupy();
		if (readOnlyCollection2 == null || readOnlyCollection2.Count <= 0)
		{
			foreach (SecretInformationId item in readOnlyCollection)
			{
				obj.Add((int)item);
			}
		}
		else
		{
			foreach (SecretInformationId item2 in readOnlyCollection)
			{
				if (!readOnlyCollection2.Contains(item2))
				{
					obj.Add((int)item2);
				}
			}
		}
		SecretInfoMetaDataId = (SecretInformationId)obj.GetRandomOrDefault(context.Random, -1);
		context.AdvanceMonthRelatedData.IntList.Release(ref obj);
		return SecretInfoMetaDataId.Valid;
	}

	public bool CheckValid(Character character, CharacterActionData actionData)
	{
		if (character.GetHealth() < character.GetLeftMaxHealth() || character.GetHealth() <= 12)
		{
			return false;
		}
		if (DomainManager.Information.CharacterHasSecretInformation(character.GetId(), SecretInfoMetaDataId))
		{
			return false;
		}
		return true;
	}

	public void PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		int targetCharId = actionData.TargetCharId;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (actionData.Succeed)
		{
			short templateId = DomainManager.Information.QuerySecretOccurence(SecretInfoMetaDataId).TemplateId;
			lifeRecordCollection.AddDivinationSucceed(id, currDate, targetCharId, location, templateId);
			DomainManager.Information.ReceiveSecretInformation(context, SecretInfoMetaDataId, id, targetCharId);
		}
		else
		{
			lifeRecordCollection.AddDivinationFail(id, currDate, location);
			character.ChangeHealth(context, -12);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 2;
		num += SecretInfoMetaDataId.GetSerializedSize();
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 1;
		ptr += 2;
		int num = SecretInfoMetaDataId.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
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
			ptr += SecretInfoMetaDataId.Deserialize(ptr);
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}

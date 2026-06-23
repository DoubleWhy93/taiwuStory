using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class MournAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public int PhaseCount => 1;

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		Grave element;
		return DomainManager.Character.TryGetElement_Graves(actionData.TargetCharId, out element);
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		int leaderId = selfChar.GetLeaderId();
		if (leaderId >= 0 && leaderId != id)
		{
			DomainManager.Character.LeaveGroup(context, selfChar);
		}
		DomainManager.LifeRecord.GetLifeRecordCollection().AddDecideToMourn(date: DomainManager.World.GetCurrDate(), location: selfChar.GetLocation(), selfCharId: id, charId: actionData.TargetCharId);
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		DomainManager.LifeRecord.GetLifeRecordCollection().AddFinishMourning(date: DomainManager.World.GetCurrDate(), location: selfChar.GetLocation(), selfCharId: id, charId: actionData.TargetCharId);
	}

	public void PreExecute(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		if (DomainManager.Character.TryGetElement_Graves(actionData.TargetCharId, out var element))
		{
			DomainManager.LifeRecord.GetLifeRecordCollection().AddMaintainGrave(date: DomainManager.World.GetCurrDate(), location: element.GetLocation(), selfCharId: id, charId: actionData.TargetCharId);
			sbyte level = element.GetLevel();
			short durability = GlobalConfig.Instance.GraveDurabilities[level];
			element.SetDurability(durability, context);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddMourn(id, actionData.TargetCharId);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
	}

	public bool OnExecutePhase(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		if (!DomainManager.Character.TryGetElement_Graves(actionData.TargetCharId, out var element))
		{
			return true;
		}
		sbyte b = element.GetLevel();
		if (b < GlobalConfig.Instance.GraveLevelMoneyCosts.Length - 1)
		{
			short num = GlobalConfig.Instance.GraveLevelMoneyCosts[b + 1];
			if (selfChar.GetResource(6) >= num)
			{
				b++;
				element.SetLevel(b, context);
				selfChar.ChangeResource(context, 6, -num);
				DomainManager.LifeRecord.GetLifeRecordCollection().AddUpgradeGrave(date: DomainManager.World.GetCurrDate(), location: element.GetLocation(), selfCharId: id, charId: actionData.TargetCharId);
			}
		}
		short durability = GlobalConfig.Instance.GraveDurabilities[b];
		element.SetDurability(durability, context);
		return false;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 2;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 0;
		int num = (int)(pData + 2 - pData);
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Deserialize(byte* pData)
	{
		_ = *(ushort*)pData;
		int num = (int)(pData + 2 - pData);
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}
}

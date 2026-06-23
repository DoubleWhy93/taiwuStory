using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.Organization;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SeekAsylumAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort SettlementId = 0;

		public const ushort CurrChance = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "SettlementId", "CurrChance" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short SettlementId;

	[SerializableGameDataField(FieldIndex = 1)]
	public sbyte CurrChance = 5;

	private const int BonusChancePerMonth = 5;

	public bool OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		Settlement settlementByOrgTemplateId = DomainManager.Organization.GetSettlementByOrgTemplateId(argGroup.OrgTemplateId);
		SettlementId = settlementByOrgTemplateId.GetId();
		actionData.TargetLocation = settlementByOrgTemplateId.GetLocation();
		return true;
	}

	public bool CheckValid(GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		if (selfChar.GetOrganizationInfo().OrgTemplateId != 0)
		{
			return false;
		}
		if (DomainManager.Organization.GetFugitiveBountySect(selfChar.GetId()) < 0)
		{
			return false;
		}
		return true;
	}

	public void OnStart(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		if (selfChar.GetLeaderId() >= 0)
		{
			DomainManager.Character.LeaveGroup(context, selfChar);
		}
		string name = DomainManager.Organization.GetSettlement(SettlementId).GetNameRelatedData().GetName();
		AdaptableLog.Info($"{selfChar} 开始前往 {name} 寻求庇护.");
		int id = selfChar.GetId();
		sbyte fugitiveBountySect = DomainManager.Organization.GetFugitiveBountySect(id);
		Sect sect = (Sect)DomainManager.Organization.GetSettlementByOrgTemplateId(fugitiveBountySect);
		SettlementBounty bounty = sect.Prison.GetBounty(id);
		Location location = selfChar.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		DomainManager.LifeRecord.GetLifeRecordCollection().AddDecideToSeekAsylum(id, currDate, location, bounty.PunishmentType, sect.GetId(), SettlementId);
	}

	public void OnInterrupt(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		AdaptableLog.Info($"{selfChar} 终止寻求庇护.");
		int id = selfChar.GetId();
		Location location = selfChar.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		DomainManager.LifeRecord.GetLifeRecordCollection().AddFinishSeekAsylum(id, currDate, location, SettlementId);
	}

	public bool OnExecutePhase(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		OrganizationInfo organizationInfo = selfChar.GetOrganizationInfo();
		if (Organization.Instance[organizationInfo.OrgTemplateId].IsSect)
		{
			return true;
		}
		if (!context.Random.CheckPercentProb(CurrChance))
		{
			CurrChance += 5;
			return false;
		}
		Settlement settlement = DomainManager.Organization.GetSettlement(SettlementId);
		sbyte orgTemplateId = settlement.GetOrgTemplateId();
		sbyte rejoinGrade = OrganizationDomain.GetOrgMemberConfig(orgTemplateId, organizationInfo.Grade).GetRejoinGrade();
		OrganizationInfo destOrgInfo = new OrganizationInfo(orgTemplateId, rejoinGrade, principal: true, SettlementId);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		int id = selfChar.GetId();
		lifeRecordCollection.AddSeekAsylumSuccess(location: selfChar.GetLocation(), gender: selfChar.GetGender(), selfCharId: id, date: currDate, settlementId: SettlementId, orgTemplateId: destOrgInfo.OrgTemplateId, orgGrade: destOrgInfo.Grade, orgPrincipal: true);
		DomainManager.Organization.ChangeOrganization(context, selfChar, destOrgInfo);
		if (DomainManager.Character.IsTaiwuPeople(id))
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddJoinOrganization(id, SettlementId);
		}
		AdaptableLog.Info($"{selfChar} 成功获得 {settlement} 的庇护.");
		return true;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 5;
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
		*(short*)num = SettlementId;
		byte* num2 = num + 2;
		*num2 = (byte)CurrChance;
		int num3 = (int)(num2 + 1 - pData);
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
			SettlementId = *(short*)ptr;
			ptr += 2;
		}
		if (num > 1)
		{
			CurrChance = (sbyte)(*ptr);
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

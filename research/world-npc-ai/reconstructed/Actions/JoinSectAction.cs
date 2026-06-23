using System;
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
using Redzen.Random;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class JoinSectAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort SettlementId = 0;

		public const ushort Count = 1;

		public static readonly string[] FieldId2FieldName = new string[1] { "SettlementId" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short SettlementId;

	public int PhaseCount => 1;

	public bool OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		Settlement settlementByOrgTemplateId = DomainManager.Organization.GetSettlementByOrgTemplateId(argGroup.OrgTemplateId);
		SettlementId = settlementByOrgTemplateId.GetId();
		actionData.TargetLocation = settlementByOrgTemplateId.GetLocation();
		return true;
	}

	public bool CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return true;
	}

	public void OnStart(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		int id = selfChar.GetId();
		Location location = selfChar.GetLocation();
		lifeRecordCollection.AddDecideToJoinSect(id, currDate, location, SettlementId);
		if (DomainManager.Character.IsTaiwuPeople(id))
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddGoToJoinOrganization(id, SettlementId);
		}
	}

	public void OnInterrupt(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		int id = selfChar.GetId();
		lifeRecordCollection.AddJoinSectFail(id, currDate, SettlementId);
	}

	public bool OnExecutePhase(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		OrganizationInfo organizationInfo = selfChar.GetOrganizationInfo();
		if (Organization.Instance[organizationInfo.OrgTemplateId].IsSect)
		{
			return true;
		}
		Settlement settlement = DomainManager.Organization.GetSettlement(SettlementId);
		OrganizationInfo organizationInfo2 = new OrganizationInfo(settlement.GetOrgTemplateId(), 0, principal: true, SettlementId);
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(organizationInfo2);
		sbyte gender = selfChar.GetGender();
		if (!OrganizationDomain.MeetGenderRestriction(organizationInfo2.OrgTemplateId, gender))
		{
			return false;
		}
		if (orgMemberConfig.Gender >= 0 && orgMemberConfig.Gender != gender)
		{
			return false;
		}
		if (orgMemberConfig.ChildGrade < 0 && (DomainManager.Character.GetAliveSpouse(selfChar.GetId()) >= 0 || DomainManager.Character.GetAliveChild(selfChar.GetId()) >= 0))
		{
			return false;
		}
		int joinOrgSuccessRate = GetJoinOrgSuccessRate(context.Random, selfChar, organizationInfo2);
		if (!context.Random.CheckPercentProb(joinOrgSuccessRate))
		{
			return false;
		}
		DomainManager.Organization.JoinSect(context, selfChar, organizationInfo2);
		int id = selfChar.GetId();
		if (DomainManager.Character.IsTaiwuPeople(id))
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddJoinOrganization(id, SettlementId);
		}
		return true;
	}

	private unsafe int GetJoinOrgSuccessRate(IRandomSource random, GameData.Domains.Character.Character selfChar, OrganizationInfo targetOrgInfo)
	{
		int num = 0;
		OrganizationItem organizationItem = Organization.Instance[targetOrgInfo.OrgTemplateId];
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(targetOrgInfo);
		int num2 = 0;
		int num3 = 0;
		CombatSkillShorts combatSkillQualifications = selfChar.GetCombatSkillQualifications();
		for (sbyte b = 0; b < 14; b++)
		{
			short num4 = orgMemberConfig.CombatSkillsAdjust[b];
			if (num4 >= 6)
			{
				num2 += combatSkillQualifications.Items[b] * num4 / 12;
				num3++;
			}
		}
		if (num3 > 0)
		{
			num += num2 / num3;
		}
		int num5 = 0;
		int num6 = 0;
		LifeSkillShorts lifeSkillQualifications = selfChar.GetLifeSkillQualifications();
		for (sbyte b2 = 0; b2 < 16; b2++)
		{
			short num7 = orgMemberConfig.LifeSkillsAdjust[b2];
			if (num7 >= 6)
			{
				num5 += lifeSkillQualifications.Items[b2] * num7 / 12;
				num6++;
			}
		}
		if (num6 > 0)
		{
			num += num5 / num6;
		}
		int num8 = 0;
		int num9 = 0;
		MainAttributes maxMainAttributes = selfChar.GetMaxMainAttributes();
		for (sbyte b3 = 0; b3 < 6; b3++)
		{
			short num10 = orgMemberConfig.MainAttributesAdjust[b3];
			if (num10 >= 6)
			{
				num8 += maxMainAttributes.Items[b3] * num10 / 12;
				num9++;
			}
		}
		if (num9 > 0)
		{
			num += num8 / num9;
		}
		sbyte b4 = selfChar.GetFameType();
		if (b4 == -2)
		{
			b4 = (sbyte)(random.NextBool() ? 4 : 2);
		}
		int num11 = num;
		num = num11 + organizationItem.Goodness switch
		{
			1 => 25 * (b4 - 3), 
			0 => 75 - 25 * Math.Abs(b4 - 3), 
			-1 => 25 * (3 - b4), 
			_ => 0, 
		};
		sbyte behaviorType = selfChar.GetBehaviorType();
		sbyte behaviorType2 = GameData.Domains.Character.BehaviorType.GetBehaviorType(organizationItem.Goodness);
		if (behaviorType == behaviorType2)
		{
			num += 50;
		}
		else if (GameData.Domains.Character.BehaviorType.IsContradictory(behaviorType, behaviorType2))
		{
			num -= 50;
		}
		return num / 5;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 4;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 1;
		byte* num = pData + 2;
		*(short*)num = SettlementId;
		int num2 = (int)(num + 2 - pData);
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
			SettlementId = *(short*)ptr;
			ptr += 2;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}

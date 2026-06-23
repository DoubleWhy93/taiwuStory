using System;
using System.Linq;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.AvatarSystem;
using GameData.Domains.Character.AvatarSystem.AvatarRes;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SocialStatusBarbAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Succeed = 0;

		public const ushort AttractionIncreased = 1;

		public const ushort TargetFrontHairId = 2;

		public const ushort TargetBackHairId = 3;

		public const ushort TargetBeard1Id = 4;

		public const ushort TargetBeard2Id = 5;

		public const ushort Count = 6;

		public static readonly string[] FieldId2FieldName = new string[6] { "Succeed", "AttractionIncreased", "TargetFrontHairId", "TargetBackHairId", "TargetBeard1Id", "TargetBeard2Id" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public bool Succeed;

	[SerializableGameDataField(FieldIndex = 1)]
	public bool AttractionIncreased;

	[SerializableGameDataField(FieldIndex = 2)]
	public short TargetFrontHairId;

	[SerializableGameDataField(FieldIndex = 3)]
	public short TargetBackHairId;

	[SerializableGameDataField(FieldIndex = 4)]
	public short TargetBeard1Id;

	[SerializableGameDataField(FieldIndex = 5)]
	public short TargetBeard2Id;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		int id = targetChar.GetId();
		if (targetChar.GetAgeGroup() != 2)
		{
			return false;
		}
		if (!DomainManager.Character.TryGetRelation(character.GetId(), id, out var relation) || relation.GetFavorabilityType() < 3)
		{
			return false;
		}
		if (!targetChar.GetAvatar().GetGrowableElementShowingState(0))
		{
			return false;
		}
		if (targetChar.GetGroupFeature(688) >= 0)
		{
			return false;
		}
		return true;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		short lifeSkillAttainment = character.GetLifeSkillAttainment(5);
		int percentProb = 80 + lifeSkillAttainment / 10;
		int percentProb2 = 20 + lifeSkillAttainment / 5;
		bool flag = context.Random.CheckPercentProb(percentProb);
		bool flag2 = context.Random.CheckPercentProb(percentProb2);
		AvatarData avatar = targetChar.GetAvatar();
		short frontHairId = avatar.FrontHairId;
		short backHairId = avatar.BackHairId;
		short beard1Id = avatar.Beard1Id;
		short beard2Id = avatar.Beard2Id;
		if (flag)
		{
			AvatarGroup avatarGroup = AvatarManager.Instance.GetAvatarGroup(avatar.AvatarId);
			if (avatar.GetGrowableElementShowingState(1) && avatar.GetGrowableElementShowingAbility(1) && avatar.GetGrowableElementShowingState(2) && avatar.GetGrowableElementShowingAbility(2) && avatarGroup.Beard1Res.CheckIndex(0) && avatarGroup.Beard2Res.CheckIndex(0))
			{
				AvatarAsset avatarAsset = avatarGroup.Beard1Res.First((AvatarAsset beardRes) => beardRes.Id == beard1Id);
				AvatarAsset avatarAsset2 = avatarGroup.Beard2Res.First((AvatarAsset beardRes) => beardRes.Id == beard2Id);
				float beardCharmRate = Math.Min(avatarAsset.Config.CharmExtraArg, avatarAsset2.Config.CharmExtraArg);
				if (flag2)
				{
					(beard1Id, beard2Id) = avatarGroup.GetRandomBeardsWithCondition(context.Random, (AvatarAsset beardRes) => beardRes.Config.CharmExtraArg > beardCharmRate);
				}
				else
				{
					(beard1Id, beard2Id) = avatarGroup.GetRandomBeardsWithCondition(context.Random, (AvatarAsset beardRes) => beardRes.Config.CharmExtraArg < beardCharmRate);
				}
				if (avatarGroup.IsBeardless(beard1Id, beard2Id))
				{
					short beard1Id2 = avatar.Beard1Id;
					short beard2Id2 = avatar.Beard2Id;
					beard2Id = beard2Id2;
					beard1Id = beard1Id2;
				}
			}
			if (avatar.GetGrowableElementShowingState(0) && avatar.GetGrowableElementShowingAbility(0) && avatarGroup.Hair1Res.CheckIndex(0) && avatarGroup.Hair2Res.CheckIndex(0))
			{
				HairRes hairRes2 = avatarGroup.Hair1Res.First((HairRes hairRes) => hairRes.Id == frontHairId);
				HairRes hairRes3 = avatarGroup.Hair2Res.First((HairRes hairRes) => hairRes.Id == backHairId);
				float hairCharmRate = Math.Min(hairRes2.Hair.Config.CharmExtraArg, hairRes3.Hair.Config.CharmExtraArg);
				if (flag2)
				{
					(frontHairId, backHairId) = avatarGroup.GetRandomHairsWithCondition(context.Random, (HairRes hairRes) => hairRes.Hair.Config.CharmExtraArg > hairCharmRate);
				}
				else
				{
					(frontHairId, backHairId) = avatarGroup.GetRandomHairsWithCondition(context.Random, (HairRes hairRes) => hairRes.Hair.Config.CharmExtraArg < hairCharmRate);
				}
				if (avatarGroup.IsHairless(frontHairId, backHairId))
				{
					short beard2Id2 = avatar.FrontHairId;
					short beard1Id2 = avatar.BackHairId;
					backHairId = beard1Id2;
					frontHairId = beard2Id2;
				}
			}
			if (avatar.FrontHairId == frontHairId && avatar.BackHairId == backHairId && avatar.Beard1Id == beard1Id && avatar.Beard2Id == beard2Id)
			{
				return false;
			}
		}
		AttractionIncreased = flag2;
		Succeed = flag;
		TargetBeard1Id = beard1Id;
		TargetBeard2Id = beard2Id;
		TargetFrontHairId = frontHairId;
		TargetBackHairId = backHairId;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return true;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		Location location = actionData.TargetChar.GetLocation();
		monthlyEventCollection.AddAdviseBarb(id, location, actionData.TargetCharId);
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
		AvatarData avatar = targetChar.GetAvatar();
		if (Succeed)
		{
			AvatarGroup avatarGroup = AvatarManager.Instance.GetAvatarGroup(avatar.AvatarId);
			if (avatarGroup.IsHairless(TargetFrontHairId, TargetBackHairId))
			{
				avatar.SetGrowableElementShowingState(0, show: false);
				DomainManager.Character.InitializeAvatarElementGrowthProgress(context, id2, 0);
			}
			else
			{
				avatar.FrontHairId = TargetFrontHairId;
				avatar.BackHairId = TargetBackHairId;
			}
			if (avatarGroup.Beard1Res.CheckIndex(0) && TargetBeard1Id == avatarGroup.Beard1Res[0].Id)
			{
				avatar.SetGrowableElementShowingState(1, show: false);
				DomainManager.Character.InitializeAvatarElementGrowthProgress(context, id2, 1);
			}
			else
			{
				avatar.Beard1Id = TargetBeard1Id;
			}
			if (avatarGroup.Beard2Res.CheckIndex(0) && TargetBeard2Id == avatarGroup.Beard2Res[0].Id)
			{
				avatar.SetGrowableElementShowingState(2, show: false);
				DomainManager.Character.InitializeAvatarElementGrowthProgress(context, id2, 2);
			}
			else
			{
				avatar.Beard2Id = TargetBeard2Id;
			}
			if (AttractionIncreased)
			{
				targetChar.AddFeature(context, 688, removeMutexFeature: true);
				DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, targetChar, character, 3000);
				lifeRecordCollection.AddBarbSucceed(id, currDate, id2, location);
				int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddRehaircutSuccess(id, id2);
				DomainManager.Information.AddSecretInformation(context, dataOffset);
			}
			else
			{
				targetChar.AddFeature(context, 689, removeMutexFeature: true);
				DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, targetChar, character, -1500);
				lifeRecordCollection.AddBarbMistake(id, currDate, id2, location);
				int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRehaircutIncompleted(id, id2);
				DomainManager.Information.AddSecretInformation(context, dataOffset2);
			}
		}
		else
		{
			avatar.ResetGrowableElementShowingState(0);
			avatar.ResetGrowableElementShowingState(1);
			avatar.ResetGrowableElementShowingState(2);
			avatar.ResetGrowableElementShowingState(6);
			DomainManager.Character.InitializeAvatarElementGrowthProgress(context, id2, 0);
			DomainManager.Character.InitializeAvatarElementGrowthProgress(context, id2, 1);
			DomainManager.Character.InitializeAvatarElementGrowthProgress(context, id2, 2);
			DomainManager.Character.InitializeAvatarElementGrowthProgress(context, id2, 6);
			targetChar.AddFeature(context, 690, removeMutexFeature: true);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			lifeRecordCollection.AddBarbFail(id, currDate, id2, location);
			int dataOffset3 = DomainManager.Information.GetSecretInformationCollection().AddRehaircutFail(id, id2);
			DomainManager.Information.AddSecretInformation(context, dataOffset3);
		}
		targetChar.SetAvatar(avatar, context);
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
		*(short*)pData = 6;
		byte* num = pData + 2;
		*num = (Succeed ? ((byte)1) : ((byte)0));
		byte* num2 = num + 1;
		*num2 = (AttractionIncreased ? ((byte)1) : ((byte)0));
		byte* num3 = num2 + 1;
		*(short*)num3 = TargetFrontHairId;
		byte* num4 = num3 + 2;
		*(short*)num4 = TargetBackHairId;
		byte* num5 = num4 + 2;
		*(short*)num5 = TargetBeard1Id;
		byte* num6 = num5 + 2;
		*(short*)num6 = TargetBeard2Id;
		int num7 = (int)(num6 + 2 - pData);
		if (num7 > 4)
		{
			return (num7 + 3) / 4 * 4;
		}
		return num7;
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
			AttractionIncreased = *ptr != 0;
			ptr++;
		}
		if (num > 2)
		{
			TargetFrontHairId = *(short*)ptr;
			ptr += 2;
		}
		if (num > 3)
		{
			TargetBackHairId = *(short*)ptr;
			ptr += 2;
		}
		if (num > 4)
		{
			TargetBeard1Id = *(short*)ptr;
			ptr += 2;
		}
		if (num > 5)
		{
			TargetBeard2Id = *(short*)ptr;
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

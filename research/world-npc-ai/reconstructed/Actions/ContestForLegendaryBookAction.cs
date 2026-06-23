using System.Collections.Generic;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Ai.GeneralAction.BehaviorAction;
using GameData.Domains.Character.Ai.GeneralAction.WealthDemand;
using GameData.Domains.Combat;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class ContestForLegendaryBookAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort LegendaryBookType = 0;

		public const ushort Count = 1;

		public static readonly string[] FieldId2FieldName = new string[1] { "LegendaryBookType" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte LegendaryBookType;

	public int PhaseCount => 1;

	public bool OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		LegendaryBookType = argGroup.CombatSkillType;
		return true;
	}

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		if (!DomainManager.Character.TryGetElement_Objects(actionData.TargetCharId, out var element))
		{
			return false;
		}
		if (element.GetKidnapperId() >= 0)
		{
			return false;
		}
		List<sbyte> charOwnedBookTypes = DomainManager.LegendaryBook.GetCharOwnedBookTypes(actionData.TargetCharId);
		if (charOwnedBookTypes == null || !charOwnedBookTypes.Contains(LegendaryBookType))
		{
			return false;
		}
		return true;
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		DomainManager.LifeRecord.GetLifeRecordCollection().AddDecideToContestForLegendaryBook(date: DomainManager.World.GetCurrDate(), location: selfChar.GetLocation(), selfCharId: id, charId: actionData.TargetCharId, itemType: 12, itemTemplateId: (short)(240 + LegendaryBookType));
		selfChar.TryRetireTreasuryGuard(context);
		DomainManager.LegendaryBook.AddContestForLegendaryBookCharacter(context, id, LegendaryBookType);
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		lifeRecordCollection.AddFinishContestForLegendaryBook(id, currDate, location);
		DomainManager.LegendaryBook.RemoveContestForLegendaryBookCharacter(context, id, LegendaryBookType);
	}

	public void OnCharacterDead(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		DomainManager.LegendaryBook.RemoveContestForLegendaryBookCharacter(context, selfChar.GetId(), LegendaryBookType);
	}

	public unsafe bool OnExecutePhase(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		Character element_Objects = DomainManager.Character.GetElement_Objects(actionData.TargetCharId);
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		int id = selfChar.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		sbyte behaviorType = selfChar.GetBehaviorType();
		Personalities personalities = selfChar.GetPersonalities();
		ItemKey legendaryBookItem = DomainManager.LegendaryBook.GetLegendaryBookItem(LegendaryBookType);
		DomainManager.LegendaryBook.AddContestForLegendaryBookCharacter(context, id, LegendaryBookType);
		selfChar.TryRetireTreasuryGuard(context);
		if (context.Random.CheckPercentProb(AiHelper.LegendaryBookRelatedConstants.IdleDuringContestActionChance[behaviorType]))
		{
			return false;
		}
		int percentProb = ((selfChar.GetCombatPower() > element_Objects.GetCombatPower()) ? 25 : 75);
		if (context.Random.CheckPercentProb(percentProb))
		{
			sbyte[] array = AiHelper.LegendaryBookContestActionType.IndirectActionPriorities[behaviorType];
			foreach (sbyte b in array)
			{
				sbyte b2 = AiHelper.LegendaryBookContestActionType.ToPersonalityType[b];
				int percentProb2 = 60 + personalities.Items[b2];
				if (!context.Random.CheckPercentProb(percentProb2))
				{
					continue;
				}
				switch (b)
				{
				case 0:
				{
					GainExpByCombatAction gainExpByCombatAction = new GainExpByCombatAction
					{
						CombatType = CombatType.Play
					};
					if (gainExpByCombatAction.CheckValid(selfChar, element_Objects))
					{
						if (actionData.TargetCharId == taiwuCharId)
						{
							gainExpByCombatAction.ApplyInitialChangesForTaiwu(context, selfChar, element_Objects);
						}
						else
						{
							gainExpByCombatAction.ApplyChanges(context, selfChar, element_Objects);
						}
					}
					return false;
				}
				case 1:
				{
					ItemBase itemBase = selfChar.SelectSpareableItem(context, element_Objects.GetInteractionGrade(selfChar), allowUsed: false);
					if (itemBase == null)
					{
						return false;
					}
					ItemKey itemKey = itemBase.GetItemKey();
					GiveItemAction giveItemAction = new GiveItemAction
					{
						TargetItem = itemKey,
						Amount = 1,
						RefusePoisonousItem = element_Objects.TryDetectAttachedPoisons(itemKey)
					};
					if (giveItemAction.CheckValid(selfChar, element_Objects))
					{
						if (actionData.TargetCharId == taiwuCharId)
						{
							giveItemAction.ApplyInitialChangesForTaiwu(context, selfChar, element_Objects);
						}
						else
						{
							giveItemAction.ApplyChanges(context, selfChar, element_Objects);
						}
					}
					return false;
				}
				case 2:
					DomainManager.Character.HandlePoisonAction(context, selfChar, element_Objects, ItemKey.Invalid, -1);
					return false;
				case 3:
					DomainManager.Character.HandlePlotHarmAction(context, selfChar, element_Objects, ItemKey.Invalid, -1);
					return false;
				}
			}
		}
		else
		{
			int itemAlertFactor = element_Objects.GetItemAlertFactor(legendaryBookItem, 1);
			sbyte[] array;
			if (actionData.TargetCharId == taiwuCharId)
			{
				array = AiHelper.LegendaryBookContestActionType.DirectActionTaiwuTargetPriorities[behaviorType];
				foreach (sbyte b3 in array)
				{
					sbyte b4 = AiHelper.LegendaryBookContestActionType.ToPersonalityType[b3];
					int percentProb3 = 60 + personalities.Items[b4];
					if (!context.Random.CheckPercentProb(percentProb3))
					{
						continue;
					}
					CharacterDomain.AddLockMovementCharSet(selfChar.GetId());
					switch (b3)
					{
					case 4:
						if (!DomainManager.Character.IsAiActionInCooldown(id, 3, 3))
						{
							monthlyEventCollection.AddChallengeForLegendaryBook(id, location, actionData.TargetCharId, (ulong)legendaryBookItem);
							DomainManager.Character.AddAiActionCooldown(context, id, 3, 3, 12);
						}
						break;
					case 5:
						monthlyEventCollection.AddRequestLegendaryBook(id, location, actionData.TargetCharId, (ulong)legendaryBookItem);
						return false;
					case 6:
						AddTradeForBookMonthlyEvent(selfChar, element_Objects, legendaryBookItem);
						return false;
					case 7:
						if (DomainManager.Taiwu.CanTaiwuBeSneakyHarmfulActionTarget())
						{
							StealItemAction stealItemAction2 = new StealItemAction();
							stealItemAction2.TargetItem = legendaryBookItem;
							stealItemAction2.Amount = 1;
							stealItemAction2.Phase = selfChar.GetStealActionPhase(context.Random, element_Objects, itemAlertFactor);
							stealItemAction2.ApplyInitialChangesForTaiwu(context, selfChar, element_Objects);
							return false;
						}
						break;
					case 8:
						if (DomainManager.Taiwu.CanTaiwuBeSneakyHarmfulActionTarget())
						{
							StealItemAction stealItemAction = new StealItemAction();
							stealItemAction.TargetItem = legendaryBookItem;
							stealItemAction.Amount = 1;
							stealItemAction.Phase = selfChar.GetScamActionPhase(context.Random, element_Objects, itemAlertFactor);
							stealItemAction.ApplyInitialChangesForTaiwu(context, selfChar, element_Objects);
							return false;
						}
						break;
					case 9:
						if (!DomainManager.Character.IsAiActionInCooldown(id, 3, 3))
						{
							RobItemAction robItemAction = new RobItemAction();
							robItemAction.TargetItem = legendaryBookItem;
							robItemAction.Amount = 1;
							robItemAction.Phase = selfChar.GetRobActionPhase(context.Random, element_Objects, itemAlertFactor);
							robItemAction.ApplyInitialChangesForTaiwu(context, selfChar, element_Objects);
							DomainManager.Character.AddAiActionCooldown(context, id, 3, 3, 12);
							return false;
						}
						break;
					}
				}
				return false;
			}
			array = AiHelper.LegendaryBookContestActionType.DirectActionNpcTargetPriorities[behaviorType];
			foreach (sbyte b5 in array)
			{
				sbyte b6 = AiHelper.LegendaryBookContestActionType.ToPersonalityType[b5];
				int percentProb4 = 60 + personalities.Items[b6];
				if (!context.Random.CheckPercentProb(percentProb4))
				{
					continue;
				}
				switch (b5)
				{
				case 4:
				{
					AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, selfChar, element_Objects, CombatType.Beat, isGroupCombat: false);
					if (npcCombatResultType == AiHelper.NpcCombatResultType.MajorVictory || npcCombatResultType == AiHelper.NpcCombatResultType.MinorVictory)
					{
						DomainManager.Character.TransferInventoryItem(context, element_Objects, selfChar, legendaryBookItem, 1);
						monthlyNotificationCollection.AddChallengeForLegendaryBook(id, location, actionData.TargetCharId, legendaryBookItem.ItemType, legendaryBookItem.TemplateId);
						lifeRecordCollection.AddLegendaryBookChallengeWin(id, currDate, actionData.TargetCharId, location, legendaryBookItem.ItemType, legendaryBookItem.TemplateId);
					}
					else
					{
						lifeRecordCollection.AddLegendaryBookChallengeLose(id, currDate, actionData.TargetCharId, location, legendaryBookItem.ItemType, legendaryBookItem.TemplateId);
					}
					return false;
				}
				case 9:
				{
					RobItemAction robItemAction2 = new RobItemAction
					{
						TargetItem = legendaryBookItem,
						Amount = 1,
						Phase = selfChar.GetRobActionPhase(context.Random, element_Objects, itemAlertFactor)
					};
					if (robItemAction2.CheckValid(selfChar, element_Objects))
					{
						robItemAction2.ApplyChanges(context, selfChar, element_Objects);
					}
					if (selfChar.GetInventory().Items.ContainsKey(legendaryBookItem))
					{
						monthlyNotificationCollection.AddRobLegendaryBook(id, location, actionData.TargetCharId, legendaryBookItem.ItemType, legendaryBookItem.TemplateId);
					}
					return false;
				}
				}
			}
		}
		return false;
	}

	private unsafe void AddTradeForBookMonthlyEvent(Character character, Character targetChar, ItemKey bookItemKey)
	{
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = character.GetLocation();
		ResourceInts resources = character.GetResources();
		int num = resources.Items[6] * GlobalConfig.ResourcesWorth[6];
		int num2 = resources.Items[7] * GlobalConfig.ResourcesWorth[7];
		int num3 = character.GetExp() * 5;
		if (num >= num2 && num >= num3)
		{
			monthlyEventCollection.AddExchangeLegendaryBookByMoney(id, location, id2, (ulong)bookItemKey);
		}
		else if (num2 >= num && num2 >= num3)
		{
			monthlyEventCollection.AddExchangeLegendaryBookByAuthority(id, location, id2, (ulong)bookItemKey);
		}
		else
		{
			monthlyEventCollection.AddExchangeLegendaryBookByExperience(id, location, id2, (ulong)bookItemKey);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 3;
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
		*num = (byte)LegendaryBookType;
		int num2 = (int)(num + 1 - pData);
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
			LegendaryBookType = (sbyte)(*ptr);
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

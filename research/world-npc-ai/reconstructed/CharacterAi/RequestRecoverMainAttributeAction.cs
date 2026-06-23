using System;
using GameData.Common;
using GameData.Domains.Information;
using GameData.Domains.Information.Collection;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;

namespace GameData.Domains.Character.Ai.GeneralAction.HealthDemand;

public class RequestRecoverMainAttributeAction : IGeneralAction
{
	public ItemKey ItemUsed;

	public sbyte MainAttributeType;

	public bool AgreeToRequest;

	public sbyte ActionEnergyType => 0;

	public unsafe bool CheckValid(Character selfChar, Character targetChar)
	{
		MainAttributes currMainAttributes = selfChar.GetCurrMainAttributes();
		MainAttributes maxMainAttributes = selfChar.GetMaxMainAttributes();
		return currMainAttributes.Items[MainAttributeType] < maxMainAttributes.Items[MainAttributeType] && targetChar.GetInventory().Items.ContainsKey(ItemUsed) && selfChar.GetEatingItems().GetAvailableEatingSlotsCount(selfChar.GetCurrMaxEatingSlotsCount()) > 0;
	}

	public void ApplyInitialChangesForTaiwu(DataContext context, Character selfChar, Character targetChar)
	{
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = selfChar.GetId();
		Location location = targetChar.GetLocation();
		monthlyEventCollection.AddRequestFood(id, location, targetChar.GetId(), (ulong)ItemUsed, MainAttributeType);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	public void ApplyChanges(DataContext context, Character selfChar, Character targetChar)
	{
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		if (AgreeToRequest)
		{
			if (ItemUsed.ItemType != 7)
			{
				throw new Exception($"Invalid item type {ItemUsed} to restore main attribute {MainAttributeType} for {selfChar.GetId()}");
			}
			ItemBase baseItem = DomainManager.Item.GetBaseItem(ItemUsed);
			targetChar.RemoveInventoryItem(context, ItemUsed, 1, deleteItem: false);
			selfChar.AddEatingItem(context, ItemUsed);
			selfChar.ChangeHappiness(context, baseItem.GetHappinessChange());
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, selfChar, targetChar, baseItem.GetFavorabilityChange() * 2);
			lifeRecordCollection.AddRequestFoodSucceed(id, currDate, id2, location, ItemUsed.ItemType, ItemUsed.TemplateId);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddAcceptRequestFood(id2, id, (ulong)ItemUsed);
			SecretInformationId secretInformationId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			selfChar.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, selfChar, targetChar, -3000);
			lifeRecordCollection.AddRequestFoodFail(id, currDate, id2, location, ItemUsed.ItemType, ItemUsed.TemplateId);
			SecretInformationCollection secretInformationCollection2 = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset2 = secretInformationCollection2.AddRefuseRequestFood(id2, id, (ulong)ItemUsed);
			SecretInformationId secretInformationId2 = DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}
}

using Config;
using GameData.Common;
using GameData.Domains.CombatSkill;
using GameData.Domains.Information;
using GameData.Domains.Information.Collection;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;

namespace GameData.Domains.Character.Ai.GeneralAction.TeachRandom;

public class TeachCombatSkillAction : IGeneralAction
{
	public short SkillTemplateId;

	public byte InternalIndex;

	public byte GeneratedPageTypes;

	public bool Succeed;

	public sbyte ActionEnergyType => 4;

	public bool CheckValid(Character selfChar, Character targetChar)
	{
		return !targetChar.GetLearnedCombatSkills().Contains(SkillTemplateId);
	}

	public void ApplyInitialChangesForTaiwu(DataContext context, Character selfChar, Character targetChar)
	{
		if (DomainManager.Taiwu.IsTaiwuAbleToGetTaught(selfChar))
		{
			DomainManager.World.GetMonthlyEventCollection().AddTeachCombatSkill(selfChar.GetId(), selfChar.GetLocation(), targetChar.GetId(), SkillTemplateId);
		}
	}

	public void ApplyChanges(DataContext context, Character selfChar, Character targetChar)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		Location location = selfChar.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		int id = targetChar.GetId();
		int id2 = selfChar.GetId();
		short bookId = Config.CombatSkill.Instance[SkillTemplateId].BookId;
		SkillBookItem skillBookItem = Config.SkillBook.Instance[bookId];
		byte pageId = CombatSkillStateHelper.GetPageId(InternalIndex);
		if (Succeed)
		{
			lifeRecordCollection.AddLearnCombatSkillWithInstructionSucceed(id, currDate, id2, location, 10, bookId, pageId + 1);
			if (id == DomainManager.Taiwu.GetTaiwuCharId())
			{
				ItemKey itemKey = DomainManager.Item.CreateDemandedSkillBook(context, bookId, InternalIndex, GeneratedPageTypes);
				targetChar.AddInventoryItem(context, itemKey, 1);
			}
			targetChar.LearnNewCombatSkill(context, SkillTemplateId, (ushort)(1 << (int)InternalIndex));
			targetChar.ChangeHappiness(context, skillBookItem.BaseHappinessChange);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, targetChar, selfChar, skillBookItem.BaseFavorabilityChange);
		}
		else
		{
			lifeRecordCollection.AddLearnCombatSkillWithInstructionFail(id, currDate, id2, location, 10, bookId, pageId + 1);
		}
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		int dataOffset = secretInformationCollection.AddInstructOnCombatSkill(id2, id, SkillTemplateId);
		SecretInformationId secretInformationId = DomainManager.Information.AddSecretInformation(context, dataOffset);
	}
}

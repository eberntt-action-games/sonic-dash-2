using System.Collections.Generic;
using Foranj.SDK.Quests;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialConditionCitizenQuestDone : TutorialCondition
{
	public new const string Name = "Conditions/QuestDoneNPC";

	private List<EntityNPC> citizens;

	protected override void Begin()
	{
		if (Owner.Targets.Count == 0)
		{
			Debug.LogError("No targets selected. Can't select a quest");
			Complete();
			return;
		}
		citizens = new List<EntityNPC>();
		for (int num = Owner.Targets.Count - 1; num >= 0; num--)
		{
			EntityNPC entityNPC = Owner.Targets[num] as EntityNPC;
			if (entityNPC != null)
			{
				citizens.Add(entityNPC);
			}
		}
		if (citizens.Count == 0)
		{
			Debug.LogError("No customers selected! Aborting!");
			Complete();
			return;
		}
		foreach (EntityNPC citizen in citizens)
		{
			citizen.OnSold += citizen_OnSold;
		}
	}

	private void citizen_OnSold(EntityNPC arg1, QuestInfo arg2)
	{
		Complete();
	}

	protected override void End()
	{
		if (citizens == null)
		{
			return;
		}
		foreach (EntityNPC citizen in citizens)
		{
			citizen.OnSold -= citizen_OnSold;
		}
		citizens = null;
	}
}

using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialConditionQuestDone : TutorialCondition
{
	public new const string Name = "Conditions/QuestDoneCustomer";

	private List<EntityNPC> customers;

	protected override void Begin()
	{
		if (Owner.Targets.Count == 0)
		{
			Debug.LogError("No targets selected. Can't select a quest");
			Complete();
			return;
		}
		customers = new List<EntityNPC>();
		for (int num = Owner.Targets.Count - 1; num >= 0; num--)
		{
			EntityNPC entityNPC = Owner.Targets[num] as EntityNPC;
			if (entityNPC != null)
			{
				customers.Add(entityNPC);
			}
		}
		if (customers.Count == 0)
		{
			Debug.LogError("No customers selected! Aborting!");
			Complete();
			return;
		}
		Player.Current.Items.ItemsUpdatedEvent += ItemsCheck;
		foreach (EntityNPC customer in customers)
		{
			if (customer.IsWaitingForQuest && customer.Quest.ready)
			{
				Complete();
				break;
			}
			customer.OnArrived += CustomerCheck;
		}
	}

	private void ItemsCheck(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		Check();
	}

	private void CustomerCheck(EntityNPC _entityCustomer)
	{
		Check();
	}

	private void Check()
	{
		foreach (EntityNPC customer in customers)
		{
			if (customer.IsWaitingForQuest && customer.Quest.ready)
			{
				Complete();
				break;
			}
		}
	}

	protected override void End()
	{
		Player.Current.Items.ItemsUpdatedEvent -= ItemsCheck;
		foreach (EntityNPC customer in customers)
		{
			customer.OnArrived -= CustomerCheck;
		}
		customers = null;
	}
}

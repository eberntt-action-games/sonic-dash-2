using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;

public class TutorialPrefabJobStart : TutorialPrefabJobAction
{
	public new const string Name = "Entities/JobStart";

	public bool AddLacking;

	private Action checkEvent;

	protected override void Subscribe(Action _callThis)
	{
		if (AddLacking && Owner.Targets.Count > 0)
		{
			List<Item> list = new List<Item>();
			foreach (EntityBase target in Owner.Targets)
			{
				ItemCraftData recipe = Item.GetRecipe(target);
				if (recipe != null)
				{
					PlayerItems.AddItemsToListWithoutDuplicates(recipe.Components, list);
				}
			}
			List<Item> list2 = Player.Current.Items.NotEnought(list);
			if (list2 != null && list2.Count > 0)
			{
				Player.Current.Items.AddItems(list2, null, StatisticTag.TUTORIAL, ProcessMethod.NoCheck, DisplayType.Hidden);
			}
		}
		checkEvent = _callThis;
		ComponentJobQueueData.OnGlobalProduceBegin += Callback;
	}

	protected override void Unsubscribe()
	{
		ComponentJobQueueData.OnGlobalProduceBegin -= Callback;
	}

	private void Callback(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		checkEvent();
	}

	protected override bool CheckComplete(ComponentJobQueueData _job)
	{
		if (!DoNotCloseWindow && GUIManager.Instance.AnyWindowsOpened())
		{
			return false;
		}
		if (_job.Entity is EntityFarm || _job.Entity.EntityData.Category == EntityCategory.Farm)
		{
			return _job.GotJob() || _job.GotDrop();
		}
		return _job.GotJob();
	}
}

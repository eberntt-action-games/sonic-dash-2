using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

public class UIProduceInterface : UIFeedBase
{
	public enum Mode
	{
		Timer = 0,
		Collect = 1,
		BeginJob = 2
	}

	private Mode mode;

	protected ItemData producing;

	[SerializeField]
	private EntityCategory[] massSelectCategories = new EntityCategory[0];

	protected override void SetTargets(EntityBase _entity)
	{
		EntityProducer entityProducer = (EntityProducer)_entity;
		if (entityProducer.IsWorking())
		{
			mode = Mode.Timer;
		}
		else
		{
			mode = (entityProducer.IsReady() ? Mode.Collect : Mode.BeginJob);
		}
		if (mode == Mode.Timer && !massSelectCategories.Contains(_entity.EntityData.Category))
		{
			base.target = _entity;
			return;
		}
		Sprite collectorImage = _entity.GetSettings<ComponentJobQueueSettings>().CollectorImage;
		List<EntityBase> entities = _entity.Controller.GetEntities(_entity.EntityData.Category);
		for (int num = entities.Count - 1; num >= 0; num--)
		{
			ComponentJobQueueSettings componentJobQueueSettings = entities[num].GetSettings<ComponentJobQueueSettings>();
			if (componentJobQueueSettings == null || componentJobQueueSettings.CollectorImage != collectorImage)
			{
				entities.RemoveAt(num);
			}
		}
		if (mode == Mode.Timer)
		{
			for (int num2 = entities.Count - 1; num2 >= 0; num2--)
			{
				EntityProducer entityProducer2 = entities[num2] as EntityProducer;
				if (entityProducer2 == null || !entityProducer2.IsWorking())
				{
					entities.RemoveAt(num2);
				}
			}
			GameCamera.instance.SortByDistance(entities, _entity.ViewObjectPosition);
		}
		entities.Remove(_entity);
		entities.Insert(0, _entity);
		targets = entities.ToArray();
	}

	protected override void SetUIInfo(ref FeedUIResult _info)
	{
		switch (mode)
		{
		case Mode.Timer:
			_info.ProgressbarTargets = base.targetJobs;
			break;
		case Mode.Collect:
			_info.HarvestSprite = base.targetJob.Settings.CollectorImage;
			if (CollectInTap)
			{
				return;
			}
			break;
		case Mode.BeginJob:
		{
			List<ItemCraftData> recipeList = base.targetJob.Settings.RecipeList;
			if (recipeList.Count > 0)
			{
				_info.Receipes = recipeList;
				producing = recipeList[0].Item.Data;
			}
			break;
		}
		}
		ShowPanel();
	}

	protected override bool DragHandle(GameObject _mouseObject, int _reciepeId)
	{
		EntityView component = _mouseObject.GetComponent<EntityView>();
		producing = ItemDatabase.instance[_reciepeId];
		if (component == null)
		{
			return false;
		}
		EntityProducer entityProducer = component.Entity as EntityProducer;
		if (entityProducer == null || targets.IndexOf(entityProducer) < 0 || IsInCollectedItem(entityProducer))
		{
			return false;
		}
		if (base.target.EntityData.Category == EntityCategory.Farm && entityProducer != base.target && CollectedItem.Count == 0)
		{
			return false;
		}
		switch (mode)
		{
		case Mode.Collect:
			if (entityProducer.IsReady() && entityProducer.TryCollect())
			{
				HidePanelAndItems();
				AddInCollectedItem(entityProducer);
				return true;
			}
			break;
		case Mode.BeginJob:
			if (entityProducer.IsIdle())
			{
				HidePanelAndItems();
				if (entityProducer.CanStart(entityProducer.jobs.Settings.RecipeList.Find((ItemCraftData x) => x.Item.id == _reciepeId)))
				{
					entityProducer.StartJob(producing);
				}
				else
				{
					StartQueueAdd(entityProducer, producing.icon);
				}
				AddInCollectedItem(entityProducer);
				return true;
			}
			break;
		}
		return false;
	}
}

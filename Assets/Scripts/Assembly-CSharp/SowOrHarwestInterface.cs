using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

public class SowOrHarwestInterface : UIFeedBase
{
	public static event Action<EntityView> OnDrag;

	public static event Action OnDragEnd;

	protected override void SetUIInfo(ref FeedUIResult _info)
	{
		_info.HarvestSprite = base.targetJob.Settings.CollectorImage;
	}

	protected override void ReciepeDragEnd(int _receipeId, bool _isCanceled)
	{
		IsDragging = false;
		if (lastZoom >= 0f)
		{
			GameCamera.instance.Zoom(lastZoom);
			lastZoom = -1f;
		}
		SowOrHarwestInterface.OnDragEnd.Execute();
		Close();
	}

	protected override bool DragHandle(GameObject _object, int _reciepeId)
	{
		if (base.target == null)
		{
			Debug.LogError("Target not found in " + GetType().Name);
			UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Remove(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
			UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
			return false;
		}
		EntityView component = _object.GetComponent<EntityView>();
		if (component != null && component.Entity != null)
		{
			if (base.target.EntityData.Category == component.Entity.EntityData.Category)
			{
				SowOrHarwestInterface.OnDrag.Execute(component);
				OnRecieptEnter(_reciepeId, component.Entity);
				return true;
			}
			HidePanelAndItems();
		}
		return false;
	}

	private void OnRecieptEnter(int id, EntityBase entity)
	{
		if (id > 0)
		{
			ComponentJobQueueData data = entity.GetData<ComponentJobQueueData>();
			Queue<EntityJob> jobs = data.GetJobs();
			if (!(entity.EntityData == base.target.EntityData) || (jobs != null && jobs.Count >= data.GetQueueSlots() + 1) || data.GotDrop())
			{
				return;
			}
			ItemCraftData recipe = data.Settings.GetRecipe(id);
			if (recipe != null)
			{
				if (!Player.Current.Items.CanRemoveItems(recipe.Components))
				{
					StartQueueAdd(entity, recipe.Components.First().Data.icon);
					return;
				}
				Payment.Pay(recipe.Components, StatisticTag.RECIPE, delegate
				{
					AddJob(recipe.Item.id, entity);
				}, null, entity.ViewGameObject);
			}
			else
			{
				Debug.LogError("Can't find recipe for item with it " + id);
			}
		}
		else
		{
			OnBasketEnter(entity);
		}
	}

	private void OnBasketEnter(EntityBase entity)
	{
		ComponentJobQueueData data = entity.GetData<ComponentJobQueueData>();
		if (data.GotDrop() && !data.ClaimDropAll())
		{
			List<Item> list = new List<Item>(data.GetDrop().Length);
			EntityDrop[] drop = data.GetDrop();
			foreach (EntityDrop entityDrop in drop)
			{
				list.Add(entityDrop);
			}
			Player.Current.Items.ExtendStorage(list);
		}
	}

	private void AddJob(int id, EntityBase entity)
	{
		entity.GetData<ComponentJobQueueData>().AddJob(ItemDatabase.instance[id]);
	}
}

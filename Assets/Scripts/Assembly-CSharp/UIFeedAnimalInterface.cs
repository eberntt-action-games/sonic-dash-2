using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using UnityEngine;

public class UIFeedAnimalInterface : SowOrHarwestInterface
{
	private EntityData unitType;

	private bool basketActive = true;

	private bool foodActive = true;

	public bool SpeedUpAllBeforeCollect { get; set; }

	protected override void SetTargets(EntityBase _entity)
	{
		EntityYard entityYard = _entity as EntityYard;
		if (entityYard == null)
		{
			EntityAnimal entityAnimal = _entity as EntityAnimal;
			if (entityAnimal == null)
			{
				base.target = _entity;
				return;
			}
			entityYard = entityAnimal.Yard;
		}
		if (entityYard == null || entityYard.Units.Count == 0)
		{
			Close();
			if (entityYard != null)
			{
				ShopWindow.Show(entityYard.UnitType);
			}
			return;
		}
		targets = new EntityBase[entityYard.Units.Count];
		for (int num = entityYard.Units.Count - 1; num >= 0; num--)
		{
			targets[num] = entityYard.Units[num];
		}
	}

	protected override void InitReciept(List<ItemCraftData> _reciept)
	{
		if (!foodActive)
		{
			return;
		}
		int num = 1;
		foreach (ItemCraftData item in _reciept)
		{
			SowItemPrefab component = base.getRecieptItems.getElement(num, true).GetComponent<SowItemPrefab>();
			component.Init(item, base.target.EntityData.Category, foodActive);
			component.transform.localPosition = UIFeedBase.GetPosition(ItemCount.Two)[0];
			num++;
		}
	}

	protected override void InitBasket(Sprite _spr)
	{
		if (basketActive)
		{
			SowItemPrefab component = base.getRecieptItems.getElement(0, true).GetComponent<SowItemPrefab>();
			EntityCategory category = base.target.EntityData.Category;
			component.Init(_spr, category, basketActive);
			component.transform.localPosition = UIFeedBase.GetPosition(ItemCount.Two)[1];
		}
	}

	protected void SetDropAndReciept(ref FeedUIResult _info, bool gotFree, bool gotDrops)
	{
		basketActive = gotDrops;
		foodActive = gotFree;
		_info.HarvestSprite = base.targetJob.Settings.CollectorImage;
		_info.Receipes = base.targetJob.Settings.RecipeList;
	}

	protected override bool UseMultiraycast()
	{
		return true;
	}

	protected override void ReciepeDragEnd(int _receipeId, bool _isCanceled)
	{
		IsDragging = false;
		if (lastZoom >= 0f)
		{
			GameCamera.instance.Zoom(lastZoom);
			lastZoom = -1f;
		}
		if (startQueue != null)
		{
			StartQueueJobStart(_receipeId);
			StartQueueClear();
		}
		if (base.IsOpened && !_isCanceled)
		{
			Init(base.target);
		}
	}

	protected override void OnProduceBegin(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		base.OnProduceBegin(_componentJobQueueData, _entityJob);
		if (!IsDragging)
		{
			GUIElement<WindowBase>.GetElement<UIProgressInterface>().Close();
			Init(base.target);
		}
	}

	protected override void OnProduceEnd(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		base.OnProduceEnd(_componentJobQueueData, _entityJob);
		if (!IsDragging)
		{
			GUIElement<WindowBase>.GetElement<UIProgressInterface>().Close();
			Init(base.target);
		}
	}

	protected override void UpdateUI(bool _noclose = false)
	{
		base.UpdateUI(basketActive || foodActive);
		if ((!SpeedUpAllBeforeCollect && basketActive) || foodActive)
		{
			ShowPanel();
		}
		else
		{
			HidePanelAndItems();
		}
	}

	protected override void SetUIInfo(ref FeedUIResult _info)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		ComponentJobQueueData componentJobQueueData = null;
		int num = int.MaxValue;
		ComponentJobQueueData[] array = base.targetJobs;
		foreach (ComponentJobQueueData componentJobQueueData2 in array)
		{
			if (componentJobQueueData2.GotDrop())
			{
				flag2 = true;
				continue;
			}
			EntityJob currentJob = componentJobQueueData2.GetCurrentJob();
			if (currentJob == null)
			{
				flag = true;
			}
			else
			{
				flag3 = true;
			}
		}
		SetDropAndReciept(ref _info, flag, flag2);
		_info.ProgressbarTargets = ((!flag3) ? null : base.targetJobs);
		_info.AutoClose = !flag2 && !flag;
		if (flag || flag2)
		{
			ShowPanel();
		}
		else
		{
			HidePanel();
		}
	}
}

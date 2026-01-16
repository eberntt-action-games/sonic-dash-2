using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

public class UIPlantsInterface : UIFeedBase
{
	private bool isDead;

	private int itemGroup;

	private bool isFirst;

	private ItemData _itemRequired;

	protected override bool DragHandle(GameObject _object, int _reciepeId)
	{
		HidePanelAndItems();
		EntityPlant plant = CheckPlantTargets(_object);
		if (plant != null && (plant == base.target || !isFirst) && (_itemRequired == null || _itemRequired == plant.ItemRequired) && plant.IsDead && isDead)
		{
			isFirst = false;
			if (!plant.Collect())
			{
				List<Item> list = new List<Item>();
				list.Add(new Item(plant.ItemRequired, 1));
				Payment.Pay(list, StatisticTag.DESTROY, delegate
				{
					plant.Collect(true);
				}, null, plant.ViewGameObject);
				Close();
				return true;
			}
		}
		return false;
	}

	protected override void SetTargets(EntityBase _entity)
	{
		List<EntityBase> entities = Player.Current.Entities.GetEntities(_entity.EntityData.Category, _entity.GetData<ComponentJobQueueData>().Settings.RecipeList[0].Item.Data.TagMask);
		targets = new EntityBase[entities.Count];
		entities.Remove(_entity);
		targets[0] = _entity;
		for (int i = 0; i < entities.Count; i++)
		{
			targets[i + 1] = entities[i];
		}
		isFirst = true;
		_itemRequired = (base.target as EntityPlant).ItemRequired;
	}

	private EntityPlant CheckPlantTargets(GameObject _object)
	{
		EntityBase[] array = targets;
		foreach (EntityBase entityBase in array)
		{
			EntityPlant result = (EntityPlant)entityBase;
			if (entityBase.ViewGameObject == _object)
			{
				return result;
			}
		}
		return null;
	}

	protected override void SetUIInfo(ref FeedUIResult _info)
	{
		itemGroup = base.target.GetData<ComponentJobQueueData>().Settings.RecipeList[0].Item.Data.TagMask;
		EntityPlant entityPlant = (EntityPlant)base.target;
		if (entityPlant.IsDead)
		{
			_info.Receipes = new List<ItemCraftData>(1)
			{
				new ItemCraftData(entityPlant.ItemRequired)
			};
			isDead = true;
		}
		else if (base.targetJob.GotDrop())
		{
			isDead = false;
		}
		else
		{
			GUIManager.Instance.OpenWindow<UIProgressInterface>(base.target);
		}
		ShowPanel();
	}

	protected override void InitReciept(List<ItemCraftData> _reciept)
	{
		int num = -1;
		foreach (ItemCraftData item in _reciept)
		{
			ReceipeItem component = RecieptItems.getElement(++num, true).GetComponent<ReceipeItem>();
			Sprite sawingIcon = GetSawingIcon(base.target);
			Sprite sprite = ((item.Components.Count <= 0) ? item.Item.Data.icon : item.Components[0].Data.icon);
			int num2 = ((item.Components.Count <= 0) ? item.Item.id : item.Components[0].id);
			component.ActiveBG(true);
			Sprite basket = sawingIcon ?? sprite;
			EntityBase entity = base.target;
			ItemCraftData receipe = null;
			int itemId = num2;
			component.Init(basket, entity, receipe, true, itemId, true);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		_itemRequired = null;
	}
}

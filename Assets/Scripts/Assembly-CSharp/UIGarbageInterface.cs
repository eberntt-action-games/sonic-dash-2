using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

public class UIGarbageInterface : UIFeedBase
{
	public bool IsQuestRequired;

	public QuestData QuestRequired;

	public int LevelRequired = 1;

	public StringLocale OnBlockedMessage;

	private bool isFirst;

	private int itemId;

	protected override bool TryOpen()
	{
		if (Player.Current.level >= LevelRequired && (!IsQuestRequired || Player.Current.Quests.IsPlayingOrComplete(QuestRequired)))
		{
			return true;
		}
		SoaringText.instance.Init(Language.Get(OnBlockedMessage.Tag, LevelRequired.ToString()));
		return false;
	}

	protected override bool DragHandle(GameObject _mouseObject, int _reciepeId)
	{
		EntityGarbage entityGarbage = CheckGarbage(_mouseObject);
		if (isFirst && entityGarbage != null && base.target != entityGarbage)
		{
			return false;
		}
		if (entityGarbage != null)
		{
			isFirst = false;
			HidePanelAndItems();
			if (entityGarbage.CanCollect())
			{
				if (!entityGarbage.Collect())
				{
					StartQueueAdd(entityGarbage, entityGarbage.ItemRequired.icon);
				}
				AddInCollectedItem(entityGarbage);
			}
		}
		return false;
	}

	protected override void ReciepeDragEnd(int _recipeID, bool _isCanceled)
	{
		if (startQueue != null)
		{
			Item item = new Item(ItemDatabase.instance[_recipeID], startQueue.Count);
			List<EntityBase> queue = startQueue;
			List<Item> list = new List<Item>();
			list.Add(item);
			Payment.Pay(list, StatisticTag.DESTROY, delegate
			{
				foreach (EntityCollectable item2 in queue)
				{
					item2.Collect(true);
				}
			}, null, startQueue[0].ViewGameObject);
			StartQueueClear();
		}
		base.ReciepeDragEnd(_recipeID, _isCanceled);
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
			int num3 = num2;
			component.Init(basket, entity, receipe, true, num3, true);
		}
	}

	private EntityGarbage CheckGarbage(GameObject _object)
	{
		EntityBase[] array = targets;
		foreach (EntityBase entityBase in array)
		{
			EntityGarbage entityGarbage = (EntityGarbage)entityBase;
			if (!IsInCollectedItem(entityBase) && entityBase.ViewObject != null && entityBase.ViewGameObject == _object && itemId == entityGarbage.ItemRequired.id)
			{
				return entityGarbage;
			}
		}
		return null;
	}

	protected override void SetTargets(EntityBase _entity)
	{
		List<EntityBase> entities = Player.Current.Entities.GetEntities(_entity.EntityData.Category);
		targets = new EntityBase[entities.Count];
		entities.Remove(_entity);
		targets[0] = _entity;
		for (int i = 0; i < entities.Count; i++)
		{
			targets[i + 1] = entities[i];
		}
		isFirst = true;
	}

	protected override void SetUIInfo(ref FeedUIResult _info)
	{
		EntityGarbage entityGarbage = (EntityGarbage)base.target;
		itemId = entityGarbage.ItemRequired.id;
		_info.Receipes = new List<ItemCraftData>
		{
			new ItemCraftData(entityGarbage.ItemRequired)
		};
		ShowPanel();
	}
}

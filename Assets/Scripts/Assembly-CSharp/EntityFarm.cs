using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

[RequireComponent(typeof(ComponentJobQueue), typeof(ComponentAnimator), typeof(ComponentMapObject))]
public class EntityFarm : EntityProducer
{
	public static bool IsAllSpent(int _itemsConsumedId, Player _player = null)
	{
		return IsAllSpent(ItemDatabase.instance[_itemsConsumedId], _player);
	}

	public static bool IsAllSpent(Item _itemsConsumed, Player _player = null)
	{
		return IsAllSpent(_itemsConsumed.Data, _player);
	}

	public static bool IsAllSpent(ItemData _itemsConsumed, Player _player = null)
	{
		if (_itemsConsumed.Category != ItemCategory.Resource || !_itemsConsumed.GotTag("Growable"))
		{
			return false;
		}
		if (_player == null)
		{
			_player = Player.Current;
		}
		if (_player.Items.ItemCount(_itemsConsumed.id) > 0)
		{
			return false;
		}
		List<EntityFarm> entities = _player.Entities.GetEntities<EntityFarm>();
		foreach (EntityFarm item in entities)
		{
			EntityJob currentJob = item.jobs.GetCurrentJob();
			if (currentJob != null && currentJob.AsItem == _itemsConsumed)
			{
				return false;
			}
			EntityDrop[] drop = item.jobs.GetDrop();
			EntityDrop[] array = drop;
			foreach (EntityDrop entityDrop in array)
			{
				if (entityDrop.AsItem == _itemsConsumed)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override bool CanStart(ItemCraftData _recipe)
	{
		return _recipe != null && (base.CanStart(_recipe) || IsAllSpent(_recipe.Item));
	}

	public override bool StartJob(ItemCraftData _recipe)
	{
		if (IsAllSpent(_recipe.Item))
		{
			base.Player.Items.AddItem(_recipe.Item.id, 1, base.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.NoCheck, DisplayType.DoNotShow);
		}
		base.Player.Items.EffectDelayBegin();
		base.StartJob(_recipe);
		PlayerItems.EffectStack effectStack = base.Player.Items.EffectDelayEnd();
		if (effectStack.Stack.Count > 0)
		{
			effectStack.Stack.Add(new PlayerItems.OnItemUpdateStack(_recipe.Item.id, -1, base.ViewGameObject, DisplayType.Normal, false));
			base.Player.Items.EffectDelayExecute(effectStack);
		}
		return true;
	}
}

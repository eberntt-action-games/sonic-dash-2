using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

public class UIChristmasTree : UIFeedBase
{
	public UIOrderRewardProgress Progressbar;

	protected override bool DragHandle(GameObject _mouseObject, int _reciepeId)
	{
		EntityView component = _mouseObject.GetComponent<EntityView>();
		if (component == null)
		{
			return false;
		}
		EntityChristmasTree entityChristmasTree = component.Entity as EntityChristmasTree;
		if (entityChristmasTree == null || !targets.Contains(entityChristmasTree) || IsInCollectedItem(entityChristmasTree))
		{
			return false;
		}
		entityChristmasTree.UseDecoration(_reciepeId);
		AddInCollectedItem(entityChristmasTree);
		return true;
	}

	protected override void SetUIInfo(ref FeedUIResult _info)
	{
		_info.Receipes = base.targetJob.Settings.RecipeList;
	}

	protected override void InitReciept(List<ItemCraftData> _reciept)
	{
		base.getRecieptItems.Clear();
		SetAxis(_reciept.Count > 2);
		int num = -1;
		foreach (ItemCraftData item in _reciept)
		{
			ReceipeItem component = RecieptItems.getElement(++num, true).GetComponent<ReceipeItem>();
			int id = item.Item.id;
			component.Init(item.Item.Data.icon, EntityCategory.None, true, true, id, true);
			component.receipeCraftData = item;
			component.Draggable = Player.Current.Items.ItemCount(id) > 0;
		}
	}

	public override bool Open(EntityBase _entity)
	{
		EntityChristmasTree entityChristmasTree = _entity as EntityChristmasTree;
		if (entityChristmasTree == null)
		{
			return false;
		}
		if (base.Open(_entity))
		{
			Progressbar.FillAnimated(0f, entityChristmasTree.CompletePercentage);
			return true;
		}
		return false;
	}
}

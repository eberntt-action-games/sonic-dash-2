using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIMineTool : DragItemPrefab
{
	public UIMine Owner;

	private static UIMineTile previousTile;

	public EntityMineSettings.ToolLogic TargetTool { get; private set; }

	public void Init(EntityMineSettings.Tool _tool)
	{
		showCount = true;
		TargetTool = _tool.Logic;
		Init(_tool.ItemData.icon, Player.Current.Items.ItemCount(_tool.Item).ToString());
	}

	private new void OnEnable()
	{
		PlayerItems.OnGlobalItemsUpdate += OnItemsChanged;
	}

	private void OnDisable()
	{
		PlayerItems.OnGlobalItemsUpdate -= OnItemsChanged;
	}

	private void OnItemsChanged(int _id, int _count, GameObject _object, StatisticTag _tag)
	{
		if (TargetTool != null && _id == TargetTool.Settings.Item)
		{
			Init(TargetTool.Settings);
		}
	}

	public override void OnBeginDrag(PointerEventData _eventData)
	{
		if (Active)
		{
			UIMineTile.CurrentTile = null;
			previousTile = null;
			base.OnBeginDrag(_eventData);
		}
	}

	public override void OnDrag(PointerEventData eventData)
	{
		base.OnDrag(eventData);
		if (Active && Owner.IsInteractable && UIMineTile.CurrentTile != previousTile)
		{
			previousTile = UIMineTile.CurrentTile;
			EntityMine.Tile tile = ((!(previousTile != null)) ? null : previousTile.Target);
			if (tile != null && tile.IsVisible && TargetTool.CanBePlaced(tile))
			{
				EntityMine.Tile[] targets = TargetTool.GetTargets(Owner.Target, tile.X, tile.YLocal);
				Owner.SetHighlight(targets, UIMineTile.HighlightType.Available);
			}
			else if (tile != null && tile.IsVisible)
			{
				Owner.SetHighlight(new EntityMine.Tile[1] { tile }, UIMineTile.HighlightType.Unavailble);
			}
			else
			{
				Owner.HideHighlight();
			}
		}
	}

	public override void OnEndDrag(PointerEventData _eventData)
	{
		base.OnEndDrag(_eventData);
		if (!Active || !Owner.IsInteractable)
		{
			return;
		}
		Owner.HideHighlight();
		previousTile = null;
		if (UIMineTile.CurrentTile != null)
		{
			UIMineTile currentTile = UIMineTile.CurrentTile;
			UIMineTile.CurrentTile = null;
			if (currentTile != null)
			{
				UseTool(currentTile);
			}
		}
	}

	public void UseTool(UIMineTile _uiTile)
	{
		EntityMine.Tile tile = _uiTile.Target;
		if (!tile.IsVisible || !TargetTool.CanBePlaced(tile) || !TargetTool.IsUseable(tile))
		{
			return;
		}
		List<Item> list = new List<Item>();
		list.Add(new Item(TargetTool.Settings.ItemData, 1));
		Payment.PurchaseShortage(list, StatisticTag.RECIPE, delegate
		{
			if (!Owner.IsOpened)
			{
				Owner.Open(tile.Owner);
			}
			if (TargetTool.Use(tile))
			{
				Player.Current.Items.RemoveItem(TargetTool.Settings.Item, 1, _uiTile.gameObject, StatisticTag.RECIPE);
			}
		}, null, _uiTile.gameObject);
	}
}

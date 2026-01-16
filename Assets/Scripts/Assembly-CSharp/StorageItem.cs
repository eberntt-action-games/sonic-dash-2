using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine.EventSystems;

public class StorageItem : ClickableItemPrefab
{
	private Item _myItem;

	private EntityData entityData;

	public new void Init(Item item)
	{
		ItemData itemData = ItemDatabase.instance[item.id];
		entityData = null;
		_myItem = item;
		image.sprite = itemData.icon;
		int num = (int)item.Count - UINewFestivalInterface.Instance.ItemInListCount(item.Data);
		countText.text = num.ToString();
	}

	public void Init(EntityData entity)
	{
		_myItem = null;
		entityData = EntityDatabase.instance[entity.id];
		image.sprite = entityData.icon;
		int count = Player.Current.Entities.GetEntitiesInStorage(entityData.id).Count;
		countText.text = count.ToString();
	}

	protected override void ShowHint()
	{
		if (showHint)
		{
			if (_myItem != null)
			{
				GUIManager.Instance.GetWindow<UIItemHInt>().Init(_myItem);
			}
			else
			{
				GUIManager.Instance.GetWindow<UIItemHInt>().Init(entityData);
			}
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (UILoadGoods.Instance != null && UILoadGoods.Instance.isActiveAndEnabled)
		{
			UILoadGoods.Instance.SelectItem(_myItem.Data);
		}
		else
		{
			base.OnPointerDown(eventData);
		}
	}
}

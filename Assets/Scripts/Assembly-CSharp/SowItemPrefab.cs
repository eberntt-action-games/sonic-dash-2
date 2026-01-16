using System;
using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.EventSystems;

public class SowItemPrefab : DragItemPrefab, IPointerUpHandler, IEventSystemHandler
{
	[SerializeField]
	protected Transform itemCountTransform;

	[SerializeField]
	protected Animator sowItemAnim;

	[SerializeField]
	protected Animator sowItemDragAnim;

	[NonSerialized]
	public ItemCraftData receipeCraftData;

	private int resId;

	protected override void OnEnable()
	{
		base.OnEnable();
		StartCoroutine(AnimDelay());
	}

	private IEnumerator AnimDelay()
	{
		sowItemAnim.speed = 0f;
		if (sowItemDragAnim != null)
		{
			sowItemDragAnim.speed = 0f;
		}
		yield return null;
		float t = 0.12f * (float)index - 0.02f * (float)index * (float)index / 2f;
		yield return new WaitForSeconds(t);
		sowItemAnim.speed = 1f;
		if (sowItemDragAnim != null)
		{
			sowItemDragAnim.speed = 1f;
		}
	}

	protected override void ShowHint()
	{
		if (receipeCraftData != null && showHint)
		{
			if (category == EntityCategory.Factory || category == EntityCategory.Farm)
			{
				GUIManager.Instance.GetWindow<UIReceipeHint>().Init(receipeCraftData);
			}
			else
			{
				GUIManager.Instance.GetWindow<UIItemHInt>().Init(new Item(ItemDatabase.instance[resId], 0));
			}
		}
	}

	protected new void HideHint()
	{
		GUIManager.Instance.GetWindow<UIReceipeHint>().Close();
	}

	public void Init(ItemCraftData receipe, EntityCategory category, bool _active = true)
	{
		receipeCraftData = receipe;
		sowItemAnim.CrossFade("Stop", 0f);
		if (sowItemDragAnim != null)
		{
			sowItemDragAnim.CrossFade("Stop", 0f);
		}
		image.transform.localPosition = Vector3.zero;
		base.category = category;
		myId = receipe.Item.id;
		resId = receipe.Components.First().id;
		int id = ((category != EntityCategory.Animal && category != EntityCategory.Yard) ? myId : resId);
		ItemData itemData = ItemDatabase.instance[id];
		image.sprite = ItemDatabase.instance[id].icon;
		SetStartPosition();
		if (category == EntityCategory.Farm && itemData.Level > Player.Current.level)
		{
			Active = false;
			needLevelText.text = "lv" + itemData.Level;
			needLevelText.gameObject.SetActive(true);
			itemCountTransform.gameObject.SetActive(false);
			Discolor(false);
		}
		else
		{
			itemCountTransform.localPosition = new Vector3(-39f, 30f);
			countText.text = Player.Current.Items.ItemCount(id).ToString();
			countText.enabled = true;
			needLevelText.gameObject.SetActive(false);
			itemCountTransform.gameObject.SetActive(true);
			Active = _active;
			Discolor(_active);
		}
	}

	public void Init(Sprite basket, EntityCategory category, bool _active = true)
	{
		receipeCraftData = null;
		SetStartPosition();
		itemCountTransform.gameObject.SetActive(false);
		Discolor(_active);
		image.transform.localPosition = Vector3.zero;
		image.sprite = basket;
		base.category = category;
		myId = -1;
		needLevelText.gameObject.SetActive(false);
		Active = _active;
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		if (Active && myId > 0)
		{
			sowItemAnim.CrossFade("Play", 0f);
			if (sowItemDragAnim != null)
			{
				sowItemDragAnim.CrossFade("Play", 0f);
			}
		}
		HideHint();
		base.OnBeginDrag(eventData);
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		sowItemAnim.CrossFade("Stop", 0f);
		if (sowItemDragAnim != null)
		{
			sowItemDragAnim.CrossFade("Stop", 0f);
		}
		itemCountTransform.localPosition = new Vector3(-39f, 30f);
		base.OnEndDrag(eventData);
	}

	public override void OnDrag(PointerEventData eventData)
	{
		if (Active && category == EntityCategory.Farm)
		{
			countText.text = Player.Current.Items.ItemCount((category != EntityCategory.Animal && category != EntityCategory.Yard) ? myId : resId).ToString();
		}
		base.OnDrag(eventData);
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (!isDrug)
		{
			ShowHint();
		}
	}
}

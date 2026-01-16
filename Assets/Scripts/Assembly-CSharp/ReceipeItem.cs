using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ReceipeItem : DragItemPrefab
{
	protected EntityBusiness entity;

	public ItemCraftData receipeCraftData;

	[SerializeField]
	protected Image lockImage;

	[SerializeField]
	protected GameObject decor;

	[SerializeField]
	protected Animator sowItemAnim;

	[SerializeField]
	protected Animator sowItemDragAnim;

	protected override void Discolor(bool key)
	{
		lockImage.enabled = !key;
		decor.SetActive(key);
		base.Discolor(key);
	}

	protected override void SetStartPosition()
	{
		lockImage.transform.rotation = Quaternion.identity;
		base.SetStartPosition();
	}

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

	public void Init(Sprite basket, EntityBase _entity, ItemCraftData receipe, bool _active = true, int itemId = -1, bool _showHint = false)
	{
		if (sowItemAnim != null)
		{
			sowItemAnim.CrossFade("Stop", 0f);
		}
		if (sowItemDragAnim != null)
		{
			sowItemDragAnim.CrossFade("Stop", 0f);
		}
		showHint = _showHint;
		entity = _entity as EntityBusiness;
		receipeCraftData = receipe;
		showCount = (_entity.EntityData.Category == EntityCategory.Garbage || _entity.EntityData.Category == EntityCategory.Farm || _entity.EntityData.Category == EntityCategory.Clicker || _entity.EntityData.Category == EntityCategory.Plant) && _active;
		countText.color = Color.white;
		Init(basket, _entity.EntityData.Category, showCount, _active, itemId, showHint);
		SetStartPosition();
	}

	protected override void ShowHint()
	{
		if (showHint && (category == EntityCategory.Factory || category == EntityCategory.House || category == EntityCategory.Farm || category == EntityCategory.None || category == EntityCategory.Administration))
		{
			GUIManager.Instance.GetWindow<UIReceipeHint>().Init(receipeCraftData);
		}
		else
		{
			base.ShowHint();
		}
	}

	protected override void HideHint()
	{
		GUIManager.Instance.GetWindow<UIReceipeHint>().Close();
		GUIManager.Instance.GetWindow<UIItemHInt>().Close();
	}

	public override void OnDrag(PointerEventData eventData)
	{
		base.OnDrag(eventData);
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		if (Active && showCount && Draggable)
		{
			ActiveBG(false);
			sowItemAnim.CrossFade("Play", 0f);
			if (sowItemDragAnim != null)
			{
				sowItemDragAnim.CrossFade("Play", 0f);
			}
		}
		base.OnBeginDrag(eventData);
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		if (Active && Draggable)
		{
			if (receipeCraftData != null)
			{
			}
			sowItemAnim.CrossFade("Stop", 0f);
			if (sowItemDragAnim != null)
			{
				sowItemDragAnim.CrossFade("Stop", 0f);
			}
			base.OnEndDrag(eventData);
		}
	}
}

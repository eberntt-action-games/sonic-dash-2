using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragItemPrefab : ClickableItemPrefab, IBeginDragHandler, IDragHandler, IEndDragHandler, IEventSystemHandler
{
	[SerializeField]
	protected Image bg;

	[SerializeField]
	protected Transform myTransform;

	[SerializeField]
	protected Transform dragParentTransform;

	[SerializeField]
	protected Text needLevelText;

	protected bool showCount;

	protected EntityCategory category;

	protected bool Active = true;

	public bool Draggable = true;

	public bool isDrug;

	protected Canvas myCanvas;

	private Action ActionOnDrag;

	private static Color White = Color.white;

	private static Color Yellow = new Color(1f, 50f / 51f, 4f / 15f, 1f);

	private static Color Red = new Color(1f, 0.32156864f, 0.24313726f, 1f);

	protected override void Awake()
	{
		base.Awake();
		if (dragParentTransform == null)
		{
			dragParentTransform = myTransform.parent;
		}
	}

	public void ActiveBG(bool key)
	{
		if (bg != null)
		{
			bg.gameObject.SetActive(key);
		}
	}

	public void SetActive(bool _isActive)
	{
		Active = _isActive;
		Discolor(_isActive);
	}

	protected virtual void Discolor(bool key)
	{
		SpriteToggle component = bg.GetComponent<SpriteToggle>();
		if (component != null)
		{
			component.Active = key;
		}
		image.material = ((!key) ? Materials.Get(MaterialType.Grayscale) : null);
		bg.material = ((!key) ? Materials.Get(MaterialType.Grayscale) : null);
	}

	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		if (Active && Draggable)
		{
			HideHint();
			countText.enabled = false;
			isDrug = true;
			image.transform.SetParent(dragParentTransform, true);
			image.transform.SetAsLastSibling();
			if (UIEventManager.onReciepeDragStart != null)
			{
				UIEventManager.onReciepeDragStart(myId);
			}
		}
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
		if (Active && Draggable)
		{
			image.transform.SetAsLastSibling();
			Vector2 localPoint;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(myCanvas.transform as RectTransform, Input.mousePosition, myCanvas.worldCamera, out localPoint);
			image.transform.position = myCanvas.transform.TransformPoint(localPoint);
			ActionOnDrag.Execute();
		}
	}

	public virtual void OnEndDrag(PointerEventData eventData)
	{
		if (showCount)
		{
			countText.enabled = true;
		}
		ReceiptDragEnd(eventData);
	}

	protected void ReceiptDragEnd(PointerEventData eventData)
	{
		image.transform.SetParent(myTransform, true);
		image.transform.localPosition = Vector3.zero;
		image.transform.SetAsLastSibling();
		MinIcon();
		bool isCanceled = eventData == null || (eventData.position - eventData.pressPosition).magnitude < 64f;
		if (UIEventManager.onReciepeDragEnd != null && eventData != null)
		{
			UIEventManager.onReciepeDragEnd(base.ItemId, isCanceled);
		}
		if (UIEventManager.onAfterReciepeDragEnd != null && eventData != null)
		{
			UIEventManager.onAfterReciepeDragEnd(base.ItemId, isCanceled);
		}
		UIFeedBase uIFeedBase = null;
		UIFeedBase[] componentsInParent = GetComponentsInParent<UIFeedBase>();
		foreach (UIFeedBase uIFeedBase2 in componentsInParent)
		{
			if (uIFeedBase2.IsOpened || uIFeedBase2.isClosing)
			{
				uIFeedBase = uIFeedBase2;
				break;
			}
		}
		if (uIFeedBase == null || !uIFeedBase.IsCollected)
		{
			ActiveBG(true);
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		myCanvas = UIMainInterface.MainInterface.myCanvas;
		MaximazeIcon();
		if (showHint)
		{
			ShowHint();
		}
		AudioController.Play("tap");
	}

	protected virtual void OnEnable()
	{
		SetStartPosition();
	}

	protected virtual void SetStartPosition()
	{
		image.transform.SetParent(myTransform, true);
		image.transform.SetSiblingIndex(1);
		isDrug = false;
		ActiveBG(true);
		MinIcon();
		image.transform.localPosition = Vector3.zero;
	}

	public override void Init(int id, int count, int need, bool _showCount = false)
	{
		ActionOnDrag = null;
		Active = true;
		SetStartPosition();
		showCount = _showCount;
		base.Init(id, count, need, _showCount);
	}

	public void Init(Sprite basket, EntityCategory category, bool _showCount = false, bool _active = true, int itemId = -1, bool _showHint = false)
	{
		ActionOnDrag = null;
		myId = itemId;
		Discolor(_active);
		image.transform.localPosition = Vector3.zero;
		image.sprite = basket ?? image.sprite;
		this.category = category;
		Active = _active;
		showHint = _showHint;
		needLevelText.gameObject.SetActive(!_active);
		if (!_active)
		{
			needLevelText.text = itemId.ToString();
		}
		showCount = _showCount;
		countText.enabled = _showCount;
		if (_showCount)
		{
			int num = Player.Current.Items.ItemCount(itemId);
			if (this.category == EntityCategory.Farm && num == 0 && EntityFarm.IsAllSpent(itemId))
			{
				countText.text = "1";
				countText.color = GUIItem.WarningColor;
			}
			else
			{
				countText.text = num.ToString();
			}
		}
	}

	public void Init(Sprite basket, EntityCategory category, int itemCount, int itemId = -1, bool _showCount = false)
	{
		ActionOnDrag = delegate
		{
			countText.text = Player.Current.Items.ItemCount(itemId).ToString();
		};
		myId = itemId;
		Discolor(true);
		image.transform.localPosition = Vector3.zero;
		image.sprite = basket ?? image.sprite;
		this.category = category;
		needLevelText.enabled = false;
		Active = true;
		showCount = _showCount;
		countText.text = itemCount.ToString();
		countText.enabled = showCount;
	}

	public void Init(Sprite basket, EntityCategory category, int need, int count, int itemId, bool _showCount = false)
	{
		ActionOnDrag = null;
		myId = itemId;
		Discolor(true);
		image.transform.localPosition = Vector3.zero;
		image.sprite = basket ?? image.sprite;
		this.category = category;
		needLevelText.enabled = false;
		Active = true;
		countText.text = string.Format("{1}/{0}", need, count);
		showCount = _showCount;
		countText.enabled = showCount;
		if (count >= need)
		{
			countText.color = GUIItem.GoodColor;
		}
		else
		{
			countText.color = GUIItem.BadColor;
		}
	}
}

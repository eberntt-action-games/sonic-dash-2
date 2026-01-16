using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIItemHInt : WindowBase, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	protected Text descriptionText;

	[SerializeField]
	protected Button ShowButton;

	[SerializeField]
	protected Image bg;

	[SerializeField]
	protected Text titleText;

	[SerializeField]
	protected RectTransform hintTransform;

	[SerializeField]
	private Transform hintBG;

	[SerializeField]
	protected GUIList componentsItems;

	private WindowBase _owner;

	private Canvas _myCanvas;

	private WindowBase owner
	{
		get
		{
			return _owner;
		}
		set
		{
			if (_owner != null)
			{
				_owner.OnThisClosed -= base.Close;
			}
			_owner = value;
			if (_owner != null)
			{
				_owner.OnThisClosed += base.Close;
			}
		}
	}

	internal void Init(Item myItem)
	{
		if (!(myItem == null) && myItem.Data.Category != ItemCategory.Currency && (base.IsOpened || Open()))
		{
			titleText.enabled = true;
			titleText.text = myItem.name.CapitalLocalize();
			descriptionText.text = (myItem.name + "_info").Localize();
			descriptionText.enabled = true;
			bg.enabled = true;
			componentsItems.Clear();
			ShowButton.gameObject.SetActive((GameCamera.GetRestrictions() & GameCamera.Restrictions.UI) == 0);
			ShowButton.onClick.RemoveAllListeners();
			ShowButton.onClick.AddListener(delegate
			{
				ShowItem(myItem);
			});
			OnInit();
		}
	}

	internal void Init(EntityData entity)
	{
		if (!(entity == null) && (base.IsOpened || Open()))
		{
			titleText.enabled = true;
			titleText.text = entity.name.CapitalLocalize();
			if (entity.Category == EntityCategory.House)
			{
				descriptionText.enabled = false;
			}
			else
			{
				descriptionText.text = (entity.name + "_info").Localize();
				descriptionText.enabled = true;
			}
			bg.enabled = true;
			componentsItems.Clear();
			ShowButton.gameObject.SetActive(false);
			OnInit();
		}
	}

	private void OnInit()
	{
		owner = GUIElement<WindowBase>.Opened.Find((WindowBase _base) => (_base.Settings & WindowSettings.Secondary) == 0);
		base.transform.SetAsLastSibling();
		SetPosition();
		base.transform.position = hintTransform.localPosition;
	}

	private void ShowItem(Item item)
	{
		GUIManager.Instance.CloseAllWindows();
		Close();
		item.ShowProducerDefault();
	}

	private void Close(List<RaycastResult> _raycastResults, PointerEventData _pointerEventData)
	{
		if (_pointerEventData.eligibleForClick && (_pointerEventData.pointerPress == null || !_pointerEventData.pointerPress.transform.IsChildOf(base.transform)))
		{
			Close();
		}
	}

	public override void OnClose()
	{
		owner = null;
		descriptionText.enabled = false;
		bg.enabled = false;
		componentsItems.Clear();
		ShowButton.gameObject.SetActive(false);
		base.OnClose();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		Close();
	}

	protected override void Awake()
	{
		_myCanvas = UIMainInterface.MainInterface.myCanvas;
		base.Awake();
	}

	public void SetPosition()
	{
		Vector2 localPoint;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_myCanvas.transform as RectTransform, Input.mousePosition, _myCanvas.worldCamera, out localPoint);
		localPoint = _myCanvas.transform.TransformPoint(localPoint);
		Vector2 localPoint2;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(GUIManager.Canvas.transform as RectTransform, Input.mousePosition, GUIManager.Canvas.worldCamera, out localPoint2);
		float x = ((!(localPoint2.x < -280f)) ? 1.25f : (-0.25f));
		float y = ((!(localPoint2.y > -30f)) ? 0f : 0.8f);
		hintTransform.pivot = new Vector2(x, y);
		hintTransform.transform.localPosition = localPoint;
	}
}

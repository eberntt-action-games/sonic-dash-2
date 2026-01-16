using System;
using System.Collections;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemDragger : MonoBehaviour
{
	protected Canvas myCanvas;

	public Action<PointerEventData> OnDragEnd;

	public Item Item { get; set; }

	public bool IsDrag { get; set; }

	protected void Awake()
	{
		myCanvas = UIMainInterface.MainInterface.myCanvas;
	}

	public void Init(int itemId, PointerEventData pointerEventData)
	{
		base.gameObject.SetActive(true);
		Vector3 worldPoint;
		RectTransformUtility.ScreenPointToWorldPointInRectangle(myCanvas.transform as RectTransform, Input.mousePosition, myCanvas.worldCamera, out worldPoint);
		base.transform.position = worldPoint;
		Item = new Item(itemId, 1);
		Image component = base.gameObject.GetComponent<Image>();
		component.sprite = Item.Data.icon;
		component.transform.localScale = Vector3.one;
		IsDrag = true;
		StartCoroutine(OnDrag(pointerEventData));
	}

	public virtual IEnumerator OnDrag(PointerEventData eventData)
	{
		while (IsDrag)
		{
			yield return null;
			base.transform.SetAsLastSibling();
			Vector2 pos;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(myCanvas.transform as RectTransform, Input.mousePosition, myCanvas.worldCamera, out pos);
			base.transform.position = myCanvas.transform.TransformPoint(pos);
			if (!Input.GetMouseButton(0))
			{
				OnPointerUp(eventData);
			}
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (IsDrag)
		{
			IsDrag = false;
			base.gameObject.SetActive(false);
			if (OnDragEnd != null)
			{
				OnDragEnd(eventData);
			}
		}
	}
}

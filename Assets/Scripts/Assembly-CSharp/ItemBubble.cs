using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemBubble : TextBubble
{
	[SerializeField]
	private Image icon;

	[SerializeField]
	private Transform panesTransform;

	internal void Set(float bonus, Sprite sprite)
	{
		icon.sprite = sprite;
		Set(bonus);
		panesTransform.localPosition = new Vector3(-1.5f, 0f, 0f);
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(OnReciepeDragEnd));
	}

	private void OnEnable()
	{
		GameCamera.instance.onDragEnd += OnDragEnd;
	}

	private void OnDisable()
	{
		GameCamera.instance.onDragEnd -= OnDragEnd;
	}

	private void OnDragEnd()
	{
		GameCamera.instance.onDragEnd -= OnDragEnd;
		Transform transform = ((!(base.transform.parent != null)) ? null : base.transform.parent.parent);
		if (transform != null)
		{
			Bubbles.Hide(transform, base.transform.parent.name);
		}
	}

	public void SetReciept(int count, Sprite sprite)
	{
		panesTransform.localPosition = new Vector3(0f, 0.5f, 0f);
		GameCamera.instance.onDragEnd -= OnDragEnd;
		icon.sprite = sprite;
		Set(count.ToString());
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(OnReciepeDragEnd));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Combine(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(OnReciepeDragEnd));
	}

	private void OnReciepeDragEnd(int _receipeId, bool _isCanceled)
	{
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(OnReciepeDragEnd));
		if (this != null && base.transform.parent != null)
		{
			Bubbles.Hide(base.transform.parent.GetComponent<BubbleGroup>());
		}
	}
}

using System;
using UnityEngine.EventSystems;

public class BubbleButton : Bubble, IPointerClickHandler, IClickable, IEventSystemHandler
{
	public Action onClick;

	public void OnTap()
	{
		if (onClick != null)
		{
			onClick();
			return;
		}
		MapObject componentInParent = GetComponentInParent<MapObject>();
		if (componentInParent != null)
		{
			componentInParent.SendMessage("OnTap");
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		OnTap();
	}
}

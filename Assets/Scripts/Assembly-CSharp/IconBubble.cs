using System;
using UnityEngine;
using UnityEngine.UI;

public class IconBubble : BubbleButton
{
	[SerializeField]
	private SpriteRenderer icon;

	[SerializeField]
	private Image iconGui;

	public void Set(Sprite _icon, Action _onConfirm)
	{
		if (icon != null)
		{
			icon.sprite = _icon;
		}
		if (iconGui != null)
		{
			iconGui.sprite = _icon;
		}
		onClick = _onConfirm;
	}

	public void Confirm()
	{
		OnTap();
	}

	public override void SetRotation(float _angleDegrees)
	{
		Transform transform = base.transform;
		Transform transform2 = ((!(icon != null)) ? iconGui.transform : icon.transform);
		if (transform != transform2)
		{
			transform.localRotation = Quaternion.Euler(0f, 0f, 0f - _angleDegrees);
			transform2.localRotation = Quaternion.Euler(0f, 0f, _angleDegrees);
		}
	}
}

using System;
using UnityEngine;
using UnityEngine.UI;

public class UIPortOrderItem : GUIItem
{
	[SerializeField]
	private Button button;

	[SerializeField]
	private Text label;

	[SerializeField]
	private Image icon;

	[SerializeField]
	private Image box;

	[SerializeField]
	private Image top;

	[SerializeField]
	private Image list;

	[SerializeField]
	private TweenAlpha topAlphaTweener;

	[SerializeField]
	private TweenScale checkMarkScaleTweener;

	private Action<int, UIPortOrderItem> onClick;

	public bool done;

	private void Awake()
	{
		button.onClick.AddListener(delegate
		{
			if (onClick != null)
			{
				onClick(index, this);
			}
		});
		checkMarkScaleTweener.duration = 0.2f;
		checkMarkScaleTweener.method = UITweener.Method.BounceIn;
		topAlphaTweener.duration = 0.2f;
	}

	public void Set(bool active, bool opened = false, bool highlighted = false, Sprite icon = null, int amount = 1, Action<int, UIPortOrderItem> onClick = null)
	{
		if (!active)
		{
			base.gameObject.SetActive(false);
			return;
		}
		base.gameObject.SetActive(true);
		label.text = amount.ToString();
		if (opened)
		{
			Complete();
		}
		else
		{
			if (done)
			{
				Done();
				return;
			}
			done = false;
			label.enabled = true;
			list.enabled = true;
			this.icon.enabled = true;
			topAlphaTweener.PlayReverse();
			checkMarkScaleTweener.PlayReverse();
		}
		this.icon.sprite = icon;
		this.onClick = onClick;
	}

	public void Complete()
	{
		label.enabled = true;
		list.enabled = true;
		icon.enabled = true;
		topAlphaTweener.PlayReverse();
		checkMarkScaleTweener.PlayForward();
	}

	public void Done()
	{
		done = true;
		topAlphaTweener.PlayForward();
		checkMarkScaleTweener.PlayReverse();
		label.enabled = false;
		list.enabled = false;
		icon.enabled = false;
	}

	public void Highlight()
	{
	}
}

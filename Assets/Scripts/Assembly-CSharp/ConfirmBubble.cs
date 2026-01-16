using System;
using UnityEngine;

public class ConfirmBubble : Bubble
{
	[SerializeField]
	private BubbleButton confirmButton;

	[SerializeField]
	private BubbleButton cancelButton;

	private Action onConfirm;

	private Action onCancel;

	public void Set(Action onConfirm, Action onCancel)
	{
		this.onConfirm = onConfirm;
		this.onCancel = onCancel;
	}

	public void Confirm()
	{
		onConfirm.Execute();
	}

	public void Cancel()
	{
		onCancel.Execute();
	}
}

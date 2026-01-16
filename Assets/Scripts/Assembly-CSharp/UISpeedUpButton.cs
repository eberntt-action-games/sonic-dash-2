using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using JetBrains.Annotations;
using UnityEngine;

public class UISpeedUpButton : MonoBehaviour
{
	public static List<UISpeedUpButton> Visible = new List<UISpeedUpButton>(4);

	public static Action OnShow;

	public static Action OnHide;

	public WindowBase[] TargetWindows;

	[SerializeField]
	private byte index;

	private static readonly EntityBase[] nullList = new EntityBase[0];

	public static UISpeedUpButton Current
	{
		get
		{
			UISpeedUpButton uISpeedUpButton = Visible.First();
			foreach (UISpeedUpButton item in Visible)
			{
				if (uISpeedUpButton != null && item != null && item.index > uISpeedUpButton.index)
				{
					uISpeedUpButton = item;
				}
			}
			return uISpeedUpButton;
		}
	}

	[NotNull]
	public EntityBase[] GetTargets()
	{
		for (int num = TargetWindows.Length - 1; num >= 0; num--)
		{
			if (TargetWindows[num].IsOpened)
			{
				ITargetedWindow targetedWindow = TargetWindows[num] as ITargetedWindow;
				if (targetedWindow != null)
				{
					EntityBase[] targets = targetedWindow.GetTargets();
					if (targets != null && targets.Length > 0)
					{
						return targets;
					}
				}
			}
		}
		return nullList;
	}

	public static bool GotTarget(params EntityBase[] _list)
	{
		if (Current == null)
		{
			return false;
		}
		EntityBase[] targets = Current.GetTargets();
		for (int num = _list.Length - 1; num >= 0; num--)
		{
			if (targets.Contains(_list[num]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool GotTarget(params iComponentData[] _list)
	{
		if (Current == null)
		{
			return false;
		}
		EntityBase[] targets = Current.GetTargets();
		for (int num = _list.Length - 1; num >= 0; num--)
		{
			if (targets.Contains(_list[num].Entity))
			{
				return true;
			}
		}
		return false;
	}

	private void OnValidate()
	{
		TargetWindows = GetComponentsInParent<WindowBase>(true);
	}

	private void OnEnable()
	{
		Visible.Add(this);
		this.CallTimeout(OnShow.Execute, 0.1f);
	}

	private void OnDisable()
	{
		Visible.Remove(this);
		OnHide.Execute();
	}
}

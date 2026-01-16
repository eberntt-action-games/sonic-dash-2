using System;
using Foranj.SDK;
using Foranj.SDK.Tools;
using UnityEngine;

public static class AreaBubbleCreator
{
	[RuntimeInitializeOnLoadMethod]
	private static void Init()
	{
		Player.OnBeforeLoad += HideAll;
		Area.OnTimerBegin = (Action<Area>)Delegate.Combine(Area.OnTimerBegin, new Action<Area>(PutTimer));
		Area.OnTimerEnd = (Action<Area>)Delegate.Combine(Area.OnTimerEnd, new Action<Area>(PutFinishedIcon));
		Area.OnGlobalUnlocked += RefreshIcons;
	}

	private static void HideAll(Player _player, bool _b)
	{
		if (AreaManager.instance == null)
		{
			return;
		}
		foreach (Area area in AreaManager.instance.Areas)
		{
			RefreshIcons(area, true);
		}
	}

	private static void PutTimer(Area _area)
	{
		Bubbles.ShowCustom(Bubbles.GetBubbleNode(_area.Transform), "timer", Bubbles.BClock());
	}

	private static void PutFinishedIcon(Area _area)
	{
		Bubbles.ShowCustom(Bubbles.GetBubbleNode(_area.Transform), "timer", Bubbles.BIcon(Bubbles.GetSprite(Icons.area)));
	}

	private static void RefreshIcons(Area _area, bool _b)
	{
		if (_b)
		{
			Bubbles.HideAll(Bubbles.GetBubbleNode(_area.Transform));
		}
		else if (AreaManager.instance.AreasInProgress.Contains(_area) && _area.UnlockFinishTime < Clocks.time)
		{
			PutFinishedIcon(_area);
		}
	}
}

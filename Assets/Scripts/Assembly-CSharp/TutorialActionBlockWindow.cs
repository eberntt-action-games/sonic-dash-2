using System.Collections.Generic;
using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;

public class TutorialActionBlockWindow : TutorialAction
{
	public new const string Name = "Windows/Block";

	[TypeSerialisedFilter(typeof(WindowBase), false)]
	public TypeSerialized[] Types;

	public StringLocale BlockText;

	private static Dictionary<WindowBase, List<TutorialActionBlockWindow>> blockers = new Dictionary<WindowBase, List<TutorialActionBlockWindow>>();

	protected override void Begin()
	{
		UnlockWindows();
		if (Types.Length > 0)
		{
			base.Root.OnStopEvent += OnTutorialEnd;
			for (int num = Types.Length - 1; num >= 0; num--)
			{
				WindowBase window = GUIManager.Instance.GetWindow(Types[num]);
				List<TutorialActionBlockWindow> value;
				if (!blockers.TryGetValue(window, out value))
				{
					value = new List<TutorialActionBlockWindow>();
					window.CanOpen += CanOpen;
					blockers.Add(window, value);
				}
				value.Add(this);
			}
		}
		Complete();
	}

	private void UnlockWindows()
	{
		base.Root.OnStopEvent -= OnTutorialEnd;
		List<WindowBase> list = null;
		foreach (KeyValuePair<WindowBase, List<TutorialActionBlockWindow>> blocker in blockers)
		{
			for (int num = blocker.Value.Count - 1; num >= 0; num--)
			{
				TutorialActionBlockWindow tutorialActionBlockWindow = blocker.Value[num];
				if (tutorialActionBlockWindow.Root == base.Root)
				{
					blocker.Value.RemoveAt(num);
				}
			}
			if (blocker.Value.Count == 0)
			{
				if (list == null)
				{
					list = new List<WindowBase>(blockers.Count);
				}
				list.Add(blocker.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (WindowBase item in list)
		{
			item.CanOpen -= CanOpen;
			blockers.Remove(item);
		}
	}

	private static bool CanOpen(WindowBase _wnd)
	{
		TutorialActionBlockWindow tutorialActionBlockWindow = blockers[_wnd].First();
		SoaringText.instance.Init(tutorialActionBlockWindow.BlockText);
		return false;
	}

	private void OnTutorialEnd(ITutorialStageController _tutorialStageController)
	{
		List<TutorialActionBlockWindow> list = null;
		foreach (KeyValuePair<WindowBase, List<TutorialActionBlockWindow>> blocker in blockers)
		{
			foreach (TutorialActionBlockWindow item in blocker.Value)
			{
				if (object.ReferenceEquals(item.Root, _tutorialStageController))
				{
					if (list == null)
					{
						list = new List<TutorialActionBlockWindow>();
					}
					list.Add(item);
				}
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (TutorialActionBlockWindow item2 in list)
		{
			item2.UnlockWindows();
		}
	}
}

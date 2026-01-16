using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionBlockEntity : TutorialAction
{
	public enum Mode
	{
		Block = 0,
		Unblock = 1,
		Clear = 2
	}

	public new const string Name = "Entities/Block";

	public Mode BlockMode;

	private static Dictionary<ITutorialStageController, List<ComponentMapObjectData>> Maps = new Dictionary<ITutorialStageController, List<ComponentMapObjectData>>();

	protected override void Begin()
	{
		base.Root.OnStopEvent -= OnStop;
		base.Root.OnStopEvent += OnStop;
		List<ComponentMapObjectData> orNew = Maps.GetOrNew(base.Root);
		foreach (EntityBase target in Owner.Targets)
		{
			ComponentMapObjectData data = target.GetData<ComponentMapObjectData>();
			if (data != null)
			{
				orNew.Add(data);
				switch (BlockMode)
				{
				case Mode.Block:
					data.IsClickableSet((Object)base.Root, false, 25);
					break;
				case Mode.Unblock:
					data.IsClickableSet((Object)base.Root, true, 25);
					break;
				case Mode.Clear:
					data.IsClickableReset((Object)base.Root);
					break;
				}
			}
		}
		Complete();
	}

	private static void OnStop(ITutorialStageController _tutorialStageController)
	{
		_tutorialStageController.OnStopEvent -= OnStop;
		List<ComponentMapObjectData> orDefault = Maps.GetOrDefault(_tutorialStageController);
		if (orDefault == null)
		{
			return;
		}
		foreach (ComponentMapObjectData item in orDefault)
		{
			item.IsClickableReset((Object)_tutorialStageController);
		}
		Maps.Remove(_tutorialStageController);
	}
}

using System;
using Foranj.SDK.Entities;
using UnityEngine;

public class TutorialPrefabJobCollect : TutorialPrefabJobAction
{
	public new const string Name = "Entities/JobCollectDrop";

	private Action checkEvent;

	protected override void Subscribe(Action _callThis)
	{
		Item = null;
		checkEvent = _callThis;
		ComponentJobQueueData.OnGlobalDropsClaimed += Callback;
	}

	protected override void Unsubscribe()
	{
		ComponentJobQueueData.OnGlobalDropsClaimed -= Callback;
	}

	private void Callback(ComponentJobQueueData _componentJobQueueData)
	{
		checkEvent();
	}

	protected override bool CheckComplete(ComponentJobQueueData _job)
	{
		return !_job.GotDrop();
	}

	protected override void ShowTapArrow()
	{
		AddStage<TutorialActionExecute>().Action = delegate
		{
			FloatingGUI.Hide(base.Root);
			EntityBase entityBase = Owner.Targets.First();
			if (!(entityBase == null))
			{
				if (entityBase.BubbleNode.childCount > 0)
				{
					FloatingGUI.ArrowShow(base.Root, entityBase.BubbleNode, Vector2.up);
				}
				else
				{
					FloatingGUI.ArrowShow(base.Root, entityBase, Vector2.up);
				}
			}
		};
	}
}

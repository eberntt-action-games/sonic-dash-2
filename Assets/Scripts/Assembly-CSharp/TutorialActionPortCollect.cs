using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionPortCollect : TutorialAction
{
	public new const string Name = "Behaviour/EntityPort/PortCollect";

	private EntityPort target;

	protected override void Begin()
	{
		target = (EntityPort)Owner.Targets.Find((EntityBase t) => t is EntityPort);
		if (target == null)
		{
			Debug.LogError("No ports found");
			Complete();
		}
		else if (!target.IsAllCompleted() || target.IsCollected)
		{
			Complete();
		}
		else
		{
			target.OnRewardTaken += base.Complete;
		}
	}

	protected override void End()
	{
		if (target != null)
		{
			target.OnRewardTaken -= base.Complete;
			target = null;
		}
	}
}

using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionStartShip : TutorialAction
{
	public new const string Name = "Behaviour/EntityPort/StartShip";

	private EntityPort targetPort;

	protected override void Begin()
	{
		targetPort = (EntityPort)Owner.Targets.Find((EntityBase t) => t is EntityPort);
		if (targetPort == null)
		{
			Debug.Log("Port is not found!");
			Complete();
		}
		else
		{
			targetPort.ForceStart();
			targetPort.OnShipReturn += base.Complete;
		}
	}

	protected override void End()
	{
		if (targetPort != null)
		{
			targetPort.OnShipReturn -= base.Complete;
		}
	}
}

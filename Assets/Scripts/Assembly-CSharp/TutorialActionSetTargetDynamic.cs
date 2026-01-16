using System.Collections.Generic;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionSetTargetDynamic : TutorialAction
{
	public new const string Name = "Targets/SetTargetDynamic";

	public StringHashed TargetName = "testTarget";

	public bool WaitToAppear = true;

	public bool ApplyArrow;

	[ConditionVisible("ApplyArrow", "true")]
	public Vector3 Side = Vector3.zero;

	[ConditionVisible("ApplyArrow", "true")]
	public float ArrowRotation;

	public bool AutoUpdate;

	private List<DynamicTarget> found;

	protected override void Begin()
	{
		base.Root.OnStopEvent -= TrueEnd;
		Owner.Targets.Clear();
		Owner.UITargets.Clear();
		GameCamera.UpdateRestrictions();
		DynamicTarget.OnEnabled += CheckTargets;
		DynamicTarget.OnDisabled += ReCheckTargets;
		if (TargetName.Value == string.Empty || CheckTargets() || !WaitToAppear)
		{
			Complete();
		}
	}

	protected override void End()
	{
		if (AutoUpdate)
		{
			base.Root.OnStopEvent += TrueEnd;
			return;
		}
		DynamicTarget.OnEnabled -= CheckTargets;
		DynamicTarget.OnDisabled -= ReCheckTargets;
	}

	private void TrueEnd(ITutorialStageController _tutorialStageController)
	{
		_tutorialStageController.OnStopEvent -= TrueEnd;
		DynamicTarget.OnEnabled -= CheckTargets;
		DynamicTarget.OnDisabled -= ReCheckTargets;
		FloatingGUI.Hide(_tutorialStageController);
	}

	private void CheckTargets(DynamicTarget _dynamicTarget)
	{
		CheckTargets();
	}

	private void ReCheckTargets(DynamicTarget _dynamicTarget)
	{
		if (found != null && found.Contains(_dynamicTarget))
		{
			CheckTargets();
		}
	}

	private bool CheckTargets()
	{
		found = DynamicTarget.Find(TargetName);
		FloatingGUI.Hide(base.Root);
		if (found != null && found.Count > 0)
		{
			if (ApplyArrow)
			{
				DynamicTarget dynamicTarget = found.First();
				FloatingGUI.ArrowShow(base.Root, dynamicTarget.transform, Side, ArrowRotation);
			}
			Owner.Targets.Clear();
			Owner.UITargets.Clear();
			foreach (DynamicTarget item in found)
			{
				EntityView component = item.GetComponent<EntityView>();
				if (component != null)
				{
					Owner.Targets.Add(component.Entity);
				}
				else
				{
					Owner.UITargets.Add(item.gameObject);
				}
			}
			GameCamera.UpdateRestrictions();
			Complete();
			return true;
		}
		return false;
	}
}

using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionMovePath : TutorialAction
{
	public new const string Name = "Visual/MoveUnitPath";

	public BezierPath Path;

	[Tooltip("Перемещать лишь первую найденную цель")]
	public bool FirstTargetOnly = true;

	[Tooltip("Ждать ли пока Юнит дойдет до точки.")]
	public bool WaitForComplete = true;

	private List<Unit> waitList = new List<Unit>();

	protected override void Begin()
	{
		if (Path == null)
		{
			Debug.LogError("Path not specified!");
			Complete();
			return;
		}
		waitList.Clear();
		foreach (EntityBase target in Owner.Targets)
		{
			if (Move(target.ViewGameObject) && FirstTargetOnly)
			{
				if (!WaitForComplete)
				{
					Complete();
				}
				return;
			}
		}
		foreach (GameObject uITarget in Owner.UITargets)
		{
			if (Move(uITarget) && FirstTargetOnly)
			{
				if (!WaitForComplete)
				{
					Complete();
				}
				return;
			}
		}
		if (!WaitForComplete)
		{
			Complete();
		}
	}

	private bool Move(GameObject _object)
	{
		Unit componentInChildren = _object.GetComponentInChildren<Unit>();
		if (componentInChildren == null)
		{
			return false;
		}
		componentInChildren.OnStop += StopChecker;
		waitList.Add(componentInChildren);
		componentInChildren.Move(Path);
		return true;
	}

	private void StopChecker(Unit _caller)
	{
		_caller.OnStop -= StopChecker;
		waitList.Remove(_caller);
		if (waitList.Count == 0)
		{
			Complete();
		}
	}
}

using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionMove : TutorialAction
{
	public new const string Name = "Visual/MoveUnit";

	[VectorPositioner]
	public Vector3 Target;

	[Tooltip("Размер зоны в точке назначения, в пределах которой Юнит будет перемещаться. Если оставить ноль - будет стоять на месте.")]
	public Vector2 AreaSize = Vector3.zero;

	[Tooltip("Перемещать лишь первую найденную цель")]
	public bool FirstTargetOnly = true;

	[Tooltip("Ждать ли пока Юнит дойдет до точки.")]
	public bool WaitForComplete = true;

	private List<Unit> waitList = new List<Unit>();

	protected override void Begin()
	{
		waitList.Clear();
		foreach (EntityBase target in Owner.Targets)
		{
			TutorialActionMoveReactor tutorialActionMoveReactor = target as TutorialActionMoveReactor;
			if (tutorialActionMoveReactor != null)
			{
				tutorialActionMoveReactor.TutorialMoveBegin();
			}
			if (Move(target.ViewGameObject) && FirstTargetOnly)
			{
				TryComplete();
				return;
			}
		}
		foreach (GameObject uITarget in Owner.UITargets)
		{
			if (Move(uITarget) && FirstTargetOnly)
			{
				TryComplete();
				return;
			}
		}
		TryComplete();
	}

	private void TryComplete()
	{
		if (!WaitForComplete || waitList.Count == 0)
		{
			Complete();
		}
	}

	private bool Move(GameObject _object)
	{
		if (_object == null)
		{
			return false;
		}
		Unit componentInChildren = _object.GetComponentInChildren<Unit>();
		if (componentInChildren == null)
		{
			return false;
		}
		componentInChildren.OnStop += StopChecker;
		waitList.Add(componentInChildren);
		bool flag = true;
		if (AreaSize != Vector2.zero)
		{
			componentInChildren.MoveAroundGlobal(Target, AreaSize);
		}
		else
		{
			flag = componentInChildren.Move(Target);
		}
		if (!flag)
		{
			StopChecker(componentInChildren, false);
		}
		return true;
	}

	private void StopChecker(Unit _caller, bool _callComplete)
	{
		_caller.OnStop -= StopChecker;
		waitList.Remove(_caller);
		EntityView component = _caller.GetComponent<EntityView>();
		if (component != null)
		{
			TutorialActionMoveReactor tutorialActionMoveReactor = component.Entity as TutorialActionMoveReactor;
			if (tutorialActionMoveReactor != null)
			{
				tutorialActionMoveReactor.TutorialMoveEnd();
			}
		}
		if (waitList.Count == 0 && _callComplete)
		{
			Complete();
		}
	}

	private void StopChecker(Unit _caller)
	{
		StopChecker(_caller, true);
	}
}

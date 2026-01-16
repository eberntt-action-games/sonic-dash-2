using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionDestroy : TutorialAction
{
	public new const string Name = "Entities/Destroy";

	public bool FirstTargetOnly = true;

	public bool UseAnimation = true;

	public bool WaitForAnimation;

	public bool UsePuffEffect;

	protected override void Begin()
	{
		if (!UseAnimation)
		{
			DestroyTargets();
			Complete();
			return;
		}
		List<Transform> list = new List<Transform>(Owner.Targets.Count + Owner.UITargets.Count);
		foreach (EntityBase target in Owner.Targets)
		{
			if (!(target == null) && !(target.ViewObject == null))
			{
				list.Add(target.ViewObjectTransform);
				if (FirstTargetOnly)
				{
					break;
				}
			}
		}
		if (!FirstTargetOnly || list.Count == 0)
		{
			foreach (GameObject uITarget in Owner.UITargets)
			{
				if (!(uITarget == null) && !(uITarget.transform is RectTransform))
				{
					list.Add(uITarget.transform);
					if (FirstTargetOnly)
					{
						break;
					}
				}
			}
		}
		if (list.Count >= 0)
		{
			Player.Current.StartCoroutine(routine(list));
			if (!WaitForAnimation)
			{
				Complete();
			}
		}
		else
		{
			Complete();
		}
	}

	private IEnumerator routine(List<Transform> _targets)
	{
		yield return null;
		foreach (Transform target in _targets)
		{
			StartCoroutine(KillIt(target));
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.4f);
		DestroyTargets();
		Complete();
	}

	private IEnumerator KillIt(Transform _target)
	{
		yield return null;
		float xRot = ((!(_target.localScale.x > 0f)) ? (-1f) : 1f);
		Vector3 pos = _target.position;
		TweenScaleMulti.Begin(_target.gameObject, 0.5f, _target.localScale, new Vector3(xRot, 1f, 1f), new Vector3(xRot * 1.2f, 0.9f, 1.2f), new Vector3(xRot * 1.15f, 0.95f, 1.15f), new Vector3(xRot * 1.1f, 1.1f, 1.1f), new Vector3(xRot, 1f, 1f), Vector3.zero);
		if (UsePuffEffect)
		{
			yield return new WaitForSeconds(0.5f);
			ClickerObjectBase.PlayPuff(pos);
		}
	}

	private void DestroyTargets()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			if (!(target == null))
			{
				target.Destroy();
				if (FirstTargetOnly)
				{
					return;
				}
			}
		}
		foreach (GameObject uITarget in Owner.UITargets)
		{
			if (!(uITarget == null) && !(uITarget.transform is RectTransform))
			{
				Object.Destroy(uITarget);
				if (FirstTargetOnly)
				{
					break;
				}
			}
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatchReplacer : BatchAnimatorBase
{
	private enum StepKind
	{
		Disable = 0,
		Enable = 1,
		Replace = 2
	}

	[Serializable]
	private class Step
	{
		public StepKind Kind;

		public Transform TargetA;

		public Transform TargetB;
	}

	public Transform Source;

	public Transform Target;

	public float Time = 0.2f;

	public int PausePer = 5;

	[SerializeField]
	private List<Step> Steps = new List<Step>();

	private void OnEnable()
	{
		Source.gameObject.SetActive(true);
		Target.gameObject.SetActive(true);
		foreach (Transform item in Source)
		{
			item.gameObject.SetActive(true);
			item.localScale = Vector3.one;
		}
		foreach (Transform item2 in Target)
		{
			item2.gameObject.SetActive(false);
			item2.localScale = Vector3.one;
		}
	}

	public override Coroutine Show()
	{
		return StartCoroutine(Shower());
	}

	private IEnumerator Shower()
	{
		int i = 0;
		int j = 0;
		while (i < Steps.Count)
		{
			Step step = Steps[i++];
			StepKind kind = step.Kind;
			switch (kind)
			{
			case StepKind.Enable:
				DoScaling(step.TargetA, 0.3f, Vector2.one * 0.2f, new Vector2(1.1f, 0.8f), new Vector2(0.95f, 1.1f), Vector2.one);
				AudioController.Play("pop", step.TargetA.position);
				break;
			case StepKind.Disable:
			{
				TweenScaleMulti scl = DoScaling(step.TargetA, 0.5f, Vector2.one, new Vector2(0.9f, 1.1f), new Vector2(0.7f, 1.2f), Vector2.zero);
				scl.SetOnFinished(delegate
				{
					scl.cachedTransform.gameObject.SetActive(false);
				});
				break;
			}
			case StepKind.Replace:
				step.TargetA.gameObject.SetActive(false);
				step.TargetB.gameObject.SetActive(true);
				j--;
				break;
			}
			int num;
			j = (num = j + 1);
			if (num >= PausePer)
			{
				j = 0;
				yield return new WaitForSeconds(Time);
			}
		}
	}

	private TweenScaleMulti DoScaling(Transform _target, float _time, params Vector2[] _sizes)
	{
		Billboard componentInChildren = _target.GetComponentInChildren<Billboard>();
		bool flag;
		GameObject gameObject;
		Vector3 baseScale;
		if (componentInChildren != null)
		{
			flag = true;
			gameObject = componentInChildren.gameObject;
			baseScale = gameObject.transform.localScale.Abs();
		}
		else
		{
			flag = false;
			gameObject = _target.gameObject;
			baseScale = Vector3.one;
		}
		Vector3[] array = new Vector3[_sizes.Length];
		for (int num = _sizes.Length - 1; num >= 0; num--)
		{
			Vector2 vector = _sizes[num];
			array[num] = new Vector3(vector.x, vector.y, (!flag) ? vector.x : 1f);
		}
		return TweenScaleMulti.Begin(gameObject, _time, baseScale, array);
	}

	private void OnValidate()
	{
		Steps.Clear();
		if (Source == null || Target == null)
		{
			return;
		}
		List<Transform> list = new List<Transform>(Source.transform.childCount);
		foreach (Transform item3 in Source.transform)
		{
			list.Add(item3);
		}
		List<Transform> list2 = new List<Transform>(Target.transform.childCount);
		foreach (Transform item4 in Target.transform)
		{
			list2.Add(item4);
		}
		foreach (Transform item5 in list)
		{
			Step step = new Step();
			Steps.Add(step);
			Vector3 pos = item5.position;
			Transform transform = list2.Find((Transform t) => (t.position - pos).sqrMagnitude <= 0.02f);
			if (transform == null)
			{
				step.Kind = StepKind.Disable;
				step.TargetA = item5;
				continue;
			}
			step.Kind = StepKind.Replace;
			step.TargetA = item5;
			step.TargetB = transform;
			list2.Remove(transform);
		}
		foreach (Transform item6 in list2)
		{
			Steps.Add(new Step
			{
				Kind = StepKind.Enable,
				TargetA = item6
			});
		}
	}
}

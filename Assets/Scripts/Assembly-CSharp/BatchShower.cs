using System;
using System.Collections;
using UnityEngine;

public class BatchShower : BatchAnimatorBase
{
	public Action<BatchShower> OnFinish;

	public GameObject[] Targets;

	public float Time = 0.2f;

	public int PausePer = 5;

	public override GameObject[] GetTargets()
	{
		return Targets;
	}

	public override Coroutine Show()
	{
		return StartCoroutine(Shower());
	}

	private void OnEnable()
	{
		GameObject[] targets = Targets;
		foreach (GameObject gameObject in targets)
		{
			gameObject.SetActive(false);
		}
	}

	private IEnumerator Shower()
	{
		WaitForSeconds waiter = new WaitForSeconds(Time);
		int i = 0;
		int j = 0;
		while (i < Targets.Length)
		{
			GameObject target = Targets[i];
			Billboard bb = target.GetComponentInChildren<Billboard>();
			bool Is2DRoot;
			GameObject ScalingRoot;
			Vector3 baseScale;
			if (bb != null)
			{
				Is2DRoot = true;
				ScalingRoot = bb.gameObject;
				baseScale = ScalingRoot.transform.localScale.Abs();
			}
			else
			{
				Is2DRoot = false;
				ScalingRoot = target.transform.gameObject;
				baseScale = Vector3.one;
			}
			target.SetActive(true);
			if (!Is2DRoot)
			{
				TweenScaleMulti.Begin(ScalingRoot, 0.3f, Vector3.one, Vector3.one * 0.2f, new Vector3(1.1f, 0.8f, 1.1f), new Vector3(0.95f, 1.1f, 0.95f), Vector3.one);
			}
			else
			{
				TweenScaleMulti.Begin(ScalingRoot, 0.3f, baseScale, new Vector3(0.2f, 0.2f, 1f), new Vector3(1.1f, 0.8f, 1f), new Vector3(0.95f, 1.1f, 1f), Vector3.one);
			}
			AudioController.Play("pop", target.transform.position);
			i++;
			int num;
			j = (num = j + 1);
			if (num >= PausePer)
			{
				j = 0;
				yield return waiter;
			}
		}
		OnFinish.Execute(this);
	}

	private void Reset()
	{
		Targets = new GameObject[base.transform.childCount];
		for (int num = base.transform.childCount - 1; num >= 0; num--)
		{
			Targets[num] = base.transform.GetChild(num).gameObject;
		}
	}
}

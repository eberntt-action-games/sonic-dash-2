using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Tools;
using UnityEngine;

public class FarmBarnAnimatorsController : MonoBehaviour
{
	[NonSerialized]
	[HideInInspector]
	public EntityView View;

	[NonSerialized]
	[HideInInspector]
	public ComponentJobQueueData JobData;

	[SerializeField]
	public FarmBarnAnimator[] animators;

	public bool IsAnimal;

	public string AnimatorName;

	private Vector2 YardSize;

	public UnitPathMono PathData;

	public float speed = 1f;

	public static bool inProcess;

	public EntityFarm Farm
	{
		get
		{
			if (View != null)
			{
				return View.Entity as EntityFarm;
			}
			return null;
		}
	}

	private void Awake()
	{
		View = GetComponentInParent<EntityView>() ?? GetComponent<EntityView>();
		if (!(View == null) && !(View.Entity == null))
		{
			View.Entity.OnThisEntityVisibility += EntityOnOnThisEntityVisibility;
			ComponentMapObjectData data = View.Entity.GetData<ComponentMapObjectData>();
			YardSize = new Vector2(data.MapSize.x, data.MapSize.z);
		}
	}

	private void EntityOnOnThisEntityVisibility(EntityView entityView, bool create)
	{
		if (create)
		{
			Event();
		}
	}

	private void Event()
	{
		FarmBarnAnimator[] array = animators;
		foreach (FarmBarnAnimator farmBarnAnimator in array)
		{
			farmBarnAnimator.Owner = this;
		}
		JobData = View.Entity.GetData<ComponentJobQueueData>();
		if (JobData == null)
		{
			Debug.LogError("Entity does not have ComponentJobQueueData");
			return;
		}
		JobData.OnDropClaimed += OnDropUpdate;
		if (!IsAnimal)
		{
			JobData.OnProduceUpdate += OnProduceUpdate;
		}
		JobData.OnProduceFinish += OnProduceFinish;
		JobData.OnProduceBegin += OnProduceBegin;
		if (IsAnimal)
		{
			FarmBarnAnimator[] array2 = animators;
			foreach (FarmBarnAnimator farmBarnAnimator2 in array2)
			{
				farmBarnAnimator2.transform.localPosition = GetYardPosition(farmBarnAnimator2);
			}
		}
		if (JobData.GetCurrentJob() != null)
		{
			InProcessAll(FarmBarmAnimState.grow);
			OnProduceUpdate(JobData, JobData.GetCurrentJob());
		}
		else if (JobData.GotDrop())
		{
			InProcessAll(FarmBarmAnimState.ready);
			OnProduceFinish(JobData, JobData.GetCurrentJob());
		}
	}

	private void InProcessAll(FarmBarmAnimState nextState, bool _inProcess = true)
	{
		StopAllCoroutines();
		FarmBarnAnimator[] array = animators;
		foreach (FarmBarnAnimator farmBarnAnimator in array)
		{
			if (farmBarnAnimator.currentState != nextState)
			{
				farmBarnAnimator.inProcess = _inProcess;
			}
		}
	}

	private void ClearAll()
	{
		StopAllCoroutines();
		FarmBarnAnimator[] array = animators;
		foreach (FarmBarnAnimator farmBarnAnimator in array)
		{
			farmBarnAnimator.StopAnimation();
		}
	}

	private bool CheckPos(Vector3 a, Vector3 b, float distance = 1.5f)
	{
		float num = distance - 1f;
		if (num > 0f)
		{
			float num2 = Vector3.Distance(a, b);
			return num2 <= distance && num2 > num;
		}
		return Vector3.Distance(a, b) <= distance;
	}

	public void StartGrowAnim(FarmBarmAnimState state, FarmBarnAnimator currentAnim)
	{
		StartCoroutine(StartAnimation(state, currentAnim));
	}

	private IEnumerator StartAnimation(FarmBarmAnimState state, FarmBarnAnimator currentAnim)
	{
		List<List<FarmBarnAnimator>> neighborsByDistance = Neighbors(currentAnim);
		currentAnim.TryStartAnimation(state);
		yield return new WaitForSeconds(0.5f);
		foreach (List<FarmBarnAnimator> list in neighborsByDistance)
		{
			bool check = false;
			foreach (FarmBarnAnimator item in list)
			{
				inProcess = true;
				if (item.TryStartAnimation(state))
				{
					check = true;
				}
			}
			if (check)
			{
				yield return new WaitForSeconds(0.35f);
			}
			else
			{
				yield return null;
			}
		}
		inProcess = false;
	}

	public List<List<FarmBarnAnimator>> Neighbors(FarmBarnAnimator currentAnim)
	{
		List<List<FarmBarnAnimator>> list = new List<List<FarmBarnAnimator>>();
		float num = Vector3.Distance(currentAnim.myPosition, animators[0].myPosition);
		float num2 = Vector3.Distance(currentAnim.myPosition, animators[animators.Length - 1].myPosition);
		float num3 = 1f;
		float num4 = ((!(num > num2)) ? num2 : num);
		while (num3 <= num4 + 2.5f)
		{
			List<FarmBarnAnimator> list2 = new List<FarmBarnAnimator>();
			FarmBarnAnimator[] array = animators;
			foreach (FarmBarnAnimator farmBarnAnimator in array)
			{
				if (!(farmBarnAnimator == currentAnim) && CheckPos(currentAnim.myPosition, farmBarnAnimator.myPosition, num3))
				{
					list2.Add(farmBarnAnimator);
				}
			}
			num3 += 1f;
			list.Add(list2);
		}
		return list;
	}

	private IEnumerator StartAnimation(FarmBarmAnimState state)
	{
		FarmBarnAnimator[] array = animators;
		foreach (FarmBarnAnimator anims in array)
		{
			inProcess = true;
			if (!anims.TryStartAnimation(state))
			{
				yield return null;
			}
			else
			{
				yield return new WaitForSeconds(0.5f);
			}
		}
		inProcess = false;
	}

	private void OnDropUpdate(ComponentJobQueueData arg1, EntityDrop arg2)
	{
		InProcessAll(FarmBarmAnimState.harvest, false);
		if (IsAnimal)
		{
			StopAllCoroutines();
			StartCoroutine(StartAnimation(FarmBarmAnimState.harvest));
		}
		else
		{
			CheckStartAnim(FarmBarmAnimState.harvest);
		}
	}

	private void OnProduceFinish(ComponentJobQueueData arg1, EntityJob arg2)
	{
		StopAllCoroutines();
		FarmBarnAnimator[] array = animators;
		foreach (FarmBarnAnimator farmBarnAnimator in array)
		{
			farmBarnAnimator.StartAnimation(FarmBarmAnimState.ready);
		}
	}

	private void OnProduceUpdate(ComponentJobQueueData jobData, EntityJob arg2)
	{
		int subState = 3 - (int)(3f * (float)(jobData.GetCurrentJob().endingTime - Clocks.time - 1) / (float)jobData.Settings.RecipeList[0].Time);
		FarmBarnAnimator[] array = animators;
		foreach (FarmBarnAnimator farmBarnAnimator in array)
		{
			farmBarnAnimator.TryStartAnimation(subState);
		}
	}

	private void CheckStartAnim(FarmBarmAnimState state = FarmBarmAnimState.grow)
	{
		StopCoroutine(CheckAnimation(state));
		StartCoroutine(CheckAnimation(state));
	}

	private IEnumerator CheckAnimation(FarmBarmAnimState state)
	{
		while (Input.GetMouseButton(0))
		{
			Vector3 currentPos = GameCamera.instance.ScreenPointToNavCoord(Input.mousePosition);
			FarmBarnAnimator[] array = animators;
			foreach (FarmBarnAnimator farmBarnAnimator in array)
			{
				if (CheckPos(farmBarnAnimator.myPosition, currentPos, 0.5f))
				{
					farmBarnAnimator.MouseEnter(state == FarmBarmAnimState.grow);
				}
			}
			yield return null;
		}
		int start = animators.Length - 1;
		StartGrowAnim(state, animators[start]);
		StopCoroutine(CheckAnimation(state));
	}

	private void OnProduceBegin(ComponentJobQueueData arg1, EntityJob arg2)
	{
		if (JobData.GetCurrentJob() != null)
		{
			InProcessAll(FarmBarmAnimState.grow, false);
			ClearAll();
			if (IsAnimal)
			{
				StopAllCoroutines();
				StartCoroutine(StartAnimation(FarmBarmAnimState.grow));
			}
			else
			{
				CheckStartAnim();
			}
		}
	}

	public void FindIcons()
	{
		animators = GetComponentsInChildren<FarmBarnAnimator>();
		FarmBarnAnimator[] array = animators;
		foreach (FarmBarnAnimator farmBarnAnimator in array)
		{
			farmBarnAnimator.Owner = this;
		}
	}

	public Vector3 GetYardPosition(FarmBarnAnimator _except = null)
	{
		UnitPath path = PathData.Path;
		if (path == null)
		{
			return YardSize.RandomXZ(-0.4f, 0.4f);
		}
		int num = 0;
		Vector3 vector = Vector3.zero;
		while (num++ < 5)
		{
			UnitPathPosition random = path.GetRandom();
			vector = random.GetRandomPoint(true, View.gameObject.transform);
			bool flag = false;
			FarmBarnAnimator[] array = animators;
			foreach (FarmBarnAnimator farmBarnAnimator in array)
			{
				if (!(_except == farmBarnAnimator) && (farmBarnAnimator.transform.localPosition - vector).sqrMagnitude < 0.8f)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		return vector;
	}
}

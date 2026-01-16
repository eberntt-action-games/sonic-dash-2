using System;
using Foranj.SDK.Entities;
using UnityEngine;

public class EntityFarmView : MonoBehaviour, IEntityView
{
	[Serializable]
	public class JobAnimator
	{
		[Id(typeof(ItemDatabase))]
		public int Item;

		public RuntimeAnimatorController Controller;
	}

	public Animator Anim;

	public JobAnimator[] Animators = new JobAnimator[0];

	private static int idle = Animator.StringToHash("idle");

	private static int[] grow = new int[3]
	{
		Animator.StringToHash("grow_1"),
		Animator.StringToHash("grow_2"),
		Animator.StringToHash("grow_3")
	};

	private static int ready = Animator.StringToHash("ready");

	private static int harvest = Animator.StringToHash("harvest");

	private ComponentJobQueueData targetJob;

	private int indexPrevious = -1;

	public void Init(EntityBase _base, EntityData _data)
	{
		targetJob = ((!(_base != null)) ? null : _base.GetData<ComponentJobQueueData>());
		if (targetJob != null)
		{
			targetJob.OnProduceBegin += SetAnimator;
			targetJob.OnProduceUpdate += Refresh;
			targetJob.OnProduceFinish += Finish;
			targetJob.OnDropClaimed += OnCollect;
			EntityJob currentJob = targetJob.GetCurrentJob();
			EntityDrop entityDrop = targetJob.GetDrop().First();
			if (currentJob != null)
			{
				SelectAnimator(currentJob);
				Refresh(targetJob, currentJob);
			}
			else if (entityDrop != null)
			{
				SelectAnimator(entityDrop);
				Finish(targetJob, null);
			}
			else
			{
				Anim.Play(idle);
			}
		}
	}

	private void OnDestroy()
	{
		if (targetJob != null)
		{
			targetJob.OnProduceBegin -= SetAnimator;
			targetJob.OnProduceUpdate -= Refresh;
			targetJob.OnProduceFinish -= Finish;
			targetJob.OnDropClaimed -= OnCollect;
			targetJob = null;
		}
	}

	private void SelectAnimator(EntityProduction _prod)
	{
		indexPrevious = -1;
		RuntimeAnimatorController runtimeAnimatorController = null;
		for (int num = Animators.Length - 1; num >= 0; num--)
		{
			if (Animators[num].Item == _prod.ID)
			{
				runtimeAnimatorController = Animators[num].Controller;
				break;
			}
		}
		Anim.runtimeAnimatorController = runtimeAnimatorController;
		if (runtimeAnimatorController == null)
		{
			Debug.LogError("No controller found for item " + _prod.AsItem);
		}
	}

	private void SetAnimator(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		SelectAnimator(_entityJob);
		Refresh(_componentJobQueueData, _entityJob);
	}

	private void Refresh(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		int num = 2 - (int)(3f * (float)(_entityJob.Timer - 1) / (float)_entityJob.Length);
		if (num != indexPrevious)
		{
			indexPrevious = num;
			if (grow.IsInRange(num))
			{
				Anim.Play(grow[num]);
			}
			else
			{
				Debug.LogError("Grow frames out of range: " + num);
			}
		}
	}

	private void Finish(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		Anim.Play(ready);
	}

	private void OnCollect(ComponentJobQueueData _componentJobQueueData, EntityDrop _entityDrop)
	{
		Anim.Play(harvest);
	}
}

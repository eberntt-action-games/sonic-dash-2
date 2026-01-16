using System.Collections;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using UnityEngine;

public class EntityTraderView : MonoBehaviour, IEntityView
{
	public Animator[] Animators;

	public bool CollectOnTap = true;

	private EntityTrader trd;

	private bool isIdle;

	public void Init(EntityBase _base, EntityData _data)
	{
		trd = _base as EntityTrader;
		if (!(trd == null))
		{
			trd.OnSend += OnSend;
			trd.OnAvailable += OnAvailable;
			trd.OnGotReward += CheckRewards;
			if (CollectOnTap)
			{
				trd.GetData<ComponentMapObjectData>().OnSelectFirst += DoCollect;
			}
			if (!isIdle)
			{
				PlayAnimLater((!trd.IsAvailable) ? "off" : "on");
			}
			CheckRewards(null);
		}
	}

	private void OnDestroy()
	{
		if (!(trd == null))
		{
			trd.OnSend -= OnSend;
			trd.OnAvailable -= OnAvailable;
			trd.OnGotReward -= CheckRewards;
			if (CollectOnTap)
			{
				trd.GetData<ComponentMapObjectData>().OnSelectFirst -= DoCollect;
			}
			trd = null;
		}
	}

	public void SetIdle(bool active)
	{
		if (!active)
		{
			PlayAnimLater("idle");
			isIdle = true;
		}
		else
		{
			PlayAnimLater("on");
			isIdle = false;
		}
	}

	private bool DoCollect(bool _b)
	{
		if (trd.IsPendingReward && trd.IsAvailable)
		{
			while (trd.Reward.Count > 0 && trd.GetReward(trd.Reward[0]))
			{
			}
			return true;
		}
		return false;
	}

	private void OnAvailable()
	{
		FestivalFireworks.Play();
		PlayAnimLater("start");
		CheckRewards(null);
	}

	private void CheckRewards(Item _item)
	{
		Bubbles.Hide(trd.BubbleNode, "coin");
		if (trd.IsPendingReward && trd.IsAvailable)
		{
			Bubbles.ShowCustom(trd.BubbleNode, "coin", Bubbles.BDrop(trd.Reward.First().Data.icon));
		}
	}

	private void OnSend()
	{
		PlayAnimLater("end");
	}

	private void PlayAnimLater(string _animName)
	{
		StopAllCoroutines();
		StartCoroutine(PlayAnimLaterRoutine(_animName));
	}

	private IEnumerator PlayAnimLaterRoutine(string _animName)
	{
		yield return null;
		Animator[] animators = Animators;
		foreach (Animator animator in animators)
		{
			animator.Play(_animName);
		}
	}
}

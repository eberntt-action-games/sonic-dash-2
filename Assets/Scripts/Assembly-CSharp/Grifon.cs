using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class Grifon : Vehicle, IClickable, IEventSystemHandler
{
	[SerializeField]
	private Animator animator;

	[SerializeField]
	private Animator[] wingAnimators;

	[SerializeField]
	private GameObject bag;

	private EntityBoard owner;

	[SerializeField]
	private SpriteRenderer[] shadows;

	private Transform[] shadowTran;

	private float[] shadowGroundY;

	[SerializeField]
	private GameObject readyEffect;

	[SerializeField]
	private LoadedItem loadedItemPrefab;

	[SerializeField]
	private SortingGroup mainGroup;

	private List<LoadedItem> loadedItems = new List<LoadedItem>();

	private float speedSaved;

	protected override void Awake()
	{
		shadowTran = new Transform[shadows.Length];
		shadowGroundY = new float[shadows.Length];
		for (int num = shadows.Length - 1; num >= 0; num--)
		{
			shadowTran[num] = shadows[num].transform;
			shadowGroundY[num] = shadowTran[num].position.y;
		}
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		EntityView componentInParent = GetComponentInParent<EntityView>();
		if (componentInParent != null)
		{
			owner = componentInParent.Entity as EntityBoard;
		}
		if (owner != null)
		{
			owner.OnBeforeCollectReward += DoBeforeCollect;
			owner.OnCollectReward += OnCollected;
			owner.OnQuestComplete += OnRemovedItems;
		}
		SetStayAnim();
	}

	private void OnDestroy()
	{
		if (owner != null)
		{
			owner.OnBeforeCollectReward -= DoBeforeCollect;
			owner.OnCollectReward -= OnCollected;
			owner.OnQuestComplete -= OnRemovedItems;
		}
	}

	protected override void Set(Transform[] path)
	{
		PathEasing = Easing.easeInOutSine;
		base.Set(path);
	}

	protected override bool UseOrientPath()
	{
		return false;
	}

	private void DoBeforeCollect()
	{
		owner.Player.Items.EffectDelayBegin();
	}

	private void OnRemovedItems(EntityBoard entityBoard, QuestInfo quest)
	{
		StartCoroutine(RemoveRoutine(quest.tasks));
	}

	private IEnumerator RemoveRoutine(List<QuestTask> tasks)
	{
		yield return new WaitForSeconds(1f);
		AudioController.Play("whistle");
		foreach (QuestTask questTask in tasks)
		{
			LoadedItem loadedItem = Object.Instantiate(loadedItemPrefab, GetComponentInChildren<Billboard>().transform);
			loadedItems.Add(loadedItem);
			loadedItem.Init(questTask.Item.Data.icon);
			yield return new WaitForSeconds(0.5f);
		}
		foreach (LoadedItem loadedItem2 in loadedItems)
		{
			Object.Destroy(loadedItem2);
		}
	}

	private void OnCollected(bool _isCollected)
	{
		PlayerItems.EffectStack effect = owner.Player.Items.EffectDelayEnd();
		if (_isCollected)
		{
			StartCoroutine(PlayCollectRoutine(effect));
		}
		readyEffect.SetActive(false);
	}

	private IEnumerator PlayCollectRoutine(PlayerItems.EffectStack _effect)
	{
		animator.CrossFadeInFixedTime("give_reward", 0.2f);
		foreach (PlayerItems.OnItemUpdateStack item in _effect.Stack)
		{
			item.Object = bag;
		}
		yield return new WaitForSeconds(2f);
		owner.Player.Items.EffectDelayExecute(_effect);
		yield return new WaitForSeconds(2f);
		SetStayAnim();
	}

	private void SetStayAnim()
	{
		if (owner == null)
		{
			StartCoroutine(StayWingsRoutine());
			this.animator.CrossFadeInFixedTime("wait1", 0.2f);
			readyEffect.SetActive(false);
			Animator[] array = wingAnimators;
			foreach (Animator animator in array)
			{
				animator.CrossFade("FlyingSlow", 0f);
			}
		}
		else if (owner.Rewards.Count > 0)
		{
			this.animator.CrossFadeInFixedTime("stay_box", 0.2f);
			StopCoroutine(StayWingsRoutine());
			Animator[] array2 = wingAnimators;
			foreach (Animator animator2 in array2)
			{
				animator2.CrossFade("Flying", 0f);
			}
			readyEffect.SetActive(true);
		}
		else
		{
			this.animator.CrossFadeInFixedTime("wait1", 0.2f);
			Animator[] array3 = wingAnimators;
			foreach (Animator animator3 in array3)
			{
				animator3.CrossFade("FlyingSlow", 0f);
			}
			StartCoroutine(StayWingsRoutine());
			readyEffect.SetActive(false);
		}
	}

	private IEnumerator StayWingsRoutine()
	{
		while (base.available)
		{
			string[] idleAnimations = new string[2] { "staticOpen", "FlyingSlow" };
			int index = Random.Range(0, idleAnimations.Length);
			Animator[] array = wingAnimators;
			foreach (Animator wingAnimator in array)
			{
				while (!wingAnimator.isInitialized)
				{
					yield return null;
				}
				wingAnimator.Play(idleAnimations[index]);
			}
			yield return null;
			AnimatorStateInfo info = wingAnimators[0].GetCurrentAnimatorStateInfo(0);
			float waitTime = ((index != 0) ? (info.length * (1f - info.normalizedTime)) : 2f);
			yield return new WaitForSeconds(waitTime);
		}
	}

	protected override void PathBegin()
	{
		base.PathBegin();
		mainGroup.sortingLayerName = "WorldGUI";
		mainGroup.sortingOrder = 10;
	}

	protected override void PathDone()
	{
		mainGroup.sortingLayerName = "Default";
		mainGroup.sortingOrder = 0;
		bool isGoingBack = IsGoingBack;
		if (IsGoingBack)
		{
			ClickerObjectBase.PlayPuff(base.transform.position);
			animator.Play("go_box");
		}
		else
		{
			AudioController.Play("griffon");
			SetStayAnim();
		}
		base.PathDone();
		if (isGoingBack)
		{
			ClickerObjectBase.PlayPuff(base.transform.position);
		}
	}

	protected override void OnMove(Transform _trans, Vector3 _positionPrevious, Vector3 _positionCurrent, Quaternion _nodeRotation)
	{
		base.OnMove(_trans, _positionPrevious, _positionCurrent, _nodeRotation);
		for (int num = shadows.Length - 1; num >= 0; num--)
		{
			float num2 = Mathf.Clamp01((_positionCurrent.y - shadowGroundY[num]) * 0.25f);
			shadows[num].color = new Color(1f, 1f, 1f, 1f - num2);
		}
		float b = (_positionCurrent - _positionPrevious).SetY(0f).sqrMagnitude / Time.deltaTime;
		speedSaved = Mathf.Lerp(speedSaved, b, 0.05f);
		animator.CrossFade((!IsGoingBack && owner.Rewards.Count != 0) ? "go_box" : "go_bag", 0f);
	}

	protected override IEnumerator StartPathPrepareRoutine(Transform[] _path)
	{
		if (IsGoingBack)
		{
			AudioController.Play("griffon");
			Animator[] array = wingAnimators;
			foreach (Animator animator in array)
			{
				animator.CrossFade("Flying", 0f);
			}
			this.animator.Play("take_order");
			yield return null;
			AnimatorStateInfo info = this.animator.GetCurrentAnimatorStateInfo(0);
			yield return new WaitForSeconds(info.length * (1f - info.normalizedTime));
			this.animator.CrossFade("go_bag", 0.2f);
			StartCoroutine(PlayWingSound());
		}
		else
		{
			StartCoroutine(PlayWingSound(4));
			this.animator.Play("go_box");
			yield return null;
		}
	}

	private IEnumerator PlayWingSound(int delayBeforeStart = 0)
	{
		yield return new WaitForSeconds(delayBeforeStart);
		AudioController.Play("wings");
		yield return new WaitForSeconds(4f);
		AudioController.Stop("wings");
	}

	public void OnTap()
	{
		if (owner != null)
		{
			owner.GetData<ComponentMapObjectData>().OnObjectSelect();
		}
	}
}

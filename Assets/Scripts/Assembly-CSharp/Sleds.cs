using System.Collections;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.EventSystems;

public class Sleds : Vehicle, IClickable, IEventSystemHandler
{
	public Animator Anim;

	public SpriteRenderer[] Shadows;

	public UnitAppearance2D[] Reindeers;

	public ParticleSystem RewardEffect;

	private Transform[] shadowTran;

	private float[] shadowGroundY;

	private EntitySleds owner;

	private float speedSaved;

	protected override bool UseOrientPath()
	{
		return false;
	}

	protected override void Awake()
	{
		base.Awake();
		base.available = true;
		collider.enabled = true;
		base.transform.position = path[path.count - 1];
		shadowTran = new Transform[Shadows.Length];
		shadowGroundY = new float[Shadows.Length];
		for (int num = Shadows.Length - 1; num >= 0; num--)
		{
			shadowTran[num] = Shadows[num].transform;
			shadowGroundY[num] = shadowTran[num].position.y;
		}
	}

	protected override void Start()
	{
		base.Start();
		EntityView componentInParent = GetComponentInParent<EntityView>();
		if (componentInParent != null)
		{
			owner = componentInParent.Entity as EntitySleds;
		}
		if (owner != null)
		{
			owner.OnBeforeCollectReward += DoBeforeCollect;
			owner.OnCollectReward += OnCollected;
		}
		SetStayAnim();
	}

	private void DoBeforeCollect()
	{
		owner.Player.Items.EffectDelayBegin();
	}

	private void OnDestroy()
	{
		if (owner != null)
		{
			owner.OnBeforeCollectReward -= DoBeforeCollect;
			owner.OnCollectReward -= OnCollected;
		}
	}

	private void OnCollected(bool _isCollected)
	{
		PlayerItems.EffectStack effect = owner.Player.Items.EffectDelayEnd();
		if (_isCollected)
		{
			RewardEffect.Stop();
			StartCoroutine(PlayCollectRoutine(effect));
		}
	}

	private IEnumerator PlayCollectRoutine(PlayerItems.EffectStack _effect)
	{
		Anim.CrossFadeInFixedTime("stay_give", 0.2f);
		foreach (PlayerItems.OnItemUpdateStack item in _effect.Stack)
		{
			item.Object = base.gameObject;
		}
		yield return new WaitForSeconds(0.3f);
		owner.Player.Items.EffectDelayExecute(_effect);
	}

	private void SetStayAnim()
	{
		RewardEffect.Stop();
		AudioController.Stop("sleds");
		if (owner == null)
		{
			Anim.CrossFadeInFixedTime("stay", 0.2f);
		}
		else
		{
			Anim.CrossFadeInFixedTime((owner.Rewards.Count <= 0) ? "stay" : "stay_produkt", 0.2f);
			if (owner.Rewards.Count > 0)
			{
				RewardEffect.Play();
			}
		}
		UnitAppearance2D[] reindeers = Reindeers;
		foreach (UnitAppearance2D unitAppearance2D in reindeers)
		{
			unitAppearance2D.IsMoving = false;
			unitAppearance2D.StartRandomUpdater();
			if (unitAppearance2D.IsAnimatorReady)
			{
				unitAppearance2D.Animator.speed = Random.Range(0.97f, 1.03f);
				unitAppearance2D.Animator.CrossFade(unitAppearance2D.IdleAnimationStates.GetRandom().Hash, 0.2f, 0, Random.value);
			}
		}
	}

	public void OnTap()
	{
		if (owner != null)
		{
			owner.GetData<ComponentMapObjectData>().OnObjectSelect();
		}
	}

	protected override void PathBegin()
	{
		speedSaved = 0f;
		ToggleWiggle(false);
		ToggleTilt(false);
		base.PathBegin();
	}

	protected override void PathDone()
	{
		AudioController.Stop("sleds");
		bool isGoingBack = IsGoingBack;
		if (IsGoingBack)
		{
			ClickerObjectBase.PlayPuff(base.transform.position);
			Anim.Play("run_back");
		}
		else
		{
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
		for (int num = Shadows.Length - 1; num >= 0; num--)
		{
			float num2 = Mathf.Clamp01((_positionCurrent.y - shadowGroundY[num]) * 0.25f);
			shadowTran[num].position = shadowTran[num].position.SetY(shadowGroundY[num]);
			Shadows[num].color = new Color(1f, 1f, 1f, 1f - num2);
		}
		bool flag = speedSaved > 0.6f;
		float num3 = (_positionCurrent - _positionPrevious).SetY(0f).sqrMagnitude / Time.deltaTime;
		speedSaved = Mathf.Lerp(speedSaved, num3, 0.05f);
		bool flag2 = speedSaved > 0.6f;
		if (IsGoingBack)
		{
			Anim.CrossFadeInFixedTime((!flag2) ? "go" : "run", 0.2f);
		}
		else
		{
			Anim.CrossFadeInFixedTime((!flag2) ? "go_back" : "run_back", 0.2f);
		}
		UnitAppearance2D[] reindeers = Reindeers;
		foreach (UnitAppearance2D unitAppearance2D in reindeers)
		{
			if (unitAppearance2D.IsAnimatorReady && flag != flag2)
			{
				unitAppearance2D.Animator.CrossFade((!flag2) ? "go" : "go_2", 0.2f, 0, Random.value);
			}
			unitAppearance2D.Animator.speed = Mathf.Clamp(0.6f + num3 * 5f, 0.6f, 1f);
		}
	}

	protected override IEnumerator StartPathPrepareRoutine(Transform[] _path)
	{
		if (IsGoingBack)
		{
			Anim.Play("stay_takes");
			yield return null;
			AnimatorStateInfo info = Anim.GetCurrentAnimatorStateInfo(0);
			yield return new WaitForSeconds(info.length * (1f - info.normalizedTime));
			AudioController.Play("sleds", base.transform);
			Anim.CrossFade("go", 0.2f);
			UnitAppearance2D[] reindeers = Reindeers;
			foreach (UnitAppearance2D unitAppearance2D in reindeers)
			{
				unitAppearance2D.Animator.CrossFade("go", 0.2f);
			}
		}
		else
		{
			Anim.Play("run_back");
			UnitAppearance2D[] reindeers2 = Reindeers;
			foreach (UnitAppearance2D unitAppearance2D2 in reindeers2)
			{
				unitAppearance2D2.TriggerState("go_2");
			}
			yield return null;
		}
	}
}

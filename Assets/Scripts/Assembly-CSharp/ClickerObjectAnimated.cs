using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class ClickerObjectAnimated : ClickerObject
{
	[Tooltip("Время ожидания между сменами анимаций простоя. Нахоидтся случайное значение в указанном промежутке.")]
	public FloatPair AnimationChangeTimer = new FloatPair(3f, 5f);

	[Tooltip("Время перед уничтожением сущности после клика на неё")]
	public float DestroyTimeout = 1f;

	public string SpawnAnims = string.Empty;

	public string[] IdleAnims = new string[1] { "Idle" };

	public string[] ClickAnims = new string[1] { "Click" };

	[SerializeField]
	[HideInInspector]
	private Animator mechanim;

	[SerializeField]
	[HideInInspector]
	private SkeletonAnimation spine;

	protected override void Awake()
	{
		base.Awake();
		if (mechanim == null && spine == null)
		{
			mechanim = GetComponentInChildren<Animator>();
			spine = GetComponentInChildren<SkeletonAnimation>();
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		if (mechanim != null && SpawnAnims != string.Empty)
		{
			mechanim.Play(SpawnAnims);
		}
		if (spine != null)
		{
			spine.AnimationName = "SpawnAnims";
		}
	}

	protected override void OnCollected()
	{
		base.IsClickable = false;
		StopAllCoroutines();
		if (mechanim != null)
		{
			if (ClickAnims.Length > 0)
			{
				mechanim.Play(ClickAnims.GetRandom());
			}
			this.CallTimeout(base.OnCollected, DestroyTimeout);
		}
		else if (spine != null)
		{
			if (ClickAnims.Length > 0)
			{
				spine.AnimationName = ClickAnims.GetRandom();
			}
			spine.Update();
			this.CallTimeout(base.OnCollected, DestroyTimeout);
		}
		else
		{
			base.OnCollected();
		}
	}

	private IEnumerator Animator()
	{
		yield return new WaitForEndOfFrame();
		while (true)
		{
			yield return new WaitForSeconds(Random.Range(AnimationChangeTimer.Left, AnimationChangeTimer.Right));
			if (mechanim != null)
			{
				mechanim.Play(IdleAnims.GetRandom());
			}
			if (spine != null)
			{
				spine.AnimationName = IdleAnims.GetRandom();
				spine.Update();
			}
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (IdleAnims.Length > 0)
		{
			StartCoroutine(Animator());
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		StopAllCoroutines();
	}

	protected override void Reset()
	{
		base.Reset();
		mechanim = GetComponentInChildren<Animator>();
		spine = GetComponentInChildren<SkeletonAnimation>();
	}
}

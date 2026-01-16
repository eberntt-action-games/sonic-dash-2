using UnityEngine;

public class ClickerObjectAnimal : ClickerObject
{
	public string AnimationName = "Click";

	[SerializeField]
	protected Unit animal;

	protected Animator mechanim;

	protected SkeletonAnimation spine;

	protected override void Awake()
	{
		base.Awake();
		if (animal == null)
		{
			animal = GetComponentInChildren<Unit>();
		}
		mechanim = animal.GetComponentInChildren<Animator>();
		spine = animal.GetComponentInChildren<SkeletonAnimation>();
	}

	protected override void OnInit()
	{
		base.OnInit();
		animal.appearance = animal.appearanceNode.GetComponent<UnitAppearance>();
		if (mechanim != null)
		{
			mechanim.SetBool("IsHungry", false);
			mechanim.SetBool("MoveAlways", true);
		}
		if (spine != null)
		{
			spine.AnimationName = string.Empty;
		}
		animal.MoveAroundGlobal(base.SpawnArea.center, new Vector2(base.SpawnArea.size.x, base.SpawnArea.size.z));
	}

	protected override void OnCollected()
	{
		base.IsClickable = false;
		animal.StopWalking();
		animal.StopAllCoroutines();
		if (mechanim != null)
		{
			mechanim.SetBool("MoveAlways", false);
			mechanim.ResetTrigger("Move");
			mechanim.Play(AnimationName);
			this.CallTimeout(base.OnCollected, 1f);
		}
		else if (spine != null)
		{
			spine.AnimationName = AnimationName;
			spine.Update();
			this.CallTimeout(base.OnCollected, 1f);
		}
		else
		{
			base.OnCollected();
		}
	}
}

using System.Collections;
using UnityEngine;

public class ChristmasTreePresent : AnimJumping
{
	public Transform Top;

	private Vector3 bottomStartPosition;

	private Vector3 topStartPosition;

	private Vector3 shadowStartPosition;

	private Vector3 shadowScale;

	protected override void Awake()
	{
		base.Awake();
		bottomStartPosition = TransformTarget.localPosition;
		topStartPosition = Top.localPosition;
	}

	public void SetIdle()
	{
		StopAllCoroutines();
		TransformTarget.localPosition = bottomStartPosition;
		TransformTarget.localScale = baseScale;
		Top.localPosition = topStartPosition;
		Top.gameObject.SetActive(true);
	}

	protected override void OnEnable()
	{
		SetIdle();
		base.OnEnable();
		StartCoroutine(AnimJumping.JumpAnimation(Top, Vector3.up * JumpHeight * 0.3f));
	}

	public void SetJumping()
	{
		SetIdle();
		StartCoroutine(AnimJumping.JumpAnimation(TransformTarget, ((!JumpInLocalSpace) ? Vector3.up : TransformTarget.up) * JumpHeight));
		StartCoroutine(AnimJumping.JumpAnimation(Top, Vector3.up * JumpHeight * 0.3f));
	}

	public Coroutine OpenUp()
	{
		SetIdle();
		return StartCoroutine(ROpenUp());
	}

	protected IEnumerator ROpenUp()
	{
		Vector3 bottomScale = TransformTarget.transform.localScale;
		TweenScaleMulti twn = TweenScaleMulti.Begin(TransformTarget.gameObject, 0.4f, bottomScale, Vector3.one, new Vector3(1.1f, 0.75f, 1.1f));
		while (twn.enabled)
		{
			yield return null;
		}
		TweenScaleMulti.Begin(TransformTarget.gameObject, 0.1f, bottomScale, new Vector3(1.1f, 0.85f, 1.1f), new Vector3(0.95f, 1.1f, 0.95f), Vector3.one);
		GameObject topCopy = Object.Instantiate(Top.gameObject);
		Transform topTransform = topCopy.transform;
		topTransform.SetParent(Top, false);
		topTransform.localPosition = Vector3.zero;
		topTransform.localScale = Vector3.one;
		topTransform.localRotation = Quaternion.identity;
		topTransform.SetParent(null, true);
		ObjectParticle prt = topCopy.AddComponent<ObjectParticle>();
		prt.UseBounce = true;
		prt.Life = Random.Range(1.3f, 2f);
		prt.AngleSpeed = new Vector3(0f, 0f, Random.Range(-270f, 270f));
		prt.Speed = Vector3.up * 6f + new Vector3(2f, 0f, 2f).RandomXZ(-1f);
		prt.Gravity = Vector3.down * 9.81f;
		Top.gameObject.SetActive(false);
	}
}

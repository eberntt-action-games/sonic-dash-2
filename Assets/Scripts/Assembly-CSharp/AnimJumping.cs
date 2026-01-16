using System;
using System.Collections;
using UnityEngine;

public class AnimJumping : PopOnEnable
{
	public float JumpHeight = 0.8f;

	public bool JumpInLocalSpace = true;

	protected Vector3 baseScale;

	protected virtual void Awake()
	{
		baseScale = TransformTarget.localScale;
	}

	protected override void OnEnable()
	{
		TransformTarget.localScale = baseScale;
		base.OnEnable();
		StartCoroutine(JumpAnimation(TransformTarget, ((!JumpInLocalSpace) ? Vector3.up : TransformTarget.up) * JumpHeight));
	}

	public static IEnumerator JumpAnimation(Transform _obj, float _height, bool _isLooped = true)
	{
		return JumpAnimation(_obj, Vector3.up * _height, _isLooped);
	}

	public static IEnumerator JumpAnimation(Transform _obj, Vector3 _jumpOffset, bool _isLooped = true)
	{
		yield return new WaitForSeconds(UnityEngine.Random.Range(0.1f, 2f));
		Vector3 baseScale = _obj.localScale;
		while (true)
		{
			TweenScaleMulti twn = TweenScaleMulti.Begin(_obj.gameObject, 0.15f, baseScale, Vector3.one, new Vector3(1.05f, 0.95f, 1.05f));
			while (twn.enabled)
			{
				yield return null;
			}
			TweenScaleMulti.Begin(_obj.gameObject, 0.3f, baseScale, new Vector3(1.05f, 0.95f, 1.05f), new Vector3(0.9f, 1.15f, 0.9f), new Vector3(0.95f, 1.1f, 0.95f));
			float time = 0f;
			Vector3 pos = _obj.localPosition;
			while (time <= 1f)
			{
				_obj.localPosition = pos + _jumpOffset * Mathf.Sin(time * (float)Math.PI);
				time += Time.deltaTime * 1.5f;
				yield return null;
			}
			_obj.localPosition = pos;
			twn = TweenScaleMulti.Begin(_obj.gameObject, 0.6f, baseScale, new Vector3(1.05f, 0.95f, 1.05f), new Vector3(1.09f, 0.88f, 1.09f), new Vector3(0.98f, 1.05f, 0.98f), Vector3.one);
			while (twn.enabled)
			{
				yield return null;
			}
			if (_isLooped)
			{
				yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 4f));
				continue;
			}
			break;
		}
	}
}

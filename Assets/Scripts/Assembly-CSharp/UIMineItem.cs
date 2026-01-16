using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIMineItem : MonoBehaviour
{
	[Tooltip("Изображение предмета, котоый игрок получит при сборе. Не обязательно указывать")]
	public Image ItemImage;

	[Tooltip("Звуковой эффект для сбора предмета")]
	public string GatherSound = string.Empty;

	private Coroutine moveRoutine;

	private Coroutine playGatherRoutine;

	public EntityMine.OreItem Target { get; private set; }

	public virtual void Init(EntityMine.OreItem _ore)
	{
		Target = _ore;
		if (ItemImage != null)
		{
			ItemImage.sprite = _ore.Container[0].Data.icon;
		}
	}

	private void OnDisable()
	{
		if (moveRoutine != null)
		{
			StopCoroutine(moveRoutine);
			moveRoutine = null;
			((RectTransform)base.transform).anchoredPosition = Vector3.zero;
		}
		if (playGatherRoutine != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public Coroutine Move(Vector2 _positionStart, Vector2 _positionEnd, float _time)
	{
		moveRoutine = StartCoroutine(MoveRoutine(_positionStart, _positionEnd, _time));
		return moveRoutine;
	}

	private IEnumerator MoveRoutine(Vector2 _start, Vector2 _end, float _time)
	{
		RectTransform trans = (RectTransform)base.transform;
		float time = 0f;
		float timestep = 1f / _time;
		bool gotSound = !string.IsNullOrEmpty(GatherSound);
		int moveDirection = 1;
		while (time < 1f)
		{
			time = Mathf.Min(1f, time + Time.deltaTime * timestep);
			Vector2 pos = Vector2.Lerp(_start, _end, Easing.easeOutBounce(0f, 1f, time));
			if (gotSound)
			{
				int num = Math.Sign(pos.y - trans.anchoredPosition.y);
				if (num != moveDirection && moveDirection < 0)
				{
					AudioController.Play(GatherSound);
				}
				moveDirection = num;
			}
			trans.anchoredPosition = pos;
			yield return null;
		}
		if (gotSound)
		{
			AudioController.Play(GatherSound);
		}
		moveRoutine = null;
	}

	public Coroutine PlayGather(ResourceIndicator _target)
	{
		return playGatherRoutine = StartCoroutine(PlayGatherAnimator(_target));
	}

	protected virtual IEnumerator PlayGatherAnimator(ResourceIndicator _target)
	{
		Transform trans = base.transform;
		Vector3 startPosition = trans.position;
		Vector3 endPosition = _target.transform.position + Vector3.up;
		trans.SetParent(_target.transform.parent, true);
		Image[] componentsInChildren = GetComponentsInChildren<Image>();
		foreach (Image image in componentsInChildren)
		{
			image.material = Materials.Get(MaterialType.UIPostDraw);
		}
		float time = 0f;
		while (time < 1f)
		{
			time = Mathf.Min(1f, time + Time.deltaTime);
			trans.position = Vector3.Lerp(startPosition, endPosition, time) + Vector3.up * Mathf.Sin(time * (float)Math.PI) * 3f;
			trans.localScale = Mathf.Min(1f, 4f * (1f - time)) * Vector3.one;
			yield return null;
		}
		if (!string.IsNullOrEmpty(GatherSound))
		{
			AudioController.Play(GatherSound);
		}
		_target.FinalPulse();
		UnityEngine.Object.Destroy(base.gameObject);
	}
}

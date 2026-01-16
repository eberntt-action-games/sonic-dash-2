using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TutorialHand : FloatingElement
{
	private Image img;

	private TweenAlpha tweener;

	protected override void OnEnable()
	{
		base.OnEnable();
		img = GetComponent<Image>();
		if (tweener == null)
		{
			tweener = base.gameObject.AddComponent<TweenAlpha>();
			tweener.from = 0f;
			tweener.to = 1f;
			tweener.duration = 0.5f;
		}
		OnShow();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		OnHide();
	}

	protected override void OnShow()
	{
		StopCoroutine("Animate");
		if (base.gameObject.activeSelf)
		{
			StartCoroutine("Animate");
		}
	}

	protected override void OnHide()
	{
		StopCoroutine("Animate");
	}

	private IEnumerator Animate()
	{
		while (true)
		{
			img.sprite = Icons.hand.GetSprite();
			base.CurrentTarget = 0f;
			tweener.PlayForward();
			yield return new WaitForEndOfFrame();
			while (tweener.enabled)
			{
				yield return null;
			}
			img.sprite = Icons.handPoint.GetSprite();
			float time = -0.1f;
			while (time <= (float)Targets.Count - 0.9f)
			{
				base.CurrentTarget = time;
				time += Time.deltaTime * 1.5f;
				yield return null;
			}
			img.sprite = Icons.hand.GetSprite();
			tweener.PlayReverse();
			while (tweener.enabled)
			{
				yield return null;
			}
		}
	}
}

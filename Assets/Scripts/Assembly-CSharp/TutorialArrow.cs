using UnityEngine;
using UnityEngine.UI;

public class TutorialArrow : FloatingElement
{
	private FloatLinearTweener tweener;

	[SerializeField]
	private AnimationCurve tweenerCurve;

	[SerializeField]
	private Vector3 fromScale = new Vector3(0.9f, 1.1f, 1f);

	[SerializeField]
	private Vector3 toScale = new Vector3(1.1f, 0.9f, 1f);

	[SerializeField]
	private Vector3 fromPosition = new Vector3(0f, -20f, 0f);

	[SerializeField]
	private Vector3 toPosition = new Vector3(0f, 20f, 0f);

	[SerializeField]
	private Color fromColor;

	[SerializeField]
	private Color toColor;

	protected override void OnEnable()
	{
		base.OnEnable();
		if ((bool)tweener)
		{
			Object.Destroy(tweener);
		}
		SetupTweener();
		tweener.PlayForward();
	}

	private void SetupTweener()
	{
		Transform t = base.transform.GetChild(0);
		Image component = t.gameObject.GetComponent<Image>();
		tweener = t.gameObject.AddComponent<FloatLinearTweener>();
		tweener.Set(0f, 0f, 1f, 2f, 2f, delegate(float value)
		{
			value = tweenerCurve.Evaluate(value);
			t.localScale = Vector3.Lerp(fromScale, toScale, value);
			t.localPosition = Vector3.Lerp(fromPosition, toPosition, value);
		}, delegate
		{
			if (tweener.direction)
			{
				tweener.PlayReverse();
			}
			else
			{
				tweener.PlayForward();
			}
		});
	}
}

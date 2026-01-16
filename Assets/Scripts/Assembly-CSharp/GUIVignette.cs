using System;
using UnityEngine;
using UnityEngine.UI;

public class GUIVignette : MonoBehaviour
{
	public Image Image;

	public FloatLinearTweener Alpha;

	public static GUIVignette Main;

	private float visibleAlpha;

	private void Awake()
	{
		if (Main == null)
		{
			Main = this;
		}
		visibleAlpha = Image.color.a;
		if (!Image.enabled)
		{
			Color color = Image.color;
			color.a = 0f;
			Image.color = color;
		}
		Alpha.from = Image.color.a;
		FloatLinearTweener alpha = Alpha;
		alpha.onApplyValue = (FloatLinearTweener.EventHandler)Delegate.Combine(alpha.onApplyValue, (FloatLinearTweener.EventHandler)delegate(float _value)
		{
			Color color2 = Image.color;
			color2.a = _value;
			Image.color = color2;
		});
	}

	public static void Show(float _speed = 1f)
	{
		if (Main != null)
		{
			Main.DoShow(_speed);
		}
	}

	public static void Hide(float _speed = 1f)
	{
		if (Main != null)
		{
			Main.DoHide(_speed);
		}
	}

	public void DoShow(float _speed = 1f)
	{
		Image.enabled = true;
		Alpha.from = Alpha.value;
		Alpha.to = visibleAlpha;
		Alpha.onFinished = null;
		Alpha.forwardSpeed = _speed;
		Alpha.reverseSpeed = _speed;
		Alpha.ResetToBeginning();
		Alpha.PlayForward();
	}

	public void DoHide(float _speed = 1f)
	{
		Image.enabled = true;
		Alpha.from = Alpha.value;
		Alpha.to = 0f;
		Alpha.forwardSpeed = _speed;
		Alpha.reverseSpeed = _speed;
		FloatLinearTweener alpha = Alpha;
		alpha.onFinished = (Tweener.EventHandler)Delegate.Combine(alpha.onFinished, (Tweener.EventHandler)delegate
		{
			Image.enabled = false;
		});
		Alpha.ResetToBeginning();
		Alpha.PlayForward();
	}

	private void Reset()
	{
		Image = GetComponent<Image>() ?? base.gameObject.AddComponent<Image>();
		Alpha = GetComponent<FloatLinearTweener>() ?? base.gameObject.AddComponent<FloatLinearTweener>();
	}
}

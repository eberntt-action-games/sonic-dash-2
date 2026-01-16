using System.Collections.Generic;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EnhancedButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IEventSystemHandler
{
	[SerializeField]
	private Vector3 hover = new Vector3(1.1f, 1.1f, 1.1f);

	[SerializeField]
	private Vector3 pressed = new Vector3(0.9f, 0.9f, 0.9f);

	[SerializeField]
	private float duration = 0.1f;

	[SerializeField]
	private Color hoverColor;

	[SerializeField]
	private Color pressedColor;

	[SerializeField]
	private string audioClip;

	private Vector3 mScale;

	private TweenScale scaleTweener;

	private TweenColor colorTweener;

	private Image image;

	private Image[] images;

	private List<Image> decor;

	public virtual void OnPointerDown(PointerEventData eventData)
	{
		OnPress(true, eventData);
	}

	public virtual void OnPointerUp(PointerEventData eventData)
	{
		OnPress(false, eventData);
	}

	private void Awake()
	{
		scaleTweener = GetComponent<TweenScale>();
		image = GetComponent<Image>();
		mScale = base.transform.localScale;
		if (!scaleTweener)
		{
			scaleTweener = base.gameObject.AddComponent<TweenScale>();
		}
		scaleTweener.duration = duration;
		if ((bool)image)
		{
			decor = GetComponentsInChildren<Image>().ToList().FindAll((Image x) => x.GetComponent<TweenColor>() != null);
			decor.Remove(image);
			colorTweener = GetComponent<TweenColor>();
			if (colorTweener == null)
			{
				colorTweener = base.gameObject.AddComponent<TweenColor>();
			}
			colorTweener.duration = duration;
			images = new Image[1] { GetComponent<Image>() };
		}
	}

	private void OnDisable()
	{
		if ((bool)scaleTweener)
		{
			scaleTweener.value = mScale;
			scaleTweener.enabled = false;
		}
		if ((bool)colorTweener)
		{
			colorTweener.enabled = false;
			GUIManager.ToggleSpriteMode(images, GUIManager.SpriteMode.Normal);
			image.color = Color.white;
		}
	}

	private void OnEnable()
	{
		if (decor == null)
		{
			return;
		}
		foreach (Image item in decor)
		{
			item.color = Color.black;
		}
	}

	private void OnPress(bool isPressed, PointerEventData eventData)
	{
		bool flag = eventData.hovered.Find((GameObject g) => g.Equals(base.gameObject)) != null;
		TweenScale.Begin(base.gameObject, duration, isPressed ? Vector3.Scale(mScale, pressed) : (flag ? Vector3.Scale(mScale, hover) : mScale)).method = UITweener.Method.EaseInOut;
		if ((bool)image && image.color == Color.white)
		{
			GUIManager.ToggleSpriteMode(images, GUIManager.SpriteMode.Additive);
			image.color = Color.black;
		}
		if (isPressed && !string.IsNullOrEmpty(audioClip))
		{
			AudioController.Play(audioClip);
		}
		if ((bool)image)
		{
			TweenColor.Begin(base.gameObject, duration, isPressed ? pressedColor : (flag ? hoverColor : Color.black));
		}
		if (decor != null)
		{
			foreach (Image item in decor)
			{
				TweenColor.Begin(item.gameObject, duration, (!isPressed) ? (flag ? hoverColor : Color.black) : pressedColor);
			}
		}
		if (!colorTweener)
		{
			return;
		}
		colorTweener.onFinished.Clear();
		if (isPressed)
		{
			return;
		}
		colorTweener.onFinished.Add(new EventDelegate(delegate
		{
			GUIManager.ToggleSpriteMode(images, GUIManager.SpriteMode.Normal);
			image.color = Color.white;
			if (decor != null)
			{
				foreach (Image item2 in decor)
				{
					item2.color = Color.white;
					if (!isPressed)
					{
						TweenColor.Begin(base.gameObject, duration, Color.white);
					}
				}
			}
		}));
	}

	public void OnHover(bool isOver, PointerEventData eventData)
	{
		if (!(eventData.pointerPress != null))
		{
			TweenScale.Begin(base.gameObject, duration, (!isOver) ? mScale : Vector3.Scale(mScale, hover)).method = UITweener.Method.EaseInOut;
		}
	}

	public void Pump()
	{
		if ((bool)image)
		{
			base.transform.localScale = Vector3.Scale(mScale, pressed);
			TweenScale.Begin(base.gameObject, 0.5f, Vector3.Scale(mScale, hover));
		}
	}
}

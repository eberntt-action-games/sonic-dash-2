using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class SoaringText : MonoBehaviour
{
	public delegate void HideMessage();

	[SerializeField]
	private Text text;

	[SerializeField]
	private TweenColor colorTweener;

	[SerializeField]
	private TweenScale scaleTweener;

	public float delay;

	private float duration = 1f;

	private int prevLvl;

	public static SoaringText instance;

	private const string needLevelKey = "Level_needed";

	public event HideMessage hideMessage;

	public void Init(int level, float duration)
	{
		if (!text.gameObject.activeSelf)
		{
			GameCamera.instance.preClick -= AnimStart;
			GameCamera.instance.preClick += AnimStart;
			text.gameObject.SetActive(true);
			text.gameObject.transform.localScale = Vector3.one;
			text.color = Color.white;
			text.text = string.Format(Language.Get("Level_needed"), level);
			this.duration = duration;
			StopCoroutine(WaitStart());
			StartCoroutine(WaitStart());
		}
	}

	public void Init(string pText)
	{
		if (!text.gameObject.activeSelf)
		{
			GameCamera.instance.preClick -= AnimStart;
			GameCamera.instance.preClick += AnimStart;
			text.gameObject.SetActive(true);
			text.gameObject.transform.localScale = Vector3.one;
			text.color = Color.white;
			text.text = pText;
			StopCoroutine(WaitStart());
			StartCoroutine(WaitStart());
		}
	}

	public void UpdateText(string pText)
	{
		text.text = pText;
	}

	public bool IsActive()
	{
		return text.gameObject.activeSelf;
	}

	public void Hide()
	{
		if (this.hideMessage != null)
		{
			this.hideMessage();
		}
		text.gameObject.SetActive(false);
		scaleTweener.enabled = false;
		colorTweener.enabled = false;
		StopCoroutine(WaitStart());
	}

	private void OnEnable()
	{
		GUIManager.OnWindowOpened += GuiManagerOnOnWindowOpened;
	}

	private void OnDisable()
	{
		GUIManager.OnWindowOpened -= GuiManagerOnOnWindowOpened;
	}

	private void GuiManagerOnOnWindowOpened(WindowBase windowBase)
	{
		Hide();
	}

	private void Awake()
	{
		instance = this;
	}

	private void AnimStart()
	{
		scaleTweener.onFinished = new List<EventDelegate>
		{
			new EventDelegate(Hide)
		};
		colorTweener.duration = duration;
		scaleTweener.duration = duration;
		scaleTweener.ResetToBeginning();
		colorTweener.ResetToBeginning();
		colorTweener.PlayForward();
		scaleTweener.PlayForward();
		GameCamera.instance.preClick -= AnimStart;
	}

	private IEnumerator WaitStart()
	{
		yield return new WaitForSeconds(delay);
		AnimStart();
	}
}

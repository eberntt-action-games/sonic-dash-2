using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TabItem : MonoBehaviour
{
	public Image icon;

	public Image tabImage;

	public Text CountOfNew;

	public Button myButton;

	public Animator _myAnimator;

	public static Action<int> onClick;

	private int CatNo;

	private bool active;

	private IEnumerator PlayAnim(bool pActivate)
	{
		yield return null;
		if (_myAnimator != null)
		{
			_myAnimator.Play((!pActivate) ? "Pressed" : "Normal");
		}
		yield return null;
	}

	public void Init(Sprite pIcon, int pCountNew, bool pActivate, int pCatNo)
	{
		CatNo = pCatNo;
		if (pCountNew < 1)
		{
			CountOfNew.transform.parent.gameObject.SetActive(false);
		}
		else
		{
			CountOfNew.transform.parent.gameObject.SetActive(true);
			CountOfNew.text = pCountNew.ToString();
		}
		icon.sprite = pIcon;
		StartCoroutine(PlayAnim(pActivate));
	}

	public void Reset(bool pActivate, int pCountNew = -1)
	{
		StartCoroutine(PlayAnim(pActivate));
		if (pCountNew != -1)
		{
			if (pCountNew < 1)
			{
				CountOfNew.transform.parent.gameObject.SetActive(false);
				return;
			}
			CountOfNew.transform.parent.gameObject.SetActive(true);
			CountOfNew.text = pCountNew.ToString();
		}
	}

	public void Init(Sprite pIcon, string pName, bool pActivate, int pCatNo)
	{
		CatNo = pCatNo;
		icon.sprite = pIcon;
		active = pActivate;
		if (base.isActiveAndEnabled)
		{
			StartCoroutine(PlayAnim(active));
		}
	}

	private void OnEnable()
	{
		myButton.onClick.AddListener(OnClick);
	}

	private void OnDisable()
	{
		myButton.onClick.RemoveAllListeners();
	}

	public void OnClick()
	{
		onClick.Execute(CatNo);
	}
}

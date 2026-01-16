using System;
using UnityEngine;
using UnityEngine.UI;

public class ShopSubCategoryItem : MonoBehaviour
{
	[SerializeField]
	private Button next;

	[SerializeField]
	private Button prev;

	[SerializeField]
	private Image image;

	[SerializeField]
	private Image mask;

	private Action onClickNext;

	private Action onClickPrev;

	public Button Next
	{
		get
		{
			return next;
		}
	}

	public Button Prev
	{
		get
		{
			return prev;
		}
	}

	private void OnEnable()
	{
		next.onClick.AddListener(OnClickNext);
		prev.onClick.AddListener(OnClickPrev);
	}

	private void OnDisable()
	{
		next.onClick.RemoveAllListeners();
		prev.onClick.RemoveAllListeners();
	}

	public void Init(Sprite Icon, Action nextClick, Action prevClick)
	{
		image.sprite = Icon;
		onClickNext = nextClick;
		onClickPrev = prevClick;
	}

	public void ElementsActive(bool hide)
	{
		base.gameObject.SetActive(hide);
		mask.gameObject.SetActive(hide);
	}

	private void OnClickPrev()
	{
		if (onClickPrev != null)
		{
			onClickPrev();
		}
	}

	private void OnClickNext()
	{
		if (onClickNext != null)
		{
			onClickNext();
		}
	}
}

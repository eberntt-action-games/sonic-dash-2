using System;
using UnityEngine;
using UnityEngine.UI;

public class TaskItem : GUIItem
{
	[SerializeField]
	private Text emptyText;

	[SerializeField]
	private Text priceText;

	[SerializeField]
	private Image image;

	[SerializeField]
	private Button OpenClotButton;

	public void Init(Action onClick, int price)
	{
		OpenClotButton.onClick.RemoveAllListeners();
		OpenClotButton.onClick.AddListener(delegate
		{
			onClick();
		});
		OpenClotButton.gameObject.SetActive(true);
		priceText.text = price.ToString();
		emptyText.enabled = false;
		image.enabled = false;
	}

	public void Init(Sprite currentSprite = null)
	{
		OpenClotButton.gameObject.SetActive(false);
		bool flag = currentSprite == null;
		emptyText.enabled = flag;
		image.enabled = !flag;
		if (!flag)
		{
			image.sprite = currentSprite;
		}
	}
}

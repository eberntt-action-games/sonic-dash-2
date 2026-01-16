using Foranj.SDK.IAP;
using UnityEngine;
using UnityEngine.UI;

public class BankItem : GUIItem
{
	[SerializeField]
	private Image typeImage;

	[SerializeField]
	private Image itemImage;

	[SerializeField]
	private GameObject badgePlace;

	[SerializeField]
	private Text countText;

	[SerializeField]
	private Text priceText;

	private GameObject badge;

	private int id;

	private VirtualGood good;

	public void Init(int id, VirtualGood _good, Sprite typeSprite, Sprite itemSprite, GameObject badgePrefab, string price, int amount)
	{
		good = _good;
		typeImage.sprite = typeSprite;
		itemImage.sprite = itemSprite;
		itemImage.transform.localPosition = Vector3.zero;
		if (badgePrefab != null)
		{
			if (badge != null)
			{
				Object.Destroy(badge);
			}
			badge = Object.Instantiate(badgePrefab);
			badge.transform.SetParent(badgePlace.transform, false);
		}
		priceText.text = price;
		countText.text = amount.ToString();
	}

	public void OnClick()
	{
		Bank.Buy(good);
	}
}

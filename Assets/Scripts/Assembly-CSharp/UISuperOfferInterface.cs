using Foranj.SDK.GUI;
using Foranj.SDK.IAP;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class UISuperOfferInterface : WindowBase
{
	[SerializeField]
	private Button buyNowButton;

	[SerializeField]
	private Text timeText;

	[SerializeField]
	private MainSlider slider;

	[SerializeField]
	private Text saleValueText;

	[SerializeField]
	private Text oldPrice;

	[SerializeField]
	private Text newPrice;

	[SerializeField]
	private Text salePercent;

	private const string locale_key = "offer_left_time";

	private OfferType myOffer;

	public GameObject[] CoinObjects;

	public GameObject[] GemObjects;

	private float _tm = -1f;

	private void BuyDiamondsNow()
	{
		if (myOffer != null && myOffer.myGood != null)
		{
			IAPWrapper.Purchase(myOffer.myGood.tag);
		}
		else
		{
			Debug.LogError("offer is null");
		}
		Close();
	}

	public void Show(OfferType pOffer)
	{
		myOffer = pOffer;
		Open();
	}

	public override void OnOpen()
	{
		buyNowButton.onClick.AddListener(BuyDiamondsNow);
		slider.value = -((int)(Clocks.time - SpecialOffers.offertime) / myOffer.offerTime);
		saleValueText.text = myOffer.myGood.amount.ToString();
		oldPrice.text = myOffer.baseGood.price;
		newPrice.text = myOffer.myGood.price;
		salePercent.text = myOffer.sale + "% OFF";
		GameObject[] coinObjects = CoinObjects;
		foreach (GameObject gameObject in coinObjects)
		{
			gameObject.SetActive(myOffer.myGood.id != ItemDatabase.instance.bankCurrency.id);
		}
		GameObject[] gemObjects = GemObjects;
		foreach (GameObject gameObject2 in gemObjects)
		{
			gameObject2.SetActive(myOffer.myGood.id == ItemDatabase.instance.bankCurrency.id);
		}
		base.OnOpen();
	}

	public override void OnClose()
	{
		myOffer = null;
		buyNowButton.onClick.RemoveAllListeners();
		UIMainInterface.MainInterface.SpecialOfferButton.GetComponent<EnhancedButton>().Pump();
		base.OnClose();
	}

	private void Update()
	{
		if (_tm > 0f)
		{
			_tm -= Time.deltaTime;
			return;
		}
		_tm = 0.5f;
		long num = SpecialOffers.offertime - Clocks.time;
		if (num <= 0)
		{
			num = 0L;
			Close();
		}
		slider.SetAnimated((int)num, 0.5f, Easing.easeInOutElastic);
		timeText.text = Language.Get("offer_left_time", Clocks.SecToTime(num));
	}
}

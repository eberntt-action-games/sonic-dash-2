using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.IAP;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.UI;

public class UIBank : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button coinTabButton;

	[SerializeField]
	private Button gemTabButton;

	[SerializeField]
	private GUIList gemsItems;

	[SerializeField]
	private GUIList coinsItems;

	[SerializeField]
	private Sprite[] typeSprite;

	[SerializeField]
	private Text titleText;

	[SerializeField]
	private Sprite[] coinImageSprites;

	[SerializeField]
	private Sprite[] gemImageSprites;

	[SerializeField]
	private GameObject[] badges;

	public static UIBank instance;

	private const string coinLocaleKey = "buy_coin";

	private const string gemLocaleKey = "buy_gem";

	private const string goodsLocaleKey = "buy_goods";

	public static StatisticTag statisticTag;

	private void LoadItems(GUIList items, string page)
	{
		List<VirtualGood> bundles = BankBundles.list.FindAll((VirtualGood vg) => vg.page.Equals(page));
		StopAllCoroutines();
		gemsItems.gameObject.SetActive(false);
		coinsItems.gameObject.SetActive(false);
		items.gameObject.SetActive(true);
		StartCoroutine(LoadItemCoroutine(items, bundles));
	}

	private IEnumerator LoadItemCoroutine(GUIList items, List<VirtualGood> bundles)
	{
		int i = 0;
		int page = ((bundles[i].id != Player.Current.Items.Coins.id) ? 1 : 0);
		while (i < bundles.Count)
		{
			BankItem bi = (BankItem)items.getElement(i);
			bi.transform.localPosition = bi.transform.localPosition;
			Sprite itemSprite = ((page != 0) ? gemImageSprites[i] : coinImageSprites[i]);
			int index = i;
			bi.Init(i, bundles[index], typeSprite[page], itemSprite, badges[(uint)bundles[i].showBanner], bundles[i].price, bundles[i].amount);
			i++;
			yield return new WaitForSeconds(0.01f / (float)bundles.Count);
		}
		StopAllCoroutines();
	}

	public void ShowCoinItems()
	{
		coinTabButton.GetComponent<Animator>().SetTrigger("Normal");
		gemTabButton.GetComponent<Animator>().SetTrigger("Pressed");
		LoadItems(coinsItems, "coins");
		titleText.text = Language.Get("buy_coin");
	}

	public void ShowGemItems()
	{
		coinTabButton.GetComponent<Animator>().SetTrigger("Pressed");
		gemTabButton.GetComponent<Animator>().SetTrigger("Normal");
		LoadItems(gemsItems, "gems");
		titleText.text = Language.Get("buy_gem");
	}

	protected override void Awake()
	{
		instance = this;
		base.Awake();
	}

	public override void OnOpen()
	{
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		coinTabButton.onClick.AddListener(ShowCoinItems);
		gemTabButton.onClick.AddListener(ShowGemItems);
	}

	public override void OnClose()
	{
		closeButton.onClick.RemoveAllListeners();
		coinTabButton.onClick.RemoveAllListeners();
		gemTabButton.onClick.RemoveAllListeners();
	}

	public static void ShowPage(int _pItemId, StatisticTag _pStatisticTag)
	{
		statisticTag = _pStatisticTag;
		instance.gameObject.SetActive(true);
		if (_pItemId == Player.Current.Items.Coins.id)
		{
			instance.ShowCoinItems();
		}
		else if (_pItemId == Player.Current.Items.Gems.id)
		{
			instance.ShowGemItems();
		}
		GUIManager.Instance.GetWindow<UIBank>().Open();
	}
}

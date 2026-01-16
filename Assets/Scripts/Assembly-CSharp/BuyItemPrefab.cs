using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.UI;

public class BuyItemPrefab : ItemPrefab
{
	[SerializeField]
	protected Text price;

	[SerializeField]
	protected Button buyItemButton;

	[SerializeField]
	protected Image okImage;

	protected Item myItem;

	protected int gemPrice;

	protected Action refreshParent;

	[SerializeField]
	protected Button ImageButton;

	private StatisticTag myTag;

	private GameObject myObject;

	private void Awake()
	{
		if (ImageButton == null)
		{
			Debug.LogWarning("нет кнопки " + base.gameObject.name);
			return;
		}
		ImageButton.onClick.AddListener(delegate
		{
			GUIManager.Instance.GetWindow<UIItemHInt>().Init(myItem);
		});
	}

	protected void BuyItem()
	{
		List<Item> list = new List<Item>();
		list.Add(myItem);
		Payment.PurchaseShortage(list, myTag, delegate
		{
			refreshParent.Execute();
		}, null, myObject);
	}

	protected virtual void CheckEnough()
	{
		int num = myItem.Count;
		int num2 = Player.Current.Items.ItemCount(myItem.id);
		bool flag = num <= num2;
		countText.color = ((!flag) ? GUIItem.BadColor : GUIItem.GoodColor);
		countText.text = num2 + "/" + num;
		okImage.enabled = flag;
		buyItemButton.gameObject.SetActive(!flag);
		if (!flag)
		{
			buyItemButton.onClick.RemoveAllListeners();
			buyItemButton.onClick.AddListener(BuyItem);
			gemPrice = Payment.GetHardPrice(new Item(myItem.id, num - num2));
			price.text = gemPrice.ToString();
		}
	}

	public virtual void Init(Item item, Action refresh, StatisticTag pStatisticTag, GameObject pObj)
	{
		myObject = pObj;
		myTag = pStatisticTag;
		refreshParent = refresh;
		myItem = item;
		image.sprite = ItemDatabase.instance[item.id].icon;
		CheckEnough();
	}

	public virtual void Init(QuestInfo quest, Item item, Action<QuestInfo> refresh, StatisticTag pStatisticTag, GameObject pObj)
	{
		myObject = pObj;
		myTag = pStatisticTag;
	}
}

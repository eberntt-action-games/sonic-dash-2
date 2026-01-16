using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.UI;

public class LoadItemPrefab : BuyItemPrefab
{
	[SerializeField]
	protected Button loadItemButton;

	private OtherQuestTask myQuest;

	public virtual bool LoadedItem
	{
		set
		{
			loadItemButton.gameObject.SetActive(!value);
			okImage.enabled = value;
			buyItemButton.gameObject.SetActive(false);
		}
	}

	protected override void CheckEnough()
	{
		if (myQuest.State != OtherQuestState.active)
		{
			countText.color = GUIItem.GoodColor;
			countText.text = string.Concat(myItem.Count, "/", myItem.Count);
			bool loadedItem = myQuest.State == OtherQuestState.done;
			LoadedItem = loadedItem;
			return;
		}
		int num = myItem.Count;
		int num2 = Player.Current.Items.ItemCount(myItem.id);
		if (num <= num2)
		{
			myQuest.Quest.SetTaskLoad(myQuest);
			CheckEnough();
			return;
		}
		buyItemButton.gameObject.SetActive(true);
		loadItemButton.gameObject.SetActive(false);
		okImage.enabled = false;
		countText.color = GUIItem.BadColor;
		countText.text = num2 + "/" + num;
		gemPrice = Payment.GetHardPrice(new Item(myItem.id, num - num2));
		price.text = gemPrice.ToString();
	}

	protected virtual void LoadItemClick()
	{
		myQuest.Quest.SetTaskDone(myQuest);
	}

	protected virtual void BuyItemClick()
	{
		myQuest.Quest.SetTaskLoad(myQuest);
	}

	public virtual void Init(OtherQuestTask quest, Action refresh)
	{
		myQuest = quest;
		myItem = quest.Item;
		image.sprite = quest.Item.Data.icon;
		CheckEnough();
		buyItemButton.onClick.RemoveAllListeners();
		loadItemButton.onClick.RemoveAllListeners();
		buyItemButton.onClick.AddListener(delegate
		{
			Payment.PurchaseShortage(new List<Item> { myItem }, StatisticTag.QUEST, delegate
			{
				BuyItemClick();
				refresh.Execute();
			}, null, null);
		});
		loadItemButton.onClick.AddListener(delegate
		{
			Payment.Pay(myItem, StatisticTag.QUEST, delegate
			{
				LoadItemClick();
				refresh.Execute();
			}, null, null);
		});
	}
}

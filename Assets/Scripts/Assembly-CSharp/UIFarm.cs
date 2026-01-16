using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UIFarm : UIProduceInterface
{
	[SerializeField]
	private Button nextPageButton;

	[SerializeField]
	private Transform nextArrowImage;

	[SerializeField]
	private GroupLayoutPool pagesIndicators;

	private int currentPageNumber;

	private int itemOnPagesCount = 5;

	private List<List<ItemCraftData>> recieptList = new List<List<ItemCraftData>>();

	public static event Action OnAllItemsLoad;

	private void SetList(List<ItemCraftData> _reciept)
	{
		recieptList.Clear();
		nextPageButton.transform.parent.gameObject.SetActive(true);
		int num = 0;
		List<ItemCraftData> list = new List<ItemCraftData>();
		foreach (ItemCraftData item in _reciept)
		{
			if (num < itemOnPagesCount)
			{
				num++;
				list.Add(item);
				continue;
			}
			recieptList.Add(new List<ItemCraftData>(list));
			list.Clear();
			list.Add(item);
			num = 0;
		}
		if (list.Count > 0)
		{
			recieptList.Add(new List<ItemCraftData>(list));
			list.Clear();
		}
		SetIndicatorsActive();
		ShowCurrentPageReciept();
	}

	private void SetIndicatorsActive()
	{
		pagesIndicators.Clear();
		nextArrowImage.localScale = ((currentPageNumber != 0) ? new Vector3(-1f, 1f, 1f) : Vector3.one);
		for (int i = 0; i < recieptList.Count; i++)
		{
			EntityModeSwitcher component = pagesIndicators.getElement(i, true).GetComponent<EntityModeSwitcher>();
			component.Mode = ((i == currentPageNumber) ? 1 : 0);
		}
	}

	private void ShowCurrentPageReciept()
	{
		base.getRecieptItems.Clear();
		SetAxis(recieptList[currentPageNumber].Count > 2);
		StopCoroutine("InitRecieptPage");
		StartCoroutine(InitRecieptPage(recieptList[currentPageNumber]));
	}

	private List<ItemCraftData> CheckLevelReciept(List<ItemCraftData> _reciept)
	{
		List<ItemCraftData> list = new List<ItemCraftData>(_reciept.Count);
		foreach (ItemCraftData item in _reciept)
		{
			list.Add(item);
			if (item.Level > Player.Current.level)
			{
				return list;
			}
		}
		return list;
	}

	private void LoadAllItems()
	{
		UIFarm.OnAllItemsLoad.Execute();
		isLoading = false;
	}

	private void NextPage()
	{
		currentPageNumber++;
		if (recieptList.Count > currentPageNumber)
		{
			ShowCurrentPageReciept();
		}
		else
		{
			currentPageNumber = 0;
			ShowCurrentPageReciept();
		}
		SetIndicatorsActive();
	}

	protected override void HidePanelAndItems()
	{
		nextPageButton.transform.parent.gameObject.SetActive(false);
		base.HidePanelAndItems();
	}

	private IEnumerator InitRecieptPage(IList<ItemCraftData> reciept)
	{
		SetAxis(reciept.Count > 2);
		WaitForSeconds time = new WaitForSeconds(0.01f / (float)reciept.Count);
		int i = -1;
		foreach (ItemCraftData reciepe in reciept)
		{
			GroupLayoutPool recieptItems = RecieptItems;
			int pNo;
			i = (pNo = i + 1);
			ReceipeItem ti = recieptItems.getElement(pNo, true).GetComponent<ReceipeItem>();
			ti.ActiveBG(true);
			bool active = reciepe.Level <= Player.Current.level;
			Sprite customSprite = GetSawingIcon(base.target);
			if (reciepe.Components.Count > 0 && reciept.Count == 1)
			{
				Sprite sprite = ((reciepe.Components.Count <= 0) ? reciepe.Item.Data.icon : reciepe.Components[0].Data.icon);
				int num = ((reciepe.Components.Count <= 0) ? reciepe.Item.id : reciepe.Components[0].id);
				ti.Init(customSprite ?? sprite, base.target, reciepe, active, (!active) ? reciepe.Level : num, base.target is EntityProducer);
			}
			else
			{
				Sprite icon = reciepe.Item.Data.icon;
				int id = reciepe.Item.id;
				ti.Init(customSprite ?? icon, base.target, reciepe, active, (!active) ? reciepe.Level : id, base.target is EntityProducer);
			}
			if (!active)
			{
				yield break;
			}
			yield return time;
		}
		yield return null;
	}

	protected override void InitReciept(List<ItemCraftData> _reciept)
	{
		base.getRecieptItems.Clear();
		_reciept = CheckLevelReciept(_reciept);
		if (_reciept.Count <= itemOnPagesCount)
		{
			SetAxis(_reciept.Count > 2);
			int num = 1;
			foreach (ItemCraftData item in _reciept)
			{
				if (item.Item.id != Player.Current.Items.Experience.id)
				{
					Sprite icon = item.Item.Data.icon;
					bool flag = item.Level <= Player.Current.level;
					ReceipeItem component = base.getRecieptItems.getElement(num, true).GetComponent<ReceipeItem>();
					component.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);
					component.Init(icon, base.target, item, flag, (!flag) ? item.Level : item.Item.id, base.target is EntityProducer);
					num++;
				}
			}
			nextPageButton.transform.parent.gameObject.SetActive(false);
			LoadAllItems();
		}
		else
		{
			SetList(_reciept);
		}
		EntityCategory category = base.target.EntityData.Category;
		if (category == EntityCategory.Factory)
		{
			UIEventManager.OnProducerDragStart.Execute(base.target);
		}
	}

	public override void OnOpen()
	{
		nextPageButton.onClick.AddListener(NextPage);
		base.OnOpen();
	}

	public override void OnClose()
	{
		nextPageButton.onClick.RemoveAllListeners();
		HidePanelAndItems();
		base.OnClose();
	}
}

using System;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class UIRepairBoatInterface : WindowBase
{
	[SerializeField]
	protected Button closeButton;

	[SerializeField]
	protected Button upgradeButton;

	[SerializeField]
	protected GUIList needsPrefab;

	[SerializeField]
	protected Text questionText;

	[SerializeField]
	protected Text titleText;

	protected IList<Item> needs;

	private Action onUpgrade;

	public virtual void Upgrade()
	{
		Close();
	}

	protected void Init()
	{
		int num = 0;
		foreach (Item need in needs)
		{
			(needsPrefab.getElement(num) as ItemPrefab).Init(need);
			num++;
		}
	}

	public void Set(IList<Item> needs, Action onUpgrade, int currentLevelBoat = -1)
	{
		Open();
		this.needs = needs;
		this.onUpgrade = onUpgrade;
		Init();
		questionText.text = Language.Get("repair_boat_question");
		titleText.text = Language.Get("repair_boat_title");
	}

	private void Set(IList<Item> needs, Action onUpgrade, string title, string question)
	{
		Open();
		this.needs = needs;
		this.onUpgrade = onUpgrade;
		Init();
		questionText.text = Language.Get(question);
		titleText.text = Language.Get(title);
	}

	public override void OnOpen()
	{
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		upgradeButton.onClick.AddListener(delegate
		{
			if (onUpgrade != null)
			{
				onUpgrade();
			}
			Upgrade();
		});
	}

	public override void OnClose()
	{
		closeButton.onClick.RemoveAllListeners();
		upgradeButton.onClick.RemoveAllListeners();
		needsPrefab.Clear();
	}

	public static void Show(IList<Item> items, Action onUpgrade)
	{
		GUIManager.Instance.GetWindow<UIRepairBoatInterface>().Set(items, onUpgrade);
	}

	public static void Show(IList<Item> items, Action onUpgrade, string title, string question)
	{
		GUIManager.Instance.GetWindow<UIRepairBoatInterface>().Set(items, onUpgrade, title, question);
	}
}

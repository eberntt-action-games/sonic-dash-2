using System;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class UILastSeed : WindowBase
{
	[SerializeField]
	private Button okButton;

	[SerializeField]
	private Button noButton;

	[SerializeField]
	private GUIList items;

	public override void OnClose()
	{
		noButton.onClick.RemoveAllListeners();
		okButton.onClick.RemoveAllListeners();
	}

	public override void OnOpen()
	{
		noButton.onClick.AddListener(base.Close);
	}

	private void Set(Action ok, Action no, List<Item> last)
	{
		items.Clear();
		Open();
		int num = 0;
		foreach (Item item in last)
		{
			(items.getElement(num) as ItemPrefab).Init(item.id, item.Count.ToString());
			num++;
		}
		okButton.onClick.AddListener(delegate
		{
			ok.Execute();
			Close();
		});
		noButton.onClick.AddListener(no.Execute);
	}

	public static void Show(Action ok, Action no, List<Item> last)
	{
		GUIManager.Instance.GetWindow<UILastSeed>().Set(ok, no, last);
	}
}

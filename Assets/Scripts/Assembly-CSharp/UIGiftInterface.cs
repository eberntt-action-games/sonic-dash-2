using System.Collections.Generic;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;

public class UIGiftInterface : WindowBase
{
	[SerializeField]
	private Animator giftAnim;

	[SerializeField]
	private GUIList items;

	protected IList<Item> gifts;

	private void Set(IList<Item> gifts)
	{
		Open();
		this.gifts = gifts;
	}

	public static void Show(IList<Item> gifts)
	{
		GUIManager.Instance.GetWindow<UIGiftInterface>().Set(gifts);
	}
}

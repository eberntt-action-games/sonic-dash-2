using System;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIDialogButton : UIDialogPart
{
	public abstract class Data : UIDialog.Data
	{
		public string Text;

		public Action OnPressed;

		public bool CallOnClose;

		public Item Item;

		public Data(string _text, Action _onPressed = null, bool _callOnClose = false, Item _itemDisplay = null)
		{
			Text = _text;
			OnPressed = _onPressed;
			CallOnClose = _callOnClose;
			Item = _itemDisplay;
		}
	}

	public Button Button;

	public Text Text;

	public GameObject ItemPanel;

	public Image ItemIcon;

	public Text ItemCount;

	public override void Init(UIDialog _owmer, UIDialog.Data _data, ref Action _onClosed)
	{
		Data info = (Data)_data;
		if (info.CallOnClose && info.OnPressed != null)
		{
			_onClosed = (Action)Delegate.Combine(_onClosed, (Action)delegate
			{
				info.OnPressed();
			});
		}
		Button.onClick.RemoveAllListeners();
		UnityAction call = _owmer.ExecuteAndClose(info.OnPressed);
		Button.onClick.AddListener(call);
		if (Text != null)
		{
			Text.text = info.Text;
		}
		ItemPanel.SetActive(info.Item != null);
		if (info.Item != null)
		{
			ItemIcon.sprite = info.Item.Data.icon;
			ItemCount.text = info.Item.Count.ToString();
		}
	}
}

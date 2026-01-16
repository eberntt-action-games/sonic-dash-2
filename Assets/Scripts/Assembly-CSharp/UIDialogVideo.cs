using System;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.UI;

public class UIDialogVideo : UIDialogPart
{
	public Image Icon;

	public Text CountText;

	public Button WatchButton;

	public GameObject Panel;

	public override void Init(UIDialog _owner, UIDialog.Data _data, ref Action _onClosed)
	{
		UIDialog.VideoButton info = (UIDialog.VideoButton)_data;
		Icon.sprite = info.RecievedItem.Data.icon;
		CountText.text = "x" + info.RecievedItem.Count.ToString();
		WatchButton.onClick.RemoveAllListeners();
		WatchButton.onClick.AddListener(delegate
		{
			AdsForanj.ShowRewardVideo(delegate(bool _isOk)
			{
				if (_isOk)
				{
					Player.Current.Items.AddItem(info.RecievedItem, null, StatisticTag.PROMO, ProcessMethod.NoCheck, DisplayType.Popup);
					info.OnWatched.Execute();
				}
				else
				{
					SoaringText.instance.Init(Language.Get("ads_skipped"));
				}
				_owner.Close();
			});
		});
		Panel.SetActive(info.RecievedItem.id != Item.CoinID && AdsForanj.RewardVideoReady());
	}
}

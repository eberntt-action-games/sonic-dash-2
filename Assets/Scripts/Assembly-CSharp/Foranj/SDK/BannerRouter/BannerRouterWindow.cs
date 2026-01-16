using System;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using Foranj.SDK.Networking;
using UnityEngine;
using UnityEngine.UI;

namespace Foranj.SDK.BannerRouter
{
	public class BannerRouterWindow : WindowBase
	{
		protected List<LoadedFile> banners;

		public BannerButton bannerButton;

		protected LoadedFile myFile;

		public int maxBannersCount = 6;

		public Text infoText;

		private LoadedFile RandomFile
		{
			get
			{
				int num = 0;
				foreach (LoadedFile banner in banners)
				{
					num += banner.GetIntValue(FileParam.PERCENT);
				}
				int num2 = UnityEngine.Random.Range(0, num);
				int num3 = 0;
				LoadedFile loadedFile = null;
				foreach (LoadedFile banner2 in banners)
				{
					int intValue = banner2.GetIntValue(FileParam.PERCENT);
					if (loadedFile == null || intValue > loadedFile.GetIntValue(FileParam.PERCENT))
					{
						loadedFile = banner2;
					}
					num3 += intValue;
					if (num3 >= num2)
					{
						return banner2;
					}
				}
				return loadedFile;
			}
		}

		protected override void Awake()
		{
			base.Awake();
		}

		protected void UpdateBanners(bool hasNew)
		{
			banners = BannerRouter.banners;
			if (banners != null)
			{
				myFile = RandomFile;
				if (!(myFile == null))
				{
					BannerRouter.SetEvent(RouterEvent.SHOWB, myFile.check);
					bannerButton.init(myFile);
				}
			}
		}

		public override void OnOpen()
		{
			base.OnOpen();
			infoText.text = BannerRouter.instance.InstallRewardRubies.ToString();
		}

		public override void OnClose()
		{
			base.OnClose();
			BannerRouter.Updated = (Action<bool>)Delegate.Remove(BannerRouter.Updated, new Action<bool>(UpdateBanners));
		}
	}
}

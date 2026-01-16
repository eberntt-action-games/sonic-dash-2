using Foranj.SDK;
using Foranj.SDK.BannerRouter;
using Foranj.SDK.GUI;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class QuitWindow : BannerRouterWindow
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button MoreAppsButton;

	public Button QuitButton;

	public static void Show(bool pShowQuitButton)
	{
		if (pShowQuitButton && Player.Active.IsCurrent())
		{
			Player.Current.Save(true);
		}
		QuitWindow window = GUIManager.Instance.GetWindow<QuitWindow>();
		window.QuitButton.gameObject.SetActive(pShowQuitButton);
		window.UpdateBanners(true);
		if (window.banners == null || window.myFile == null)
		{
			if (pShowQuitButton)
			{
				NativeTools.QuitApplication();
			}
		}
		else
		{
			window.Open();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		QuitButton.onClick.AddListener(QuitButtonClick);
		MoreAppsButton.onClick.AddListener(MoreAppsButtonClick);
	}

	public override void OnOpen()
	{
		UpdateBanners(true);
		base.OnOpen();
		WindowBackground.Show(true, this);
		MoreAppsButton.gameObject.SetActive(TapjoyForanj.OffersCached);
		if (banners == null || myFile == null)
		{
			if (QuitButton.gameObject.activeSelf)
			{
				NativeTools.QuitApplication();
			}
			else
			{
				Close();
			}
		}
	}

	private void QuitButtonClick()
	{
		NativeTools.QuitApplication();
	}

	private void MoreAppsButtonClick()
	{
		TapjoyForanj.ShowOffers();
		Close();
	}
}

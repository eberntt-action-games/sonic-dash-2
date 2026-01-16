using System;
using Foranj.SDK;
using Foranj.SDK.Config;
using Foranj.SDK.GUI;
using Foranj.SDK.SocialPlatforms;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class UISettingsInterface : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private SpriteToggle soundButton;

	[SerializeField]
	private SpriteToggle musicButton;

	[SerializeField]
	private Button facebookButton;

	[SerializeField]
	private Button forumButton;

	[SerializeField]
	private Button helpButton;

	[SerializeField]
	private Button policyButton;

	[SerializeField]
	private GameObject languagePanel;

	private LanguageToggleButton[] buttons;

	[SerializeField]
	private Button infoButton;

	protected override void Awake()
	{
		base.Awake();
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		infoButton.onClick.AddListener(delegate
		{
			GUIManager.Instance.GetWindow<UISystemInfo>().Show(CurrentBundle.fullInfo);
		});
		facebookButton.onClick.AddListener(delegate
		{
			SpriteToggle st = facebookButton.GetComponent<SpriteToggle>();
			if (SocialManager.facebookLoggedIn)
			{
				SocialManager.FacebookLogout();
				st.Active = false;
			}
			else
			{
				SocialManager.FacebookLogin(delegate
				{
					st.Active = true;
				});
			}
			Close();
		});
		if (buttons == null)
		{
			buttons = languagePanel.GetComponentsInChildren<LanguageToggleButton>(true);
			LanguageToggleButton[] array = buttons;
			foreach (LanguageToggleButton languageToggleButton in array)
			{
				languageToggleButton.OnPress = (Action<LanguageCode>)Delegate.Combine(languageToggleButton.OnPress, new Action<LanguageCode>(SwitchLanguage));
			}
		}
		soundButton.GetComponent<Button>().onClick.AddListener(delegate
		{
			SoundManager.ToggleSound(!SoundManager.sfx);
			soundButton.Active = SoundManager.sfx;
		});
		musicButton.GetComponent<Button>().onClick.AddListener(delegate
		{
			SoundManager.ToggleMusic(!SoundManager.music);
			musicButton.Active = SoundManager.music;
		});
	}

	private void Forums()
	{
		NativeTools.OpenURL(BundleManager.forumLink);
	}

	public static void Help()
	{
		string reportText = string.Empty;
		UIDialog.Show(Language.Get("rate_report"), new UIDialog.TextInput(Language.Get("report_write"), delegate(string input)
		{
			reportText = input;
		}), new UIDialog.ButtonDefault(Language.Get("continue"), delegate
		{
			MakeReport(reportText);
		}));
	}

	public static void MakeReport(string _additionalInfo = null)
	{
		string text = PlayerPrefs.GetString("data_0");
		string text2;
		string url;
		if (string.IsNullOrEmpty(_additionalInfo))
		{
			text2 = "Game data from " + Player.Current.UserId;
			url = string.Format("{0}\r\n\r\n{1}", CurrentBundle.fullInfo, text);
		}
		else
		{
			text2 = "Issue report from " + Player.Current.UserId;
			url = string.Format("{0}\r\n\r\n\r\n{1}\r\n\r\n{2}", _additionalInfo, CurrentBundle.fullInfo, text);
		}
		string pUrl = "mailto:" + BundleManager.HelpEmail + "?subject=" + text2 + "&body=" + StringUtils.EscapeURL(url);
		NativeTools.OpenURL(pUrl);
	}

	private void OpenPolicy()
	{
		NativeTools.OpenURL("http://foranj.com/privacy.html");
	}

	private void SwitchLanguage(LanguageCode code)
	{
		Language.SwitchLanguage(code);
		LanguageToggleButton[] array = buttons;
		foreach (LanguageToggleButton languageToggleButton in array)
		{
			languageToggleButton.SetActive(code == languageToggleButton.myLanguage);
		}
	}

	private void Init()
	{
		soundButton.Active = SoundManager.sfx;
		musicButton.Active = SoundManager.music;
		SwitchLanguage(Language.CurrentLanguage);
		SpriteToggle component = facebookButton.GetComponent<SpriteToggle>();
		if (component != null)
		{
			component.Active = SocialManager.facebookLoggedIn;
		}
	}

	public static void Show()
	{
		GUIManager.Instance.GetWindow<UISettingsInterface>().Open();
	}

	public override void OnOpen()
	{
		SpriteToggle component = facebookButton.GetComponent<SpriteToggle>();
		if (component != null)
		{
			component.Active = SocialManager.facebookLoggedIn;
		}
		forumButton.onClick.AddListener(Forums);
		helpButton.onClick.AddListener(Help);
		policyButton.onClick.AddListener(OpenPolicy);
		Init();
	}

	public override void OnClose()
	{
		forumButton.onClick.RemoveAllListeners();
		helpButton.onClick.RemoveAllListeners();
	}
}

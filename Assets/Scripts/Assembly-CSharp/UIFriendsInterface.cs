using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.SocialPlatforms;
using UnityEngine;
using UnityEngine.UI;

public class UIFriendsInterface : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button facebookButton;

	[SerializeField]
	private Button addButton;

	[SerializeField]
	private GUIList friendsList;

	[SerializeField]
	private Texture JamesIcon;

	[SerializeField]
	private ScrollRect scrollRect;

	public static Texture JamesTexture;

	private void Init()
	{
		facebookButton.gameObject.SetActive(!SocialManager.facebookLoggedIn);
		facebookButton.onClick.RemoveAllListeners();
		facebookButton.onClick.AddListener(delegate
		{
			if (SocialManager.facebookLoggedIn)
			{
				facebookButton.transform.parent.gameObject.SetActive(false);
			}
			else
			{
				SocialManager.FacebookLogin(Init);
			}
		});
		addButton.onClick.RemoveAllListeners();
		addButton.onClick.AddListener(delegate
		{
			if (SocialManager.facebookLoggedIn)
			{
				SocialManager.AppRequest();
			}
			else
			{
				SocialManager.FacebookLogin(Init);
			}
		});
		List<SocialManager.SocialData> friends = SocialManager.friends;
		int num = 0;
		foreach (SocialManager.SocialData item in friends)
		{
			if (!item.isBot)
			{
				FriendsIcon friendsIcon = (FriendsIcon)friendsList.getElement(num++);
				friendsIcon.Init(item);
			}
		}
	}

	public FriendsIcon GetFriend(string _fbid)
	{
		int index = SocialManager.friends.IndexOf((SocialManager.SocialData t) => t.id == _fbid);
		return (FriendsIcon)friendsList.entries.Get(index);
	}

	public void ScrollToBegin()
	{
		scrollRect.horizontalNormalizedPosition = 0f;
	}

	public static void Show()
	{
		GUIManager.Instance.GetWindow<UIFriendsInterface>().Open();
	}

	public override void OnOpen()
	{
		Player.OnActiveChanged += PlayerOnOnActiveChanged;
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		Init();
		SocialManager.OnFriendsLoaded += OnLoaded;
	}

	private void OnLoaded(List<SocialManager.SocialData> _socialDatas)
	{
		Init();
	}

	private void PlayerOnOnActiveChanged(Player player)
	{
		Close();
	}

	public override void OnClose()
	{
		Player.OnActiveChanged -= PlayerOnOnActiveChanged;
		closeButton.onClick.RemoveAllListeners();
		SocialManager.OnFriendsLoaded -= OnLoaded;
	}

	protected override void Awake()
	{
		JamesTexture = JamesIcon;
		Player.OnAfterLoaded += Player_OnAfterLoaded;
	}

	private void Player_OnAfterLoaded(Player player, bool isFirst)
	{
	}

	private void OnDestroy()
	{
		Player.OnAfterLoaded -= Player_OnAfterLoaded;
	}
}

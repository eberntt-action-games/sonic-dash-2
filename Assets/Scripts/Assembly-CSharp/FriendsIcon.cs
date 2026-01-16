using System;
using Foranj.SDK;
using Foranj.SDK.SocialPlatforms;
using UnityEngine;
using UnityEngine.UI;

public class FriendsIcon : GUIItem
{
	[SerializeField]
	protected new Text name;

	[SerializeField]
	protected RawImage image;

	[SerializeField]
	protected Button inviteButton;

	[SerializeField]
	protected EntityModeSwitcher modeSwitcher;

	private SocialManager.SocialData myFriend;

	private static FriendReward _rewards;

	private static FriendReward rewards
	{
		get
		{
			if (_rewards != null)
			{
				return _rewards;
			}
			_rewards = Player.Current.GetComponent<FriendReward>();
			return _rewards;
		}
	}

	public void Init(SocialManager.SocialData friend)
	{
		myFriend = friend;
		SocialManager.instance.LoadIcon(friend, delegate(Texture2D photo)
		{
			image.texture = photo;
		});
		SetName(friend);
		RefreshStatus();
		inviteButton.onClick.RemoveAllListeners();
		inviteButton.onClick.AddListener(delegate
		{
			if (myFriend.Status == SocialManager.SocialData.SaveStatus.Available)
			{
				Players.LoadFriend(myFriend);
				RefreshStatus();
			}
			else
			{
				myFriend.OnServerResponse -= CheckResponse;
				myFriend.OnServerResponse += CheckResponse;
				if (myFriend.Status == SocialManager.SocialData.SaveStatus.Unavailable)
				{
					SocialManager.DownLoadProfile(myFriend);
				}
				else if (myFriend.Status == SocialManager.SocialData.SaveStatus.WaitingForResponse)
				{
					SoaringText.instance.Init("friendLoading");
				}
				RefreshStatus();
			}
		});
	}

	private void RefreshStatus()
	{
		SocialManager.SocialData.SaveStatus saveStatus = myFriend.Status;
		if (Players.ActiveOrLoading.UserId == myFriend.id && !Players.ActiveOrLoading.Loaded)
		{
			saveStatus = SocialManager.SocialData.SaveStatus.WaitingForResponse;
		}
		image.material = ((saveStatus != SocialManager.SocialData.SaveStatus.Available) ? Materials.Get(MaterialType.Grayscale) : null);
		if (saveStatus == SocialManager.SocialData.SaveStatus.WaitingForResponse)
		{
			modeSwitcher.Mode = 2;
		}
		else
		{
			modeSwitcher.Mode = (rewards.CanCollectReward(myFriend.id) ? 1 : 0);
		}
	}

	private void CheckResponse(SocialManager.SocialData _socialData, SocialManager.SocialData.SaveStatus _saveStatus)
	{
		_socialData.OnServerResponse -= CheckResponse;
		RefreshStatus();
		if (Player.Current.IsCurrent())
		{
			Players.LoadFriend(myFriend);
		}
	}

	public void Init(SocialManager.SocialData friend, Action<SocialManager.SocialData> invite)
	{
		SocialManager.instance.LoadIcon(friend, delegate(Texture2D photo)
		{
			image.texture = photo;
		});
		SetName(friend);
		inviteButton.onClick.RemoveAllListeners();
		inviteButton.onClick.AddListener(delegate
		{
			if (invite != null)
			{
				invite(friend);
			}
		});
	}

	private void SetName(SocialManager.SocialData _friend)
	{
		if (_friend.name.Length > 16)
		{
			int num = _friend.name.IndexOf(" ");
			if (num != -1)
			{
				name.text = _friend.name.Substring(0, num);
				return;
			}
		}
		name.text = _friend.name;
	}
}

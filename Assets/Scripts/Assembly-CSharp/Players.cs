using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.SocialPlatforms;
using UnityEngine;

public class Players : MonoBehaviour
{
	private static Players Instance;

	private static Player player;

	private static List<Player> playersToUnload = new List<Player>();

	private static bool isLoading;

	public static Player ActiveOrLoading
	{
		get
		{
			return player;
		}
	}

	private void Awake()
	{
		Instance = this;
		player = Player.Current;
	}

	public static void LoadFriend(string _id, string name = null)
	{
		if (!isLoading)
		{
			Player.Current.Save();
			playersToUnload.Add(player);
			Player.OnBeforeLoad -= OnBeforeLoad;
			Player.OnBeforeLoad += OnBeforeLoad;
			player = Player.Create();
			player.name = name ?? _id;
			isLoading = true;
			Instance.StartCoroutine(WaitForLoad(player.Load(_id)));
		}
	}

	public static void LoadFriend(SocialManager.SocialData pFriend)
	{
		LoadFriend(pFriend.id, pFriend.name);
	}

	private static void OnBeforeLoad(Player _player, bool _b)
	{
		Player.OnBeforeLoad -= OnBeforeLoad;
		Unload();
	}

	public static void ReturnHome()
	{
		if (!isLoading && (!(player != null) || !player.IsCurrent()))
		{
			Player.Current.Save();
			playersToUnload.Add(player);
			Player.OnBeforeLoad -= OnBeforeLoad;
			Player.OnBeforeLoad += OnBeforeLoad;
			player = Player.Current;
			player.SetEnabled(true);
			isLoading = true;
			Instance.StartCoroutine(WaitForLoad(player.Load()));
		}
	}

	private static IEnumerator WaitForLoad(Coroutine _loadingRoutine)
	{
		yield return _loadingRoutine;
		isLoading = false;
		if (!player.Loaded)
		{
			string id = player.UserId;
			UIDialog.ShowQueued("Error".Localize(), "friend_missing".Localize(), new UIDialog.ButtonDefault("friend_remind".Localize(), delegate
			{
				SocialManager.FacebookPostFriendReminder(id);
			}));
			playersToUnload.Remove(Player.Current);
			playersToUnload.Add(player);
			player = null;
			ReturnHome();
		}
	}

	private static void Unload()
	{
		if (playersToUnload.Count == 0)
		{
			return;
		}
		foreach (Player item in playersToUnload)
		{
			if (!(item == null))
			{
				item.SetEnabled(false);
				if (!item.IsCurrent())
				{
					UnityEngine.Object.Destroy(item.gameObject);
				}
			}
		}
		playersToUnload.Clear();
		Player.Current.CallTimeout(GC.Collect, 1f);
	}
}

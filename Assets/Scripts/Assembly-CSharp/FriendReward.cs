using System;
using System.Collections;
using System.Collections.Generic;
using Facebook.Unity;
using Foranj.SDK;
using Foranj.SDK.Config;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Pathfinding;
using UnityEngine;

public class FriendReward : PlayerStored
{
	[Serializable]
	public class ItemPack
	{
		public List<Item> Rewards = new List<Item>();
	}

	private class RewardInfo : ISerializable<JsonObject>
	{
		public string PlayerID = string.Empty;

		public RewardInfo()
		{
		}

		public RewardInfo(JsonObject _data)
		{
			Deserialize(_data);
		}

		public JsonObject Serialize()
		{
			if (string.IsNullOrEmpty(PlayerID))
			{
				return null;
			}
			JsonObject jsonObject = new JsonObject();
			jsonObject["id"] = PlayerID;
			return jsonObject;
		}

		public void Deserialize(JsonObject _data)
		{
			PlayerID = _data.Get<string>("id");
		}
	}

	public new const string NameShort = "frew";

	public new const string NameFull = "Friend Reward";

	[HideInInspector]
	public ClickerObject Prefab;

	[HideInInspector]
	public List<ItemPack> Packs;

	[Tooltip("Максимальное количество монет, которые можно получить у друзей в день")]
	public Expression CoinLimit = new Expression("50 + L * 25");

	private int coinCollected;

	public string[] PictureLinks;

	public static FriendReward Instance;

	private bool IsReady = true;

	private ClickerObject existing;

	private List<RewardInfo> collectInfo = new List<RewardInfo>();

	public override bool CanSave()
	{
		return true;
	}

	private void Awake()
	{
		Instance = this;
		MapObject.OnAllCollidersActivated += OnLoad;
		Player.OnAfterLoaded += OnLoad;
	}

	private void OnDestroy()
	{
		MapObject.OnAllCollidersActivated -= OnLoad;
		Player.OnAfterLoaded -= OnLoad;
	}

	public bool CanCollectReward(string _id)
	{
		if (string.IsNullOrEmpty(_id))
		{
			return false;
		}
		return collectInfo.Find((RewardInfo t) => t.PlayerID == _id) == null;
	}

	private void OnLoad()
	{
		if (!Player.IsCurrent())
		{
			MapObject.OnAllCollidersActivated -= OnLoad;
		}
		else
		{
			if (!IsReady)
			{
				return;
			}
			IsReady = false;
			if (existing != null)
			{
				UnityEngine.Object.Destroy(existing.gameObject);
				existing = null;
			}
			if (Player.Active.IsCurrent())
			{
				return;
			}
			RewardInfo rewardInfo = collectInfo.Find((RewardInfo t) => t.PlayerID == Player.Active.UserId);
			if (rewardInfo != null)
			{
				return;
			}
			existing = UnityEngine.Object.Instantiate(Prefab.gameObject).GetComponent<ClickerObject>();
			existing.ClickableForOtherPlayer = true;
			Area random = AreaManager.instance.AreasUnlocked.GetRandom();
			List<GridNode> list = random.Nodes.FindAll((GridNode n) => n.mapObject == null && (n.SafetyZones == null || n.SafetyZones.Count == 0) && n.Tag == 0);
			if (list.Count > 0)
			{
				existing.transform.position = (Vector3)list.GetRandom().position;
			}
			else
			{
				existing.transform.position = random.ZoneBorder.GetRandomPoint();
			}
			existing.OnCollectThis += delegate
			{
				Item[] array = Packs.GetRandom().Rewards.ToArray();
				int num = CoinLimit.EvaluateToInt(new Expression.Arg("L", Player.level));
				for (int num2 = array.Length - 1; num2 >= 0; num2--)
				{
					Item item = array[num2];
					if (item.id == ItemDatabase.instance.basicCurrencyId)
					{
						if (coinCollected + (int)item.Count > num)
						{
							item.Count = Math.Max(0, num - coinCollected);
						}
						coinCollected += item.Count;
					}
				}
				Player.Current.Items.AddItems(array, existing.gameObject, StatisticTag.FRIEND_REWARD, ProcessMethod.NoCheck, DisplayType.Drop);
				collectInfo.Add(new RewardInfo
				{
					PlayerID = Player.Active.UserId
				});
				StartCoroutine(PostMessage());
			};
		}
	}

	private IEnumerator PostMessage()
	{
		yield return new WaitForSeconds(2f);
		FB.FeedShare(Player.Active.UserId, new Uri(BundleManager.forumLink), Language.Get("friendRewardName"), Language.Get("friendRewardCaption"), Language.Get("friendRewardDescription"), new Uri(PictureLinks.GetRandom()), null, delegate(IShareResult _result)
		{
			Debug.Log(_result.RawResult);
		});
	}

	private void PostResult(IGraphResult _result)
	{
		Debug.Log(_result.RawResult);
	}

	private void OnLoad(Player _player, bool _b)
	{
		if (!Player.IsCurrent())
		{
			Player.OnAfterLoaded -= OnLoad;
			return;
		}
		if (existing != null)
		{
			UnityEngine.Object.Destroy(existing.gameObject);
			existing = null;
		}
		IsReady = true;
	}

	public override JsonObject Serialize()
	{
		if (Player.IsDateChangedNow || collectInfo.Count == 0)
		{
			coinCollected = 0;
			collectInfo.Clear();
			return null;
		}
		JsonObject jsonObject = new JsonObject();
		JsonArray jsonArray = new JsonArray();
		foreach (RewardInfo item in collectInfo)
		{
			jsonArray.Add(item.Serialize());
		}
		jsonObject["l"] = jsonArray;
		jsonObject["c"] = coinCollected;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		collectInfo.Clear();
		coinCollected = 0;
		if (Player.IsDateChanged)
		{
			return;
		}
		JsonArray jsonArray = _data.Get<JsonArray>("l");
		if (jsonArray != null)
		{
			foreach (JsonObject item in jsonArray)
			{
				collectInfo.Add(new RewardInfo(item));
			}
		}
		coinCollected = _data.Get("c", 0);
	}
}

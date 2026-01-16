using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Facebook.Unity;
using Facebook.Unity.Mobile.Android;
using Foranj.SDK.Config;
using Foranj.SDK.Networking;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using JetBrains.Annotations;
using UnityEngine;

namespace Foranj.SDK.SocialPlatforms
{
	public class SocialManager : PlayerStored
	{
		public class SocialData
		{
			public enum SaveStatus : byte
			{
				Unavailable = 0,
				WaitingForResponse = 1,
				Available = 2
			}

			public string id;

			public string name;

			public int level;

			public long lastLoadTime;

			public bool profileLoading;

			public string photo
			{
				get
				{
					return string.Format("{0}/{1}.png", basePath, id);
				}
			}

			public Texture2D texture
			{
				get
				{
					Texture2D texture2D = new Texture2D(160, 160);
					texture2D.LoadImage(File.ReadAllBytes(photo));
					return texture2D;
				}
			}

			public SaveStatus Status
			{
				get
				{
					if (profileLoading)
					{
						return SaveStatus.WaitingForResponse;
					}
					if (lastLoadTime > 0 && Clocks.time - lastLoadTime > 86400)
					{
						return SaveStatus.Unavailable;
					}
					if (!PlayerPrefs.HasKey(id))
					{
						return SaveStatus.Unavailable;
					}
					return SaveStatus.Available;
				}
			}

			public bool isBot
			{
				get
				{
					return "James".Equals(id);
				}
			}

			public event Action<SocialData, SaveStatus> OnServerResponse;

			public void Parse(JsonObject data)
			{
				if (data.ContainsKey("id"))
				{
					id = data["id"].ToString();
				}
				else if (data.ContainsKey("\"id"))
				{
					id = data["\"id"].ToString();
				}
				if (data.ContainsKey("name") || data.ContainsKey("first_name"))
				{
					if (data.ContainsKey("name"))
					{
						name = data["name"].ToString().Trim();
					}
					else
					{
						name = data["first_name"].ToString().Trim();
					}
					if (name.Contains("u0"))
					{
						name = name.Replace("\\", string.Empty);
						name = name.Replace(" ", "u0020");
						name = name.Replace("u0", "\\u0");
						name = UnicodeToCharacter(name);
					}
				}
				if (data.ContainsKey("level") && data["level"] != null)
				{
					level = int.Parse(data["level"].ToString());
				}
				if (data.ContainsKey("lt"))
				{
					long.TryParse(data["lt"].ToString(), out lastLoadTime);
				}
			}

			public JsonObject Serialize()
			{
				JsonObject jsonObject = new JsonObject();
				jsonObject.Add("id", id);
				jsonObject.Add("name", name);
				if (lastLoadTime > 0 && Clocks.time - lastLoadTime < 86400 && !profileLoading)
				{
					jsonObject.Add("lt", lastLoadTime.ToString());
				}
				if (level > 0)
				{
					jsonObject.Add("level", level);
				}
				return jsonObject;
			}

			public IEnumerator ProfileLoader()
			{
				profileLoading = true;
				lastLoadTime = Clocks.time;
				yield return instance.StartCoroutine(ServerDataTransfer.getDataFromServer(id));
				if (ServerDataTransfer.lastUID.Equals(id))
				{
					ServerDataTransfer.SaveDataOnPref(id, ServerDataTransfer.lastLoadedData, id);
				}
				else
				{
					lastLoadTime = 0L;
				}
				profileLoading = false;
				this.OnServerResponse.Execute(this, Status);
			}
		}

		public delegate void EventHandler();

		public enum FriendSelectionType
		{
			ALL = 0,
			PLAYERS = 1,
			NON_PLAYERS = 2
		}

		public delegate void PhotoEventHandler(Texture2D photo);

		private static SocialManager _instance;

		public new const string NameShort = "sm";

		public new const string NameFull = "SocialManager";

		public static SocialData player;

		public static readonly List<SocialData> friends = new List<SocialData>();

		public static string basePath;

		private static bool _FirstLoad = false;

		private static string[] FriendFilterTypes = new string[3] { "None (default)", "app_users", "app_non_users" };

		private Coroutine _loader;

		private bool allIconsLoading;

		public static string id
		{
			get
			{
				if (AccessToken.CurrentAccessToken != null && AccessToken.CurrentAccessToken.UserId != null)
				{
					return AccessToken.CurrentAccessToken.UserId;
				}
				WebGLGateway.SendMsg("Empty AT");
				if (player == null)
				{
					return string.Empty;
				}
				return player.id;
			}
		}

		public static SocialManager instance
		{
			get
			{
				if (_instance != null)
				{
					return _instance;
				}
				_instance = Player.Current.GetComponent<SocialManager>();
				return _instance;
			}
		}

		public static bool facebookLoggedIn
		{
			get
			{
				return FB.IsLoggedIn;
			}
		}

		public static event Action<bool> OnLogin;

		public static event Action<List<SocialData>> OnFriendsLoaded;

		public override string GetNameShort()
		{
			return "sm";
		}

		public override string GetNameFull()
		{
			return "SocialManager";
		}

		private void Awake()
		{
			if (instance != null && !instance.Equals(this))
			{
				base.gameObject.SetActive(false);
				return;
			}
			basePath = string.Format("{0}/{1}", Application.persistentDataPath, "FBTextures").Replace("\\", string.Empty).Trim();
			Player.OnAfterLoaded -= OnAfterLoaded;
			Player.OnAfterLoaded += OnAfterLoaded;
		}

		private void OnAfterLoaded(Player pPlayer, bool pFirstLoad)
		{
			if (pFirstLoad)
			{
				_FirstLoad = pFirstLoad;
				Init();
			}
		}

		public static void Init()
		{
			FB.Init(OnFBInitComplete);
		}

		public override JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			JsonArray jsonArray = new JsonArray();
			foreach (SocialData friend in friends)
			{
				jsonArray.Add(friend.Serialize());
			}
			jsonObject.Add("friends", jsonArray);
			if (player != null)
			{
				jsonObject["pl"] = player.Serialize();
			}
			return jsonObject;
		}

		public override void Deserialize([CanBeNull] JsonObject _data)
		{
			if (Player.IsCurrent())
			{
				friends.Clear();
				JsonArray jsonArray = _data.Get<JsonArray>("friends");
				if (jsonArray != null)
				{
					Load(jsonArray, true);
				}
				JsonObject jsonObject = _data.Get<JsonObject>("pl");
				if (jsonObject != null)
				{
					player = new SocialData();
					player.Parse(jsonObject);
				}
			}
		}

		private static void OnFBInitComplete()
		{
			if (facebookLoggedIn && _FirstLoad)
			{
				GetFriends();
			}
			_FirstLoad = false;
			AndroidFacebook androidFacebook = FB.FacebookImpl as AndroidFacebook;
			string text = ((androidFacebook == null) ? string.Empty : androidFacebook.KeyHash);
		}

		public static void FacebookLogin(InitDelegate callback = null)
		{
			Player.Current.Save();
			FB.LogInWithReadPermissions(new string[2] { "public_profile", "user_friends" }, delegate(ILoginResult result)
			{
				if (result.Error != null)
				{
					Debug.LogError("<color=blue>FB:</color> login error " + result.Error);
					SocialManager.OnLogin.Execute(false);
				}
				else if (FB.IsLoggedIn)
				{
					if (callback != null)
					{
						callback();
					}
					OnFBLogin();
				}
				else
				{
					SocialManager.OnLogin.Execute(false);
				}
			});
		}

		private static void OnFBLogin()
		{
			SocialManager.OnLogin.Execute(true);
			GetMyInfo();
			GetFriends();
		}

		private static void GetMyInfo()
		{
			FB.API("/me?fields=id,birthday,name,gender", HttpMethod.GET, delegate(IGraphResult result)
			{
				JsonObject data = JsonObject.FromJson(result.RawResult);
				player = new SocialData();
				player.Parse(data);
				Player.Current.Save();
			});
		}

		private static void GetFriends()
		{
			FB.API("/me/friends?limit=500&fields=installed,id,birthday,name,gender", HttpMethod.GET, delegate(IGraphResult result)
			{
				if (!string.IsNullOrEmpty(result.Error))
				{
					Debug.LogError("<color=blue>FB:</color> Friends load error: " + result.Error);
					FacebookLogout();
				}
				else
				{
					JsonObject jsonObject = JsonObject.FromJson(result.RawResult);
					if (jsonObject.ContainsKey("data"))
					{
						Load((JsonArray)jsonObject["data"], false);
					}
					instance.StartCoroutine(instance.loadIcons());
				}
			});
		}

		public static void FriendSelector(string _title, string _message, int _max = -1, FriendSelectionType _selectionType = FriendSelectionType.NON_PLAYERS)
		{
			int? maxRecipients = ((_max <= 0) ? ((int?)null) : new int?(_max));
			List<object> list = new List<object>();
			if (_selectionType != FriendSelectionType.ALL)
			{
				list.Add(FriendFilterTypes[(int)_selectionType]);
			}
			FB.AppRequest(_message, null, (list.Count <= 0) ? null : list, null, maxRecipients, "{}", _title);
		}

		public static void AppRequest()
		{
			Player.Current.Save();
			if (facebookLoggedIn)
			{
				FB.AppRequest("Please Help!", null, null, null, null, string.Empty, string.Empty);
			}
			else
			{
				FacebookLogin();
			}
		}

		public static void FacebookLogout()
		{
			FB.LogOut();
		}

		public static void FacebookPostLevelUp(int level)
		{
			if (FB.IsLoggedIn)
			{
				Player.Current.Save();
				FB.ShareLink(new Uri(BundleManager.forumLink), string.Format(Language.Get("lvl_up_post_title"), level), Language.Get("lvl_up_post"), new Uri(FriendReward.Instance.PictureLinks.GetRandom()), ShareResultCall);
			}
		}

		public static void FacebookPostFriendReminder(string userId)
		{
			if (FB.IsLoggedIn)
			{
				FB.FeedShare(userId, new Uri(BundleManager.forumLink), Language.Get("friendRemindName"), Language.Get("friendRemindCaption"), Language.Get("friendRemindDescription"), new Uri(FriendReward.Instance.PictureLinks.GetRandom()), null, delegate(IShareResult _result)
				{
					Debug.Log(_result.RawResult);
				});
			}
		}

		public static void OpenGroupFBApp()
		{
			string forumLinkShort = BundleManager.forumLinkShort;
			string package = "com.facebook.katana";
			string package2 = "com.facebook.lite";
			if (CheckPackageAppIsPresent(package))
			{
				Application.OpenURL("fb://page/" + forumLinkShort);
			}
			else if (CheckPackageAppIsPresent(package2))
			{
				Application.OpenURL("fblite://page/" + forumLinkShort);
			}
			else
			{
				NativeTools.OpenURL(BundleManager.forumLink);
			}
		}

		private static bool CheckPackageAppIsPresent(string _package)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getPackageManager", new object[0]);
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>("getInstalledPackages", new object[1] { 0 });
			int num = androidJavaObject3.Call<int>("size", new object[0]);
			for (int i = 0; i < num; i++)
			{
				AndroidJavaObject androidJavaObject4 = androidJavaObject3.Call<AndroidJavaObject>("get", new object[1] { i });
				string text = androidJavaObject4.Get<string>("packageName");
				if (text.CompareTo(_package) == 0)
				{
					return true;
				}
			}
			return false;
		}

		private static void ShareResultCall(IResult results)
		{
			if (string.IsNullOrEmpty(results.Error))
			{
				return;
			}
			List<string> list = new List<string>();
			list.Add("publish_actions");
			FB.LogInWithPublishPermissions(list, delegate(ILoginResult result)
			{
				if (!string.IsNullOrEmpty(result.RawResult))
				{
					FacebookPostLevelUp(Player.Current.level);
				}
			});
		}

		public static string UnicodeToCharacter(string inStr)
		{
			string text = inStr;
			if (Regex.Match(inStr, ".*\\\\u.*").Success)
			{
				Regex regex = new Regex("\\\\[uU]([0-9A-Fa-f]{4})");
				text = regex.Replace(text, (Match match) => ((char)int.Parse(match.Value.Substring(2), NumberStyles.HexNumber)/*cast due to .constrained prefix*/).ToString());
			}
			return text;
		}

		public static void Load(JsonArray data, bool fromSave)
		{
			if (data == null)
			{
				return;
			}
			if (!fromSave)
			{
				Statistics.SetUserFriendCount(data.Count);
			}
			string id;
			foreach (JsonObject datum in data)
			{
				if (datum == null)
				{
					continue;
				}
				if (datum.ContainsKey("id"))
				{
					id = datum["id"].ToString();
				}
				else if (datum.ContainsKey("\"id"))
				{
					id = datum["\"id"].ToString();
				}
				else if (datum.ContainsKey("uid"))
				{
					id = datum["uid"].ToString();
				}
				else
				{
					id = data.ToString();
				}
				if (id != string.Empty)
				{
					SocialData socialData = friends.Find((SocialData sd) => sd.id.Equals(id));
					if (socialData == null)
					{
						socialData = new SocialData();
						socialData.Parse(datum);
						friends.Add(socialData);
					}
					else
					{
						socialData.Parse(datum);
					}
				}
			}
		}

		public static void DownLoadProfile(SocialData pData)
		{
			switch (pData.Status)
			{
			case SocialData.SaveStatus.Available:
				Debug.LogError("Alredy loaded ");
				break;
			case SocialData.SaveStatus.Unavailable:
				pData.lastLoadTime = -1L;
				break;
			default:
				Debug.LogError("unknown state: " + pData.Status);
				break;
			case SocialData.SaveStatus.WaitingForResponse:
				break;
			}
			instance.CheckLoad();
		}

		private void CheckLoad()
		{
			SocialData socialData = null;
			foreach (SocialData friend in friends)
			{
				if (friend.profileLoading && Clocks.time - friend.lastLoadTime < 15)
				{
					return;
				}
				if (friend.lastLoadTime < 0 || friend.profileLoading)
				{
					socialData = friend;
				}
			}
			if (socialData != null)
			{
				if (_loader != null)
				{
					StopCoroutine(_loader);
				}
				_loader = StartCoroutine(ProfileLoader(socialData));
			}
		}

		private IEnumerator ProfileLoader(SocialData pData)
		{
			yield return StartCoroutine(pData.ProfileLoader());
			_loader = null;
			CheckLoad();
		}

		private IEnumerator loadIcons()
		{
			allIconsLoading = true;
			yield return null;
			foreach (SocialData d in friends)
			{
				yield return StartCoroutine(LoadIconRoutine(d, null));
				yield return null;
			}
			allIconsLoading = false;
			SocialManager.OnFriendsLoaded.Execute(friends);
		}

		public void LoadIcon(SocialData socialData, PhotoEventHandler onLoaded)
		{
			if (File.Exists(socialData.photo))
			{
				if (onLoaded != null)
				{
					onLoaded(socialData.texture);
				}
			}
			else
			{
				StartCoroutine(LoadIconRoutine(socialData, onLoaded));
			}
		}

		private IEnumerator LoadIconRoutine(SocialData socialData, PhotoEventHandler onLoaded)
		{
			yield return null;
			while (onLoaded != null && allIconsLoading)
			{
				yield return null;
			}
			if (!File.Exists(socialData.photo))
			{
				yield return StartCoroutine(DownloadPicture(string.Format("https://graph.facebook.com/{0}/picture?access_token={1}", socialData.id, (AccessToken.CurrentAccessToken == null) ? null : AccessToken.CurrentAccessToken.TokenString), socialData));
			}
			if (File.Exists(socialData.photo) && onLoaded != null)
			{
				onLoaded(socialData.texture);
			}
		}

		private static IEnumerator DownloadPicture(string url, SocialData sd)
		{
			yield return null;
			WWW www = new WWW(url);
			yield return www;
			if (www == null || !(www.texture != null))
			{
				yield break;
			}
			try
			{
				if (!Directory.Exists(basePath))
				{
					Directory.CreateDirectory(basePath);
				}
				Texture2D texture = www.texture;
				File.WriteAllBytes(sd.photo, texture.EncodeToPNG());
			}
			catch (Exception ex)
			{
				Debug.LogError("<color=blue>FB:</clolr> " + ex.Message);
			}
		}
	}
}

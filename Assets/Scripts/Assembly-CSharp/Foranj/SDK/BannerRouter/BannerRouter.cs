using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Config;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Networking;
using Foranj.SDK.Plugins;
using Foranj.SDK.SocialPlatforms;
using Foranj.SDK.Tools;
using UnityEngine;

namespace Foranj.SDK.BannerRouter
{
	public class BannerRouter : MonoBehaviour
	{
		public static BannerRouter instance;

		public int InstallRewardRubies;

		private static string _serverAddress = null;

		private FileLoader files;

		private LoadedFile config;

		private List<LoadedFile> _banners = new List<LoadedFile>();

		public static Action<bool> Updated;

		private static float _timer = float.MaxValue;

		private bool isFirstLoad = true;

		private static Dictionary<RouterEvent, string> _events = new Dictionary<RouterEvent, string>();

		private static Coroutine _coroutine;

		private static string serverAddress
		{
			get
			{
				if (string.IsNullOrEmpty(_serverAddress))
				{
					_serverAddress = BannerRouterConfig.serverURL + CurrentBundle.platform.ToString() + "/" + CurrentBundle.identifier + "/index4.php";
				}
				return _serverAddress;
			}
		}

		public static List<LoadedFile> banners
		{
			get
			{
				if (instance == null)
				{
					return null;
				}
				if (instance._banners == null || instance._banners.Count < 1)
				{
					instance.CheckChangesWhenLoaded(true);
				}
				return instance._banners;
			}
		}

		private static string StringEvents
		{
			get
			{
				string text = string.Empty;
				foreach (KeyValuePair<RouterEvent, string> @event in _events)
				{
					string text2 = text;
					text = text2 + (byte)@event.Key/*cast due to .constrained prefix*/ + "|" + @event.Value + "^";
				}
				return text;
			}
		}

		public static void ResetTimer()
		{
			if (_timer > 1000f)
			{
				_timer = 300f;
			}
		}

		private static void HoldTimer()
		{
			_timer = 5f;
		}

		private static void DisableTimer()
		{
			_timer = float.MaxValue;
		}

		private void Update()
		{
			_timer -= Time.deltaTime;
			if (_timer < 0f)
			{
				if (Player.Current != null && Player.FBAvailible && Player.Active.IsCurrent())
				{
					DisableTimer();
					ShowBannerQueyed();
				}
				else
				{
					HoldTimer();
				}
			}
		}

		public void ShowBannerQueyed()
		{
			if ((GameCamera.GetRestrictions() & GameCamera.Restrictions.Clicks) == 0)
			{
				this.CallTimeout(delegate
				{
					GUIManager.Instance.CallInQueue(delegate
					{
						GUIManager.Instance.OpenWindow<UISuperFriendly>();
					});
				});
			}
			else
			{
				HoldTimer();
			}
		}

		private void Awake()
		{
			if (instance == null)
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
				instance = this;
				files = new FileLoader("twist", this, serverAddress);
				ResetTimer();
			}
			else
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		private void Start()
		{
			Deserialize();
			config = files.getFile("config", FileType.SETTINGS);
			if (isFirstLoad)
			{
				SetEvent(RouterEvent.FIRST, string.Empty);
			}
			else
			{
				SetEvent(RouterEvent.LOGIN, string.Empty);
			}
		}

		private void OnApplicationPause(bool p)
		{
			if (Player.Current.level < 5 || Player.Current.IsDateChanged || Player.Current.IsDateChangedNow)
			{
				ResetTimer();
			}
		}

		private void OnDisable()
		{
			SetEvent(RouterEvent.NONE, string.Empty);
		}

		private void prepareFiled(string[] columns, string[] data)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			string text6 = string.Empty;
			if (columns != null && data != null && columns.Length == data.Length)
			{
				for (int i = 0; i < columns.Length; i++)
				{
					switch (columns[i].Trim().ToLower())
					{
					case "name":
						text = data[i].Trim();
						break;
					case "checksum":
						text2 = data[i].Trim();
						break;
					case "link":
						text3 = data[i].Trim();
						break;
					case "art":
						text4 = data[i].Trim();
						break;
					case "perc":
						text5 = data[i].Trim();
						break;
					case "time":
						text6 = data[i].Trim();
						break;
					}
				}
			}
			else if (data != null && data.Length > 0)
			{
				string text7 = string.Empty;
				bool flag = false;
				foreach (string text8 in data)
				{
					text7 = text7 + text8 + "|";
					if (!string.IsNullOrEmpty(text8))
					{
						flag = true;
					}
				}
				if (flag)
				{
					Debug.LogError("error parcing " + text7);
				}
				return;
			}
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
			{
				LoadedFile file = files.getFile(text2);
				if (file.check != text2)
				{
					file.Clear();
					file.url = text4;
				}
				file.name = text2;
				file.link = text3;
				file.check = text2;
				file.SetValue(FileParam.DESCR, text);
				if (!string.IsNullOrEmpty(text5))
				{
					file.SetValue(FileParam.PERCENT, text5);
				}
				if (!string.IsNullOrEmpty(text6))
				{
					file.SetValue(FileParam.TIME, text6);
				}
				file.fileActual = true;
			}
		}

		private void WhenConfigFileLoaded()
		{
			files.Actualize(false);
			string[] array = config.asString.Split('\n');
			string[] array2 = null;
			string[] array3 = array;
			foreach (string text in array3)
			{
				string[] array4 = text.Split('\t');
				if (array2 == null)
				{
					array2 = array4;
				}
				else
				{
					prepareFiled(array2, array4);
				}
			}
			int num = files.DelNonActual();
			files.UpdateFiles(CheckChangesWhenLoaded);
			CheckChangesWhenLoaded(false);
			if (num > 0)
			{
				EntityBase ent = Player.Current.Entities.GetEntity("Storage");
				Action onPressed = delegate
				{
					Player.Current.Items.AddItem(ItemDatabase.instance.bankCurrencyId, instance.InstallRewardRubies, (!(ent != null)) ? null : ent.ViewGameObject, StatisticTag.PROMO, ProcessMethod.NoCheck);
					GUIManager.Instance.OpenWindow<UISuperFriendly>();
				};
				UIDialog.ShowQueued(Language.Get("award_title"), Language.Get("Twist_reward", num.ToString()), new List<Item>
				{
					new Item(Player.Current.Items.Gems.id, instance.InstallRewardRubies * num)
				}, new UIDialog.ButtonDefault("ok", onPressed, true));
			}
		}

		private void CheckChangesWhenLoaded(bool isFinished)
		{
			bool flag = false;
			foreach (LoadedFile file in files.files)
			{
				if (file.type == FileType.PICTURE && file.loaded && !_banners.Contains(file))
				{
					_banners.Add(file);
					flag = true;
				}
			}
			if (flag && Updated != null)
			{
				Updated(true);
			}
			Serialize();
		}

		private void Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject["list"] = files.Serialize();
			PlayerPrefs.SetString("twist", jsonObject.ToJson());
			PlayerPrefs.Save();
		}

		private void Deserialize()
		{
			try
			{
				string text = ((!PlayerPrefs.HasKey("twist")) ? string.Empty : PlayerPrefs.GetString("twist"));
				isFirstLoad = string.IsNullOrEmpty(text);
				if (!string.IsNullOrEmpty(text))
				{
					JsonObject jsonObject = JsonObject.FromJson(text);
					if (jsonObject != null && jsonObject.ContainsKey("list"))
					{
						files.Deserialize(jsonObject["list"].ToString());
					}
				}
			}
			catch
			{
			}
		}

		public static void click(LoadedFile pFile)
		{
			if (pFile == null)
			{
				Debug.Log("Empty file ");
				return;
			}
			Debug.Log("click to " + pFile.link);
			NativeTools.OpenURL(pFile.link);
			SetEvent(RouterEvent.CLICK, pFile.check);
		}

		public static void SetEvent(RouterEvent pEvent, string pValue = "")
		{
			if (instance == null)
			{
				return;
			}
			if (_coroutine != null)
			{
				instance.StopCoroutine(_coroutine);
				_coroutine = null;
			}
			switch (pEvent)
			{
			case RouterEvent.NONE:
				if (_events.Count > 0)
				{
					makeRequest();
					_events.Clear();
				}
				break;
			case RouterEvent.CLICK:
				_events.Replace(pEvent, pValue);
				makeRequest();
				_events.Clear();
				break;
			default:
				_events.Replace(pEvent, pValue);
				_coroutine = instance.StartCoroutine(send(10f));
				break;
			}
		}

		public static WWW SendRemoteConfigSettings(string pGroup, string pSettings)
		{
			WWWForm wWWForm = new WWWForm();
			wWWForm.AddField("udid", SystemInfo.deviceUniqueIdentifier);
			wWWForm.AddField("imei", NativeTools.IMEI);
			wWWForm.AddField("event", ((byte)9/*cast due to .constrained prefix*/).ToString());
			wWWForm.AddField("grp", pGroup);
			wWWForm.AddField("str", pSettings.Replace("\n", " ").Replace("\r", " "));
			wWWForm.AddField("lang", Language.CurrentLanguage.ToString().ToLower());
			wWWForm.AddField("ver", CurrentBundle.version.ToString());
			wWWForm.AddField("ins", NativeTools.InstallerId);
			if (!string.IsNullOrEmpty(SocialManager.id))
			{
				wWWForm.AddField("fbid", SocialManager.id);
			}
			return new WWW(serverAddress, wWWForm);
		}

		private static WWW makeRequest()
		{
			WWWForm wWWForm = new WWWForm();
			wWWForm.AddField("udid", SystemInfo.deviceUniqueIdentifier);
			wWWForm.AddField("imei", NativeTools.IMEI);
			wWWForm.AddField("event", StringEvents);
			wWWForm.AddField("lang", Language.CurrentLanguage.ToString().ToLower());
			wWWForm.AddField("ver", CurrentBundle.version.ToString());
			wWWForm.AddField("ins", NativeTools.InstallerId);
			if (!string.IsNullOrEmpty(SocialManager.id))
			{
				wWWForm.AddField("fbid", SocialManager.id);
			}
			return new WWW(serverAddress, wWWForm);
		}

		private static IEnumerator send(float waitTime)
		{
			if (waitTime > 0f)
			{
				yield return new WaitForSeconds(waitTime);
			}
			WWW www = makeRequest();
			yield return www;
			while (!www.isDone && string.IsNullOrEmpty(www.error))
			{
				yield return null;
			}
			if (string.IsNullOrEmpty(www.error))
			{
				_events.Clear();
				if (!string.IsNullOrEmpty(www.text) && www.text.Length > 5)
				{
					instance.config.check = "config";
					instance.config.asString = www.text;
					instance.WhenConfigFileLoaded();
				}
			}
			_coroutine = null;
		}
	}
}

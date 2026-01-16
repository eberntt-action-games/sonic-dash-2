using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Config;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Networking;
using Foranj.SDK.Quests;
using Foranj.SDK.SocialPlatforms;
using Foranj.SDK.Tools;
using JetBrains.Annotations;
using UnityEngine;

namespace Foranj.SDK
{
	[ExecuteInEditMode]
	public class Player : MonoBehaviour
	{
		public delegate void CanSaveDelegate(ref bool _canSave);

		public class CloudInfo
		{
			public int Level;

			public DateTime SaveTime;
		}

		private const float AutosaveInterval = 180f;

		private static Player _active;

		private static readonly List<Type> SerializersForced;

		private static readonly List<Type> Serializers;

		private const int DateChangeHour = 5;

		[NonSerialized]
		public bool IsDateChanged;

		[NonSerialized]
		public bool IsDaily;

		public DateTime LastSave;

		public DateTime LastSaveUpdated;

		[HideInInspector]
		[NotNull]
		public Transform Transform;

		[HideInInspector]
		[NotNull]
		public EntitiesController Entities;

		[HideInInspector]
		[NotNull]
		public PlayerItems Items;

		[HideInInspector]
		[NotNull]
		public Tasks Tasks;

		[HideInInspector]
		[NotNull]
		public AchievementManager Achievements;

		[HideInInspector]
		[NotNull]
		public Population Population;

		[HideInInspector]
		[NotNull]
		public ClickerSavedata Clickers;

		[HideInInspector]
		[NotNull]
		public CBQuestManager Quests;

		[SerializeField]
		[HideInEditor]
		private int _level = 1;

		[HideInPlay]
		[Tooltip("Для дебага. Начальный уровень игрока")]
		public int LevelDefault = 1;

		[Tooltip("Уровень, с которого доступны ФБ и друзья")]
		[SerializeField]
		private int fbLevel = 5;

		[SerializeField]
		[Id(typeof(EntityDatabase))]
		private List<int> NewBuildingList = new List<int>();

		private readonly List<PlayerStored> Components = new List<PlayerStored>();

		private string userID;

		private string _IMEI;

		private static Coroutine saveTimeout;

		private static Transform Group;

		public GameObject PlayerPrefab;

		private readonly Dictionary<string, Transform> folders = new Dictionary<string, Transform>();

		private long pauseTime;

		private const string Sole = "CityBuilderFile";

		private static Dictionary<string, string> param;

		public const int SavesCount = 3;

		public static Player Current { get; private set; }

		public static Player Active
		{
			get
			{
				return _active;
			}
			set
			{
				if (!(_active == value))
				{
					_active = value;
					Player.OnActiveChanged.Execute(_active);
				}
			}
		}

		public bool Loaded { get; private set; }

		public static GameVersion VersionCurrent
		{
			get
			{
				return GameVersion.Current;
			}
		}

		public GameVersion VersionLoaded { get; private set; }

		public bool IsVersionChanged
		{
			get
			{
				return VersionCurrent > VersionLoaded;
			}
		}

		public bool IsDateChangedNow
		{
			get
			{
				return IsTimeReachedNow(5);
			}
		}

		public bool IsNewProfile { get; private set; }

		public int level
		{
			get
			{
				return _level;
			}
			set
			{
				if (value > _level)
				{
					_level = value;
					UIItemCountSlider.OnAnimationEnd -= WaitForLvlUp;
					UIItemCountSlider.OnAnimationEnd += WaitForLvlUp;
					Player.OnLevelUp.Execute(this);
				}
				else
				{
					_level = value;
				}
			}
		}

		public static int FBLevel
		{
			get
			{
				return Current.fbLevel;
			}
		}

		public static bool FBAvailible
		{
			get
			{
				return Current.fbLevel <= Current.level;
			}
		}

		public string UserId
		{
			get
			{
				if (userID != null)
				{
					return userID;
				}
				if (!string.IsNullOrEmpty(SocialManager.id))
				{
					return SocialManager.id;
				}
				return IMEI;
			}
		}

		public string IMEI
		{
			get
			{
				if (_IMEI != null)
				{
					return _IMEI;
				}
				_IMEI = NativeTools.IMEI;
				return _IMEI;
			}
		}

		public int sessionNumber { get; private set; }

		public static bool HaveSaves
		{
			get
			{
				for (int i = 0; i < 3; i++)
				{
					if (PlayerPrefs.HasKey("data_" + i))
					{
						return true;
					}
				}
				return false;
			}
		}

		public static event CanSaveDelegate CanSave;

		public static event Action<Player, bool> OnBeforeLoad;

		public static event Action<Player, bool> OnLoaded;

		public static event Action<Player, bool> OnAfterLoaded;

		public static event Action<Player, GameVersion> OnVersionChanged;

		public static event Action<Player> OnSaved;

		public static event Action<Player> OnLevelUp;

		public static event Action<Player> OnLevelUpAnimation;

		public static event Action<Player> OnActiveChanged;

		public static event Action NewBuildingListUpdate;

		static Player()
		{
			param = new Dictionary<string, string>();
			Serializers = ScriptInfo.Get(typeof(PlayerStored), false).Subtypes;
			SerializersForced = new List<Type>(Serializers);
			for (int num = SerializersForced.Count - 1; num >= 0; num--)
			{
				if (typeof(PlayerStoredOptional).IsAssignableFrom(SerializersForced[num]))
				{
					SerializersForced.RemoveAt(num);
				}
			}
			CanSave += OnCanSave;
			OnLoaded += OnLoad;
		}

		public bool IsTimeReachedNow(int hour)
		{
			try
			{
				float num = (float)(DateTime.Now - new DateTime(LastSaveUpdated.Year, LastSaveUpdated.Month, LastSaveUpdated.Day, hour, 0, 0) + new TimeSpan((LastSaveUpdated.Hour < hour) ? 1 : 0, 0, 0, 0)).TotalDays;
				return num >= 1f;
			}
			catch (Exception ex)
			{
				Debug.LogError("IsTimeReachedNow Error! " + ex);
				return true;
			}
		}

		public bool IsTimeReachedOffline(int hour)
		{
			try
			{
				float num = (float)(DateTime.Now - new DateTime(LastSave.Year, LastSave.Month, LastSave.Day, hour, 0, 0) + new TimeSpan((LastSave.Hour < hour) ? 1 : 0, 0, 0, 0)).TotalDays;
				return num >= 1f;
			}
			catch (Exception ex)
			{
				Debug.LogError("IsTimeReachedOffline Error! " + ex);
				return true;
			}
		}

		private void UpdateNewsList()
		{
			EntityDatabase.NewsReport news = EntityDatabase.GetNews(level);
			foreach (EntityDatabase.NewsReport.EntityCapacity item in news.IncreasedCapacity)
			{
				if (!NewBuildingList.Contains(item.Entity.id))
				{
					NewBuildingList.Add(item.Entity.id);
				}
			}
			foreach (EntityData newEntity in news.NewEntities)
			{
				if (!NewBuildingList.Contains(newEntity.id))
				{
					NewBuildingList.Add(newEntity.id);
				}
			}
			if (Player.NewBuildingListUpdate != null)
			{
				Player.NewBuildingListUpdate();
			}
		}

		public void RemoveFromNews(List<int> shown)
		{
			NewBuildingList.RemoveAll((int i) => shown.Contains(i));
			if (Player.NewBuildingListUpdate != null)
			{
				Player.NewBuildingListUpdate();
			}
		}

		public int NewsInList(List<int> tabContent)
		{
			int num = 0;
			foreach (int item in tabContent)
			{
				if (NewBuildingList.Contains(item))
				{
					num++;
				}
			}
			return num;
		}

		public bool IsNewBuilding(int id)
		{
			return NewBuildingList.Contains(id);
		}

		public bool IsCurrent()
		{
			return object.ReferenceEquals(this, Current);
		}

		private static void OnLoad(Player _player, bool _b)
		{
			if (saveTimeout != null)
			{
				Current.StopCoroutine(saveTimeout);
				saveTimeout = null;
			}
		}

		private static void OnSave(Player _player)
		{
			saveTimeout = Current.CallTimeout(delegate
			{
				saveTimeout = null;
			}, 0.1f);
		}

		private static void OnCanSave(ref bool _canSave)
		{
			_canSave &= saveTimeout == null;
		}

		private void WaitForLvlUp(Item _item)
		{
			if (_item.id == Current.Items.Experience.id)
			{
				Player.OnLevelUpAnimation.Execute(this);
				UIItemCountSlider.OnAnimationEnd -= WaitForLvlUp;
			}
		}

		private void CheckComponents()
		{
			for (int i = 0; i < Components.Count; i++)
			{
				Type type = Components[i].GetType();
				if (!Serializers.Contains(type))
				{
					RemoveComponent(type);
					i--;
				}
			}
			foreach (Type item in SerializersForced)
			{
				AddComponent(item);
			}
		}

		public new T GetComponent<T>()
		{
			return Components.Find((PlayerStored _t) => _t is T).Cast<T>();
		}

		public new PlayerStored GetComponent(Type _type)
		{
			return Components.Find((PlayerStored _t) => _t.GetType() == _type);
		}

		private TComponent AddComponent<TComponent>() where TComponent : PlayerStored
		{
			return (TComponent)AddComponent(typeof(TComponent));
		}

		private PlayerStored AddComponent(Type _type)
		{
			if (_type == null || _type.IsAbstract)
			{
				return null;
			}
			string staticFieldValue = _type.GetStaticFieldValue<string>("NameFull");
			Transform folder = GetFolder(staticFieldValue);
			PlayerStored playerStored = (PlayerStored)(folder.gameObject.GetComponent(_type) ?? folder.gameObject.AddComponent(_type));
			if (playerStored == null)
			{
				return null;
			}
			playerStored.Player = this;
			if (!Components.Contains(playerStored))
			{
				Components.Add(playerStored);
			}
			return playerStored;
		}

		private void RemoveComponent(Type _type)
		{
			PlayerStored component = GetComponent(_type);
			Components.Remove(component);
			RemoveFolder(_type.Name);
		}

		public static Player Create()
		{
			Player player = ((!(Current == null) && !(Current.PlayerPrefab == null)) ? UnityEngine.Object.Instantiate(Current.PlayerPrefab).GetComponent<Player>() : new GameObject().AddComponent<Player>());
			player.Transform.SetParent(Group);
			return player;
		}

		private void Awake()
		{
			if (Current == null)
			{
				Current = this;
			}
			if (_active == null)
			{
				_active = this;
			}
			Transform = base.gameObject.transform;
			if (Group == null)
			{
				Group = Transform.parent;
			}
			OnValidate();
			base.gameObject.transform.SetParent(Group, false);
			if (IsCurrent())
			{
				AutosaveBegin();
				Load(null, true);
				PlayerExperience.LevelUpEvent = (PlayerLevelHandler)Delegate.Combine(PlayerExperience.LevelUpEvent, new PlayerLevelHandler(UpdateNewsList));
			}
		}

		private void OnValidate()
		{
			Transform = base.gameObject.transform;
			CheckComponents();
			Entities = AddComponent<EntitiesController>();
			Items = AddComponent<PlayerItems>();
			Achievements = AddComponent<AchievementManager>();
			Clickers = AddComponent<ClickerSavedata>();
			Quests = AddComponent<CBQuestManager>();
			Population = AddComponent<Population>();
			Tasks = AddComponent<Tasks>();
		}

		public void SetEnabled(bool _isEnabled)
		{
			foreach (PlayerStored component in Components)
			{
				if (_isEnabled)
				{
					component.OnActivated();
				}
				else
				{
					component.OnDeactivated();
				}
				component.enabled = _isEnabled;
			}
		}

		public Transform GetFolder(string _name)
		{
			Transform value;
			if (!folders.TryGetValue(_name, out value))
			{
				value = Transform.Find(_name);
				if (value == null)
				{
					value = new GameObject(_name).transform;
				}
				value.SetParent(Transform, false);
				folders.Add(_name, value);
			}
			return value;
		}

		private void RemoveFolder(string _name)
		{
			Transform folder = GetFolder(_name);
			UnityEngine.Object.DestroyImmediate(folder.gameObject);
			folders.Remove(_name);
		}

		private void OnApplicationQuit()
		{
			Save();
		}

		private void OnApplicationPause(bool _isPaused)
		{
			Save();
			if (!IsCurrent())
			{
				return;
			}
			if (_isPaused)
			{
				pauseTime = Clocks.UnixTime;
				AutosaveStop();
				return;
			}
			AutosaveBegin();
			if (pauseTime > 0 && Loaded && Clocks.UnixTime - pauseTime > 180)
			{
				pauseTime = Clocks.UnixTime;
				sessionNumber++;
			}
		}

		private void AutosaveBegin()
		{
			if (Application.isPlaying && IsCurrent())
			{
				StopCoroutine("Autosave");
				StartCoroutine("Autosave");
			}
		}

		private void AutosaveStop()
		{
			if (IsCurrent())
			{
				StopCoroutine("Autosave");
			}
		}

		private IEnumerator Autosave()
		{
			while (true)
			{
				yield return new WaitForSeconds(180f);
				Save();
			}
		}

		public Coroutine CheckUploadedProfile(Action<CloudInfo> _onComplete)
		{
			return StartCoroutine(checkUploadedProfile(_onComplete));
		}

		private IEnumerator checkUploadedProfile(Action<CloudInfo> _onComplete)
		{
			WWW www = new WWW(ServerConfig.uServer + ServerConfig.uProfile, ServerDataTransfer.makeRequest(ServerModeName.CLOUD, new MessageArgs { 
			{
				StoreParamName.userID,
				UserId
			} }));
			yield return www;
			string[] elems = www.text.Split(':');
			int result;
			int result2;
			int result3;
			if (elems.Length > 2 && int.TryParse(elems[0], out result) && int.TryParse(elems[1], out result2) && int.TryParse(elems[2], out result3))
			{
				DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(result);
				DateTime dateTime2 = new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(result2);
				CloudInfo cloudInfo = new CloudInfo();
				cloudInfo.Level = result3;
				cloudInfo.SaveTime = dateTime2 + (DateTime.Now - dateTime);
				_onComplete.Execute(cloudInfo);
			}
			else
			{
				_onComplete.Execute(null);
			}
		}

		public Coroutine Load(string _userID = null, bool _loadDefaultOnError = false)
		{
			return StartCoroutine(doLoad(_userID, _loadDefaultOnError));
		}

		public byte[] ToByte(string pID)
		{
			zipLoader zipLoader2 = new zipLoader();
			return zipLoader2.getZip(pID, param);
		}

		private IEnumerator doLoad(string _userID = null, bool _loadDefaultOnError = false)
		{
			userID = _userID;
			string saveKey = _userID ?? "CityBuilderFile";
			bool firstLoad = !Loaded && _userID == null;
			Loaded = false;
			VersionLoaded = VersionCurrent;
			bool gotProfile = false;
			if (_userID != null)
			{
				if (!ServerDataTransfer.getDataFromPref(_userID, _userID))
				{
					yield return StartCoroutine(ServerDataTransfer.getDataFromServer(_userID));
				}
				gotProfile = !string.IsNullOrEmpty(ServerDataTransfer.lastUID);
				if (!gotProfile && !_loadDefaultOnError)
				{
					yield break;
				}
			}
			Active = this;
			Player.OnBeforeLoad.Execute(this, firstLoad);
			yield return null;
			if (_userID == null)
			{
				gotProfile = HaveSaves;
				if (gotProfile)
				{
					for (int i = 0; i < 3; i++)
					{
						bool flag;
						try
						{
							flag = ServerDataTransfer.getDataFromPref("CityBuilderFile", "data_" + i);
						}
						catch (Exception ex)
						{
							flag = false;
							Debug.LogError("Err " + ex.Message);
						}
						if (flag)
						{
							break;
						}
						Debug.LogError("Failed to load Profile #" + i);
					}
				}
			}
			IsNewProfile = !gotProfile;
			string val = ServerDataTransfer.getCachedString(saveKey, "lvl");
			_level = (string.IsNullOrEmpty(val) ? LevelDefault : int.Parse(val));
			val = ServerDataTransfer.getCachedString(saveKey, "sno");
			sessionNumber = ((!string.IsNullOrEmpty(val)) ? int.Parse(val) : 0);
			if (firstLoad)
			{
				sessionNumber++;
			}
			val = ServerDataTransfer.getCachedString(saveKey, "time");
			if (!string.IsNullOrEmpty(val))
			{
				Clocks.totalTimeInGame = long.Parse(val);
			}
			val = ServerDataTransfer.getCachedString(saveKey, "ver");
			if (!string.IsNullOrEmpty(val))
			{
				VersionLoaded = new GameVersion(val);
			}
			else
			{
				VersionLoaded = ((!gotProfile || _userID != null) ? VersionCurrent : new GameVersion(1, 0));
			}
			val = ServerDataTransfer.getCachedString(saveKey, "imei");
			_IMEI = (string.IsNullOrEmpty(val) ? null : val);
			val = ServerDataTransfer.getCachedString(saveKey, "last");
			LastSaveUpdated = DateTime.Now;
			if (!string.IsNullOrEmpty(val))
			{
				LastSave = DateTime.FromBinary(val.Cast(DateTime.Now.ToBinary()));
				float num;
				try
				{
					num = (float)(LastSaveUpdated - new DateTime(LastSave.Year, LastSave.Month, LastSave.Day, 5, 0, 0) + new TimeSpan((LastSave.Hour < 5) ? 1 : 0, 0, 0, 0)).TotalDays;
				}
				catch (Exception ex2)
				{
					Debug.LogError("Date Parse Error! " + ex2);
					num = 1.1f;
				}
				IsDateChanged = num >= 1f;
				IsDaily = num < 2f;
				if (num < 0f && _userID == null)
				{
					Debug.LogError("Clock is going backward. Probably a cheater");
				}
			}
			else
			{
				LastSave = DateTime.Now;
				IsDateChanged = true;
				IsDaily = false;
			}
			bool errorLoading = false;
			foreach (PlayerStored component in Components)
			{
				component.BeforeDeserialize();
			}
			foreach (PlayerStored component2 in Components)
			{
				JsonObject data = null;
				string nameShort = component2.GetNameShort();
				val = ServerDataTransfer.getCachedString(saveKey, nameShort);
				if (!string.IsNullOrEmpty(val))
				{
					data = JsonObject.FromJson(val);
				}
				try
				{
					component2.Deserialize(data);
				}
				catch (Exception ex3)
				{
					Debug.LogError("Deserialization error for component " + component2.GetNameFull() + ": " + ex3);
					errorLoading = true;
				}
			}
			if (IsCurrent() && ServerDataTransfer.GetCachedString(saveKey) != null)
			{
				foreach (KeyValuePair<string, string> item in ServerDataTransfer.GetCachedString(saveKey))
				{
					param[item.Key] = item.Value;
				}
			}
			yield return null;
			Loaded = !errorLoading;
			try
			{
				Player.OnLoaded.Execute(this, firstLoad);
			}
			catch (Exception ex4)
			{
				Debug.LogError("OnLoaded error: " + ex4);
			}
			yield return null;
			try
			{
				Player.OnAfterLoaded.Execute(this, firstLoad);
			}
			catch (Exception ex5)
			{
				Debug.LogError("OnAfterLoaded error: " + ex5);
			}
			if (IsVersionChanged)
			{
				Player.OnVersionChanged.Execute(this, VersionLoaded);
			}
			if (errorLoading && _userID == null)
			{
				UIDialog.ShowQueued("Error", "There was an error during loading. Do you wish to disable saving so your savegames won't get broken?", new UIDialog.ButtonBlue("Yes (Recommended)", WindowBase.Close<UIDialog>, true), new UIDialog.ButtonRed("No", delegate
				{
					Loaded = true;
				}));
				yield break;
			}
			yield return null;
			if (!firstLoad)
			{
				yield break;
			}
			for (int num2 = 1; num2 >= 0; num2--)
			{
				if (PlayerPrefs.HasKey("data_" + num2))
				{
					PlayerPrefs.SetString("data_" + (num2 + 1), PlayerPrefs.GetString("data_" + num2));
				}
			}
			PlayerPrefs.Save();
			if (SocialManager.player != null && !string.IsNullOrEmpty(SocialManager.player.id))
			{
				StartCoroutine(ServerDataTransfer.SaveDataOnServer(ServerDataTransfer.UIDatServer, new Dictionary<string, string>(param), new MessageArgs { 
				{
					StoreParamName.userID,
					ServerDataTransfer.UIDatServer
				} }));
			}
		}

		public void Save(bool _forced = false, bool _toServer = false)
		{
			if (!IsCurrent())
			{
				return;
			}
			if (!Loaded)
			{
				Debug.LogError("Can't save - not loaded yet.");
				return;
			}
			if (!_forced && Player.CanSave != null)
			{
				bool _canSave = true;
				Player.CanSave(ref _canSave);
				if (!_canSave)
				{
					Debug.LogWarning("Saving was blocked. Not really an error.");
					return;
				}
			}
			foreach (PlayerStored component in Components)
			{
				if (!component.CanSave())
				{
					continue;
				}
				try
				{
					JsonObject jsonObject = component.Serialize();
					string text = ((jsonObject == null) ? string.Empty : jsonObject.ToJson());
					if (text == null)
					{
						Debug.LogError("Json Serialization error for component " + component.GetNameFull());
					}
					else
					{
						param[component.GetNameShort()] = text;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("Attention! Serialization error in " + component.GetNameFull() + " " + ex.Message);
				}
			}
			if (!param.ContainsKey("en") || param["en"].Length < 2)
			{
				Debug.LogError("Warning! Empty Entities!");
				return;
			}
			if (!param.ContainsKey("it") || param["it"].Length < 2)
			{
				Debug.LogError("Warning! Empty Items!");
				return;
			}
			param["lvl"] = level.ToString();
			param["time"] = Clocks.totalTimeInGame.ToString();
			param["last"] = DateTime.Now.ToBinary().ToString();
			param["imei"] = IMEI;
			param["sno"] = sessionNumber.ToString();
			param["ver"] = CurrentBundle.version;
			param["zip"] = "fix";
			ServerDataTransfer.SaveDataOnPref("CityBuilderFile", param, "data_0");
			PlayerPrefs.Save();
			LastSaveUpdated = DateTime.Now;
			Player.OnSaved.Execute(this);
		}

		public void Delete()
		{
			for (int num = 2; num >= 0; num--)
			{
				PlayerPrefs.SetString("data_" + num, string.Empty);
			}
			PlayerPrefs.Save();
		}

		public static void DeleteFull()
		{
			PlayerPrefs.DeleteAll();
			PlayerPrefs.Save();
		}

		public void Print()
		{
			Debug.Log("Level:" + ((!PlayerPrefs.HasKey("lvl")) ? LevelDefault : PlayerPrefs.GetInt("lvl")));
			foreach (PlayerStored component in Components)
			{
				if (PlayerPrefs.HasKey(component.GetNameShort()))
				{
					Debug.Log(component.GetNameShort() + " : " + PlayerPrefs.GetString(component.GetNameShort(), "null"));
				}
			}
		}
	}
}

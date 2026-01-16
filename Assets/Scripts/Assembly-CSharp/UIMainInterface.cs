using System;
using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIMainInterface : MonoBehaviour
{
	[SerializeField]
	private UIItemCountSlider expSlider;

	[SerializeField]
	private Button settingsButton;

	[SerializeField]
	private Button shopButton;

	[SerializeField]
	private Button friendsButton;

	[SerializeField]
	private Button freeCrystallButton;

	[SerializeField]
	private Button inStorageButton;

	[SerializeField]
	private Button addCrystalButton;

	[SerializeField]
	private Button addCoinButton;

	[SerializeField]
	private Text crystalCountText;

	[SerializeField]
	private Text coinsCountText;

	[SerializeField]
	private Text itemsCountText;

	[SerializeField]
	private Text newItemsInShopCountText;

	[SerializeField]
	private Text cityNameText;

	[SerializeField]
	private Button renameCityButton;

	[SerializeField]
	private Button fbButton;

	[SerializeField]
	public Button SpecialOfferButton;

	[SerializeField]
	private Text specialOfferTime;

	[SerializeField]
	private Animation hideAnimation;

	[Tooltip("Уровень появления голосования")]
	[SerializeField]
	private int voteLevel = 6;

	[Tooltip("Уровень опыта, при достижении которого показывается голосование")]
	[SerializeField]
	private int voteStartExp = 20;

	[Tooltip("Уровень появления дэйлибонуса")]
	[SerializeField]
	private int dailyLevel = 4;

	private EntityBase Storage;

	public static UIMainInterface MainInterface;

	[HideInInspector]
	public Transform draggedObject;

	[HideInInspector]
	public Vector3 startPosition;

	public MagicButtonAnim goHomeButton;

	[HideInInspector]
	public bool LvlUpWindowCompleted = true;

	private static bool _isVote;

	private static bool _isLevelShow;

	private bool wait;

	[Tooltip("Часы обновления голосовалки")]
	[SerializeField]
	private int[] _restockVoteHours;

	private bool _voteShown;

	public Canvas myCanvas
	{
		get
		{
			return GetComponentInParent<Canvas>();
		}
	}

	private void Init()
	{
		expSlider.Init();
		crystalCountText.text = Player.Current.Items.Gems.Count.ToString();
		coinsCountText.text = Player.Current.Items.Coins.Count.ToString();
		GameCamera.instance.OnDragStart += OnDragStart;
		GameCamera.instance.onDragEnd += OnDragEnd;
		Storage = Player.Current.Entities.GetEntity("Storage");
		if (Storage == null)
		{
			Debug.LogWarning("Storage is not found");
		}
		SetCountOfNewInShop();
		ShowDaily();
	}

	private void OnDragStart(Transform obj)
	{
		if (!(obj == null))
		{
			EntityView component = obj.GetComponent<EntityView>();
			if (!(component == null) && !(component.Entity as EntityBuilder) && component.Entity.EntityData.Category != EntityCategory.Road)
			{
				draggedObject = obj;
				startPosition = draggedObject.position;
			}
		}
	}

	private void ItemUpdate(int pId, int pCount, StatisticTag pStatisticTag)
	{
		if (pCount < 0)
		{
			crystalCountText.text = Player.Current.Items.Gems.Count.ToString();
			coinsCountText.text = Player.Current.Items.Coins.Count.ToString();
		}
		else if (!_isLevelShow)
		{
			ShowVote();
		}
	}

	public void ShowHouseButton(bool show = true)
	{
		inStorageButton.gameObject.SetActive(show);
	}

	private void OnDragEnd()
	{
	}

	public IEnumerator ResetObject(bool setStartPos = false)
	{
		yield return null;
		if (setStartPos)
		{
			draggedObject.position = startPosition;
			foreach (MapObject @object in MapObject.objectList)
			{
				if (@object.transform.name == draggedObject.name)
				{
					Map.ApplyNavArea(@object.BoundingBox, @object, true);
				}
			}
			Map.instance.DeselectCurrentMapObject(draggedObject);
		}
		draggedObject = null;
	}

	private void PlayerOnOnActiveChanged(Player player)
	{
		ShowFBButton(Player.FBAvailible && Player.Active.IsCurrent());
		SetCountOfNewInShop();
		goHomeButton.SetSprite(player.IsCurrent());
	}

	public void RefreshOfferButton(bool enabled)
	{
		SpecialOfferButton.gameObject.SetActive(enabled);
	}

	public void UpdateOfferTime(long time)
	{
		specialOfferTime.text = Clocks.SecToTimeWithoutLetters(time);
	}

	private void OpenSettings()
	{
		UISettingsInterface.Show();
	}

	private void OpenShop()
	{
		if (Player.Active.IsCurrent())
		{
			ShopWindow.Show();
		}
		else
		{
			Players.ReturnHome();
		}
	}

	private void OpenFriends()
	{
		if (Player.FBAvailible)
		{
			UIFriendsInterface.Show();
		}
		else
		{
			SoaringText.instance.Init(Player.FBLevel, 0f);
		}
	}

	private void BuyDiamonds()
	{
		UIBank.ShowPage(Player.Current.Items.Gems.id, StatisticTag.DIRECT_FOLLOW);
	}

	private void BuyCoins()
	{
		UIBank.ShowPage(Player.Current.Items.Coins.id, StatisticTag.DIRECT_FOLLOW);
	}

	public void ShowFBButton(bool active)
	{
		if (!Player.Active.IsCurrent())
		{
			fbButton.gameObject.SetActive(false);
		}
		else
		{
			fbButton.gameObject.SetActive(active);
		}
	}

	private void ShowFbQuest()
	{
		GUIManager.Instance.OpenWindow<UISuperFriendly>();
	}

	private void FreeCrystal()
	{
		TapjoyForanj.ShowOffers();
	}

	private void Awake()
	{
		UIEventManager.OnUIVisibilityChanged += NeedShowMainUi;
		MainInterface = this;
		settingsButton.onClick.AddListener(OpenSettings);
		shopButton.onClick.AddListener(OpenShop);
		friendsButton.onClick.AddListener(OpenFriends);
		fbButton.onClick.AddListener(ShowFbQuest);
		freeCrystallButton.onClick.AddListener(FreeCrystal);
		addCrystalButton.onClick.AddListener(BuyDiamonds);
		addCoinButton.onClick.AddListener(BuyCoins);
		SpecialOfferButton.gameObject.SetActive(false);
		Player.Current.Items.ItemsUpdatedEvent += ItemUpdate;
		PlayerExperience.LevelUpEvent = (PlayerLevelHandler)Delegate.Combine(PlayerExperience.LevelUpEvent, new PlayerLevelHandler(OpenLevelUpWindow));
		PlayerExperience.LevelUpEvent = (PlayerLevelHandler)Delegate.Combine(PlayerExperience.LevelUpEvent, (PlayerLevelHandler)delegate
		{
			ShowFBButton(Player.FBAvailible);
		});
		Player.NewBuildingListUpdate += SetCountOfNewInShop;
		Player.OnActiveChanged += PlayerOnOnActiveChanged;
		CityBillboard.OnNameLoad = (Action<string>)Delegate.Combine(CityBillboard.OnNameLoad, (Action<string>)delegate(string newName)
		{
			cityNameText.text = newName;
		});
		renameCityButton.onClick.AddListener(BillboardInterface.Show);
		PlayerData.SerializationSubscribe("vote", Serialize, Deserialize);
	}

	public void Population_OnValuesGlobalChanged()
	{
	}

	private void SetCountOfNewInShop()
	{
		if (!Player.Active.IsCurrent())
		{
			newItemsInShopCountText.transform.parent.gameObject.SetActive(false);
			return;
		}
		int countOfNew = ShopWindow.instance.GetCountOfNew();
		newItemsInShopCountText.transform.parent.gameObject.SetActive(countOfNew > 0);
		if (countOfNew > 0)
		{
			newItemsInShopCountText.text = countOfNew.ToString();
		}
	}

	private void OpenLevelUpWindow()
	{
		GUIElement<WindowBase>.OnClosed -= WindowBase_OnClosed;
		GUIElement<WindowBase>.OnClosed += WindowBase_OnClosed;
		WaitCloseWindows(delegate
		{
			GUIManager.Instance.OpenWindowQueued<UILevelUpInterface>();
		});
	}

	private void WindowBase_OnClosed(WindowBase window)
	{
		if (window is UILevelUpInterface)
		{
			GUIElement<WindowBase>.OnClosed -= WindowBase_OnClosed;
			LvlUpWindowCompleted = true;
		}
	}

	public void WaitCloseWindows(Action action, float waitTime = 0f)
	{
		StartCoroutine(WaitCloseAllWindows(action, waitTime));
	}

	public IEnumerator WaitCloseAllWindows(Action action, float waitTime = 0f)
	{
		wait = true;
		if (waitTime > 0f)
		{
			yield return new WaitForSeconds(waitTime);
		}
		while (GUIManager.Instance.AnyWindowsOpened() || UITutorialInterface.IsOpen() || (GameCamera.GetRestrictions() & GameCamera.Restrictions.Clicks) > GameCamera.Restrictions.None)
		{
			yield return null;
		}
		wait = false;
		action.Execute();
	}

	private void Deserialize(Player arg1, JsonObject _jsonObject)
	{
		_isVote = _jsonObject.Get("v", false);
		_isLevelShow = _jsonObject.Get("l", false);
		_voteShown = _jsonObject.Get("vs", false);
	}

	private JsonObject Serialize(Player arg1)
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject["v"] = _isVote;
		jsonObject["l"] = _isLevelShow;
		jsonObject["vs"] = _voteShown;
		return jsonObject;
	}

	public void ShowVoteInterface()
	{
		if (wait)
		{
			return;
		}
		this.CallTimeout(delegate
		{
			GUIManager.Instance.CallInQueue(delegate
			{
				UIVoteInterface.Show(delegate
				{
					_isVote = true;
				});
			});
		}, 5f);
	}

	public void ShowDaily()
	{
		if (Player.Current.level <= dailyLevel)
		{
			return;
		}
		EntityDaily entity = Player.Current.Entities.GetEntity<EntityDaily>();
		if (entity == null || entity.IsForcedHidden)
		{
			return;
		}
		if (entity.IsCollected)
		{
			GUIManager.Instance.CallInQueue(ShowVote);
		}
		else if (entity.IsEnabled)
		{
			this.CallTimeout(delegate
			{
				GUIManager.Instance.OpenWindowQueued<UIDailyBonus>();
			}, 2f);
		}
	}

	public static void ShowVote()
	{
		if (_isVote)
		{
			return;
		}
		if (!_isLevelShow)
		{
			if (Player.Current.level < MainInterface.voteLevel || (int)Player.Current.Items.Experience.Count < MainInterface.voteStartExp)
			{
				return;
			}
			_isLevelShow = true;
		}
		int[] restockVoteHours = MainInterface._restockVoteHours;
		foreach (int hour in restockVoteHours)
		{
			if (Player.Current.IsTimeReachedOffline(hour) || Player.Current.IsTimeReachedNow(hour))
			{
				MainInterface._voteShown = false;
				break;
			}
		}
		if (!MainInterface._voteShown)
		{
			MainInterface.ShowVoteInterface();
		}
		MainInterface._voteShown = true;
	}

	private void NeedShowMainUi(bool show)
	{
		hideAnimation.Play((!show) ? "hideMain" : "showMain");
	}

	private void OnLoad(Player _player, bool _isFirstLoad)
	{
		PlayerOnOnActiveChanged(_player);
		if (_player.IsCurrent())
		{
			Init();
		}
	}

	private void OnEnable()
	{
		Player.OnLoaded += OnLoad;
	}

	private void OnDisable()
	{
		Player.OnLoaded -= OnLoad;
	}
}

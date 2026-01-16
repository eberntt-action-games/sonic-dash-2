using System;
using System.Collections;
using System.Collections.Generic;
using Candlelight;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using Foranj.SDK.Tutorial;
using JetBrains.Annotations;
using UnityEngine;

public class CBQuestManager : PlayerStored
{
	[Serializable]
	public class QuestList : ISerializable<JsonObject>
	{
		public CBQuestManager Owner;

		[HideInInspector]
		public QuestCategory Category;

		[SerializeField]
		public QuestData[] quests = new QuestData[0];

		private QuestData[] customOrder;

		private readonly Queue<QuestData> queued = new Queue<QuestData>(3);

		private readonly List<QuestActionsOrder> active = new List<QuestActionsOrder>(3);

		private readonly List<QuestData> complete = new List<QuestData>();

		public bool UseQuestPending = true;

		public int Timeout;

		public int MaxActive = 1;

		private bool checkInfiniteLoop;

		private Coroutine timer;

		private readonly Dictionary<int, JsonObject> __savegames = new Dictionary<int, JsonObject>(3);

		public QuestData[] Quests
		{
			get
			{
				return customOrder ?? quests;
			}
		}

		public QuestData QuestPending
		{
			get
			{
				return Owner.QuestPending;
			}
		}

		public event Action OnBegin;

		public event Action OnEnd;

		public QuestList(QuestCategory _category)
		{
			Category = _category;
		}

		public bool IsQuestPending(QuestData _data)
		{
			return Owner.questsQueued.Contains(_data);
		}

		public void EraseProgress()
		{
			complete.Clear();
		}

		public bool IsComplete(QuestData _quest)
		{
			return complete.Contains(_quest);
		}

		public List<QuestData> CompleteQuests()
		{
			return complete;
		}

		public void ForceCompleteQuest(QuestData questData)
		{
			complete.AddOnce(questData);
		}

		public void Shuffle()
		{
			List<QuestData> list = new List<QuestData>(quests);
			List<QuestData> list2 = new List<QuestData>(quests.Length);
			while (list.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				list2.Add(list[index]);
				list.RemoveAt(index);
			}
			customOrder = list2.ToArray();
		}

		public void Deshuffle()
		{
			customOrder = null;
		}

		public bool BeginPending(QuestData _quest)
		{
			if (_quest == null || !Quests.Contains(_quest) || active.Count >= MaxActive || Owner.activeQuests.Count >= Owner.MaxQuestsActive)
			{
				return false;
			}
			BeginQuest(_quest);
			return true;
		}

		public void Begin(bool _ignoreTimeouts = false)
		{
			if (timer != null || Owner == null || IsCutsceneActive() || !Owner.Player.IsCurrent())
			{
				return;
			}
			QuestData questData = null;
			while (active.Count + Owner.questsQueued.FindAll((QuestData _m) => _m.Category == Category).Count < MaxActive && Owner.activeQuests.Count + Owner.questsQueued.Count < Owner.MaxQuestsActive)
			{
				QuestData questData2 = ((queued.Count <= 0) ? null : queued.Dequeue());
				bool flag = questData2 != null;
				if (questData2 == null)
				{
					if (active.Count == 0 && complete.Count == 0)
					{
						this.OnBegin.Execute();
					}
					questData2 = GetNext();
					if (questData2 == null)
					{
						break;
					}
				}
				if (questData == questData2)
				{
					break;
				}
				questData = questData2;
				if (IsComplete(questData2))
				{
					continue;
				}
				if (questData2.LevelBinding && questData2.Level != Player.Current.level && !flag)
				{
					complete.Add(questData2);
					continue;
				}
				bool flag2 = false;
				foreach (QuestActions act in questData2.Order.Acts)
				{
					QuestLogic[] allObjectives = act.AllObjectives;
					foreach (QuestLogic questLogic in allObjectives)
					{
						questLogic.InitObjectives(true);
						if (questLogic.ShouldAbandon())
						{
							complete.Add(questData2);
							if (complete.Count >= quests.Length)
							{
								if (!checkInfiniteLoop)
								{
									checkInfiniteLoop = true;
									this.OnEnd.Execute();
									checkInfiniteLoop = false;
								}
								return;
							}
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						break;
					}
				}
				if (flag2)
				{
					continue;
				}
				if ((UseQuestPending || questData2.UsePending) && !GotSavegame(questData2))
				{
					if (!IsQuestPending(questData2))
					{
						Owner.PendingEnqueue(questData2);
					}
					continue;
				}
				BeginQuest(questData2, _ignoreTimeouts);
				if ((timer == null || _ignoreTimeouts) && !IsCutsceneActive())
				{
					continue;
				}
				break;
			}
		}

		private bool IsCutsceneActive()
		{
			return QuestActions.IsCutsceneActive();
		}

		private void BeginQuest(QuestData _currentQuest, bool _ignoreTimeouts = false)
		{
			if (_currentQuest == null || !Owner.Player.IsCurrent())
			{
				return;
			}
			QuestActionsOrder executing = UnityEngine.Object.Instantiate(_currentQuest.Order.gameObject).GetComponent<QuestActionsOrder>();
			executing.transform.SetParent(Owner.transform, false);
			if (GotSavegame(_currentQuest))
			{
				_ignoreTimeouts = true;
			}
			executing.Deserialize(GetSavegame(_currentQuest));
			executing.OnStartEvent += delegate(QuestActions _actions)
			{
				CBQuestManager.OnQuestStage.Execute(executing, _actions);
			};
			executing.OnStopEvent += delegate
			{
				if (!executing.IsComplete)
				{
					Player.Current.Items.AddItems((!(executing.Active != null)) ? ((IList<Item>)_currentQuest.Reward) : ((IList<Item>)executing.Active.GetReward()), null, StatisticTag.QUEST, ProcessMethod.NoCheck);
				}
				CBQuestManager.OnQuestComplete.Execute(executing);
				Owner.activeQuests.Remove(executing);
				active.Remove(executing);
				UnityEngine.Object.Destroy(executing.gameObject);
				complete.Add(executing.OwnerQuest);
				_currentQuest = GetNext();
				if (_currentQuest == null && active.Count == 0)
				{
					this.OnEnd.Execute();
				}
				else if (_currentQuest != null && !queued.Contains(_currentQuest))
				{
					queued.Enqueue(_currentQuest);
					QuestList[] allQuests = Owner.AllQuests;
					foreach (QuestList questList in allQuests)
					{
						questList.Begin();
					}
				}
			};
			Owner.activeQuests.Add(executing);
			active.Add(executing);
			executing.Begin();
			CBQuestManager.OnQuestBegin.Execute(executing);
			if (!_ignoreTimeouts && Timeout > 0 && timer == null)
			{
				timer = Owner.StartCoroutine(Timer());
			}
		}

		private IEnumerator Timer()
		{
			WaitForSeconds yielder = new WaitForSeconds(1f);
			long nextQuestTime = Clocks.time + Timeout;
			while (Clocks.time < nextQuestTime)
			{
				yield return yielder;
			}
			timer = null;
			Begin();
		}

		public void Stop()
		{
			for (int num = active.Count - 1; num >= 0; num--)
			{
				active[num].Destroy();
			}
			active.Clear();
		}

		[CanBeNull]
		public QuestActions GetCurrent()
		{
			QuestActionsOrder questActionsOrder = active.First();
			return (!(questActionsOrder != null)) ? null : questActionsOrder.Active;
		}

		[NotNull]
		public List<QuestActionsOrder> GetCurrents()
		{
			return active;
		}

		[CanBeNull]
		public QuestActionsOrder GetActive(QuestData _data)
		{
			if (_data == null)
			{
				return null;
			}
			return active.Find((QuestActionsOrder t) => t.OwnerQuest == _data);
		}

		private bool CheckConditions(QuestData _data)
		{
			if (_data == null)
			{
				return false;
			}
			if (Player.Current.level < _data.Level)
			{
				return false;
			}
			QuestData[] requiredQuests = _data.RequiredQuests;
			foreach (QuestData questData in requiredQuests)
			{
				if (questData == null)
				{
					continue;
				}
				if (questData.Category == Category)
				{
					if (complete.Contains(questData))
					{
						continue;
					}
				}
				else
				{
					bool flag = false;
					QuestList[] allQuests = Owner.AllQuests;
					foreach (QuestList questList in allQuests)
					{
						if (questList.complete.Contains(questData))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
				}
				return false;
			}
			return true;
		}

		public QuestData GetNext()
		{
			for (int i = 0; i < Quests.Length; i++)
			{
				QuestData quest = Quests[i];
				if (CheckConditions(quest) && active.Find((QuestActionsOrder t) => t.OwnerQuest == quest) == null && complete.Find((QuestData t) => t == quest) == null && !queued.Contains(quest) && !IsQuestPending(quest))
				{
					return quest;
				}
			}
			return null;
		}

		public JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			JsonArray jsonArray = new JsonArray(complete.Count + active.Count);
			foreach (QuestData item in complete)
			{
				jsonArray.Add(item.id);
			}
			jsonObject["c"] = jsonArray;
			if (customOrder != null)
			{
				JsonArray jsonArray2 = new JsonArray(customOrder.Length);
				QuestData[] array = customOrder;
				foreach (QuestData questData in array)
				{
					if (object.ReferenceEquals(questData, null))
					{
						Debug.LogError("Null quests in custom quest order!");
					}
					else
					{
						jsonArray2.Add(questData.id);
					}
				}
				jsonObject["o"] = jsonArray2;
			}
			jsonArray = new JsonArray(active.Count + queued.Count);
			foreach (QuestActionsOrder item2 in active)
			{
				JsonObject jsonObject2 = null;
				try
				{
					jsonObject2 = item2.Serialize();
					jsonObject2["_i"] = item2.OwnerQuest.id;
					jsonArray.Add(jsonObject2);
				}
				catch
				{
					if (object.ReferenceEquals(item2, null))
					{
						Debug.LogError("Quest from active list is null. Saves may become currupt");
					}
					else if (object.ReferenceEquals(jsonObject2, null))
					{
						Debug.LogError("Trying to serialize inactive quest! What is it doing in active quest's list?");
					}
					else if (object.ReferenceEquals(item2.OwnerQuest, null))
					{
						Debug.LogError("Quest's OwnerQuest is not specified for some weird reason.");
					}
					else
					{
						Debug.LogError("Unknown error!");
					}
				}
			}
			foreach (QuestData item3 in queued)
			{
				jsonArray.Add(new JsonObject { { "_i", item3.id } });
			}
			jsonObject["s"] = jsonArray;
			return jsonObject;
		}

		public void Deserialize(CBQuestManager _owner, JsonObject _data)
		{
			Owner = _owner;
			Deserialize(_data);
		}

		private JsonObject GetSavegame(QuestData _quest, bool _removeData = true)
		{
			if (_quest == null)
			{
				return null;
			}
			JsonObject value;
			if (__savegames.TryGetValue(_quest.id, out value))
			{
				if (_removeData)
				{
					__savegames.Remove(_quest.id);
				}
				return value;
			}
			return null;
		}

		private bool GotSavegame(QuestData _quest)
		{
			if (_quest == null)
			{
				return false;
			}
			return __savegames.ContainsKey(_quest.id);
		}

		public void Deserialize(JsonObject _data)
		{
			Stop();
			JsonArray jsonArray = _data.Get<JsonArray>("c");
			complete.Clear();
			if (jsonArray != null)
			{
				foreach (object item in jsonArray)
				{
					QuestData questData = QuestDatabase.Instance[item.Cast(-1)];
					if (questData != null)
					{
						complete.Add(questData);
					}
				}
			}
			JsonArray jsonArray2 = _data.Get<JsonArray>("o");
			if (jsonArray2 != null)
			{
				List<QuestData> list = new List<QuestData>(jsonArray2.Count);
				for (int num = jsonArray2.Count - 1; num >= 0; num--)
				{
					QuestData questData2 = QuestDatabase.Instance[jsonArray2[num].Cast(0)];
					if (questData2 == null)
					{
						Debug.LogError("Failed to load custom quest order! Quest with id " + jsonArray2[num].Cast(0) + " not found!");
					}
					else
					{
						list.Add(questData2);
					}
				}
				customOrder = list.ToArray();
			}
			else
			{
				customOrder = null;
			}
			active.Clear();
			__savegames.Clear();
			JsonArray jsonArray3 = _data.Get<JsonArray>("s");
			if (jsonArray3 == null)
			{
				return;
			}
			foreach (JsonObject item2 in jsonArray3)
			{
				QuestData questData3 = QuestDatabase.Instance[item2.Get("_i", -1)];
				if (!(questData3 == null) && !__savegames.ContainsKey(questData3.id) && !queued.Contains(questData3))
				{
					queued.Enqueue(questData3);
					__savegames.Add(questData3.id, item2);
				}
			}
		}
	}

	public new const string NameShort = "qm";

	public new const string NameFull = "Quests";

	[SerializeField]
	[PropertyBackingField("IsEnabled")]
	private bool isEnabled;

	[Tooltip("Максимальное число активных квестов по всем спискам")]
	public int MaxQuestsActive = 3;

	private List<QuestActionsOrder> activeQuests = new List<QuestActionsOrder>(5);

	[Tooltip("Выполняются в случайном порядке. Перезапускается при завершении.")]
	public QuestList QuestsGeneric = new QuestList(QuestCategory.Generic);

	[Tooltip("Выполняются линейно один раз.")]
	public QuestList QuestsStory = new QuestList(QuestCategory.Story);

	[Tooltip("Выполняются линейно один раз.")]
	public QuestList QuestsCharacter = new QuestList(QuestCategory.Character);

	[Tooltip("Выполняются линейно один раз.")]
	public QuestList QuestsSpecial = new QuestList(QuestCategory.Special);

	private int[] categoryPriorities = new int[4] { 0, 3, 2, 1 };

	private readonly List<QuestData> questsQueued = new List<QuestData>();

	private readonly List<QuestActionsOrder> pendingReward = new List<QuestActionsOrder>();

	private static int Swipes;

	public bool IsEnabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			isEnabled = value;
			if (value)
			{
				QuestList[] allQuests = AllQuests;
				foreach (QuestList questList in allQuests)
				{
					questList.Begin();
				}
			}
			else
			{
				QuestList[] allQuests2 = AllQuests;
				foreach (QuestList questList2 in allQuests2)
				{
					questList2.Stop();
				}
			}
		}
	}

	public QuestList[] AllQuests
	{
		get
		{
			return new QuestList[4] { QuestsCharacter, QuestsStory, QuestsSpecial, QuestsGeneric };
		}
	}

	public QuestData QuestPending
	{
		get
		{
			return questsQueued.First();
		}
	}

	public static event Action<QuestData> OnQuestPending;

	public static event Action<QuestActionsOrder> OnQuestBegin;

	public static event Action<QuestActionsOrder, QuestActions> OnQuestStage;

	public static event Action<QuestActions, QuestLogic> OnQuestUpdateProgress;

	public static event Action<QuestActionsOrder> OnQuestComplete;

	public static event Action<QuestData> OnQuestWaitForClaim;

	public static event Action<QuestData, List<Item>> OnQuestClaimed;

	static CBQuestManager()
	{
		QuestLogic.OnGlobalProgressUpdate += delegate(QuestLogic _logic)
		{
			QuestActions a = _logic.Root as QuestActions;
			CBQuestManager.OnQuestUpdateProgress.Execute(a, _logic);
		};
	}

	public void PendingEnqueue(QuestData _data)
	{
		QuestData questData = questsQueued.First();
		if (questsQueued.Count > 0)
		{
			int num = questsQueued.Count - 1;
			while (true)
			{
				if (num >= 0)
				{
					QuestData questData2 = questsQueued[num];
					if (categoryPriorities[(byte)questData2.Category] > categoryPriorities[(byte)_data.Category])
					{
						questsQueued.Insert(num + 1, _data);
						break;
					}
					num--;
					continue;
				}
				questsQueued.Insert(0, _data);
				break;
			}
		}
		else
		{
			questsQueued.Add(_data);
		}
		QuestData questData3 = questsQueued.First();
		if (questData3 != questData)
		{
			CBQuestManager.OnQuestPending.Execute(questData3);
		}
	}

	public bool QuestPendingBegin()
	{
		if (questsQueued.Count == 0)
		{
			Debug.LogError("Trying to begin NULL quest!");
			return false;
		}
		QuestData questData = questsQueued.Find((QuestData x) => x == UIQuestNotification.Instance.Quest) ?? questsQueued.First();
		questsQueued.Remove(questData);
		QuestList[] allQuests = AllQuests;
		foreach (QuestList questList in allQuests)
		{
			if (questList.BeginPending(questData))
			{
				if (questsQueued.Count > 0)
				{
					CBQuestManager.OnQuestPending.Execute(QuestPending);
				}
				QuestList[] allQuests2 = AllQuests;
				foreach (QuestList questList2 in allQuests2)
				{
					questList2.Begin();
				}
				return true;
			}
		}
		return false;
	}

	public List<QuestActionsOrder> GetRewardsPending()
	{
		return pendingReward;
	}

	public void PutReward(QuestActionsOrder _activeQuest)
	{
		if (!(_activeQuest == null))
		{
			pendingReward.Add(_activeQuest);
			CBQuestManager.OnQuestWaitForClaim.Execute(_activeQuest.OwnerQuest);
		}
	}

	public bool GetReward(QuestActionsOrder _quest, List<Item> _rewards = null)
	{
		if (_quest == null || _quest.Active == null)
		{
			if (_quest != null)
			{
				Debug.LogError("Trying to get reward for quest " + _quest.name + ", but it's inacive!");
			}
			return false;
		}
		if (_rewards != null)
		{
			_rewards.Clear();
		}
		if (!_quest.Active.IsComplete())
		{
			return false;
		}
		if (pendingReward.Contains(_quest))
		{
			List<Item> reward = _quest.Active.GetReward();
			if (_rewards != null)
			{
				_rewards.AddRange(reward);
			}
			if (!Player.Current.Items.AddItems(reward, null, StatisticTag.QUEST))
			{
				return false;
			}
			CBQuestManager.OnQuestClaimed.Execute(_quest.OwnerQuest, reward);
			pendingReward.Remove(_quest);
		}
		_quest.IsComplete = true;
		return true;
	}

	public bool IsPlaying(QuestData _quest)
	{
		QuestList[] allQuests = AllQuests;
		foreach (QuestList questList in allQuests)
		{
			if (questList.GetActive(_quest) != null)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsComplete(QuestData _quest)
	{
		QuestList[] allQuests = AllQuests;
		foreach (QuestList questList in allQuests)
		{
			if (questList.IsComplete(_quest))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPlayingOrComplete(QuestData _quest)
	{
		QuestList[] allQuests = AllQuests;
		foreach (QuestList questList in allQuests)
		{
			if (questList.GetActive(_quest) != null || questList.IsComplete(_quest))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPlayingOrComplete(int _id)
	{
		return IsPlayingOrComplete(QuestDatabase.Instance[_id]);
	}

	public QuestActionsOrder GetActive(QuestData _quest)
	{
		QuestList[] allQuests = AllQuests;
		foreach (QuestList questList in allQuests)
		{
			QuestActionsOrder active = questList.GetActive(_quest);
			if (active != null)
			{
				return active;
			}
		}
		return null;
	}

	private void Awake()
	{
		QuestsGeneric.OnBegin += delegate
		{
			QuestsGeneric.Shuffle();
		};
		QuestsGeneric.OnEnd += delegate
		{
			QuestsGeneric.EraseProgress();
			this.CallTimeoutByClock(delegate
			{
				QuestsGeneric.Begin();
			}, 3600f);
		};
		Player.OnLoaded += OnStart;
		Player.OnLevelUpAnimation += OnStartNoTimeout;
	}

	private void OnEnable()
	{
		TutorialBase.OnGlobalStopEvent += OnTutorEnd;
	}

	private void OnDisable()
	{
		TutorialBase.OnGlobalStopEvent -= OnTutorEnd;
	}

	private void OnTutorEnd(TutorialBase _tutorialBase)
	{
		QuestList[] allQuests = AllQuests;
		foreach (QuestList questList in allQuests)
		{
			questList.Begin();
		}
	}

	private void OnDestroy()
	{
		Player.OnLoaded -= OnStart;
		Player.OnLevelUpAnimation -= OnStartNoTimeout;
	}

	private void QuestComplete(QuestActionsOrder _quest)
	{
		CBQuestManager.OnQuestComplete.Execute(_quest);
	}

	public override void BeforeDeserialize()
	{
		TutorialBase.OnGlobalStopEvent -= OnTutorEnd;
		QuestList[] allQuests = AllQuests;
		foreach (QuestList questList in allQuests)
		{
			questList.Stop();
		}
		pendingReward.Clear();
		questsQueued.Clear();
		activeQuests.Clear();
		TutorialBase.OnGlobalStopEvent += OnTutorEnd;
		StopAllCoroutines();
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject["gen"] = QuestsGeneric.Serialize();
		jsonObject["str"] = QuestsStory.Serialize();
		jsonObject["chr"] = QuestsCharacter.Serialize();
		jsonObject["spc"] = QuestsSpecial.Serialize();
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		QuestsGeneric.Deserialize(this, _data.Get<JsonObject>("gen"));
		QuestsStory.Deserialize(this, _data.Get<JsonObject>("str"));
		QuestsCharacter.Deserialize(this, _data.Get<JsonObject>("chr"));
		QuestsSpecial.Deserialize(this, _data.Get<JsonObject>("spc"));
	}

	private void OnStart(Player _player)
	{
		if (_player == Player)
		{
			OnStart();
		}
	}

	private void OnStart(Player _player, bool _b)
	{
		OnStart(_player);
	}

	private void OnStartNoTimeout(Player _player)
	{
		if (isEnabled)
		{
			QuestList[] allQuests = AllQuests;
			foreach (QuestList questList in allQuests)
			{
				questList.Begin(true);
			}
		}
	}

	private void Items_ItemUpdatedEventEnd(int pId, int pCount, GameObject _object, DisplayType _type, bool _isFirstTime)
	{
		if (isEnabled && Player.IsCurrent() && pId == Player.Items.Experience.id)
		{
			QuestList[] allQuests = AllQuests;
			foreach (QuestList questList in allQuests)
			{
				questList.Begin();
			}
		}
	}

	private void OnStart()
	{
		IsEnabled = isEnabled;
	}
}

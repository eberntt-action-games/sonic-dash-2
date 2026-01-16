using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using Foranj.SDK.Tools;
using UnityEngine;

[RequireComponent(typeof(ComponentMapObject))]
public class EntityPort : EntityRepairable, PushNotifications.ISender, EntityDatabase.IStation
{
	public class Request : ISerializable<JsonObject>
	{
		public Item Item;

		public bool IsComplete;

		public short ExpReward;

		public Item[] Rewards;

		public QuestInfo BaseQuest;

		public Request(QuestInfo _quest)
		{
			if (_quest.tasks.Count > 1)
			{
				Debug.LogWarning("Camelcade got a task with " + _quest.tasks.Count + " requests. Only first item saved.");
			}
			Item = ((_quest.tasks.Count <= 0) ? null : _quest.tasks[0].Item);
			BaseQuest = _quest;
			List<Item> list = new List<Item>(_quest.rewards.Count);
			foreach (QuestReward reward in _quest.rewards)
			{
				if (reward.Item.id == ItemDatabase.instance.expId)
				{
					ExpReward = (short)reward.itemCount;
				}
				else
				{
					list.Add(reward.Item);
				}
			}
			Rewards = list.ToArray();
		}

		public Request(JsonObject _data)
		{
			Deserialize(_data);
		}

		public JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			if (Item != null)
			{
				jsonObject["i"] = Item.Serialize();
				if (IsComplete)
				{
					jsonObject["c"] = true;
				}
				jsonObject["e"] = ExpReward;
				JsonArray jsonArray = new JsonArray(Rewards.Length);
				for (int i = 0; i < Rewards.Length; i++)
				{
					jsonArray.Add(Rewards[i].Serialize());
				}
				jsonObject["r"] = jsonArray;
				jsonObject["q"] = BaseQuest.Serialize();
			}
			return jsonObject;
		}

		public void Deserialize(JsonObject _data)
		{
			Item = new Item(_data.Get<JsonObject>("i"));
			IsComplete = _data.Get("c", false);
			ExpReward = _data.Get("e", (short)0);
			JsonArray jsonArray = _data.Get<JsonArray>("r");
			if (jsonArray != null)
			{
				Rewards = new Item[jsonArray.Count];
				for (int num = jsonArray.Count - 1; num >= 0; num--)
				{
					Rewards[num] = new Item((JsonObject)jsonArray[num]);
				}
			}
			else
			{
				Rewards = new Item[0];
			}
			BaseQuest = new QuestInfo();
			if (_data.ContainsKey("q"))
			{
				BaseQuest.Deserialize(_data.Get<JsonObject>("q"));
			}
			BaseQuest.type = QuestType.Boat;
		}
	}

	[Header("Tasks")]
	[SerializeField]
	[Id(typeof(TaskDatabase))]
	private int requestGenerator;

	public int BoxCount = 3;

	[Tooltip("Зависимые квесты")]
	[SerializeField]
	[Id(typeof(QuestDatabase))]
	private int[] quests;

	private Request[] requests = new Request[0];

	[SerializeField]
	[ExpressionArgument("C", 0.0, "Суммарное количество отправленных кораблей")]
	[ExpressionArgument("c", 0.0, "Количество кораблей, отплавленных за сегодня")]
	private Expression cooldown = new Expression("min( 60 + C * 60, 18000)");

	private EntityData mobData;

	[NonSerialized]
	public int SendCountToday;

	[NonSerialized]
	public int SendCount;

	private ComponentMapObjectData map;

	private Coroutine waitRoutine;

	private DeskShipController shipController;

	public int Level
	{
		get
		{
			return base.RepairInfo.Level;
		}
	}

	public TaskData RequestGenerator
	{
		get
		{
			return TaskDatabase.instance[requestGenerator];
		}
	}

	public EntityNPC Mob { get; private set; }

	public int Cooldown
	{
		get
		{
			return cooldown.EvaluateToInt(new Expression.Arg("C", SendCount), new Expression.Arg("c", SendCountToday));
		}
	}

	public long NextArriveTime { get; set; }

	public int SecondsTillArrival
	{
		get
		{
			return (NextArriveTime > 0) ? Mathf.Max(0, (int)(NextArriveTime - Clocks.time)) : 0;
		}
	}

	public FlyingShip Ship { get; private set; }

	public bool IsAvailible
	{
		get
		{
			return Level <= base.Player.level && base.IsRepaired;
		}
	}

	public bool IsCollected { get; set; }

	public string GetTitleTag
	{
		get
		{
			return "ship_quest";
		}
	}

	public string GetArriveTag
	{
		get
		{
			return "ship_back_time";
		}
	}

	public string GetButtonTag
	{
		get
		{
			return "get_back_ship";
		}
	}

	public event Action OnGenerate;

	public event Action<Request> OnRequestComplete;

	public event Action OnShipSend;

	public event Action OnGotReward;

	public event Action OnRewardTaken;

	public event Action OnShipReturn;

	protected override void Init()
	{
		base.Init();
		map = GetData<ComponentMapObjectData>();
		map.IsDraggable = false;
		map.OnSelectFirst += OnSelect;
		mobData = FilterValues.GetValue<EntityData>(EntityData, "sadMob");
	}

	public override void Start()
	{
		base.Start();
		base.OnRepaired -= DidRepaired;
		base.OnRepaired += DidRepaired;
		if ((bool)mobData)
		{
			if (!base.IsRepaired)
			{
				Mob = (Controller.GetEntity(mobData) as EntityNPC) ?? ((EntityNPC)EntityBase.Create(mobData, Vector3.zero, null, Controller));
				SaveMob(Mob);
			}
			else
			{
				RemoveMob(Mob, true);
			}
			EntityBase.OnEntityCreate += SaveMob;
			EntityBase.OnEntityDestroy += RemoveMob;
		}
	}

	private void RemoveMob(EntityBase _entityBase, bool _b)
	{
		if (!(Mob == null) && !(Mob != _entityBase))
		{
			Mob.OnThisVisibilityConfirm -= DisableMob;
			Mob = null;
		}
	}

	private void SaveMob(EntityBase _entityBase)
	{
		if (!(_entityBase.EntityData != mobData) && !(Mob != null))
		{
			EntityNPC entityNPC = (Mob = _entityBase as EntityNPC);
			if (!(entityNPC == null))
			{
				Mob.OnThisVisibilityConfirm += DisableMob;
			}
		}
	}

	private bool DisableMob(EntityBase _entityBase)
	{
		if (base.IsRepaired && (!IsAvailible || (Ship != null && !Ship.available)))
		{
			return false;
		}
		return true;
	}

	private void DidRepaired(EntityDatabase.IUnlockable _unlockable)
	{
		if (base.IsRepaired && !base.IsRepairing)
		{
			mobData = FilterValues.GetValue<EntityData>(EntityData, "happyMob");
			Generate(true);
			Request[] array = requests;
			foreach (Request request in array)
			{
				request.IsComplete = true;
				base.Player.Tasks.QuestComplete(request.BaseQuest);
			}
			Ship.SpeedUp(ShipReturn);
		}
	}

	public bool OnSelect(bool isCurrent)
	{
		if (!isCurrent)
		{
			return false;
		}
		if (Level > base.Player.level)
		{
			SoaringText.instance.Init(Level, 1f);
			return false;
		}
		if (!base.IsRepaired)
		{
			return false;
		}
		if (Ship.available)
		{
			if (IsAllCompleted())
			{
				TakeRewards();
				return true;
			}
			return false;
		}
		if (NextArriveTime < 0 || NextArriveTime < Clocks.time)
		{
			SoaringText.instance.Init(Language.Get("ship_back"));
		}
		else
		{
			List<Item> list = new List<Item>();
			Request[] array = GetRequests();
			foreach (Request request in array)
			{
				Item item = request.Rewards.ToList().Find((Item x) => x.Category != ItemCategory.None && x.Category != ItemCategory.Currency);
				Item item2 = item ?? request.Rewards[0];
				list.Add(item2);
			}
			string title = GetTitleTag.Localize();
			UIDialog.Data[] array2 = new UIDialog.Data[3];
			long nextArriveTime = NextArriveTime;
			int length = Cooldown;
			Action onTimerReached = delegate
			{
				SpeedUp();
			};
			string getArriveTag = GetArriveTag;
			array2[0] = new UIDialog.TimerProgressbar(nextArriveTime, length, onTimerReached, null, null, getArriveTag);
			array2[1] = new UIDialog.ItemList(list.AsReadOnly(), "ship_rewards".Localize());
			getArriveTag = GetButtonTag.Localize();
			onTimerReached = delegate
			{
				SpeedUp();
			};
			Item itemDisplay = new Item(Item.GemId, GamePricing.SpeedUpPrice(NextArriveTime));
			array2[2] = new UIDialog.ButtonDefault(getArriveTag, onTimerReached, false, itemDisplay);
			UIDialog.Show(title, array2);
		}
		return true;
	}

	protected override bool CheckQuests()
	{
		if (!base.Player.Quests.IsPlayingOrComplete(QuestDatabase.Instance[quests[2]]))
		{
			SoaringText.instance.Init("wait_button".Localize());
			return false;
		}
		return true;
	}

	public bool HaveCompleteQuests()
	{
		Request[] array = requests;
		foreach (Request request in array)
		{
			if (request.IsComplete)
			{
				return true;
			}
		}
		return false;
	}

	public bool TakeRewards()
	{
		if (IsCollected)
		{
			return false;
		}
		List<Item> list = new List<Item>();
		Request[] array = requests;
		foreach (Request request in array)
		{
			PlayerItems.AddItemsToListWithoutDuplicates(request.Rewards, list);
		}
		if (!base.Player.Items.CanAddItems(list))
		{
			Player.Current.Items.ExtendStorage(list);
			return false;
		}
		Request[] array2 = requests;
		foreach (Request request2 in array2)
		{
			List<Item> list2 = new List<Item>(request2.Rewards.Length + 1);
			list2.AddRange(request2.Rewards);
			if (request2.ExpReward > 0)
			{
				list2.Add(new Item(ItemDatabase.instance.exp, request2.ExpReward));
			}
			BoatBoxes box = shipController.GetBox(request2);
			base.Player.Items.AddItems(list2, (!(box != null)) ? Ship.gameObject : box.gameObject, StatisticTag.RECIPE, ProcessMethod.NoCheck, DisplayType.Drop);
		}
		IsCollected = true;
		this.OnRewardTaken.Execute();
		shipController.StartCoroutine(WaitAndGenerate());
		return true;
	}

	private IEnumerator WaitAndGenerate()
	{
		yield return new WaitForSeconds(2f);
		requests = null;
		Generate();
		this.OnGotReward.Execute();
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		base.Destroy(_isClearing, _removeViewObject);
		RemoveMob(Mob, true);
		EntityBase.OnEntityCreate -= SaveMob;
		EntityBase.OnEntityDestroy -= RemoveMob;
		base.Player.Quests.QuestsStory.OnBegin -= RefreshQuests;
	}

	public void ForceStart()
	{
		if (!IsAllCompleted())
		{
			DidRepaired(this);
		}
		RefreshQuests();
	}

	public bool IsAllCompleted()
	{
		Request[] array = requests;
		foreach (Request request in array)
		{
			if (!request.IsComplete)
			{
				return false;
			}
		}
		return true;
	}

	public void Generate(bool _forced = false)
	{
		if (!IsAvailible && !_forced)
		{
			return;
		}
		if (requests != null)
		{
			Request[] array = requests;
			foreach (Request request in array)
			{
				base.Player.Tasks.QuestCancel(request.BaseQuest);
			}
		}
		NextArriveTime = 0L;
		requests = new Request[BoxCount];
		for (int j = 0; j < requests.Length; j++)
		{
			QuestInfo quest = base.Player.Tasks.AddQuest(RequestGenerator);
			requests[j] = new Request(quest);
		}
		this.OnGenerate.Execute();
	}

	public bool TrySendShip()
	{
		Request[] array = requests;
		foreach (Request request in array)
		{
			if (!request.IsComplete)
			{
				return false;
			}
		}
		return SendShip();
	}

	private bool SendShip()
	{
		if (NextArriveTime > 0)
		{
			return false;
		}
		map.IsClickableSet(this, true, 5);
		SendCount++;
		SendCountToday++;
		NextArriveTime = Clocks.time + Cooldown;
		Ship.ReturnTime = NextArriveTime;
		Ship.Send();
		this.OnShipSend();
		StartWaitTimer();
		if (Mob != null)
		{
			ClickerObjectBase.PlayPuff(Mob.ViewObjectWorldPosition);
			Mob.ViewObjectDestroy();
		}
		return true;
	}

	public bool SpeedUp()
	{
		if (SecondsTillArrival <= 0)
		{
			return false;
		}
		NextArriveTime = Clocks.time;
		if (Ship != null)
		{
			Ship.SpeedUp(ShipReturn);
		}
		StopWaitTimer();
		return true;
	}

	private void StopWaitTimer()
	{
		if (waitRoutine != null && base.ViewObject != null)
		{
			base.ViewObject.StopCoroutine(waitRoutine);
		}
		waitRoutine = null;
	}

	private void StartWaitTimer()
	{
		if (!(base.ViewObject == null))
		{
			if (waitRoutine != null)
			{
				base.ViewObject.StopCoroutine(waitRoutine);
			}
			waitRoutine = base.ViewObject.StartCoroutine(RWaitForTime());
		}
	}

	private IEnumerator RWaitForTime()
	{
		yield return null;
		WaitForSeconds waiter = new WaitForSeconds(1f);
		while (Clocks.time < NextArriveTime)
		{
			yield return waiter;
		}
		waitRoutine = null;
		Ship.Summon(ShipReturn);
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		shipController = GetViewComponentInChildren<DeskShipController>();
		Ship = GetViewComponentInChildren<FlyingShip>();
		if (IsAvailible)
		{
			if (Clocks.time > NextArriveTime)
			{
				Ship.SpeedUp(ShipReturn);
			}
			else
			{
				StartWaitTimer();
			}
		}
	}

	public void ShipReturn()
	{
		IsCollected = false;
		if (this.OnShipReturn != null)
		{
			this.OnShipReturn.Execute();
		}
		AudioController.Play("ship");
		map.IsClickableSet(this, false, 5);
		if (mobData != null)
		{
			if (Mob != null)
			{
				Mob.Destroy();
			}
			Mob = (EntityNPC)EntityBase.Create(mobData, Vector3.zero, null, Controller);
		}
		if (Mob != null)
		{
			Mob.ViewObjectCreate(base.Player.Entities.GetEntities<EntityPirateZone>().GetRandom().ViewObjectPosition);
			EntityCitizen entityCitizen = Mob as EntityCitizen;
			if (entityCitizen != null)
			{
				entityCitizen.PlayHello();
			}
			ClickerObjectBase.PlayPuff(Mob.ViewObjectWorldPosition);
		}
	}

	protected override void OnViewDisable()
	{
		shipController = null;
		Ship = null;
		StopWaitTimer();
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		JsonArray jsonArray = new JsonArray(requests.Length);
		Request[] array = requests;
		foreach (Request request in array)
		{
			jsonArray.Add(request.Serialize());
		}
		jsonObject["rew"] = jsonArray;
		jsonObject["s"] = SendCount;
		if (!base.Player.IsDateChangedNow)
		{
			jsonObject["st"] = SendCountToday;
		}
		if (NextArriveTime > 0)
		{
			jsonObject["a"] = NextArriveTime;
		}
		mobData = FilterValues.GetValue<EntityData>(EntityData, (!base.IsRepaired) ? "sadMob" : "happyMob");
		return jsonObject;
	}

	private void RefreshQuests()
	{
		if (base.IsRepaired && base.Player.Quests.IsComplete(QuestDatabase.Instance[quests[2]]))
		{
			int[] array = quests;
			foreach (int id in array)
			{
				base.Player.Quests.QuestsStory.ForceCompleteQuest(QuestDatabase.Instance[id]);
			}
		}
		else if (base.IsRepaired && !base.Player.Quests.IsComplete(QuestDatabase.Instance[quests[1]]))
		{
			base.Player.Quests.QuestsStory.ForceCompleteQuest(QuestDatabase.Instance[quests[0]]);
			base.Player.Quests.QuestsStory.ForceCompleteQuest(QuestDatabase.Instance[quests[1]]);
			base.Player.Quests.QuestsStory.ForceCompleteQuest(QuestDatabase.Instance[quests[2]]);
		}
		else if (base.Player.Quests.IsPlayingOrComplete(quests[2]))
		{
			base.Player.Quests.QuestsStory.ForceCompleteQuest(QuestDatabase.Instance[quests[0]]);
			base.Player.Quests.QuestsStory.ForceCompleteQuest(QuestDatabase.Instance[quests[1]]);
		}
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		NextArriveTime = _data.Get("a", 0L);
		SendCount = _data.Get("s", 0);
		SendCountToday = ((!base.Player.IsDateChanged) ? _data.Get("st", 0) : 0);
		JsonArray jsonArray = _data.Get<JsonArray>("rew");
		if (jsonArray != null)
		{
			requests = new Request[jsonArray.Count];
			for (int num = jsonArray.Count - 1; num >= 0; num--)
			{
				requests[num] = new Request((JsonObject)jsonArray[num]);
			}
		}
		else
		{
			requests = new Request[0];
			Generate(true);
		}
		base.OnRepaired -= DidRepaired;
		base.OnRepaired += DidRepaired;
		RefreshQuests();
	}

	public Request[] GetRequests()
	{
		return requests;
	}

	public GameObject GetViewObject()
	{
		return base.ViewGameObject;
	}

	public PushNotifications.Message PushMessage()
	{
		int secondsTillArrival = SecondsTillArrival;
		if (SecondsTillArrival > 0)
		{
			return new PushNotifications.Message("port", secondsTillArrival, "NOTIF_PORT");
		}
		return null;
	}
}

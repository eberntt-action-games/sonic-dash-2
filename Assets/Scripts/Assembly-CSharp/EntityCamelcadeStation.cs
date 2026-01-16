using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using Foranj.SDK.Tools;
using UnityEngine;

public class EntityCamelcadeStation : EntityRepairable, EntityDatabase.IStation
{
	[Header("Tasks")]
	[SerializeField]
	[Id(typeof(TaskDatabase))]
	private int requestGenerator;

	private EntityPort.Request[] requests = new EntityPort.Request[1];

	public const int TaskCount = 3;

	[SerializeField]
	[Tooltip("Суммарное количество отправленных поездов")]
	[ExpressionArgument("C", 0.0, "Суммарное количество отправленных поездов")]
	[ExpressionArgument("L", 0.0, "Уровень игрока")]
	private Expression cooldown = new Expression("min( 60 + C * 60, 18000)");

	private int sendCount;

	private bool isFirst;

	private Coroutine loadBCamelsRoutine;

	private ComponentMapObjectData map;

	private Coroutine waitRoutine;

	public TaskData RequestGenerator
	{
		get
		{
			return TaskDatabase.instance[requestGenerator];
		}
	}

	public int Cooldown
	{
		get
		{
			return cooldown.EvaluateToInt(new Expression.Arg("C", sendCount), new Expression.Arg("L", base.Player.level));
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

	public Camelcade Camelcade { get; private set; }

	public bool IsAvailable
	{
		get
		{
			return Camelcade != null && Camelcade.available;
		}
	}

	public string GetTitleTag
	{
		get
		{
			return "camelcade";
		}
	}

	public string GetArriveTag
	{
		get
		{
			return "camel_back_time";
		}
	}

	public string GetButtonTag
	{
		get
		{
			return "get_back_camel";
		}
	}

	public event Action OnAvailable;

	public event Action OnSend;

	public event Action OnGenerate;

	public event Action OnRewardsTaken;

	public EntityPort.Request[] GetRequests()
	{
		return requests;
	}

	private void EntityRepaired_OnFinalClick()
	{
		if (base.IsRepaired && !base.IsRepairing)
		{
			Generate(true);
			EntityPort.Request[] array = requests;
			foreach (EntityPort.Request request in array)
			{
				request.IsComplete = true;
				base.Player.Tasks.QuestComplete(request.BaseQuest);
			}
			isFirst = true;
			Anim.SwitchToState("on");
			SpeedUp();
		}
	}

	public bool OnSelect(bool _isCurrent)
	{
		if (!_isCurrent || !isRepaired || Camelcade == null)
		{
			return false;
		}
		if (Camelcade.available)
		{
			TakeRewards();
		}
		else
		{
			SoaringText.instance.Init(Language.Get("TrainComes"));
		}
		if (NextArriveTime >= 0 && NextArriveTime >= Clocks.time)
		{
			List<Item> list = new List<Item>();
			EntityPort.Request[] array = GetRequests();
			foreach (EntityPort.Request request in array)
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
			return true;
		}
		return false;
	}

	public void OnComplete(EntityPort.Request _request)
	{
		Player.Current.Tasks.QuestComplete(_request.BaseQuest);
		TrySend();
	}

	private void OnLoad(Player _player, bool _isFirst)
	{
		Player.OnAfterLoaded -= OnLoad;
		if (_player != base.Player)
		{
			return;
		}
		if (base.ViewObject == null)
		{
			Debug.LogError("Train is not initialized!");
			return;
		}
		if (Camelcade != null)
		{
			Anim.SwitchToState((!isRepaired || Camelcade.available) ? "off" : "on");
		}
		OnFinalClick -= EntityRepaired_OnFinalClick;
		OnFinalClick += EntityRepaired_OnFinalClick;
	}

	private void InitCamelcade()
	{
		Camelcade.onReturn -= OnCamelcadeReturn;
		Camelcade.onReturn += OnCamelcadeReturn;
		if (requests.Length == 0)
		{
			requests = new EntityPort.Request[3];
		}
		if (!base.IsRepaired)
		{
			return;
		}
		if (Clocks.time > NextArriveTime)
		{
			if (base.Player.IsCurrent() && requests.ToList().FindAll((EntityPort.Request x) => x == null || x.Item == null || x.Item.id == -1).Count > 0)
			{
				Generate();
			}
			Camelcade.Summon(CamelcadeReturn, true);
		}
		else
		{
			StartWaitTimer();
		}
	}

	private void OnCamelcadeReturn()
	{
		if (Camelcade.available)
		{
			Camelcade.InitCarriages();
			Load();
			this.OnAvailable.Execute();
		}
	}

	private void Load()
	{
		if (isRepaired)
		{
			base.ViewObject.StartCoroutine(LoadCamels(), ref loadBCamelsRoutine);
		}
	}

	private IEnumerator LoadCamels()
	{
		int max = ((requests.Length <= Camelcade.Carriages.Length) ? requests.Length : Camelcade.Carriages.Length);
		for (int i = 0; i < max; i++)
		{
			if (Camelcade.Carriages.Get(i) != null)
			{
				Camelcade.Carriages[i].Load();
			}
			yield return new WaitForSeconds(0.5f);
		}
		loadBCamelsRoutine = null;
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		Camelcade = GetViewComponentInChildren<Camelcade>();
		if (Camelcade != null)
		{
			InitCamelcade();
		}
		if (base.Player.Loaded)
		{
			OnLoad(base.Player, true);
		}
		else
		{
			Player.OnAfterLoaded += OnLoad;
		}
	}

	protected override void OnViewDisable()
	{
		base.OnViewDisable();
		StopWaitTimer();
		Player.OnAfterLoaded -= OnLoad;
	}

	protected override void Init()
	{
		base.Init();
		map = GetData<ComponentMapObjectData>();
		map.IsDraggable = false;
		Player.OnAfterLoaded += Player_OnAfterLoaded;
	}

	private void Player_OnAfterLoaded(Player _player, bool _isFirst)
	{
		Player.OnAfterLoaded -= Player_OnAfterLoaded;
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		data.OnSelectFirst -= OnSelect;
		data.OnSelectFirst += OnSelect;
	}

	public bool IsAllCompleted()
	{
		EntityPort.Request[] array = requests;
		foreach (EntityPort.Request request in array)
		{
			if (request != null && !request.IsComplete)
			{
				return false;
			}
		}
		return true;
	}

	public void Generate(bool _forced = false)
	{
		if (base.IsRepaired || _forced)
		{
			NextArriveTime = 0L;
			requests = new EntityPort.Request[3];
			for (int i = 0; i < requests.Length; i++)
			{
				QuestInfo quest = base.Player.Tasks.AddQuest(RequestGenerator);
				requests[i] = new EntityPort.Request(quest);
			}
			this.OnGenerate.Execute();
		}
	}

	public bool TrySend()
	{
		EntityPort.Request[] array = requests;
		foreach (EntityPort.Request request in array)
		{
			if (!request.IsComplete)
			{
				return false;
			}
		}
		GameCamera.instance.ClearTarget();
		return SendTrain();
	}

	private bool SendTrain()
	{
		if (NextArriveTime > 0)
		{
			return false;
		}
		map.IsClickableSet(this, true, 5);
		sendCount++;
		NextArriveTime = Clocks.time + Cooldown;
		Camelcade.ReturnTime = NextArriveTime;
		Camelcade.Send();
		if (this.OnSend != null)
		{
			this.OnSend();
		}
		Anim.SwitchToState("on");
		StartWaitTimer();
		return true;
	}

	public bool SpeedUp()
	{
		NextArriveTime = -1L;
		if (Camelcade != null)
		{
			Camelcade.Summon(CamelcadeReturn, true);
		}
		StopWaitTimer();
		return true;
	}

	public void ForceSummon()
	{
		if (IsAllCompleted())
		{
			EntityPort.Request[] array = requests;
			foreach (EntityPort.Request request in array)
			{
				if (request == null)
				{
					continue;
				}
				Item[] rewards = request.Rewards;
				foreach (Item item in rewards)
				{
					if (!base.Player.Items.CanAddItems(new Item[1] { item }))
					{
						base.Player.Items.AddItems(new Item[1] { item }, base.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.Reject, DisplayType.DoNotShow);
					}
				}
			}
		}
		StopWaitTimer();
		Generate();
		NextArriveTime = -1L;
		if (!IsAvailable)
		{
			SpeedUp();
		}
	}

	public bool TakeRewards()
	{
		if (!IsAllCompleted())
		{
			return false;
		}
		if (base.Player == null)
		{
			Debug.LogError("EntityTrain's Player is null?");
			return false;
		}
		if (requests == null)
		{
			requests = new EntityPort.Request[0];
			Debug.LogError("Request list is null!");
		}
		List<Item> list = new List<Item>();
		Item item = new Item(base.Player.Items.Experience.id, 0);
		EntityPort.Request[] array = requests;
		foreach (EntityPort.Request request in array)
		{
			if (request == null)
			{
				continue;
			}
			Item[] rewards = request.Rewards;
			foreach (Item item2 in rewards)
			{
				if (!(item2 == null))
				{
					if (item2.id == item.id)
					{
						item += item2;
					}
					else
					{
						PlayerItems.AddItemsToListWithoutDuplicates(item2, list);
					}
				}
			}
		}
		if (!base.Player.Items.CanAddItems(list))
		{
			Player.Current.Items.ExtendStorage(list);
			return false;
		}
		if (Camelcade != null)
		{
			Carriage[] carriages = Camelcade.Carriages;
			foreach (Carriage carriage in carriages)
			{
				if (carriage == null)
				{
					Debug.LogError("Train's carriage is null?");
					break;
				}
				carriage.PlayCollect();
			}
		}
		if (isFirst)
		{
			isFirst = false;
		}
		else
		{
			for (int l = 0; l < requests.Length; l++)
			{
				requests[l] = null;
			}
		}
		for (int m = 0; m < list.Count; m++)
		{
			Carriage carriage2 = ((!(Camelcade != null)) ? null : Camelcade.Carriages.GetClamped(m));
			base.Player.Items.AddItem(list[m], (!(carriage2 != null)) ? null : carriage2.gameObject, StatisticTag.RECIPE, ProcessMethod.Reject, DisplayType.Drop);
		}
		base.Player.Items.AddItem(item, (!(Camelcade != null)) ? base.ViewGameObject : Camelcade.gameObject, StatisticTag.RECIPE);
		this.OnRewardsTaken.Execute();
		Generate();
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

	public void StartWaitTimer()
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
		Camelcade.Summon(CamelcadeReturn, true);
	}

	private void CamelcadeReturn()
	{
		if (sendCount < 1 && IsAllCompleted() && isFirst)
		{
			GameCamera.instance.ClearTarget();
			GUIManager.Instance.CallInQueue(delegate
			{
				if (Camelcade != null)
				{
					GameCamera.instance.ShowObject(Camelcade.transform, Camelcade.gameObject, false, default(Vector3), false);
				}
			});
		}
		map.IsClickableSet(this, false, 5);
		Anim.SwitchToState("off");
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["a"] = NextArriveTime;
		jsonObject["s"] = sendCount;
		JsonArray jsonArray = new JsonArray(requests.Length);
		for (int i = 0; i < requests.Length; i++)
		{
			if (requests[i] != null)
			{
				jsonArray.Add(requests[i].Serialize());
			}
		}
		jsonObject["tr"] = jsonArray;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		NextArriveTime = _data.Get("a", 0L);
		sendCount = _data.Get("s", 0);
		JsonArray jsonArray = _data.Get<JsonArray>("tr");
		if (jsonArray != null)
		{
			requests = new EntityPort.Request[jsonArray.Count];
			for (int num = jsonArray.Count - 1; num >= 0; num--)
			{
				if (jsonArray[num] != null)
				{
					requests[num] = new EntityPort.Request((JsonObject)jsonArray[num]);
				}
			}
		}
		else
		{
			requests = new EntityPort.Request[1];
		}
		this.OnGenerate.Execute();
	}

	public void Unsuscribe()
	{
		if (!(Camelcade == null) && Camelcade.Carriages != null)
		{
			Carriage[] carriages = Camelcade.Carriages;
			foreach (Carriage carriage in carriages)
			{
				carriage.OnComplete = (Action<EntityPort.Request>)Delegate.Remove(carriage.OnComplete, new Action<EntityPort.Request>(OnComplete));
			}
		}
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		data.OnSelectFirst -= OnSelect;
		Player.OnAfterLoaded -= Player_OnAfterLoaded;
		base.Destroy(_isClearing, _removeViewObject);
	}

	public GameObject GetViewObject()
	{
		return base.ViewGameObject;
	}

	public PushNotifications.Message[] PushMessage()
	{
		int secondsTillArrival = SecondsTillArrival;
		if (SecondsTillArrival > 0)
		{
			return new PushNotifications.Message[1]
			{
				new PushNotifications.Message("train", secondsTillArrival, "NOTIF_TRAIN")
			};
		}
		return null;
	}
}

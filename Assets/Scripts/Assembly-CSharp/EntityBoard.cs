using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using Foranj.SDK.Tools;
using JetBrains.Annotations;
using UnityEngine;

public class EntityBoard : EntityBase
{
	public int RequiredLevel = 1;

	[SerializeField]
	[ExpressionArgument("L", 1.0, "Уровень игрока")]
	private Expression questRejectWait = new Expression("60 * L");

	private EntityRepairable _station;

	[Tooltip("Здание, на факт ремонта которого опирается сущность")]
	[SerializeField]
	[Id(typeof(EntityDatabase))]
	private int station;

	[Tooltip("Генератор заказов доски")]
	[SerializeField]
	[Id(typeof(TaskDatabase))]
	private int taskGenerator;

	[Tooltip("Количество заказов, доступных на доске")]
	[SerializeField]
	[ExpressionArgument("L", 1.0, "Уровень игрока")]
	private Expression taskCount = new Expression("min(9, 2 + L * 0.25)");

	public bool DoPendRewards;

	[Tooltip("Количество возможных квестодателей")]
	[SerializeField]
	private int giverCount;

	public readonly List<Item> Rewards = new List<Item>();

	private ComponentMapObjectData map;

	public Vehicle Vehicle { get; private set; }

	public EntityRepairable Station
	{
		get
		{
			if (_station != null)
			{
				return _station;
			}
			_station = base.Player.Entities.GetEntity(EntityDatabase.instance[station]) as EntityRepairable;
			return _station;
		}
	}

	public bool IsUnlocked
	{
		get
		{
			return base.Player.level >= RequiredLevel && (Station == null || (Station.IsRepaired && !Station.IsRepairing));
		}
	}

	public bool IsAvailable
	{
		get
		{
			return Vehicle == null || Vehicle.available;
		}
	}

	public TaskData TaskGenerator
	{
		get
		{
			return TaskDatabase.instance[taskGenerator];
		}
	}

	public virtual int TaskCount
	{
		get
		{
			return taskCount.EvaluateToInt(new Expression.Arg("L", base.Player.level));
		}
	}

	[NotNull]
	public QuestInfo[] Tasks { get; private set; }

	public int RejectTime
	{
		get
		{
			return questRejectWait.EvaluateToInt(new Expression.Arg("L", base.Player.level));
		}
	}

	public event Action<EntityBoard, QuestInfo> OnQuestComplete;

	public event Action<EntityBoard, QuestInfo> OnQuestRejected;

	public event Action<EntityBoard> OnGenerateTasks;

	public event Action OnUnlocked;

	public event Action OnAvailable;

	public event Action OnBeforeCollectReward;

	public event Action OnBeforeRemoveItems;

	public event Action<bool> OnCollectReward;

	protected override void Init()
	{
		base.Init();
		Tasks = new QuestInfo[0];
		Player.OnLevelUp += OnLvlUP;
		map = GetData<ComponentMapObjectData>();
		map.IsDraggable = false;
		map.OnSelectFirst += Clicked;
	}

	protected virtual bool Clicked(bool _b)
	{
		if (base.Player.level < RequiredLevel)
		{
			SoaringText.instance.Init(RequiredLevel, 1f);
			return true;
		}
		return TakeRewards();
	}

	public bool TakeRewards()
	{
		if (Rewards.Count == 0 || !IsAvailable)
		{
			return false;
		}
		this.OnBeforeCollectReward.Execute();
		if (base.Player.Items.AddItems(Rewards, base.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.Reject, DisplayType.Drop))
		{
			this.OnCollectReward.Execute(true);
			Rewards.Clear();
			return true;
		}
		this.OnCollectReward.Execute(false);
		return false;
	}

	private void OwnerRepaired()
	{
		GenerateTasks();
		this.OnUnlocked.Execute();
		if (Vehicle != null)
		{
			Vehicle.Summon();
		}
	}

	public override void Start()
	{
		base.Start();
		if (Station != null)
		{
			Station.OnFinalClick += OwnerRepaired;
			Station.GetData<ComponentMapObjectData>().OnSelectSecond += OnClickOwner;
		}
		GenerateTasks(false);
	}

	private void OnClickOwner(bool _b)
	{
		map.OnObjectSelect();
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		Player.OnLevelUp -= OnLvlUP;
		if (Station != null)
		{
			Station.OnFinalClick -= OwnerRepaired;
			Station.GetData<ComponentMapObjectData>().OnSelectSecond -= OnClickOwner;
		}
		base.Destroy(_isClearing, _removeViewObject);
	}

	private void OnLvlUP(Player _player)
	{
		if (_player == base.Player)
		{
			if (RequiredLevel == base.Player.level && IsUnlocked)
			{
				this.OnUnlocked.Execute();
			}
			GenerateTasks(false);
		}
	}

	public void TryCompleteQuest(QuestInfo _quest, GameObject _dropObject = null)
	{
		if (DoPendRewards)
		{
			this.OnBeforeRemoveItems.Execute();
			Pay(_quest);
			return;
		}
		_quest.TryExchangeItems(delegate
		{
			this.OnCollectReward.Execute(true);
			DoCompleteQuest(_quest);
		}, base.Player);
	}

	private void Pay(QuestInfo _quest)
	{
		Payment.Pay(_quest.tasks.ToItems(), StatisticTag.RECIPE, delegate
		{
			PlayerItems.AddItemsToListWithoutDuplicates(_quest.rewards.ToItems(), Rewards);
			DoCompleteQuest(_quest);
		}, null, (!(Vehicle == null)) ? Vehicle.gameObject : null);
	}

	private void DoCompleteQuest(QuestInfo _quest)
	{
		base.Player.Tasks.QuestComplete(_quest);
		this.OnQuestComplete.Execute(this, _quest);
		if (Vehicle != null)
		{
			Vehicle.Send();
		}
		Tasks.Replace(_quest, null);
		GenerateTasks(false);
	}

	public bool TryRejectQuest(QuestInfo _quest)
	{
		if (!base.Player.Tasks.QuestReject(_quest))
		{
			return false;
		}
		_quest.time = Clocks.time + RejectTime;
		this.OnQuestRejected.Execute(this, _quest);
		if (base.ViewObject != null)
		{
			base.ViewObject.StartCoroutine(RQuestWaiter());
		}
		return true;
	}

	private IEnumerator RQuestWaiter()
	{
		yield return null;
		WaitForSeconds waiter = new WaitForSeconds(1f);
		while (true)
		{
			bool gotTimers = false;
			bool needUpdate = false;
			for (int num = Tasks.Length - 1; num >= 0; num--)
			{
				QuestInfo questInfo = Tasks[num];
				if (questInfo.time > 0)
				{
					if (Clocks.time < questInfo.time)
					{
						gotTimers = true;
					}
					else
					{
						questInfo.time = -1L;
						Tasks[num] = null;
						needUpdate = true;
					}
				}
			}
			if (needUpdate)
			{
				GenerateTasks(false);
			}
			if (!gotTimers)
			{
				break;
			}
			yield return waiter;
		}
	}

	public void SpeedUp(QuestInfo _quest)
	{
		if (_quest.time >= Clocks.time)
		{
			Payment.Pay(new Item(Player.Current.Items.Gems.id, GamePricing.SpeedUpPrice(_quest.time)), StatisticTag.RECIPE_SPEEDUP, delegate
			{
				Tasks[Tasks.IndexOf(_quest)] = null;
				GenerateTasks(false);
			}, null, (!(Vehicle == null)) ? Vehicle.gameObject : null);
		}
	}

	public void GenerateTasks(bool _overrideExisting = true)
	{
		if (!IsUnlocked)
		{
			return;
		}
		int num = TaskCount;
		List<int> list = new List<int>();
		if (Tasks.Length != num)
		{
			QuestInfo[] tasks = Tasks;
			Tasks = new QuestInfo[num];
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				Tasks[num2] = tasks.Get(num2);
			}
		}
		QuestInfo[] tasks2 = Tasks;
		foreach (QuestInfo questInfo in tasks2)
		{
			if (questInfo != null && questInfo.questGiver != 0)
			{
				list.AddOnce(questInfo.questGiver);
			}
		}
		for (int j = 1; j <= giverCount; j++)
		{
			if (list.Contains(j))
			{
				list.Remove(j);
			}
			else
			{
				list.Add(j);
			}
		}
		bool flag = false;
		for (int num3 = Tasks.Length - 1; num3 >= 0; num3--)
		{
			QuestInfo questInfo2 = Tasks[num3];
			if (questInfo2 == null || (_overrideExisting && base.Player.Tasks.QuestReject(questInfo2)))
			{
				questInfo2 = base.Player.Tasks.AddQuest(TaskGenerator);
				questInfo2.questGiver = (byte)list.GetRandom(0);
				list.Remove(questInfo2.questGiver);
				flag = true;
				Tasks[num3] = questInfo2;
			}
		}
		if (flag)
		{
			this.OnGenerateTasks.Execute(this);
		}
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		Vehicle = GetViewComponentInChildren<Vehicle>();
		if (Vehicle != null)
		{
			Vehicle.onReturn += CallAvailable;
			if (IsUnlocked)
			{
				Vehicle.Summon();
			}
		}
		base.ViewObject.StartCoroutine(RQuestWaiter());
	}

	public void ForceSummon()
	{
		if (Vehicle == null)
		{
			ViewObjectCreate();
		}
		if (Vehicle != null)
		{
			Vehicle.Summon();
		}
	}

	private void CallAvailable()
	{
		this.OnAvailable.Execute();
	}

	protected override void OnViewDisable()
	{
		base.OnViewDisable();
		if (Vehicle != null)
		{
			Vehicle.onReturn -= CallAvailable;
		}
		Vehicle = null;
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["t"] = Tasks.Serialize();
		if (Rewards.Count > 0)
		{
			jsonObject["rew"] = Rewards.Serialize();
		}
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		JsonArray jsonArray = _data.Get<JsonArray>("t");
		Tasks = new QuestInfo[jsonArray.CountSafe()];
		if (jsonArray != null)
		{
			for (int num = jsonArray.Count - 1; num >= 0; num--)
			{
				Tasks[num] = base.Player.Tasks.AddQuest((JsonObject)jsonArray[num]);
			}
		}
		Rewards.Clear();
		Rewards.AddRange(_data.Deserialize<Item>("rew"));
		bool flag = false;
		for (int num2 = Tasks.Length - 1; num2 >= 0; num2--)
		{
			QuestInfo questInfo = Tasks[num2];
			if (questInfo == null || (questInfo.time > 0 && questInfo.time < Clocks.time) || questInfo.tasks.Count == 0 || questInfo.rewards.Count == 0)
			{
				if (questInfo != null)
				{
					questInfo.time = -1L;
					Tasks[num2] = null;
				}
				flag = true;
			}
		}
		if (flag)
		{
			GenerateTasks(false);
		}
	}
}

using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;

public class EntityChristmasTree : EntityBase
{
	[Tooltip("Необходимое количество счастья до получения подарка")]
	[ExpressionArgument("L", 1.0, "Уровень игрока")]
	[SerializeField]
	private Expression joyNeeded = new Expression("45 + L * L * 5");

	[Tooltip("Тип предмета, который требуется копить для получения подарков")]
	[SerializeField]
	[Id(typeof(ItemDatabase))]
	private int joyItem;

	[SerializeField]
	[Id(typeof(TaskDatabase))]
	[Tooltip("Ссылка на генератор, определяющий награду за заполнение шкалы счастья")]
	private int joyGenerator;

	private ComponentJobQueueData jobs;

	public ItemData JoyItem { get; private set; }

	public TaskData JoyGenerator
	{
		get
		{
			return TaskDatabase.instance[joyGenerator];
		}
	}

	public int JoyNeeded { get; private set; }

	public int TreeLevel { get; private set; }

	public int JoyCurrent
	{
		get
		{
			return base.Player.Items.ItemCount(joyItem);
		}
	}

	public bool RewardReady
	{
		get
		{
			return JoyCurrent >= JoyNeeded && JoyNeeded > 0;
		}
	}

	public float CompletePercentage
	{
		get
		{
			return (float)JoyCurrent / (float)JoyNeeded;
		}
	}

	public event Action OnRewardReady;

	public event Action OnBeforeRewardCollected;

	public event Action OnRewardCollected;

	public event Action OnRequrementsUpdated;

	public event Action<ItemCraftData> OnDecorationUsed;

	protected override void Init()
	{
		base.Init();
		JoyItem = ItemDatabase.instance[joyItem];
		base.Player.Items.ItemsUpdatedEvent += OnItemsChanged;
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		data.OnSelectFirst += OnTap;
		data.IsDraggable = false;
		jobs = GetData<ComponentJobQueueData>();
	}

	private bool OnTap(bool _b)
	{
		return TryTakeReward();
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		base.Player.Items.ItemsUpdatedEvent -= OnItemsChanged;
		base.Destroy(_isClearing, _removeViewObject);
	}

	public override void Start()
	{
		base.Start();
		if (JoyNeeded <= 0)
		{
			UpdateJoyReward();
		}
	}

	private void OnItemsChanged(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		if (_pId != joyItem || _pCount <= 0)
		{
			return;
		}
		int joyCurrent = JoyCurrent;
		if (joyCurrent < JoyNeeded || joyCurrent - _pCount >= JoyNeeded)
		{
			return;
		}
		GUIManager.Instance.CallInQueue(delegate
		{
			if (RewardReady)
			{
				GameCamera.instance.ShowObject(base.ViewObjectTransform);
			}
		});
		this.OnRewardReady.Execute();
	}

	public void UpdateJoyReward()
	{
		JoyNeeded = joyNeeded.EvaluateToInt(new Expression.Arg("L", base.Player.level));
		this.OnRequrementsUpdated.Execute();
	}

	public bool TryTakeReward()
	{
		if (JoyCurrent < JoyNeeded)
		{
			return false;
		}
		QuestInfo questInfo = base.Player.Tasks.AddQuest(JoyGenerator);
		Item[] array = questInfo.rewards.ToItems();
		if (!base.Player.Items.CanAddItems(array))
		{
			Player.Current.Items.ExtendStorage(array);
			return false;
		}
		this.OnBeforeRewardCollected.Execute();
		base.Player.Items.RemoveItem(joyItem, JoyCurrent, base.ViewGameObject, StatisticTag.RECIPE);
		base.Player.Tasks.QuestComplete(questInfo);
		base.Player.Items.AddItems(array, base.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.NoCheck, DisplayType.Drop);
		this.OnRewardCollected.Execute();
		UpdateJoyReward();
		return true;
	}

	public bool UseDecoration(int _itemId)
	{
		ItemCraftData recipe = jobs.Settings.GetRecipe(_itemId);
		if (recipe == null)
		{
			return false;
		}
		if (!base.Player.Items.CanRemoveItem(recipe.Item))
		{
			return false;
		}
		if (!base.Player.Items.CanAddItems(recipe.Components))
		{
			Player.Current.Items.ExtendStorage(recipe.Components);
			return false;
		}
		base.Player.Items.RemoveItem(recipe.Item, base.ViewGameObject, StatisticTag.RECIPE);
		TreeLevel += Mathf.RoundToInt(recipe.Item.Data.ExpOnUse);
		base.Player.Items.AddItems(recipe.Components, base.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.NoCheck, DisplayType.Drop);
		this.OnDecorationUsed.Execute(recipe);
		return true;
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["jn"] = JoyNeeded;
		jsonObject["lv"] = TreeLevel;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		JoyNeeded = _data.Get("jn", 0);
		TreeLevel = _data.Get("lv", 0);
	}
}

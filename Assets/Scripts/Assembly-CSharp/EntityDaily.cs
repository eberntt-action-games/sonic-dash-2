using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.SocialPlatforms;
using UnityEngine;

public class EntityDaily : EntityBase
{
	public enum LogicType
	{
		ResetAfterNDays = 0,
		ResetIfNotDaily = 1
	}

	public int LevelRequired = 1;

	[Id(typeof(QuestDatabase))]
	public int QuestRequired = -1;

	[SerializeField]
	[Tooltip("Если истина - сущность будет принудительно скрыта пока значение не будет изменено вручную")]
	private bool isForcedHidden;

	public LogicType Logic;

	[SerializeField]
	[ExpressionArgument("L", 1.0, "Уровень игрока")]
	private ItemDynamic[] bonusListIntro = new ItemDynamic[0];

	[SerializeField]
	private ItemDynamic[] bonusListDefault = new ItemDynamic[0];

	private bool useIntroList = true;

	private DateTime? firstCollectDate;

	private bool isCollected;

	public bool IsForcedHidden
	{
		get
		{
			return isForcedHidden;
		}
		set
		{
			if (isForcedHidden != value)
			{
				isForcedHidden = value;
				if (isForcedHidden)
				{
					ViewObjectDestroy();
				}
				else
				{
					ViewObjectCreate();
				}
			}
		}
	}

	public bool IsEnabled
	{
		get
		{
			if (isForcedHidden)
			{
				return false;
			}
			if (base.Player.level < LevelRequired)
			{
				return false;
			}
			QuestData questData = QuestDatabase.Instance[QuestRequired];
			return questData == null || base.Player.Quests.IsPlayingOrComplete(questData);
		}
	}

	public Item[] BonusList
	{
		get
		{
			return ItemDynamic.AsItems((!useIntroList) ? bonusListDefault : bonusListIntro, new Expression.Arg("L", base.Player.level), new Expression.Arg("F", SocialManager.friends.Count));
		}
	}

	public int BonusPosition { get; private set; }

	public bool IsCollected
	{
		get
		{
			return isCollected;
		}
		set
		{
			if (IsCollected == value)
			{
				return;
			}
			isCollected = value;
			if (isCollected)
			{
				this.OnBeforeCollected.Execute();
				base.Player.Items.AddItem(BonusList[BonusPosition], base.ViewGameObject, StatisticTag.DAILY_BONUS, ProcessMethod.NoCheck, DisplayType.Drop);
				DateTime? dateTime = firstCollectDate;
				if (!dateTime.HasValue)
				{
					DateTime now = DateTime.Now;
					firstCollectDate = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				}
				this.OnCollected.Execute();
			}
			else
			{
				ShowReady();
			}
		}
	}

	public event Action OnBeforeCollected;

	public event Action OnCollected;

	public event Action OnReady;

	public void DoCollect()
	{
		IsCollected = true;
	}

	protected override void Init()
	{
		base.Init();
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		data.IsClickableSet(this, true, 10);
		data.IsDraggable = false;
		if (useIntroList && bonusListIntro.Length == 0)
		{
			useIntroList = false;
		}
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		base.Destroy(_isClearing, _removeViewObject);
	}

	private void TryCreate(Player _player)
	{
		ViewObjectCreate();
	}

	private void TryCreate(QuestActionsOrder _questActionsOrder)
	{
		if (_questActionsOrder.OwnerQuest.id == QuestRequired)
		{
			ViewObjectCreate();
		}
	}

	protected override GameObject ViewObjectInstantiate(EntityData _entity)
	{
		if (!IsEnabled)
		{
			return null;
		}
		return base.ViewObjectInstantiate(_entity);
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		if (!IsCollected)
		{
			ShowReady();
		}
	}

	private void ShowReady()
	{
		this.OnReady.Execute();
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		if (Player.Current.IsDateChangedNow)
		{
			SkipToNextDay(true);
		}
		jsonObject["cl"] = IsCollected;
		jsonObject["b"] = BonusPosition;
		DateTime? dateTime = firstCollectDate;
		if (dateTime.HasValue)
		{
			jsonObject["dt"] = firstCollectDate.Value.ToBinary();
		}
		if (useIntroList)
		{
			jsonObject["in"] = true;
		}
		if (isForcedHidden)
		{
			jsonObject["h"] = true;
		}
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		isCollected = _data.Get("cl", false);
		if (_data != null && _data.ContainsKey("dt"))
		{
			firstCollectDate = DateTime.FromBinary(_data.Get("dt", 0L));
		}
		else
		{
			firstCollectDate = null;
		}
		useIntroList = (_data == null || _data.ContainsKey("in")) && bonusListIntro.Length > 0;
		BonusPosition = _data.Get("b", 0);
		isForcedHidden = _data.Get("h", false);
		if (Player.Current.IsDateChanged)
		{
			SkipToNextDay(Player.Current.IsDaily);
		}
		QuestData questData = QuestDatabase.Instance[QuestRequired];
		if (questData != null && !base.Player.Quests.IsComplete(questData))
		{
			IsForcedHidden = true;
		}
	}

	public void SkipToNextDay(bool _isDaily)
	{
		bool flag;
		switch (Logic)
		{
		case LogicType.ResetAfterNDays:
		{
			DateTime? dateTime = firstCollectDate;
			flag = (dateTime.HasValue && DateTime.Now > firstCollectDate.Value.AddDays(BonusList.Length)) || BonusPosition >= BonusList.Length || (isCollected && ++BonusPosition >= BonusList.Length);
			break;
		}
		case LogicType.ResetIfNotDaily:
			flag = !_isDaily;
			if (!flag && isCollected)
			{
				BonusPosition = Math.Min(BonusList.Length - 1, BonusPosition + 1);
				if (useIntroList && BonusPosition >= BonusList.Length - 1)
				{
					flag = true;
				}
			}
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			BonusPosition = 0;
			firstCollectDate = null;
			useIntroList = false;
		}
		IsCollected = false;
	}
}

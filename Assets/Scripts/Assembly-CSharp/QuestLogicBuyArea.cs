using Foranj.SDK;
using Foranj.SDK.Items;
using UnityEngine;

public class QuestLogicBuyArea : QuestLogic
{
	public enum SelectionKind
	{
		[Tooltip("Выбор зоны покупки вручную")]
		Manual = 0,
		[Tooltip("Выбирает самую дешевую ещё не купленную зону")]
		Auto = 1
	}

	public new const string Name = "Quests/BuyArea";

	public new const string Description = "Купить определённую территорию";

	public SelectionKind Kind;

	public int AreaIndex = -1;

	public ItemFloat[] RewardPerCoin = new ItemFloat[0];

	private Area Target
	{
		get
		{
			return AreaManager.instance[AreaIndex];
		}
		set
		{
			AreaIndex = ((!(value != null)) ? (-1) : value.Index);
		}
	}

	public override Item[] GetBonusReward()
	{
		if (RewardPerCoin.Length == 0 || Target == null)
		{
			return null;
		}
		return RewardPerCoin.Convert(Target.BasicPrice);
	}

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		SelectArea();
		Area.OnGlobalUnlocked += CheckUnlocked;
	}

	public override void InitObjectives(bool _forced = false)
	{
		if (!(Target != null) || _forced)
		{
			SelectArea();
		}
	}

	private void SelectArea()
	{
		if (Kind != SelectionKind.Auto || base.IsLoaded)
		{
			return;
		}
		Area target = null;
		int num = int.MaxValue;
		foreach (Area area in AreaManager.instance.Areas)
		{
			if (!area.Unlocked && area.Level < Player.Current.level && area.BasicPrice < num)
			{
				num = area.BasicPrice;
				target = area;
			}
		}
		Target = target;
	}

	public override bool ShouldAbandon()
	{
		return Target == null;
	}

	protected override void OnStart()
	{
		if (CheckComplete())
		{
			Complete();
		}
	}

	protected override void OnEnd()
	{
		Area.OnGlobalUnlocked -= CheckUnlocked;
	}

	private void CheckUnlocked(Area _area, bool _b)
	{
		if (_area.Index == AreaIndex && _b)
		{
			onProgressUpdate.Execute();
			Complete();
		}
	}

	private bool CheckComplete()
	{
		if (!Player.Active.IsCurrent())
		{
			return false;
		}
		return AreaManager.GetUnlocked(AreaIndex);
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestBuyArea") + ": " + ((!(Target != null)) ? "???" : Target.name.CapitalLocalize()), Language.Get("QuestBuyArea_hint"), Icons.area.GetSprite(), CheckComplete());
	}

	public override void Show()
	{
		if (Target != null)
		{
			ShowObject(Target.gameObject);
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		if (Kind == SelectionKind.Manual)
		{
			return jsonObject;
		}
		jsonObject["i"] = AreaIndex;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		if (Kind == SelectionKind.Auto)
		{
			AreaIndex = _data.Get("i", -1);
		}
	}
}

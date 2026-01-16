using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

public class QuestLogicCollectMoney : QuestLogic<ObjectiveMoney>
{
	public new const string Name = "Quests/CollectByRecipe";

	public new const string Description = "Игрок должен иметь на счету определенное количество предметов чтобы завершить данный квест.";

	public ItemData ItemType;

	[SerializeField]
	protected ItemFloat[] RewardPerClick = new ItemFloat[0];

	protected override void OnGenerate()
	{
		base.Obj.Generate(ItemType);
	}

	public override bool ShouldAbandon()
	{
		return base.Obj.ClickCount <= 0;
	}

	protected override void OnStart()
	{
		if (!CheckComplete())
		{
			Player.Current.Items.ItemsUpdatedEvent += CheckChanged;
		}
	}

	protected override void OnEnd()
	{
		Player.Current.Items.ItemsUpdatedEvent -= CheckChanged;
	}

	private void CheckChanged(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		if (_pId == ItemType.id && _pCount >= 0)
		{
			base.Obj.Progress += _pCount;
			onProgressUpdate.Execute();
			CheckComplete();
		}
	}

	private bool CheckComplete()
	{
		if (base.Obj.Progress >= base.Obj.Required)
		{
			Complete();
			return true;
		}
		return false;
	}

	public override int GetCost()
	{
		return (base.Obj != null && Application.isPlaying) ? base.Obj.ClickCount : (-100);
	}

	public override Item[] GetBonusReward()
	{
		if (base.Obj == null)
		{
			return null;
		}
		Item[] array = new Item[RewardPerClick.Length];
		for (int num = RewardPerClick.Length - 1; num >= 0; num--)
		{
			array[num] = (RewardPerClick[num] * base.Obj.ClickCount).Round();
		}
		return array;
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestMoneyCollect", ItemType.name.CapitalLocalize(), base.Obj.Required.ToString()), Language.Get(ItemType.name + "_info"), ItemType.icon, (base.Obj != null) ? base.Obj.Progress : 0, (base.Obj == null) ? 500 : base.Obj.Required);
	}

	public override void Show()
	{
		if (base.OwnerActions == null)
		{
			return;
		}
		List<EntityBase> entities = Player.Current.Entities.GetEntities(typeof(EntityProducer));
		List<EntityBase> list = new List<EntityBase>(entities.Count);
		for (int num = entities.Count - 1; num >= 0; num--)
		{
			EntityProducer entityProducer = (EntityProducer)entities[num];
			if (entityProducer == null || !entityProducer.jobs.Settings.GotRecipe(ItemType))
			{
				entities.RemoveAt(num);
			}
			else if (entityProducer.jobs.GotDrop())
			{
				list.Add(entityProducer);
			}
		}
		if (list.Count == 0)
		{
			if (entities.Count > 0)
			{
				ShowObject(entities);
				SoaringText.instance.Init(Language.Get("QuestMoneyNoTargets"));
			}
			else
			{
				ShopWindow.Show(EntityCategory.House);
			}
		}
		else
		{
			ShowObject(list);
		}
	}
}

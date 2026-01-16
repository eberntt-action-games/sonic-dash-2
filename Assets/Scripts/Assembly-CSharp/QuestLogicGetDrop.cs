using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

public class QuestLogicGetDrop : QuestLogic<QuestLogicGetDrop_Objective>
{
	[Serializable]
	public struct ItemLevelInfo
	{
		[Tooltip("Небходимый тип предмета")]
		public ItemData Item;

		[Tooltip("Минимальный уровень, после которого начинают появляться квесты на данный тип предмета")]
		public int MinLevel;

		public bool CheckCondition()
		{
			return Player.Current.level >= MinLevel;
		}
	}

	public new const string Name = "Quests/GetDrop";

	public new const string Description = "Получить предмет определенного типа. Количество генерируется относительно шанса случайного дропа с непремиум зданий.";

	[Tooltip("Список возможных предметов для выдачи задания")]
	public ItemLevelInfo[] PossibleItems;

	public ItemFloat[] RewardPerItem;

	public override Item[] GetBonusReward()
	{
		return RewardPerItem.Convert((int)base.Obj.Target.Count);
	}

	protected override void OnGenerate()
	{
		List<ItemData> list = new List<ItemData>(PossibleItems.Length);
		ItemLevelInfo[] possibleItems = PossibleItems;
		for (int i = 0; i < possibleItems.Length; i++)
		{
			ItemLevelInfo itemLevelInfo = possibleItems[i];
			if (itemLevelInfo.CheckCondition())
			{
				list.Add(itemLevelInfo.Item);
			}
		}
		base.Obj.Generate(list.GetRandom());
	}

	public override bool ShouldAbandon()
	{
		return base.Obj.Target.Data == null || (int)base.Obj.Target.Count <= 0;
	}

	protected override void OnStart()
	{
		if (CheckCondition())
		{
			Complete();
		}
		else
		{
			Player.Current.Items.ItemsUpdatedEvent += CheckItem;
		}
	}

	private bool CheckCondition()
	{
		return Player.Current.Items.ItemCount(base.Obj.Target.id) >= (int)base.Obj.Target.Count;
	}

	protected override void OnOwnerEnd()
	{
		Player.Current.Items.ItemsUpdatedEvent -= CheckItem;
		Player.Current.Items.RemoveItem(base.Obj.Target, null, StatisticTag.QUEST);
	}

	private void CheckItem(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		if (_pId == base.Obj.Target.id)
		{
			onProgressUpdate.Execute();
			if (CheckCondition())
			{
				Complete();
			}
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestGetDrop") + ": " + base.Obj.Target.name.CapitalLocalize(), Language.Get("QuestGetDrop_hint"), Player.Current.Items.ItemCount(base.Obj.Target.id), base.Obj.Target.Count);
	}

	public override void Show()
	{
		ToolsDropper.ItemKeys dropperInfo = ToolsDropper.GetDropperInfo(base.Obj.Target.id);
		if (dropperInfo.Entities.Length == 0)
		{
			Debug.LogWarning("Not dropper entities found!");
			return;
		}
		ToolsDropper.KeyInfo[] info = dropperInfo.Info;
		foreach (ToolsDropper.KeyInfo keyInfo in info)
		{
			List<EntityBase> entities = Player.Current.Entities.GetEntities(keyInfo.Entity);
			if (entities.Count > 0)
			{
				SoaringText.instance.Init(Language.Get("QuestGetDrop_show"));
				ShowObject(entities);
				return;
			}
		}
		Language.Get("QuestGetDrop_buy", dropperInfo.Entities.First().name);
		ShopWindow.instance.Open();
		ShopWindow.instance.changeCategory(dropperInfo.Entities.First());
	}
}

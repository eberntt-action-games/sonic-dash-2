using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;

public class QuestLogicCollect : QuestLogic
{
	public enum Kind
	{
		Collect = 0,
		Store = 1,
		Bring = 2,
		Spend = 3
	}

	public new const string Name = "Quests/Collect";

	public new const string Description = "Собрать указанное количество предметов. Разные варианты логики.";

	[Tooltip("Collect - Суммарно получить указанное количество предметов. Не обязательно иметь их на складе.\nStore - Иметь на складе указанное количество предметов.\nBring - Набрать указанное количество предметов и отдать их квестодателю.Spend - Потратить указанное количество предметов")]
	public Kind QuestKind;

	[Tooltip("Требуемые предметы")]
	public Item Item;

	private int progress;

	private EntityData[] producer;

	protected override string Autoname()
	{
		return "Collect: " + ((!(Item != null) || !(Item.Data != null)) ? "null" : Item.Data.name);
	}

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		producer = ((QuestKind == Kind.Spend) ? EntityDatabase.instance.GetUsers(Item.id).ToArray() : new EntityData[1] { EntityDatabase.instance.GetProducer(Item.id) });
		if (QuestKind == Kind.Bring)
		{
			CBQuestManager.OnQuestClaimed += OnClaim;
		}
		Player.Current.Items.ItemsUpdatedEvent += ItemCheck;
	}

	protected override void OnStart()
	{
		if (IsCompleted())
		{
			Complete();
		}
	}

	protected override void OnQuestEnd()
	{
		CBQuestManager.OnQuestClaimed -= OnClaim;
		Player.Current.Items.ItemsUpdatedEvent -= ItemCheck;
	}

	private void OnClaim(QuestData _questData, List<Item> _items)
	{
		QuestActions questActions = base.Root as QuestActions;
		if (questActions != null && _questData == questActions.OwnerQuest)
		{
			Player.Current.Items.RemoveItem(Item.id, Item.Count, null, StatisticTag.QUEST);
			CBQuestManager.OnQuestClaimed -= OnClaim;
		}
	}

	private bool IsCompleted()
	{
		return GetProgress() >= (int)Item.Count;
	}

	private void ItemCheck(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		if (_pId == Item.id && _pCount != 0)
		{
			if (QuestKind == Kind.Spend)
			{
				_pCount = -_pCount;
			}
			if (_pCount > 0)
			{
				progress += _pCount;
			}
			onProgressUpdate.Execute();
			if (IsCompleted())
			{
				Complete();
			}
		}
	}

	private int GetProgress()
	{
		Kind questKind = QuestKind;
		if (questKind == Kind.Collect || questKind == Kind.Spend)
		{
			return progress;
		}
		return Player.Current.Items.ItemCount(Item.id);
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("Quest" + QuestKind) + ": " + Item.name.CapitalLocalize(), GetItemHint(Item.Data), Item.Data.icon, GetProgress(), Item.Count);
	}

	public override void Show()
	{
		if (QuestKind != Kind.Spend)
		{
			Item.Data.ShowProducerDefault();
			return;
		}
		ScriptInfo scriptInfo = ScriptInfo.Get(typeof(TaskManagerBasic), false);
		foreach (Type subtype in scriptInfo.Subtypes)
		{
			TaskManagerBasic taskManagerBasic = Player.Current.GetComponent(subtype) as TaskManagerBasic;
			if (taskManagerBasic == null)
			{
				continue;
			}
			QuestInfo questInfo = taskManagerBasic.FindQuest(Item.Data);
			if (questInfo != null)
			{
				EntityBase target = taskManagerBasic.GetTarget(questInfo);
				if (target != null)
				{
					ShowObject(target);
					return;
				}
			}
		}
		EntityBase target2 = Player.Current.Tasks.GetTarget();
		if (target2 != null)
		{
			ShowObject(target2);
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		Kind questKind = QuestKind;
		if (questKind == Kind.Collect || questKind == Kind.Spend)
		{
			jsonObject["p"] = progress;
		}
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		progress = _data.Get("p", 0);
	}
}

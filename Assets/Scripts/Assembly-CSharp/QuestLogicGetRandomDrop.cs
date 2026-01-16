using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

public class QuestLogicGetRandomDrop : QuestLogic
{
	public new const string Name = "Quests/GetRandomDrop";

	public new const string Description = "Требуется собрать определенное количество предметов, которые становятся случайным дропом со зданий пока квест активен.";

	public Item ItemToGet;

	[Range(0f, 1f)]
	public float DropChance = 0.01f;

	protected override void OnStart()
	{
		if (GetProgress() >= (int)ItemToGet.Count)
		{
			Complete();
		}
	}

	protected override void OnQuestBegin()
	{
		EntityProducer.OnCollect += OnCollect;
	}

	protected override void OnQuestEnd()
	{
		EntityProducer.OnCollect -= OnCollect;
	}

	private void OnCollect(EntityProducer _entityProducer)
	{
		int progress = GetProgress();
		if (progress < (int)ItemToGet.Count && !(Random.value > DropChance))
		{
			Player.Current.Items.AddItem(ItemToGet.id, 1, null, StatisticTag.QUEST_RANDOM_DROP, ProcessMethod.NoCheck);
			if (++progress >= (int)ItemToGet.Count)
			{
				Complete();
			}
		}
	}

	private int GetProgress()
	{
		return Player.Current.Items.ItemCount(ItemToGet.id);
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestGetRandomDrop") + ": " + ItemToGet.Data.name.Localize(), Language.Get("QuestGetRandomDrop_hint"), ItemToGet.Data.icon, GetProgress(), ItemToGet.Count);
	}

	public override void Show()
	{
		List<EntityProducer> entities = Player.Current.Entities.GetEntities<EntityProducer>();
		if (entities.Count != 0)
		{
			List<EntityProducer> list = entities.FindAll((EntityProducer t) => t.IsReady());
			GameCamera.instance.ShowObject(GameCamera.instance.FindNearest((list.Count <= 0) ? entities : list).ViewObjectTransform);
		}
	}
}

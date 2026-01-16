using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Quests;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionGiveQuest : TutorialAction
{
	public new const string Name = "Misc/GiveQuests";

	[TypeSerialisedFilter(typeof(TaskManagerBasic), false)]
	public TypeSerialized QuestType;

	[Tooltip("Требуемкое количество квестов данного типа")]
	public int RequiredQuests = 1;

	protected override void Begin()
	{
		TaskManagerBasic taskManagerBasic = (TaskManagerBasic)Player.Current.GetComponent(QuestType);
		if (taskManagerBasic == null)
		{
			Complete();
			return;
		}
		List<Item> list = new List<Item>(Player.Current.Items.GetItemTypesByCategory(ItemCategory.Resource));
		List<QuestInfo> list2 = new List<QuestInfo>(RequiredQuests);
		int i = 0;
		foreach (QuestInfo activeQuest in taskManagerBasic.ActiveQuests)
		{
			if (activeQuest.complex == QuestComplexity.Premade)
			{
				i++;
			}
		}
		for (; i < RequiredQuests; i++)
		{
			Item random = list.GetRandom();
			if (random == null)
			{
				break;
			}
			if ((int)(--random.Count) <= 0)
			{
				list.Remove(random);
			}
			QuestInfo questInfo = new QuestInfo();
			questInfo.type = taskManagerBasic.GetQuestType();
			questInfo.tasks = new List<QuestTask>
			{
				new QuestTask
				{
					itemCount = 1,
					itemID = random.id,
					progress = 0,
					type = QuestTaskType.Items_Get
				}
			};
			QuestInfo item = questInfo;
			list2.Add(item);
		}
		if (list2.Count > 0 && QuestType == typeof(Tasks))
		{
			List<EntityCitizen> entities = Player.Current.Entities.GetEntities<EntityCitizen>();
			for (int num = entities.Count - 1; num >= 0; num--)
			{
				if (entities[num].Quest != null && entities[num].Quest.complex == QuestComplexity.Premade)
				{
					entities.RemoveAt(num);
				}
			}
			entities.Sort(delegate(EntityCitizen _l, EntityCitizen _r)
			{
				if (_l.Quest == null && _r.Quest == null)
				{
					return 0;
				}
				if (_l.Quest != null && _r.Quest != null)
				{
					return 0;
				}
				if (_l.Quest != null)
				{
					return -1;
				}
				return (_r.Quest != null) ? 1 : 0;
			});
			foreach (EntityCitizen item2 in entities)
			{
				QuestInfo questInfo2 = list2.First();
				if (questInfo2 == null)
				{
					break;
				}
				list2.RemoveAt(0);
				taskManagerBasic.AddQuest(questInfo2);
				item2.GiveQuest(questInfo2);
			}
		}
		Complete();
	}
}

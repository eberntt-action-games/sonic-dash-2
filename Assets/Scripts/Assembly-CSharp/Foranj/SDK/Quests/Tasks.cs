using System.Collections.Generic;
using Foranj.SDK.Entities;
using UnityEngine;

namespace Foranj.SDK.Quests
{
	public sealed class Tasks : TaskManagerBasic
	{
		public new const string NameShort = "cq";

		public new const string NameFull = "Tasks";

		[Tooltip("Время ожидания между генерацией квестов для мобов")]
		[ExpressionArgument("L", 1.0, "Уровень игрока.")]
		public Expression QuestWaitTime = new Expression("60 + L * 5");

		public override string GetNameShort()
		{
			return "cq";
		}

		public override string GetNameFull()
		{
			return "Tasks";
		}

		public override QuestType GetQuestType()
		{
			return QuestType.Citizen;
		}

		public override EntityBase GetTarget(QuestInfo _quest = null)
		{
			List<EntityCitizen> entities = Player.Current.Entities.GetEntities<EntityCitizen>();
			if (_quest != null)
			{
				foreach (EntityCitizen item in entities)
				{
					if (item.Quest == _quest)
					{
						return item;
					}
				}
			}
			entities.RemoveAll((EntityCitizen t) => !t.IsWaitingForQuest);
			if (entities.Count > 0)
			{
				return entities.GetRandom();
			}
			return Player.Current.Entities.GetEntities<EntityCitizen>().GetRandom();
		}
	}
}

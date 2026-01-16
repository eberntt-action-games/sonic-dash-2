using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Plugins;
using UnityEngine;

namespace Foranj.SDK.Quests
{
	[Serializable]
	public class Achievement
	{
		public string name;

		public Sprite icon;

		public AchievementType actionType;

		public QuestType questTypeNeeded;

		[SerializeField]
		[Id(typeof(EntityDatabase))]
		public List<int> entitiesIds;

		[SerializeField]
		[Id(typeof(ItemDatabase))]
		public List<int> itemIds;

		[SerializeField]
		public EntityCategory[] Category;

		public List<AchievementLevel> levels = new List<AchievementLevel>();

		public int progress;

		public int level;

		public int maxProgress
		{
			get
			{
				return (!levels.IsInRange(level)) ? (-1) : levels[level].goal;
			}
		}

		public bool done
		{
			get
			{
				return progress >= maxProgress;
			}
		}

		public string id
		{
			get
			{
				return (level < 0 || levels.Count <= level) ? string.Empty : levels[level].id;
			}
		}

		public bool RewardDone { get; set; }

		public event Action<Achievement> OnGotReward;

		public static int compare(Achievement x, Achievement y)
		{
			float num = (float)x.progress / (float)x.maxProgress;
			if (x.done)
			{
				num += 1f;
			}
			if (x.RewardDone)
			{
				num -= 5f;
			}
			float num2 = (float)y.progress / (float)y.maxProgress;
			if (y.done)
			{
				num2 += 1f;
			}
			if (y.RewardDone)
			{
				num2 -= 5f;
			}
			if (num > num2)
			{
				return -1;
			}
			if (num < num2)
			{
				return 1;
			}
			return 0;
		}

		public bool SubmitProgress(int progressAmount = 1)
		{
			progress += progressAmount;
			if (maxProgress > 0 && progress >= maxProgress)
			{
				return true;
			}
			return false;
		}

		public void GetReward()
		{
			if (!RewardDone && Player.Current.Items.AddItems(levels[level].reward.ToList(), (!(AchievementManager.Instance.AchievementBuilding != null)) ? null : AchievementManager.Instance.AchievementBuilding.gameObject, StatisticTag.ACHIEVE))
			{
				if (level < levels.Count - 1)
				{
					level++;
				}
				else
				{
					RewardDone = true;
				}
				this.OnGotReward.Execute(this);
				AchievementManager.Instance.Notification();
			}
		}
	}
}

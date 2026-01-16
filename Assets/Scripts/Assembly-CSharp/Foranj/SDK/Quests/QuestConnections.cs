using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

namespace Foranj.SDK.Quests
{
	public static class QuestConnections
	{
		public static Type GetQuestObjectCategory(QuestRewardType type)
		{
			if (type == QuestRewardType.Items)
			{
				return typeof(ItemCategory);
			}
			return null;
		}

		public static Type GetQuestObjectCategory(QuestTaskType type)
		{
			if (type == QuestTaskType.Items_Get || type == QuestTaskType.Items_Sell || type == QuestTaskType.Items_Use)
			{
				return typeof(ItemCategory);
			}
			return null;
		}

		public static Database GetQuestObjectDB(QuestRewardType type)
		{
			if (type == QuestRewardType.Items)
			{
				return ItemDatabase.instance;
			}
			return null;
		}

		public static Database GetQuestObjectDB(QuestTaskType type)
		{
			if (type == QuestTaskType.Items_Get || type == QuestTaskType.Items_Sell || type == QuestTaskType.Items_Use)
			{
				return ItemDatabase.instance;
			}
			return null;
		}

		public static List<int> GetAvaliableTasks(QuestTaskType task, List<int> categoryList)
		{
			List<int> result = new List<int>();
			if (task == QuestTaskType.Items_Sell)
			{
				List<ItemCategory> list = new List<ItemCategory>();
				foreach (int category in categoryList)
				{
					list.Add((ItemCategory)category);
				}
			}
			return result;
		}

		public static bool CheckQuestGiverUnlock(QuestType type, byte id)
		{
			return true;
		}

		public static bool NeedSaveProgress(QuestTaskType type)
		{
			return type != QuestTaskType.Items_Sell && type != QuestTaskType.Items_Get && type != QuestTaskType.Entity_Get;
		}

		public static int GetTaskProgress(QuestTask task)
		{
			if (task.type == QuestTaskType.Items_Sell || task.type == QuestTaskType.Items_Get)
			{
				return Player.Current.Items.ItemCount(task.itemID);
			}
			return 0;
		}

		public static Sprite GetQuestIcon(QuestType type, byte giver)
		{
			return null;
		}

		public static void SetPending(QuestInfo quest)
		{
		}

		public static void SetActive(QuestInfo quest)
		{
		}

		public static void SetActiveOnLoad(QuestInfo quest)
		{
		}

		public static bool SetDone(QuestInfo quest)
		{
			return true;
		}
	}
}

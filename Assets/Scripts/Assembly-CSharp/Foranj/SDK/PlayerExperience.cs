using System.Collections.Generic;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

namespace Foranj.SDK
{
	public class PlayerExperience : MonoBehaviour
	{
		public SingleLevedData[] levels;

		public static PlayerLevelHandler LevelUpEvent;

		public static PlayerExperience instance
		{
			get
			{
				return DataManager.levelData;
			}
		}

		public static int maxExp
		{
			get
			{
				return (Player.Current.level < instance.levels.Length) ? instance.levels[Player.Current.level - 1].experience : (-1);
			}
		}

		public static void check()
		{
			int num = maxExp;
			int expId = ItemDatabase.instance.expId;
			while (num > 0 && Player.Current.Items.ItemCount(expId) >= num)
			{
				UIMainInterface.MainInterface.LvlUpWindowCompleted = false;
				Player.Current.Items.RemoveItem(expId, num, null, StatisticTag.LEVELUP);
				Player.Current.level++;
				num = maxExp;
			}
		}

		public static void TakeReward()
		{
			Player.Current.Items.AddItems(instance.levels[Player.Current.level - 1].reward, null, StatisticTag.LEVELUP, ProcessMethod.NoCheck);
		}

		public static List<Item> BasicReward(int level)
		{
			List<Item> list = new List<Item>();
			list.Add(new Item(ItemDatabase.instance.basicCurrencyId, 0));
			list.Add(new Item(ItemDatabase.instance.bankCurrencyId, 0));
			if (level < 1 || level > instance.levels.Length)
			{
				return list;
			}
			foreach (Item it in list)
			{
				Item item = instance.levels[level - 1].reward.Find((Item r) => r.id == it.id);
				if (item != null)
				{
					it.Count = item.Count;
				}
			}
			return list;
		}
	}
}

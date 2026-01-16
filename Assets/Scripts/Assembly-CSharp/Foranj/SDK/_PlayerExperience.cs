using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

namespace Foranj.SDK
{
	public static class _PlayerExperience
	{
		public static int ExpNeedToLevel(this Player _player)
		{
			if (!PlayerExperience.instance.levels.IsInRange(_player.level - 1))
			{
				return 0;
			}
			return PlayerExperience.instance.levels[_player.level - 1].experience - (int)_player.Items.Experience.Count;
		}

		public static int ExpNeedToLevel(this Player _player, int _level)
		{
			if (_player.level >= _level)
			{
				return 0;
			}
			int num = 0;
			for (int i = _player.level - 1; i < _level - 1; i++)
			{
				if (PlayerExperience.instance.levels.IsInRange(i))
				{
					num += PlayerExperience.instance.levels[i].experience;
				}
			}
			return Mathf.Max(num - (int)_player.Items.Experience.Count, 0);
		}

		public static void LevelUp(this Player _player)
		{
			_player.Items.AddItem(_player.Items.Experience.id, _player.ExpNeedToLevel(), null, StatisticTag.LEVELUP, ProcessMethod.NoCheck);
		}

		public static int LevelQuater(this Player _player)
		{
			int num = PlayerExperience.instance.levels[_player.level - 1].experience >> 2;
			num = (int)_player.Items.Experience.Count / num;
			if (num <= 0)
			{
				return 0;
			}
			if (num >= 3)
			{
				return 3;
			}
			return num;
		}
	}
}

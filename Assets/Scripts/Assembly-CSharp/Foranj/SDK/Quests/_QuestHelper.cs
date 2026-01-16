using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

namespace Foranj.SDK.Quests
{
	public static class _QuestHelper
	{
		public static Item[] ToItems(this IList<QuestTask> _tasks)
		{
			Item[] array = new Item[_tasks.Count];
			for (int num = _tasks.Count - 1; num >= 0; num--)
			{
				array[num] = _tasks[num].Item;
			}
			return array;
		}

		public static Item[] ToItems(this IList<QuestReward> _tasks)
		{
			Item[] array = new Item[_tasks.Count];
			for (int num = _tasks.Count - 1; num >= 0; num--)
			{
				array[num] = _tasks[num].Item;
			}
			return array;
		}

		public static void TryExchangeItems(this QuestInfo _quest, Action _onSuccess = null, Player _player = null, GameObject _target = null, ProcessMethod _method = ProcessMethod.Reject)
		{
			if (_player == null)
			{
				_player = Player.Current;
			}
			Item[] array = _quest.tasks.ToItems();
			Item[] rews = _quest.rewards.ToItems();
			if (_player.Items.CanRemoveItems(array) && !_player.Items.CanAddItems(rews, _method))
			{
				Player.Current.Items.ExtendStorage(rews);
				return;
			}
			Payment.Pay(array, StatisticTag.QUEST, delegate
			{
				_player.Items.AddItems(rews, _target, StatisticTag.QUEST, ProcessMethod.NoCheck);
				_onSuccess.Execute();
			}, null, _target);
		}
	}
}

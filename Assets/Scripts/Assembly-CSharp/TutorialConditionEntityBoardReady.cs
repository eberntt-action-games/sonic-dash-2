using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialConditionEntityBoardReady : TutorialCondition
{
	public new const string Name = "Behaviour/EntityBoard_Ready";

	public bool ContinueIfAlreadyDone = true;

	[Tooltip("Добавляет игроку предметы для выполнения квеста если нету ни одного квеста, который он бы мог выполнить")]
	public bool AddLackingItems;

	private EntityBoard mng;

	private bool addLacking;

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			mng = target as EntityBoard;
			if (mng != null)
			{
				break;
			}
		}
		if (mng == null)
		{
			Debug.LogError("No EntityBoard selected");
			Complete();
			return;
		}
		Player.Current.Items.ItemsUpdatedEvent += Check;
		mng.OnGenerateTasks += Check;
		if (!mng.IsAvailable)
		{
			mng.OnAvailable += Check;
			return;
		}
		addLacking = AddLackingItems;
		if (ContinueIfAlreadyDone)
		{
			Check(0, 0, StatisticTag.NONE);
		}
	}

	private void Check(EntityBoard _entityBoard)
	{
		Check(0, 0, StatisticTag.NONE);
	}

	private void Check()
	{
		Check(0, 0, StatisticTag.NONE);
	}

	private void Check(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		if (!mng.IsAvailable)
		{
			return;
		}
		QuestInfo[] tasks = mng.Tasks;
		foreach (QuestInfo questInfo in tasks)
		{
			if (questInfo.ready)
			{
				Complete();
				return;
			}
		}
		if (!addLacking)
		{
			return;
		}
		if (mng.Tasks.Length == 0)
		{
			Debug.LogError("No active quests for " + mng.name);
			return;
		}
		QuestInfo questInfo2 = mng.Tasks[0];
		Item[] array = new Item[questInfo2.tasks.Count];
		for (int num = array.Length - 1; num >= 0; num--)
		{
			array[num] = (Item)questInfo2.tasks[num];
		}
		Player.Current.Items.AddItems(Player.Current.Items.NotEnought(array), null, StatisticTag.TUTORIAL, ProcessMethod.NoCheck);
		addLacking = false;
		Check(0, 0, StatisticTag.NONE);
	}

	protected override void End()
	{
		Player.Current.Items.ItemsUpdatedEvent -= Check;
		mng.OnGenerateTasks -= Check;
		mng.OnAvailable -= Check;
	}
}

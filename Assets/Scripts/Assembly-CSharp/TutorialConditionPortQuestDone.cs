using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialConditionPortQuestDone : TutorialCondition
{
	public new const string Name = "Conditions/QuestDoneManager";

	public bool ContinueIfAlreadyDone = true;

	[TypeSerialisedFilter(typeof(TaskManagerBasic), false)]
	public TypeSerialized ManagerType;

	[Tooltip("Добавляет игроку предметы для выполнения квеста если нету ни одного квеста, который он бы мог выполнить")]
	public bool AddLackingItems;

	private TaskManagerBasic mng;

	private bool addLacking;

	protected override void Begin()
	{
		mng = (TaskManagerBasic)Player.Current.GetComponent(ManagerType);
		Player.Current.Items.ItemsUpdatedEvent += Check;
		mng.OnQuestNew += Check;
		if (!mng.IsReady)
		{
			mng.OnReady += Check;
			return;
		}
		addLacking = AddLackingItems;
		if (ContinueIfAlreadyDone)
		{
			Check(0, 0, StatisticTag.NONE);
		}
	}

	private void Check(QuestInfo q)
	{
		Check(0, 0, StatisticTag.NONE);
	}

	private void Check()
	{
		Check(0, 0, StatisticTag.NONE);
	}

	private void Check(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		if (!mng.IsReady)
		{
			return;
		}
		foreach (QuestInfo activeQuest in mng.ActiveQuests)
		{
			if (!activeQuest.ready)
			{
				continue;
			}
			Complete();
			return;
		}
		if (!addLacking)
		{
			return;
		}
		if (mng.ActiveQuests.Count == 0)
		{
			Debug.LogError("No active quests for " + mng.name);
			return;
		}
		QuestInfo questInfo = mng.ActiveQuests[0];
		Item[] array = new Item[questInfo.tasks.Count];
		for (int num = array.Length - 1; num >= 0; num--)
		{
			array[num] = (Item)questInfo.tasks[num];
		}
		Player.Current.Items.AddItems(Player.Current.Items.NotEnought(array), null, StatisticTag.TUTORIAL, ProcessMethod.NoCheck);
		addLacking = false;
		Check(0, 0, StatisticTag.NONE);
	}

	protected override void End()
	{
		Player.Current.Items.ItemsUpdatedEvent -= Check;
		mng.OnQuestNew -= Check;
		mng.OnReady -= Check;
	}
}

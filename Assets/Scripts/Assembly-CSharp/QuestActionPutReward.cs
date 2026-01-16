using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class QuestActionPutReward : TutorialAction
{
	public new const string Name = "Quests/PUT_REWARD";

	public new const string Description = "Выкладывает награду за квест в меню где игрок вручную должен её забрать. После действия игрока квест продолжается с этого момента.";

	[Tooltip("Если FALSE, то окно квеста автоматически откроется при выполенни всех условий и заставит игрока забрать награду.")]
	public QuestActions.AutoCollectMode CollectMode;

	private QuestActions quest;

	private bool gotExp;

	protected override void Begin()
	{
		quest = base.Root as QuestActions;
		if (quest == null || quest.Orders == null)
		{
			Debug.LogWarning("Can be used in quests only!");
			Complete();
			return;
		}
		gotExp = quest.GetReward().Find((Item t) => t.id == ItemDatabase.instance.expId) != null;
		Player.Current.Quests.PutReward(quest.Orders);
		CBQuestManager.OnQuestClaimed += Waiting;
		if (gotExp)
		{
			UIItemCountSlider.OnAnimationEnd += CheckAnim;
		}
		if (CollectMode != QuestActions.AutoCollectMode.Manual && !TryComplete())
		{
			CBQuestManager.OnQuestUpdateProgress += CheckProgress;
		}
	}

	private void CheckProgress(QuestActions _questActions, QuestLogic _questLogic)
	{
		if (_questActions == quest)
		{
			TryComplete();
		}
	}

	private bool TryComplete()
	{
		foreach (QuestActions.Objective objective in quest.GetObjectives())
		{
			if (!objective.IsComplete)
			{
				return false;
			}
		}
		if (!Player.Current.Items.CanAddItems(quest.GetReward()))
		{
			return false;
		}
		if (CollectMode == QuestActions.AutoCollectMode.AutoOpen)
		{
			GUIManager.Instance.GetWindow<QuestsInterface>().OnThisClosed += OnQuestClosed;
			QuestsInterface.Show(quest.Orders);
		}
		else
		{
			OnQuestClosed();
		}
		return true;
	}

	private void OnQuestClosed()
	{
		GUIManager.Instance.GetWindow<QuestsInterface>().OnThisClosed -= OnQuestClosed;
		if (quest.Orders.IsComplete || !Player.Current.Quests.GetReward(quest.Orders))
		{
			StartCoroutine(CompleteTimout());
		}
	}

	protected override void End()
	{
		StopAllCoroutines();
		GUIManager.OnWindowClosed -= GuiManagerOnOnWindowClosed;
		UIItemCountSlider.OnAnimationEnd -= CheckAnim;
		CBQuestManager.OnQuestClaimed -= Waiting;
		CBQuestManager.OnQuestUpdateProgress -= CheckProgress;
	}

	private void Waiting(QuestData _quest, List<Item> _items)
	{
		if (quest.OwnerQuest == _quest)
		{
			StartCoroutine(CompleteTimout());
		}
	}

	private IEnumerator CompleteTimout()
	{
		if (gotExp)
		{
			yield return new WaitForSeconds(5f);
			gotExp = false;
			if (!base.IsComplete)
			{
				Complete();
			}
		}
		else
		{
			yield return new WaitForSeconds(0.1f);
			if (!GUIManager.Instance.AnyWindowsOpened())
			{
				Complete();
			}
			else
			{
				GUIManager.OnWindowClosed += GuiManagerOnOnWindowClosed;
			}
		}
	}

	private void CheckAnim(Item _item)
	{
		if ((!gotExp || _item.id == ItemDatabase.instance.expId) && !Player.Current.Quests.GetRewardsPending().Contains(quest.Orders))
		{
			UIItemCountSlider.OnAnimationEnd -= CheckAnim;
			gotExp = false;
			StopAllCoroutines();
			StartCoroutine(CompleteTimout());
		}
	}

	private void GuiManagerOnOnWindowClosed(WindowBase _windowBase)
	{
		GUIManager.OnWindowClosed -= GuiManagerOnOnWindowClosed;
		StartCoroutine(CompleteTimout());
	}
}

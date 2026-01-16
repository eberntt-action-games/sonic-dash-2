using System;
using System.Collections;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;

public class EntityCutsceneMermaid : EntityStatic
{
	public TaskData Generator;

	public static Action<EntityCutsceneMermaid, QuestInfo> OnQuestRemind;

	public QuestInfo Quest { get; protected set; }

	protected override void Init()
	{
		base.Init();
		base.IsTemporary = false;
		ComponentFilterSettings settings = GetSettings<ComponentFilterSettings>();
		FilterDatabaseLocalData value = settings.GetValue<FilterDatabaseLocalData>();
		if (value == null)
		{
			Debug.LogError("EntityCustomer must have filter of type FilterDatabase");
			Generator = null;
		}
		else
		{
			Generator = value.entries[0] as TaskData;
		}
	}

	protected bool CanTakeQuest()
	{
		return Quest == null && base.Player.Tasks.GotPremade(Generator);
	}

	protected void TakeQuest()
	{
		if (CanTakeQuest())
		{
			Quest = MakeQuest();
			if (Quest != null)
			{
			}
		}
	}

	public void GiveQuest(QuestInfo _quest = null)
	{
		if (_quest != null || CanTakeQuest())
		{
			Quest = _quest ?? MakeQuest();
		}
	}

	protected virtual QuestInfo MakeQuest()
	{
		QuestInfo questInfo = base.Player.Tasks.AddQuest(Generator);
		base.ViewObject.StartCoroutine(RemindQuest(questInfo));
		return questInfo;
	}

	private IEnumerator RemindQuest(QuestInfo quest)
	{
		if (quest != null && OnQuestRemind != null)
		{
			OnQuestRemind.Execute(this, quest);
		}
		yield return new WaitForSeconds(10f);
	}

	public void CompleteQuest()
	{
		base.ViewObject.StopCoroutine(RemindQuest(Quest));
		Controller.Player.Tasks.QuestComplete(Quest);
		TakeReward();
		Quest = null;
		TakeQuest();
	}

	protected override void OnViewDisable()
	{
		base.OnViewDisable();
		base.ViewObject.StopCoroutine(RemindQuest(Quest));
	}

	protected virtual void TakeReward()
	{
		foreach (QuestReward reward in Quest.rewards)
		{
			base.Player.Items.AddItem(reward.itemID, reward.itemCount, base.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.NoCheck, GetRewardVisibility(reward));
		}
	}

	protected virtual DisplayType GetRewardVisibility(QuestReward _reward)
	{
		return (_reward.visibility == QuestRewardVisibility.Hidden && _reward.itemID != ItemDatabase.instance.expId) ? DisplayType.Popup : DisplayType.DoNotShow;
	}

	protected override void OnViewEnable()
	{
		GiveQuest();
	}
}

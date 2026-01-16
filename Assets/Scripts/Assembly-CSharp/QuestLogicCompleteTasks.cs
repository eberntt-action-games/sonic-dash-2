using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Quests;

public class QuestLogicCompleteTasks : QuestLogic
{
	public new const string Name = "Quests/CompleteTasks";

	public TaskData Target;

	public int Count = 1;

	public bool IgnoreTimeouts;

	public bool ShowProgress = true;

	private int Progress;

	protected override void OnQuestBegin()
	{
		if (Progress >= Count)
		{
			Complete();
			return;
		}
		TaskManagerBasic.OnGlobalQuestComplete += CheckComplete;
		if (IgnoreTimeouts)
		{
			EntityNPC.OnGlobalSold += Refresh;
		}
	}

	protected override void OnEnd()
	{
		TaskManagerBasic.OnGlobalQuestComplete -= CheckComplete;
		if (IgnoreTimeouts)
		{
			EntityNPC.OnGlobalSold -= Refresh;
		}
	}

	private void Refresh(EntityNPC _entityCitizen, QuestInfo _questInfo)
	{
		if (_entityCitizen.Quest != null && _entityCitizen.Quest.OwnerID == Target.id)
		{
			_entityCitizen.TryCompleteQuest();
			if (Progress < Count)
			{
				_entityCitizen.TrySendToQuest(false);
			}
		}
	}

	private void CheckComplete(TaskManagerBasic _taskManagerBasic, QuestInfo _questInfo)
	{
		if (_questInfo.OwnerID == Target.id)
		{
			Progress++;
			onProgressUpdate.Execute();
			if (Progress >= Count)
			{
				Complete();
			}
		}
	}

	protected override void OnStart()
	{
		if (Progress >= Count)
		{
			Complete();
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		if (ShowProgress)
		{
			return new QuestActions.Objective(this, Language.Get("QuestCompleteTasks", Target.name.CapitalLocalize()), Target.icon, Progress, Count);
		}
		return new QuestActions.Objective(this, Language.Get("QuestCompleteTasks", Target.name.CapitalLocalize()), Target.icon, Progress >= Count);
	}

	public override void Show()
	{
		List<EntityNPC> entities = Player.Active.Entities.GetEntities<EntityNPC>();
		entities.Sort((EntityNPC l, EntityNPC r) => (r.Quest != null).CompareTo(l.Quest != null));
		foreach (EntityNPC item in entities)
		{
			if (item.Quest != null && item.Quest.OwnerID == Target.id)
			{
				ShowObject(item);
				return;
			}
		}
		EntityCutsceneMermaid entity = Player.Active.Entities.GetEntity<EntityCutsceneMermaid>();
		if (entity != null && entity.Quest != null && entity.Quest.OwnerID == Target.id)
		{
			ShowObject(entity);
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["p"] = Progress;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		Progress = _data.Get("p", 0);
	}
}

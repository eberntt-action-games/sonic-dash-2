using Foranj.SDK;
using Foranj.SDK.Quests;
using UnityEngine;

public class QuestLogicQuestsComplete : QuestLogic
{
	public new const string Name = "Quests/CompleteQuests";

	public new const string Description = "Завершить определенное количество квестов указанного вида";

	[SerializeField]
	private QuestType Type = QuestType.Citizen;

	public int Count = 5;

	protected int progress;

	protected override string Autoname()
	{
		return string.Concat("CompleteQuests: ", Type, " x ", Count);
	}

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		TaskManagerBasic.OnGlobalQuestComplete += CompleteCheck;
	}

	protected override void OnStart()
	{
		if (progress >= Count)
		{
			Complete();
		}
	}

	protected override void OnEnd()
	{
		TaskManagerBasic.OnGlobalQuestComplete -= CompleteCheck;
	}

	private void CompleteCheck(TaskManagerBasic _taskManagerBasic, QuestInfo _questInfo)
	{
		if (_questInfo != null && _questInfo.type == Type)
		{
			if (++progress >= Count)
			{
				Complete();
			}
			onProgressUpdate.Execute();
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestCompleteQuests") + ": " + Type.ToString().CapitalLocalize(), Language.Get("QuestCompleteQuests_hint"), Icons.citizen.GetSprite(), progress, Count);
	}

	public override void Show()
	{
		TaskManagerBasic taskManagerBasic = null;
		QuestType type = Type;
		if (type == QuestType.Boat)
		{
			EntityPort entity = Player.Current.Entities.GetEntity<EntityPort>();
			if (entity != null)
			{
				ShowObject(entity);
				return;
			}
		}
		else
		{
			taskManagerBasic = Player.Current.GetComponent<Tasks>();
		}
		if (!(taskManagerBasic == null))
		{
			ShowObject(taskManagerBasic.GetTarget());
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["p"] = progress;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		progress = _data.Get("p", 0);
	}
}

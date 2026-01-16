using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Quests;
using UnityEngine;

public class QuestFeedMobsQueue : QuestLogic
{
	public new const string Name = "Quests/CompleteTasksQueue";

	private int Progress;

	[Tooltip("Список мобов")]
	public EntityData[] MobQueue;

	[VectorPositioner]
	public Vector3 Position;

	[Tooltip("Уничтожить моба после выполнения квеста")]
	[SerializeField]
	private bool destroyAfterComplete;

	private TaskData taskGenerator
	{
		get
		{
			return TaskDatabase.instance[2];
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestCompleteTasks", "TaskData2"), taskGenerator.icon, Progress, MobQueue.Length);
	}

	public override void Show()
	{
		EntityData[] mobQueue = MobQueue;
		foreach (EntityData data in mobQueue)
		{
			EntityBase entity = Player.Current.Entities.GetEntity(data);
			if (entity != null)
			{
				ShowObject(entity);
				break;
			}
		}
	}

	protected override void OnQuestBegin()
	{
		if (Progress >= MobQueue.Length)
		{
			Complete();
		}
		else
		{
			EntityNPC.OnGlobalSold += Refresh;
		}
	}

	protected override void OnEnd()
	{
		EntityNPC.OnGlobalSold -= Refresh;
	}

	private void Refresh(EntityNPC entityNPC, QuestInfo _questInfo)
	{
		EntityBase entity = Player.Current.Entities.GetEntity(MobQueue[Progress]);
		entity.Destroy();
		Progress++;
		onProgressUpdate.Execute();
		if (Progress >= MobQueue.Length)
		{
			Complete();
			return;
		}
		EntityCitizen entityCitizen = EntityBase.Create(MobQueue[Progress], Position) as EntityCitizen;
		if (!(entityCitizen == null))
		{
			entityCitizen.ViewObjectCreate();
			entityCitizen.GiveQuest();
		}
	}

	protected override void OnStart()
	{
		if (Progress >= MobQueue.Length)
		{
			Complete();
		}
		EntityCitizen entityCitizen = EntityBase.Create(MobQueue[0], Position) as EntityCitizen;
		if (!(entityCitizen == null))
		{
			entityCitizen.ViewObjectCreate();
			entityCitizen.GiveQuest();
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

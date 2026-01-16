using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Quests;

public class QuestLogicBoardComplete : QuestLogic
{
	public new const string Name = "Quests/EntityBehaviour_CompleteQuest";

	public EntityData TargetEntity;

	public int Count = 1;

	private EntityBoard board;

	private int completeCount;

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		board = Player.Current.Entities.GetEntity(TargetEntity) as EntityBoard;
		if (board == null)
		{
			EntityBase.OnEntityCreate += OnEntityCreated;
		}
		SubscribeBoard(board);
	}

	protected override void OnStart()
	{
		if (completeCount >= Count)
		{
			Complete();
		}
	}

	private void OnEntityCreated(EntityBase _entityBase)
	{
		if (_entityBase.EntityDataActual == TargetEntity)
		{
			board = _entityBase as EntityBoard;
			if (!(board == null))
			{
				SubscribeBoard(board);
				EntityBase.OnEntityCreate -= OnEntityCreated;
			}
		}
	}

	protected override void OnEnd()
	{
		EntityBase.OnEntityCreate -= OnEntityCreated;
		if (board != null)
		{
			board.OnQuestComplete -= OnComplete;
			board = null;
		}
	}

	private void SubscribeBoard(EntityBoard _board)
	{
		_board.OnQuestComplete += OnComplete;
	}

	private void OnComplete(EntityBoard _entityBoard, QuestInfo _questInfo)
	{
		if (++completeCount >= Count)
		{
			Complete();
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestBoardComplete"), TargetEntity.icon, completeCount, Count);
	}

	public override void Show()
	{
		if (board != null)
		{
			GameCamera.instance.ShowObject(board.ViewObjectTransform);
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["c"] = completeCount;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		completeCount = _data.Get("c", 0);
	}
}

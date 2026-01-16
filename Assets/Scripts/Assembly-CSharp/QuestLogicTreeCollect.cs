using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Plugins;

public class QuestLogicTreeCollect : QuestLogic
{
	public new const string Name = "Quests/EntityChristmasTree_Collect";

	public EntityData TargetEntity;

	private EntityChristmasTree tree;

	private bool isComplete;

	protected override void OnQuestBegin()
	{
		tree = Player.Current.Entities.GetEntity(TargetEntity) as EntityChristmasTree;
		if (tree == null)
		{
			EntityBase.OnEntityCreate += OnEntityCreated;
		}
		Subscribe(tree);
	}

	protected override void OnStart()
	{
		if (isComplete)
		{
			Complete();
		}
	}

	private void OnEntityCreated(EntityBase _entityBase)
	{
		if (_entityBase.EntityDataActual == TargetEntity)
		{
			tree = _entityBase as EntityChristmasTree;
			if (!(tree == null))
			{
				Subscribe(tree);
				EntityBase.OnEntityCreate -= OnEntityCreated;
			}
		}
	}

	protected override void OnEnd()
	{
		EntityBase.OnEntityCreate -= OnEntityCreated;
		Player.Current.Items.ItemsUpdatedEvent -= OnItemsChanged;
		if (tree != null)
		{
			tree.OnRewardCollected -= OnRewardCollect;
			tree = null;
		}
	}

	private void OnRewardCollect()
	{
		isComplete = true;
		Complete();
		onProgressUpdate.Execute();
	}

	private void Subscribe(EntityChristmasTree _board)
	{
		_board.OnRewardCollected += OnRewardCollect;
		Player.Current.Items.ItemsUpdatedEvent += OnItemsChanged;
	}

	private void OnItemsChanged(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		if (_pId == Player.Current.Entities.GetEntity<EntityChristmasTree>().JoyItem.id && _pCount > 0)
		{
			onProgressUpdate.Execute();
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestTreeCollect"), TargetEntity.icon, isComplete ? 1 : 0, 1);
	}

	public override void Show()
	{
		if (!(tree != null))
		{
			return;
		}
		if (tree.RewardReady)
		{
			GameCamera.instance.ShowObject(tree.ViewObjectTransform);
			return;
		}
		EntityBoard entity = tree.Player.Entities.GetEntity<EntityBoard>();
		if (entity != null)
		{
			GameCamera.instance.ShowObject(entity.ViewObjectTransform);
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		if (isComplete)
		{
			jsonObject["c"] = true;
		}
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		isComplete = _data.Get("c", false);
	}
}

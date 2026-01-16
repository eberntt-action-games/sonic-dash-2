using Foranj.SDK;
using Foranj.SDK.Items;
using UnityEngine;

public class QuestLogicExtendStorage : QuestLogic
{
	public EntityData StorageEntity;

	[Tooltip("Уровень, до которого надо расширить. <=0 - следующий уровень")]
	public int Level = -1;

	public string StorageName = "storage";

	private bool isComplete;

	private PlayerItems.Storage Target
	{
		get
		{
			return Player.Current.Items.GetStorage(StorageName);
		}
	}

	public override bool ShouldAbandon()
	{
		return Level > 0 && Target.StorageLevel >= Level;
	}

	protected override void OnQuestBegin()
	{
		PlayerItems.Storage.OnStorageUpdate += OnUpdated;
	}

	protected override void OnEnd()
	{
		PlayerItems.Storage.OnStorageUpdate -= OnUpdated;
	}

	private void OnUpdated(PlayerItems.Storage _storage, GameObject _object)
	{
		if (Target == _storage && (Level <= 0 || _storage.StorageLevel >= Level))
		{
			isComplete = true;
			Complete();
		}
	}

	protected override void OnStart()
	{
		if (isComplete)
		{
			Complete();
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		if (Level <= 0)
		{
			return new QuestActions.Objective(this, Language.Get("QuestExtendStorage"), StorageEntity.icon, isComplete ? 1 : 0, 1);
		}
		return new QuestActions.Objective(this, Language.Get("QuestExtendStorage"), StorageEntity.icon, Target.StorageLevel, Level);
	}

	public override void Show()
	{
		GameCamera.instance.ShowObject(Player.Current.Entities.GetEntity(StorageEntity).ViewObjectTransform);
	}
}

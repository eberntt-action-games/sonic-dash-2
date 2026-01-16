using Foranj.SDK.Entities;

public class EntityQuestBlockedGarbage : EntityGarbage
{
	[Id(typeof(QuestDatabase))]
	public int QuestRequired = -1;

	protected override void Init()
	{
		base.Init();
		GetData<ComponentMapObjectData>().OnSelectFirst += delegate
		{
			if (QuestRequired != -1 && !base.Player.Quests.IsPlayingOrComplete(QuestRequired))
			{
				int level = QuestDatabase.Instance[QuestRequired].Level;
				if (level > base.Player.level)
				{
					SoaringText.instance.Init(level, 1f);
				}
				else
				{
					SoaringText.instance.Init("help_mermaid".Localize());
					EntityCutsceneMermaid entity = base.Player.Entities.GetEntity<EntityCutsceneMermaid>();
					if (entity != null)
					{
						GameCamera.instance.ShowObject(entity.ViewObjectTransform, null, false);
					}
				}
				return true;
			}
			return false;
		};
	}

	public override bool CanCollect()
	{
		if (QuestRequired != -1 && !base.Player.Quests.IsPlayingOrComplete(QuestRequired))
		{
			return false;
		}
		return base.CanCollect();
	}
}

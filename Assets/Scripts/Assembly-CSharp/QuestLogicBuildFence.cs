using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Fences;

public class QuestLogicBuildFence : QuestLogicBuild
{
	public new const string Name = "Quests/BuildFence";

	public new const string Description = "Построить указанное количество заборов.";

	public override int GetProgress()
	{
		int num = 0;
		foreach (EntityBase entity in Player.Current.Entities.GetEntities(EntityCategory.House))
		{
			if (HouseFenceBuilder.Instance.FenceExists(entity.ID, Data.id))
			{
				num++;
			}
		}
		return num;
	}
}

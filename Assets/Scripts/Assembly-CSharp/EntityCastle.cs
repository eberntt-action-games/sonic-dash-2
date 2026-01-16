using Foranj.SDK;
using Foranj.SDK.Entities;

public class EntityCastle : EntityStatic
{
	private void Awake()
	{
		Player.OnAfterLoaded += Player_OnAfterLoaded;
	}

	private void Player_OnAfterLoaded(Player arg1, bool arg2)
	{
		GetData<ComponentMapObjectData>().OnSelectFirst += EntityCastle_OnSelectFirst;
	}

	private bool EntityCastle_OnSelectFirst(bool arg1)
	{
		Castle componentInChildren = base.ViewGameObject.GetComponentInChildren<Castle>();
		if (componentInChildren != null && AreaManager.GetArea(componentInChildren.AreaIndex).Unlocked && Player.Current.level < componentInChildren.Level)
		{
			SoaringText.instance.Init(componentInChildren.Level, 1f);
			return false;
		}
		return true;
	}
}

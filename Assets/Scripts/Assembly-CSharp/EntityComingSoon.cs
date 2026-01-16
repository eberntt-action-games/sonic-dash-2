using Foranj.SDK.Entities;

public class EntityComingSoon : EntityBase
{
	protected override void Init()
	{
		base.Init();
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		data.OnSelectFirst += delegate(bool b)
		{
			if (b)
			{
				SoaringText.instance.Init("comingsoon".Localize());
				return true;
			}
			return false;
		};
		data.IsDraggable = false;
	}
}

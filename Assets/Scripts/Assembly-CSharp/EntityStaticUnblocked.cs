public class EntityStaticUnblocked : EntityStatic
{
	protected override void Init()
	{
		base.Init();
		if (Map == null)
		{
			return;
		}
		Area area = AreaManager.FindArea(base.ViewObjectPosition);
		if (area == null)
		{
			return;
		}
		Map.IsClickableSet(this, true, 2);
		Map.OnSelectFirst += delegate(bool _b)
		{
			if ((base.Player.level < area.Level && !area.Unlocked) || !_b)
			{
				SoaringText.instance.Init(area.Level, 1f);
				return true;
			}
			return false;
		};
	}
}

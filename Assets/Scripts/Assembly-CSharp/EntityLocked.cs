public class EntityLocked : EntityStatic
{
	public string LockedMessage = "comingsoon";

	protected override void Init()
	{
		base.Init();
		Map.OnSelectFirst += delegate
		{
			SoaringText.instance.Init(LockedMessage.Localize());
			return true;
		};
	}
}

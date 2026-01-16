namespace Foranj.SDK.Entities
{
	[ComponentUpdate(UpdateEvent.Noone)]
	public class ComponentAnimator : ComponentBase<ComponentAnimatorSettings, ComponentAnimatorData>
	{
		public override string NameShort()
		{
			return "ANIM";
		}

		public override string NameFull()
		{
			return "Animator";
		}
	}
}

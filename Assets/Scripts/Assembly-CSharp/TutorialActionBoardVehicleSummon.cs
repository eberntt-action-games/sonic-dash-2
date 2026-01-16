using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;

public class TutorialActionBoardVehicleSummon : TutorialAction
{
	public new const string Name = "Behaviour/EntityBoard_SummonVehicle";

	protected override void Begin()
	{
		EntityBoard entityBoard = (EntityBoard)Owner.Targets.Find((EntityBase t) => t is EntityBoard);
		if (entityBoard != null)
		{
			entityBoard.ForceSummon();
		}
		Complete();
	}
}

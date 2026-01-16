using System;
using Foranj.SDK.Tutorial;

public class TutorialActionExecute : TutorialAction
{
	public Action Action;

	protected override void Begin()
	{
		Action.Execute();
		Complete();
	}
}

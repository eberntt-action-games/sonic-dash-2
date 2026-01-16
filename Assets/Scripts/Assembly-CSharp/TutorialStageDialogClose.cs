using System;
using Foranj.SDK.Tutorial;

public class TutorialStageDialogClose : TutorialAction
{
	public new const string Name = "Windows/DialogClose";

	public new const string Description = "Скрывает окно диалогов.";

	[NonSerialized]
	public bool Weak;

	protected override void Begin()
	{
		UITutorialInterface.Hide(Weak);
		Complete();
	}
}

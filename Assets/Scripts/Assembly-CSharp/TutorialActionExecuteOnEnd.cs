using System.Collections.Generic;
using Foranj.SDK.Tutorial;

public class TutorialActionExecuteOnEnd : TutorialAction
{
	public new const string Name = "Misc/ExecuteOnEnd";

	public new const string Description = "Выполняет указанный туториал по завершении данного. Особенность в том, что выполнение происходит даже если туториал прерывается на полпути, позволяя очистить какие-то временные изменения";

	public Tutorial Actions;

	private static Dictionary<ITutorialStageController, Tutorial> Registered = new Dictionary<ITutorialStageController, Tutorial>();

	protected override void Begin()
	{
		base.Root.OnStopEvent -= ExecuteOnStop;
		base.Root.OnStopEvent += ExecuteOnStop;
		Registered[base.Root] = Actions;
		Complete();
	}

	private static void ExecuteOnStop(ITutorialStageController _tutorialStageController)
	{
		_tutorialStageController.OnStopEvent -= ExecuteOnStop;
		Tutorial value;
		if (Registered.TryGetValue(_tutorialStageController, out value))
		{
			Registered.Remove(_tutorialStageController);
			value.Begin();
		}
		else
		{
			Registered.Remove(_tutorialStageController);
		}
	}
}

using Foranj.SDK.Tutorial;

public class TutorialActionConditionsEnd : TutorialAction
{
	public new const string Name = "Misc/ConditionsEnd";

	private void OnEnable()
	{
		Tutorials.OnBegin += OnBegin;
	}

	private void OnDisable()
	{
		Tutorials.OnBegin -= OnBegin;
	}

	private void OnBegin(Tutorial _tutorial, int _i)
	{
		if (object.ReferenceEquals(_tutorial, Owner))
		{
			_tutorial.IsWeak = true;
		}
	}

	protected override void Begin()
	{
		Tutorial tutorial = Owner as Tutorial;
		if (tutorial != null)
		{
			tutorial.IsWeak = false;
		}
		Complete();
	}
}

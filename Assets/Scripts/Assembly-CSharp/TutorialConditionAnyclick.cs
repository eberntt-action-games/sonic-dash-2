using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialConditionAnyclick : TutorialCondition
{
	public new const string Name = "Conditions/AnyClick";

	public new const string Description = "Срабатывает при любом клике";

	protected override void Begin()
	{
		GameCamera.OnClick += OnClick;
		GameCamera.OnScrollBegin += GameCamera_OnScrollBegin;
	}

	private void GameCamera_OnScrollBegin()
	{
		Complete();
	}

	private void OnClick(Transform obj)
	{
		Complete();
	}

	protected override void End()
	{
		GameCamera.OnClick -= OnClick;
	}
}

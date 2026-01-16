using Foranj.SDK.Tutorial;
using UnityEngine;
using UnityEngine.UI;

public class TutorialConditionClickUI : TutorialCondition
{
	public new const string Name = "Conditions/UIClicked";

	public new const string Description = "Срабатывает при нажатии на определенный объект";

	private Button UIElement;

	protected override void Begin()
	{
		foreach (GameObject uITarget in Owner.UITargets)
		{
			UIElement = uITarget.GetComponentInChildren<Button>();
			if (!(UIElement != null))
			{
				continue;
			}
			goto IL_006a;
		}
		Debug.LogError("Can't find a button!");
		return;
		IL_006a:
		GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[1] { UIElement.gameObject });
		UIElement.onClick.AddListener(UIClicked);
	}

	protected override void End()
	{
		if (UIElement != null)
		{
			UIElement.onClick.RemoveListener(UIClicked);
			UIElement = null;
		}
		GameCamera.Disallow(this);
	}

	private void UIClicked()
	{
		Complete();
	}
}

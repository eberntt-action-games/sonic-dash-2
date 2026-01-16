using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionShowAnimation : TutorialAction
{
	public new const string Name = "Windows/ShowAnimation";

	public new const string Description = "Открывает окно с анимацией.";

	[Tooltip("Тип анимации")]
	public TraningAnimationEnum typeAnim = TraningAnimationEnum.SowFields;

	protected override void Begin()
	{
		UITraningAnimation window = GUIManager.Instance.GetWindow<UITraningAnimation>();
		window.PlayAnim(typeAnim);
		window.OnThisClosed += base.Complete;
	}

	protected override void End()
	{
		UITraningAnimation window = GUIManager.Instance.GetWindow<UITraningAnimation>();
		window.OnThisClosed -= base.Complete;
	}
}

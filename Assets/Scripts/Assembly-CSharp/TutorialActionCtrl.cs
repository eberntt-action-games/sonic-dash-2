using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionCtrl : TutorialAction
{
	public new const string Name = "Camera/SetRestrictions";

	public new const string Description = "Устанавливает ограничения на управление, привязанные к данному туториалу. Они автоматически отменяются в конце туториала.";

	public GameCamera.Restrictions Restrictions = GameCamera.Restrictions.Everything;

	public GameCamera.Restrictions Permissions;

	public bool AllowTargets = true;

	public bool AllowUITargets = true;

	protected override void Begin()
	{
		GameCamera.Block((Object)Owner, Restrictions);
		GameCamera.Allow((Object)Owner, Permissions, (!AllowTargets) ? null : Owner.Targets, (!AllowUITargets) ? null : Owner.UITargets);
		Complete();
	}
}

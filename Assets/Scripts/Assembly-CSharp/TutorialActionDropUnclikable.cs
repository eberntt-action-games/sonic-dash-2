using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;

public class TutorialActionDropUnclikable : TutorialAction
{
	public new const string Name = "Targets/DropUnclickable";

	protected override void Begin()
	{
		for (int num = Owner.Targets.Count - 1; num >= 0; num--)
		{
			ComponentMapObjectData data = Owner.Targets[num].GetData<ComponentMapObjectData>();
			if (data == null || !data.IsClickable)
			{
				Owner.Targets.RemoveAt(num);
			}
		}
		GameCamera.UpdateRestrictions();
		Complete();
	}
}

using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionCameraMove : TutorialAction
{
	public new const string Name = "Camera/Move";

	public new const string Description = "Двигает камеру к цели.";

	public GameCamera.ZoomLevel Zoom = GameCamera.ZoomLevel.Normal;

	public bool Follow;

	public bool ShowAll;

	protected override void Begin()
	{
		if (Owner.Targets.Count > 0)
		{
			if (!Follow)
			{
				Vector3 zero = Vector3.zero;
				int num = ((!ShowAll) ? 1 : Owner.Targets.Count);
				for (int i = 0; i < num; i++)
				{
					EntityBase entityBase = Owner.Targets[i];
					ComponentMapObjectData data = entityBase.GetData<ComponentMapObjectData>();
					MapObject mapObject = ((data == null) ? null : data.mapObject);
					zero += entityBase.ViewObjectWorldPosition + ((!(mapObject != null)) ? Vector3.zero : GameCamera.instance.GetCenterOffset(mapObject));
				}
				zero /= (float)num;
				GameCamera.instance.Show(zero);
			}
			else
			{
				GameCamera.instance.Follow(Owner.Targets[0].ViewObjectTransform);
			}
			GameCamera.instance.Zoom(Zoom);
			Complete();
		}
		else if (Owner.UITargets.Count > 0 && !(Owner.UITargets[0].transform is RectTransform))
		{
			if (!Follow)
			{
				GameCamera.instance.Show(Owner.UITargets[0].transform.position);
			}
			else
			{
				GameCamera.instance.Follow(Owner.UITargets[0].transform);
			}
			GameCamera.instance.Zoom(Zoom);
			Complete();
		}
		else
		{
			Complete();
		}
	}
}

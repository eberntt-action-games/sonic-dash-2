using Foranj.SDK.Tutorial;

public class TutorialActionCameraZoom : TutorialAction
{
	public new const string Name = "Camera/Zoom";

	public GameCamera.ZoomLevel Zoom = GameCamera.ZoomLevel.Normal;

	protected override void Begin()
	{
		GameCamera.instance.Zoom(Zoom);
		Complete();
	}
}

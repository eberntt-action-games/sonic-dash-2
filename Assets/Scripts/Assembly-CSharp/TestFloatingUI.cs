using UnityEngine;

public class TestFloatingUI : MonoBehaviour
{
	public RectTransform canvasRectT;

	public RectTransform menu;

	public Transform objectToFollow;

	private void LateUpdate()
	{
		Vector2 localPoint = RectTransformUtility.WorldToScreenPoint(Camera.main, objectToFollow.position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectT, localPoint, HUD.Camera, out localPoint);
		menu.anchoredPosition = localPoint;
	}
}

using Foranj.SDK.Road;
using UnityEngine;

public class RoadFlag : RoadFlagBase
{
	protected override void Drag(ref Transform _draggedObject)
	{
		if (!TheRoad.Instance.EditMode || _draggedObject != null)
		{
			return;
		}
		_draggedObject = base.transform;
		if (lastMousePosition == Vector3.zero || lastMousePosition == Input.mousePosition)
		{
			lastMousePosition = GameCamera.instance.ScreenPointToNavCoord();
			return;
		}
		float num = Vector3.Distance(lastMousePosition, GameCamera.instance.ScreenPointToNavCoord(Input.mousePosition));
		if (!(num < TheRoad.Instance.CellWidth / 2f))
		{
			lastMousePosition = GameCamera.instance.ScreenPointToNavCoord();
			RoadPoint roadPoint = new RoadPoint(lastMousePosition, TheRoad.Instance);
			TheRoad.Instance.AddPoint(roadPoint, false);
			_draggedObject = base.transform;
		}
	}

	public void MoveToCenter()
	{
		base.transform.position = new Vector3(TheRoad.Instance.CurrentPoint.PointToWorld.x, 0.6f, TheRoad.Instance.CurrentPoint.PointToWorld.y);
	}

	public override void MoveToDefault()
	{
		base.transform.position = new Vector3(TheRoad.Instance.CurrentPoint.PointToWorld.x, 0.6f, TheRoad.Instance.CurrentPoint.PointToWorld.y) + defaultPosition;
	}
}

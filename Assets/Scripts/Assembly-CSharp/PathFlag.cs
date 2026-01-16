using Foranj.SDK.Road;
using UnityEngine;

public class PathFlag : RoadFlagBase
{
	protected override void Drag(ref Transform _draggedObject)
	{
		if (!Path.Instance.EditMode || _draggedObject != null)
		{
			return;
		}
		_draggedObject = base.transform;
		Vector3 vector = GameCamera.instance.ScreenPointToNavCoord(Input.mousePosition);
		if (lastMousePosition == Vector3.zero || lastMousePosition == vector)
		{
			lastMousePosition = vector;
			return;
		}
		float num = Vector3.Distance(lastMousePosition, vector);
		if (!(num < Path.Instance.CellWidth / 2f))
		{
			lastMousePosition = vector;
			RoadPoint newPoint = new RoadPoint(lastMousePosition, Path.Instance);
			Path.Instance.AddPoint(newPoint, false);
			_draggedObject = base.transform;
		}
	}

	public override void MoveToDefault()
	{
		base.transform.position = new Vector3(Path.Instance.CurrentPoint.PointToWorld.x, 0.6f, Path.Instance.CurrentPoint.PointToWorld.y) + defaultPosition;
	}
}

using UnityEngine;

public class ZoneBorderFiller : ZoneBorderPlane
{
	public ZoneBorderElement Part;

	public float MoveInsideDistance = 1f;

	public override void SetSize(Vector3 _min, Vector3 _max)
	{
	}
}

using UnityEngine;
using UnityEngine.UI;

public class ZoneBorderPlaneScaled : ZoneBorderPlane
{
	public Image Img;

	public float Spacing;

	public override void SetSize(Vector3 _min, Vector3 _max)
	{
		_min += new Vector3(Spacing, 0f, Spacing);
		_max -= new Vector3(Spacing, 0f, Spacing);
		RectTransform rectTransform = (RectTransform)base.transform;
		rectTransform.position = _min;
		Vector3 vector = _max - _min;
		rectTransform.sizeDelta = new Vector2(vector.x / rectTransform.localScale.x, vector.z / rectTransform.localScale.y);
	}
}

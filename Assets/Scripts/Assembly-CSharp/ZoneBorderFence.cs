using UnityEngine;

public class ZoneBorderFence : ZoneBorderElement
{
	public Sprite FenceFront;

	public Sprite FenceBack;

	public float Gap = 1.5f;

	public override float Init(Side _side)
	{
		Renderer.sprite = ((_side >= Side.FrontLeft) ? FenceFront : FenceBack);
		Trans.localRotation = (((byte)_side % 2 != 0) ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.Euler(0f, 180f, 0f));
		Trans.localPosition = (((byte)_side % 2 != 0) ? new Vector3(0f, 0f, Gap * 0.5f) : new Vector3(Gap * 0.5f, 0f, 0f));
		return Gap;
	}
}

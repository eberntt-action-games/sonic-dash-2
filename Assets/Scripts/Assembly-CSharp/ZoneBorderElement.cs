using UnityEngine;

public abstract class ZoneBorderElement : MonoBehaviour
{
	public enum Side
	{
		BackLeft = 0,
		BackRight = 1,
		FrontRight = 2,
		FrontLeft = 3
	}

	public enum Arrange
	{
		NotChanged = 0,
		Stretch = 1,
		Fit = 2
	}

	[SerializeField]
	[HideInInspector]
	protected Transform Trans;

	[SerializeField]
	[HideInInspector]
	public SpriteRenderer Renderer;

	public Arrange ArrangeType;

	public abstract float Init(Side _side);

	protected virtual void Reset()
	{
		Trans = base.transform;
		Renderer = GetComponentInChildren<SpriteRenderer>() ?? base.gameObject.AddComponent<SpriteRenderer>();
	}

	protected T Choose<T>(params T[] _values)
	{
		return _values.GetRandom();
	}
}

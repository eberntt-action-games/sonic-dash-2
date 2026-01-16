using System;

[Serializable]
public class FloatPair : _Pair
{
	public float Left;

	public float Right;

	public FloatPair(float _left, float _right)
	{
		Left = _left;
		Right = _right;
	}
}

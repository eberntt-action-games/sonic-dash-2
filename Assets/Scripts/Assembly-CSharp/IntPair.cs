using System;

[Serializable]
public class IntPair : _Pair
{
	public int Left;

	public int Right;

	public IntPair(int _left, int _right)
	{
		Left = _left;
		Right = _right;
	}
}

using System;

[Serializable]
public class Pair<T> : _Pair
{
	public T Left;

	public T Right;

	public Pair(T _left, T _right)
	{
		Left = _left;
		Right = _right;
	}
}

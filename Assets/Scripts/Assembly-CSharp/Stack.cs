using System;

[Serializable]
public class Stack
{
	public int id;

	public int amount;

	public Stack(int id = 0, int amount = 0)
	{
		this.id = id;
		this.amount = amount;
	}
}

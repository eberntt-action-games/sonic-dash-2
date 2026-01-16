using System;

[Serializable]
public class Stat
{
	public enum Identifier
	{
		None = 0,
		Health = 1,
		Damage = 2,
		Range = 3,
		DamageReduction = 4,
		DamageMultiplier = 5
	}

	public enum Modifier
	{
		Add = 0,
		Add_Percent = 1
	}

	public Identifier identifier;

	public Modifier modifier;

	public int amount;

	public Stat(Identifier identifier, Modifier modifier, int amount)
	{
		this.identifier = identifier;
		this.modifier = modifier;
		this.amount = amount;
	}

	public Stat GetCopy()
	{
		return new Stat(identifier, modifier, amount);
	}
}

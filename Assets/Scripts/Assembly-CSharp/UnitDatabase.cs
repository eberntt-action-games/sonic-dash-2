public class UnitDatabase : Database
{
	public new UnitData this[int id]
	{
		get
		{
			return entries.Find((DatabaseEntry e) => e.id == id) as UnitData;
		}
	}

	public static UnitDatabase instance
	{
		get
		{
			return DataManager.units;
		}
	}

	public override string GetCategory(byte _index)
	{
		return "Main";
	}
}

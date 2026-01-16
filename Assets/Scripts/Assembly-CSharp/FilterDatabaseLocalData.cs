using System.Collections.Generic;

public class FilterDatabaseLocalData : FilterLocalData
{
	public List<DatabaseEntry> entries = new List<DatabaseEntry>();

	public DatabaseEntry Entry
	{
		get
		{
			return (entries.Count <= 0) ? null : entries[0];
		}
	}

	public void Init(Database _db)
	{
		entries.Clear();
	}
}

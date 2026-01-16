using System;

public class FilterDatabaseGlobalData : FilterGlobalData
{
	public Database Database;

	public Type GetDatabaseType()
	{
		return (!(Database != null)) ? null : Database.GetType();
	}
}

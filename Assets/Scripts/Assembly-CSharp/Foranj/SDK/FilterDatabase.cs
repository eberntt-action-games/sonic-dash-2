namespace Foranj.SDK
{
	public class FilterDatabase : Filter<FilterDatabaseGlobalData, FilterDatabaseLocalData>
	{
		public override string GetFilterName()
		{
			return "Database Entry";
		}

		public override string GetFilterDescription()
		{
			return "Filters by certain entry of database";
		}
	}
}

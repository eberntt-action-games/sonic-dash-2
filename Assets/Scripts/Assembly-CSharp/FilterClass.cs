public abstract class FilterClass<T> : Filter<FilterGlobalData, FilterClassLocalData> where T : class
{
	public override string GetFilterName()
	{
		return "By Type: " + typeof(T).Name;
	}

	public override string GetFilterDescription()
	{
		return "Lets you choose any class, inherited from type " + typeof(T).Name;
	}
}

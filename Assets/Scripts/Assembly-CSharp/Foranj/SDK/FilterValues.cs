namespace Foranj.SDK
{
	public class FilterValues : Filter<FilterValuesGlobalData, FilterValuesLocalData>
	{
		public override string GetFilterName()
		{
			return "Values";
		}

		public override string GetFilterDescription()
		{
			return "Allows to store values by names";
		}

		public static T GetValue<T>(DatabaseEntry _entity, string _key, T _default = default(T))
		{
			FilterValuesLocalData filterValuesLocalData = Filter<FilterValuesGlobalData, FilterValuesLocalData>.GetLocals(_entity);
			if (filterValuesLocalData == null)
			{
				return _default;
			}
			return filterValuesLocalData.GetValue(_key, _default);
		}
	}
}

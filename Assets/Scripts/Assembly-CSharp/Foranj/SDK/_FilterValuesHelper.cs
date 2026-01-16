namespace Foranj.SDK
{
	public static class _FilterValuesHelper
	{
		public static T GetValue<T>(this DatabaseEntry _entity, string _key, T _default = default(T))
		{
			return FilterValues.GetValue(_entity, _key, _default);
		}
	}
}

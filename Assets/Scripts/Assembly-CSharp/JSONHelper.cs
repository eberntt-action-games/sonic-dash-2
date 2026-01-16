using JetBrains.Annotations;

public static class JSONHelper
{
	public static TResult Get<TResult>(this JsonObject _obj, string _key, TResult _default = default(TResult))
	{
		if (_obj == null || !_obj.ContainsKey(_key))
		{
			return _default;
		}
		return _obj[_key].Cast(_default);
	}

	public static void Get<TResult>(this JsonObject _obj, string _key, ref TResult _value)
	{
		if (_obj != null && _obj.ContainsKey(_key))
		{
			_value = _obj[_key].Cast(_value);
		}
	}

	[NotNull]
	public static TResult GetForced<TResult>(this JsonObject _obj, string _key) where TResult : new()
	{
		if (_obj == null || !_obj.ContainsKey(_key))
		{
			return new TResult();
		}
		return _obj[_key].CastNew<TResult>();
	}
}

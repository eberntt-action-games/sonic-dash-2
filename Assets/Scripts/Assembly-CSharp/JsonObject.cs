using System.Collections.Generic;
using Foranj.SDK;

public class JsonObject : Dictionary<string, object>
{
	public object this[string _key, object _default]
	{
		get
		{
			return this.Get(_key, _default);
		}
	}

	public JsonObject()
	{
	}

	public JsonObject(IDictionary<string, object> _dictionary)
		: base(_dictionary)
	{
	}

	public void Set(string _key, object _value)
	{
		this.Replace(_key, _value);
	}

	public string ToJson()
	{
		return ToJson(this);
	}

	public static string ToJson(JsonObject _object)
	{
		return MiniJson.Serialize(_object);
	}

	public static JsonObject FromJson(string _jsonString)
	{
		return MiniJson.Deserialize(_jsonString) as JsonObject;
	}

	public override string ToString()
	{
		return JsonFormatter.prettyPrint(ToJson(this)) ?? string.Empty;
	}
}

using System.Collections.Generic;
using Foranj.SDK;

public class JsonArray : List<object>
{
	public JsonArray()
	{
	}

	public JsonArray(IEnumerable<object> collection)
		: base(collection)
	{
	}

	public JsonArray(int capacity)
		: base(capacity)
	{
	}

	public string ToJson()
	{
		return ToJson(this);
	}

	public static string ToJson(JsonArray _object)
	{
		return MiniJson.Serialize(_object);
	}

	public static JsonArray FromJson(string _jsonString)
	{
		return MiniJson.Deserialize(_jsonString) as JsonArray;
	}
}

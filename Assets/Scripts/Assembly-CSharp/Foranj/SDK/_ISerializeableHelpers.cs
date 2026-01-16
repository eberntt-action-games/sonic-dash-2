using System.Collections.Generic;

namespace Foranj.SDK
{
	public static class _ISerializeableHelpers
	{
		public static JsonArray ToJsonArray<T>(this IList<T> _list)
		{
			if (_list == null)
			{
				return new JsonArray(0);
			}
			JsonArray jsonArray = new JsonArray(_list.Count);
			foreach (T item in _list)
			{
				jsonArray.Add(item);
			}
			return jsonArray;
		}

		public static T[] FromJsonArray<T>(this JsonArray _list)
		{
			if (_list == null)
			{
				return new T[0];
			}
			T[] array = new T[_list.Count];
			for (int num = _list.Count - 1; num >= 0; num--)
			{
				array[num] = _list[num].Cast<T>();
			}
			return array;
		}

		public static JsonArray Serialize<T>(this IList<T> _list) where T : ISerializable<JsonObject>
		{
			if (_list == null)
			{
				return new JsonArray(0);
			}
			JsonArray jsonArray = new JsonArray(_list.Count);
			foreach (T item in _list)
			{
				jsonArray.Add(item.Serialize());
			}
			return jsonArray;
		}

		public static TOriginalType[] Deserialize<TOriginalType>(this JsonArray _array) where TOriginalType : ISerializable<JsonObject>, new()
		{
			if (_array == null)
			{
				return new TOriginalType[0];
			}
			TOriginalType[] array = new TOriginalType[_array.Count];
			for (int i = 0; i < _array.Count; i++)
			{
				TOriginalType val = new TOriginalType();
				val.Deserialize((JsonObject)_array[i]);
				array[i] = val;
			}
			return array;
		}

		public static TOriginalType[] Deserialize<TOriginalType>(this JsonObject _object, string _key) where TOriginalType : ISerializable<JsonObject>, new()
		{
			JsonArray array = _object.Get<JsonArray>(_key);
			return array.Deserialize<TOriginalType>();
		}
	}
}

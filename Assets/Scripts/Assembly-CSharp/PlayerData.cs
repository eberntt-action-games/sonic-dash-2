using System.Collections.Generic;
using Foranj.SDK;
using JetBrains.Annotations;

public class PlayerData : PlayerStored
{
	public delegate T SerializatorDelegate<out T>(Player _player);

	public delegate void DeserializatorDelegate<in T>(Player _player, T _data);

	private class Serializator
	{
		public SerializatorDelegate<object> Serialize;

		public DeserializatorDelegate<object> Deserialize;

		public Serializator(SerializatorDelegate<object> _serialize, DeserializatorDelegate<object> _deserialize)
		{
			Serialize = _serialize;
			Deserialize = _deserialize;
		}
	}

	public new const string NameShort = "cdt";

	public new const string NameFull = "Custom Data";

	private static readonly Dictionary<string, Serializator> CustomSerializers = new Dictionary<string, Serializator>();

	private JsonObject currentData = new JsonObject();

	public static bool SerializationSubscribe<T>(string _key, SerializatorDelegate<T> _onSerialize, DeserializatorDelegate<T> _onDeserialize)
	{
		if (CustomSerializers.ContainsKey(_key))
		{
			return false;
		}
		SerializatorDelegate<object> serialize = ((_onSerialize == null) ? null : ((SerializatorDelegate<object>)((Player _player) => _onSerialize(_player))));
		DeserializatorDelegate<object> deserialize = ((_onDeserialize == null) ? null : ((DeserializatorDelegate<object>)delegate(Player _player, object _data)
		{
			_onDeserialize(_player, _data.Cast<T>());
		}));
		CustomSerializers.Add(_key, new Serializator(serialize, deserialize));
		return true;
	}

	public static void SerializationUnsubscribe(string _key)
	{
		CustomSerializers.Remove(_key);
	}

	protected static PlayerData Get(Player _player = null)
	{
		if (_player == null)
		{
			_player = Player.Current;
		}
		return _player.GetComponent<PlayerData>();
	}

	public static void ClearData(string _key = null, Player _player = null)
	{
		PlayerData playerData = Get(_player);
		if (playerData != null)
		{
			if (_key != null)
			{
				playerData.currentData.Remove(_key);
			}
			else
			{
				playerData.currentData.Clear();
			}
		}
	}

	[CanBeNull]
	public static T Get<T>(string _key, bool _refresh = false, Player _player = null)
	{
		if (_player == null)
		{
			_player = Player.Current;
		}
		PlayerData playerData = Get(_player);
		if (playerData != null)
		{
			if (!_refresh)
			{
				return playerData.currentData.Get<T>(_key);
			}
			Serializator serializator = ((!CustomSerializers.ContainsKey(_key)) ? null : CustomSerializers[_key]);
			return (serializator == null) ? playerData.currentData.Get<T>(_key) : serializator.Serialize(_player).Cast<T>();
		}
		return default(T);
	}

	public static void Set(string _key, object _object, Player _player = null)
	{
		PlayerData playerData = Get(_player);
		if (!(playerData == null))
		{
			playerData.currentData[_key] = _object;
		}
	}

	public override JsonObject Serialize()
	{
		foreach (KeyValuePair<string, Serializator> customSerializer in CustomSerializers)
		{
			if (customSerializer.Value.Serialize != null)
			{
				currentData.Replace(customSerializer.Key, customSerializer.Value.Serialize(Player));
			}
		}
		return currentData;
	}

	public override void Deserialize(JsonObject _data)
	{
		currentData = _data;
		foreach (KeyValuePair<string, Serializator> customSerializer in CustomSerializers)
		{
			if (customSerializer.Value.Deserialize != null)
			{
				customSerializer.Value.Deserialize(Player, (_data == null || !_data.ContainsKey(customSerializer.Key)) ? null : _data[customSerializer.Key]);
			}
		}
		if (currentData == null)
		{
			currentData = new JsonObject();
		}
	}
}

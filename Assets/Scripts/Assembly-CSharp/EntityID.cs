public struct EntityID
{
	public const ushort Max = ushort.MaxValue;

	private static PackedLayoutPosition_USHORT _IsDefault = new PackedLayoutPosition_USHORT(1, 0);

	private static PackedLayoutPosition_USHORT _ID = new PackedLayoutPosition_USHORT(15, 1);

	public ushort ID;

	public bool IsDefault;

	public EntityID(ushort _id, bool _isDefault)
	{
		ID = _id;
		IsDefault = _isDefault;
	}

	public EntityID(ushort _value)
	{
		ID = _ID.Get(_value);
		IsDefault = _IsDefault.Get(_value) != 0;
	}

	public static ushort SetID(ushort _value, ushort _type)
	{
		return _ID.Set(_value, _type);
	}

	public static ushort SetDefault(ushort _value, bool _isDefault)
	{
		return _IsDefault.Set(_value, _isDefault);
	}

	public static ushort GetID(ushort _value)
	{
		return _ID.Get(_value);
	}

	public static bool GetDefault(ushort _value)
	{
		return _IsDefault.Get(_value) > 0;
	}

	public ushort GetValue()
	{
		return GetValue(ID, IsDefault);
	}

	public static ushort GetValue(ushort _id, bool _isDefault)
	{
		ushort pack = 0;
		pack = _ID.Set(pack, _id);
		return _IsDefault.Set(pack, _isDefault);
	}

	public static bool IsSameID(ushort _value1, ushort _value2)
	{
		return _ID.Compare(_value1, _value2);
	}

	public static bool IsSameDefault(ushort _value1, ushort _value2)
	{
		return _IsDefault.Compare(_value1, _value2);
	}

	public override string ToString()
	{
		return AsText(GetValue());
	}

	public static string AsBinary(ushort _value)
	{
		string text = string.Empty;
		do
		{
			text = (_value & 1) + text;
			_value >>= 1;
		}
		while (_value > 0);
		return text;
	}

	public static string AsText(ushort _value)
	{
		return "Packed ID: " + _value + ". ID: " + GetID(_value) + ". IsDefault: " + ((!GetDefault(_value)) ? "false" : "true");
	}
}

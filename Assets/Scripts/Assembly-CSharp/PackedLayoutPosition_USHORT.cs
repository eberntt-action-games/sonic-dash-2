using System;

public struct PackedLayoutPosition_USHORT
{
	private readonly int maxValue;

	private readonly byte bitOffset;

	private readonly ushort maskSelect;

	public PackedLayoutPosition_USHORT(byte _bitSize, byte _bitOffset)
	{
		maxValue = (1 << (int)_bitSize) - 1;
		bitOffset = _bitOffset;
		maskSelect = (ushort)(~(65535 << (int)_bitSize) << (int)bitOffset);
	}

	public ushort Set(ushort _pack, ushort _value)
	{
		if (_value > maxValue)
		{
			throw new ArgumentOutOfRangeException("_value", "Maximum value is " + maxValue);
		}
		return (ushort)((_pack & ~maskSelect) | (_value << (int)bitOffset));
	}

	public ushort Set(ushort _pack, bool _value)
	{
		return Set(_pack, (ushort)(_value ? 1u : 0u));
	}

	public ushort Get(ushort _pack)
	{
		return (ushort)((_pack & maskSelect) >> (int)bitOffset);
	}

	public bool Compare(ushort _pack1, ushort _pack2)
	{
		return Get(_pack1) == Get(_pack2);
	}
}

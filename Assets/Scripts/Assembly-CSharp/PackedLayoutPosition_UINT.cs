using System;

public struct PackedLayoutPosition_UINT
{
	private readonly int maxValue;

	private readonly byte bitOffset;

	private readonly uint maskSelect;

	public PackedLayoutPosition_UINT(byte _bitSize, byte _bitOffset)
	{
		maxValue = (1 << (int)_bitSize) - 1;
		bitOffset = _bitOffset;
		maskSelect = (uint)(~(-1 << (int)_bitSize) << (int)bitOffset);
	}

	public ushort Set(uint _pack, uint _value)
	{
		if (_value > maxValue)
		{
			throw new ArgumentOutOfRangeException("_value", "Maximum value is " + maxValue);
		}
		return (ushort)((_pack & ~maskSelect) | (_value << (int)bitOffset));
	}

	public ushort Set(uint _pack, bool _value)
	{
		return Set(_pack, _value ? 1u : 0u);
	}

	public uint Get(uint _pack)
	{
		return (_pack & maskSelect) >> (int)bitOffset;
	}

	public bool Compare(uint _pack1, uint _pack2)
	{
		return Get(_pack1) == Get(_pack2);
	}
}

using System;
using Candlelight;
using UnityEngine;

[Serializable]
public class StringHashed
{
	[SerializeField]
	[PropertyBackingField("Value")]
	private string value;

	[SerializeField]
	private int hash;

	public string Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
			hash = Animator.StringToHash(value);
		}
	}

	public int Hash
	{
		get
		{
			return hash;
		}
	}

	public StringHashed()
	{
	}

	public StringHashed(string _value)
	{
		Value = _value;
	}

	public static implicit operator string(StringHashed _value)
	{
		return _value.Value;
	}

	public static implicit operator int(StringHashed _value)
	{
		return _value.Hash;
	}

	public static implicit operator StringHashed(string _value)
	{
		return new StringHashed(_value);
	}
}

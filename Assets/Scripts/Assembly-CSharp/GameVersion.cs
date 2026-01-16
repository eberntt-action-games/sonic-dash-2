using System;
using Foranj.SDK.Config;
using UnityEngine;

[Serializable]
public struct GameVersion
{
	public int Major;

	public int Minor;

	private static GameVersion _current;

	public static GameVersion Current
	{
		get
		{
			if (!_current.IsDefined())
			{
				_current = new GameVersion(CurrentBundle.version);
			}
			return _current;
		}
	}

	public GameVersion(int _major, int _minor)
	{
		Major = _major;
		Minor = _minor;
	}

	public GameVersion(string _line)
	{
		string[] list = _line.Split('.', ',');
		Major = int.Parse(list.Get(0, "1"));
		Minor = int.Parse(list.Get(1, "0"));
	}

	public bool IsDefined()
	{
		return Major + Minor > 0;
	}

	public override string ToString()
	{
		return Major + "." + Minor;
	}

	public static bool operator ==(GameVersion _ver, float _number)
	{
		return (double)Math.Abs((float)_ver.Major + (float)_ver.Minor / Mathf.Floor(Mathf.Log10(_ver.Minor) + 1f) - _number) < 0.001;
	}

	public static bool operator !=(GameVersion _ver, float _number)
	{
		return !(_ver == _number);
	}

	public override bool Equals(object obj)
	{
		if (obj is GameVersion)
		{
			return this == (GameVersion)obj;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(GameVersion _lhs, GameVersion _rhs)
	{
		return _lhs.Major == _rhs.Major && _lhs.Minor == _rhs.Minor;
	}

	public static bool operator !=(GameVersion _lhs, GameVersion _rhs)
	{
		return !(_lhs == _rhs);
	}

	public static bool operator >=(GameVersion _lhs, GameVersion _rhs)
	{
		return _lhs > _rhs || _lhs == _rhs;
	}

	public static bool operator <=(GameVersion _lhs, GameVersion _rhs)
	{
		return _lhs < _rhs || _lhs == _rhs;
	}

	public static bool operator >(GameVersion _lhs, GameVersion _rhs)
	{
		return (_rhs.Major == _lhs.Major && _lhs.Minor > _rhs.Minor) || _lhs.Major > _rhs.Major;
	}

	public static bool operator <(GameVersion _lhs, GameVersion _rhs)
	{
		return _rhs > _lhs;
	}
}

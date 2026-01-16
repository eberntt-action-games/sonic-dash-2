using System;
using UnityEngine;

[Serializable]
public class StringLocale
{
	[SerializeField]
	private string tag;

	public string Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
		}
	}

	public string Text
	{
		get
		{
			return (tag == null) ? null : Language.Get(tag);
		}
		set
		{
			tag = value;
		}
	}

	public StringLocale(string _tag)
	{
		tag = _tag;
	}

	public static implicit operator string(StringLocale _text)
	{
		return (_text == null) ? null : _text.Text;
	}

	public static implicit operator StringLocale(string _text)
	{
		return new StringLocale(_text);
	}

	public override string ToString()
	{
		return Text;
	}
}

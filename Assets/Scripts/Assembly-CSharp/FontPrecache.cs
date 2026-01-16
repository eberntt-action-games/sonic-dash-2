using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FontPrecache : MonoBehaviour
{
	[Serializable]
	private class CacheFont
	{
		public Font theFont;

		public int size;

		public FontStyle style;

		public List<Text> References = new List<Text>();

		public CacheFont(Text _text)
		{
			theFont = _text.font;
			size = _text.fontSize;
			style = _text.fontStyle;
		}

		public CacheFont(Text _text, int _size)
		{
			theFont = _text.font;
			size = _size;
			style = _text.fontStyle;
		}

		public static bool operator ==(CacheFont _l, CacheFont _r)
		{
			if (object.ReferenceEquals(_l, _r))
			{
				return true;
			}
			if ((object)_l == null || (object)_r == null)
			{
				return false;
			}
			return _l.theFont == _r.theFont && _l.size == _r.size && _l.style == _r.style;
		}

		public static bool operator !=(CacheFont _l, CacheFont _r)
		{
			return !(_l == _r);
		}

		public static bool operator ==(CacheFont _l, Text _r)
		{
			if ((object)_l == null || (object)_r == null)
			{
				return false;
			}
			return _l.theFont == _r.font && _l.size == _r.fontSize && _l.style == _r.fontStyle;
		}

		public static bool operator !=(CacheFont _l, Text _r)
		{
			return !(_l == _r);
		}

		public override bool Equals(object obj)
		{
			if (obj is CacheFont)
			{
				return this == (CacheFont)obj;
			}
			return base.Equals(obj);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}

	private static readonly string kPrecacheFontGlyphsString = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZабвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ0123456789!@#$%^&*()-_+=~`[]{}|\\:;\"'<>,.?/ ";

	[SerializeField]
	private CacheFont[] fontsUsed;

	private void Reset()
	{
		List<CacheFont> list = new List<CacheFont>();
		Text[] componentsInChildren = GetComponentsInChildren<Text>(true);
		Text[] array = componentsInChildren;
		foreach (Text text in array)
		{
			CacheFont cacheFont = list.Find((CacheFont t) => t == text);
			if (cacheFont == (CacheFont)null)
			{
				cacheFont = new CacheFont(text);
				list.AddOnce(cacheFont);
			}
			cacheFont.References.Add(text);
		}
		list.Sort(Comparison);
		fontsUsed = list.ToArray();
	}

	private int Comparison(CacheFont _l, CacheFont _r)
	{
		if (_l.theFont == null)
		{
			return -1;
		}
		if (_r.theFont == null)
		{
			return 1;
		}
		if (_l.theFont != _r.theFont)
		{
			return string.Compare(_l.theFont.name, _r.theFont.name);
		}
		if (_l.style != _r.style)
		{
			return _l.style - _r.style;
		}
		return Math.Sign(_l.size - _r.size);
	}

	private IEnumerator Start()
	{
		for (int fontIndex = 0; fontIndex < fontsUsed.Length; fontIndex++)
		{
			StartCoroutine(PrecacheFontGlyphs(fontsUsed[fontIndex].theFont, fontsUsed[fontIndex].size, fontsUsed[fontIndex].style, kPrecacheFontGlyphsString));
			yield return new WaitForSeconds(1f);
		}
	}

	private IEnumerator PrecacheFontGlyphs(Font theFont, int fontSize, FontStyle style, string glyphs)
	{
		for (int index = 0; index < glyphs.Length; index++)
		{
			theFont.RequestCharactersInTexture(glyphs[index].ToString(), fontSize, style);
			yield return null;
		}
	}
}

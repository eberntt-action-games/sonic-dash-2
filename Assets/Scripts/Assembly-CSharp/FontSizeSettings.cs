using System;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class FontSizeSettings : MonoBehaviour
{
	[Serializable]
	public class Setting
	{
		public Font Font;

		public int[] AllowedSizes;
	}

	public Setting[] Settings = new Setting[0];

	public static FontSizeSettings Instance { get; private set; }

	public Setting GetSettings(Font _font)
	{
		return Array.Find(Settings, (Setting t) => t.Font == _font);
	}

	public void Normalize(Text _text)
	{
		Setting settings = GetSettings(_text.font);
		if (settings == null)
		{
			return;
		}
		int fontSize = _text.fontSize;
		int num = int.MaxValue;
		int[] allowedSizes = settings.AllowedSizes;
		foreach (int num2 in allowedSizes)
		{
			int num3 = Math.Abs(num2 - _text.fontSize);
			if (num3 < num)
			{
				num = num3;
				fontSize = num2;
			}
		}
		_text.fontSize = fontSize;
		_text.resizeTextForBestFit = false;
	}

	private void OnEnable()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	private void OnDisable()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}
}

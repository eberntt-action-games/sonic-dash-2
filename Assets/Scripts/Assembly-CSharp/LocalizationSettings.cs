using System;
using UnityEngine;

[Serializable]
public class LocalizationSettings : ScriptableObject
{
	public bool useSystemLanguagePerDefault = true;

	public string defaultLangCode = "EN";

	public string[] sheetTitles
	{
		get
		{
			return new string[1] { "Google Sheets" };
		}
		set
		{
		}
	}

	public static LanguageCode GetLanguageEnum(string langCode)
	{
		langCode = langCode.ToUpper();
		foreach (LanguageCode value in Enum.GetValues(typeof(LanguageCode)))
		{
			if (string.Concat(value, string.Empty) == langCode)
			{
				return value;
			}
		}
		Debug.LogError("ERORR: There is no language: [" + langCode + "]");
		return LanguageCode.EN;
	}
}

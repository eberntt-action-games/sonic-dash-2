using System.Collections.Generic;
using UnityEngine;

public abstract class LanguageReciever : MonoBehaviour, __ILanguageReciever
{
	private static List<LanguageReciever> Existing = new List<LanguageReciever>();

	protected virtual void OnEnable()
	{
		Existing.Add(this);
	}

	protected virtual void OnDisable()
	{
		Existing.Remove(this);
	}

	public static void OnChangedLanguage(LanguageCode _code)
	{
		foreach (LanguageReciever item in Existing)
		{
			item.ChangedLanguage(_code);
		}
	}

	public abstract void ChangedLanguage(LanguageCode _code);
}

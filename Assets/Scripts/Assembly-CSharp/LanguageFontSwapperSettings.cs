using System;
using UnityEngine;

[ExecuteInEditMode]
public class LanguageFontSwapperSettings : MonoBehaviour
{
	[Serializable]
	public class SwapInfo
	{
		public LanguageCode Code;

		public SwapTarget[] Swaps = new SwapTarget[1];
	}

	[Serializable]
	public class SwapTarget
	{
		public Font Source;

		public Font Target;

		public float fontResize = -1f;
	}

	private static LanguageFontSwapperSettings instance;

	[SerializeField]
	private SwapInfo[] swappers = new SwapInfo[0];

	public static SwapInfo[] Swappers
	{
		get
		{
			return (!(instance != null)) ? null : instance.swappers;
		}
	}

	private void OnEnable()
	{
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public static SwapInfo GetInfo(LanguageCode _code)
	{
		if (instance == null)
		{
			return null;
		}
		SwapInfo[] array = instance.swappers;
		foreach (SwapInfo swapInfo in array)
		{
			if (swapInfo.Code == _code)
			{
				return swapInfo;
			}
		}
		return null;
	}
}

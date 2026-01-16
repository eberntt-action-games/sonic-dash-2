using System;
using Foranj.SDK.Config;
using UnityEngine;

public class ChargeNotification
{
	private static readonly string fullClassName = "foranj.manager";

	private static AndroidJavaClass pluginClass;

	private static bool CheckPlugin()
	{
		if (pluginClass == null)
		{
			pluginClass = new AndroidJavaClass(fullClassName);
		}
		return pluginClass != null;
	}

	public static void SendParams(long interval, string title, string message, string ticker, int sound, int vibrate, int lights, string largeIconResource, string smallIconResource, int bgColor)
	{
		try
		{
			if (CheckPlugin())
			{
				pluginClass.CallStatic("SetParams", interval, title, message, ticker, sound, vibrate, lights, largeIconResource, smallIconResource, bgColor, CurrentBundle.identifier);
			}
		}
		catch (Exception ex)
		{
			Debug.Log("foranj manager error " + ex.Message);
		}
	}
}

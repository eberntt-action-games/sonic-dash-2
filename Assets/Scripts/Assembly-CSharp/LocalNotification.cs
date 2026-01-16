using UnityEngine;

internal class LocalNotification
{
	public enum NotificationExecuteMode
	{
		Inexact = 0,
		Exact = 1,
		ExactAndAllowWhileIdle = 2
	}

	private static readonly string fullClassName = "net.agasper.unitynotification.UnityNotificationManager";

	private static readonly string mainActivityClassName = "com.google.firebase.MessagingUnityPlayerActivity";

	private static AndroidJavaClass pluginClass;

	private static bool CheckPlugin()
	{
		if (pluginClass == null)
		{
			pluginClass = new AndroidJavaClass(fullClassName);
		}
		return pluginClass != null;
	}

	public static void SendNotification(int id, long delay, string title, string message, Color32 bgColor, bool sound = true, bool vibrate = true, bool lights = true, string bigIcon = null, NotificationExecuteMode executeMode = NotificationExecuteMode.ExactAndAllowWhileIdle)
	{
		if (CheckPlugin())
		{
			pluginClass.CallStatic("SetNotification", id, delay * 1000, title, message, message, sound ? 1 : 0, vibrate ? 1 : 0, lights ? 1 : 0, bigIcon, "notify_icon_small", bgColor.r * 65536 + bgColor.g * 256 + bgColor.b, (int)executeMode, mainActivityClassName);
		}
	}

	public static void CancelNotification(int id)
	{
		if (CheckPlugin())
		{
			pluginClass.CallStatic("CancelNotification", id);
		}
	}
}

using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Tools;
using UnityEngine;

public class WebGLGateway : MonoBehaviour
{
	private double lastRun;

	private void Awake()
	{
		Object.DontDestroyOnLoad(this);
		SendMsg("started");
		lastRun = (float)Clocks.time - 60f;
	}

	public static void SendMsg(string pMessage, string pReciever = "ForanjEvt")
	{
	}

	private void ExtMessage(string pMsg)
	{
		Debug.Log("message recieved " + pMsg);
		if (Screen.fullScreen)
		{
			Time.timeScale = 1f;
		}
		else if (pMsg == "pause")
		{
			if (!GUIManager.Instance.GetWindow<UISuperFriendly>().IsOpened && !UIBank.instance.gameObject.activeSelf && Player.FBAvailible)
			{
				Player.Current.Save();
				if ((double)Clocks.time - lastRun > 180.0)
				{
					lastRun = Clocks.time;
					GUIManager.Instance.OpenWindow<UISuperFriendly>();
				}
			}
		}
		else if (pMsg == "unpause")
		{
			Time.timeScale = 1f;
		}
	}
}

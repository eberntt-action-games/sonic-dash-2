using System.Collections;
using System.Collections.Generic;
using System.IO;
using Foranj.SDK.Config;
using Foranj.SDK.Tools;
using UnityEngine;

public class RemoteLogger : MonoBehaviour
{
	private bool isEnabled;

	[SerializeField]
	[Tooltip("\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd, \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd")]
	public int maxParams = 10;

	private Queue<string> logs = new Queue<string>();

	private string googleScriptUrl = "http://log.foranj.com:65112/?p={0}&v={1}&i={2}&m={3}";

	private string url;

	private const string warning = "Warning: ";

	private const string error = "Error: ";

	private const string exception = "Exception: ";

	private const string n = "\n";

	private Coroutine logHandleRoutine;

	public void Enable()
	{
		if (!isEnabled)
		{
			isEnabled = true;
			PlayerPrefs.SetInt("remoteLogger", 1);
			Application.RegisterLogCallback(HandleLog);
		}
	}

	public void Disable()
	{
		isEnabled = false;
		PlayerPrefs.SetInt("remoteLogger", 0);
		Application.RegisterLogCallback(null);
		StopAllCoroutines();
	}

	private void Start()
	{
		if (string.IsNullOrEmpty(googleScriptUrl))
		{
			Debug.LogError("Remote Logger - Error: Google Script Url is empty");
		}
		Enable();
	}

	private void HandleLog(string _logString, string _stackTrace, LogType _type)
	{
		string item;
		switch (_type)
		{
		default:
			return;
		case LogType.Exception:
			item = "Exception: " + _logString + "\n" + _stackTrace;
			break;
		case LogType.Error:
			item = "Error: " + _logString + "\n" + _stackTrace;
			break;
		}
		if (!logs.Contains(item))
		{
			logs.Enqueue(item);
			if (logHandleRoutine == null)
			{
				logHandleRoutine = StartCoroutine(WaitForRequest());
			}
		}
	}

	private IEnumerator WaitForRequest()
	{
		yield return new WaitForSeconds(1f);
		WWWForm form = new WWWForm();
		int cnt = 0;
		while (logs.Count > 0)
		{
			int num = ((logs.Count <= maxParams) ? logs.Count : maxParams);
			for (int i = 0; i < num; i++)
			{
				cnt++;
				form.AddField("p" + i, logs.Dequeue());
			}
		}
		if (cnt > 0)
		{
			url = string.Format(googleScriptUrl, BundleManager.platform, CurrentBundle.version, CurrentBundle.identifier, NativeTools.IMEI);
			form.AddField("f", CurrentBundle.fullInfo);
			form.AddField("c", cnt);
			WWW www = new WWW(url, form);
			logHandleRoutine = null;
			yield return www;
			www.Dispose();
		}
		else
		{
			logHandleRoutine = null;
		}
	}

	private string UrlEncode(string instring)
	{
		StringReader stringReader = new StringReader(instring);
		StringWriter stringWriter = new StringWriter();
		for (int num = stringReader.Read(); num != -1; num = stringReader.Read())
		{
			if ((num >= 48 && num <= 57) || (num >= 65 && num <= 90) || (num >= 97 && num <= 122))
			{
				stringWriter.Write((char)num);
			}
			else if (num == 32)
			{
				stringWriter.Write("+");
			}
			else
			{
				stringWriter.Write("%{0:x2}", num);
			}
		}
		return stringWriter.ToString();
	}
}

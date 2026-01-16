using System.Collections;
using Foranj.SDK.GUI;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class TimerInAnimation : MonoBehaviour
{
	[SerializeField]
	private Text timeText;

	[SerializeField]
	private float fullTime = 180f;

	private float currentTime;

	private void StartTimer()
	{
		StopAllCoroutines();
		currentTime = fullTime;
		timeText.text = Clocks.SecToTime(currentTime);
		StartCoroutine(UpdateTimer());
	}

	private IEnumerator UpdateTimer()
	{
		WindowBase parentWindow = GetComponentInParent<WindowBase>();
		while (parentWindow != null && parentWindow.IsOpened)
		{
			yield return new WaitForSeconds(1f);
			currentTime -= 1f;
			timeText.text = Clocks.SecToTime(currentTime);
		}
	}
}

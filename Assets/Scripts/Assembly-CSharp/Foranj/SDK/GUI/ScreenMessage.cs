using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Foranj.SDK.GUI
{
	public class ScreenMessage : MonoBehaviour
	{
		public float timeToFade;

		public float fadeTime;

		private Transform messagesContainer;

		[SerializeField]
		private Text messagePrefab;

		private Queue<Text> onScreenMessagesQueue;

		private const int MAX_MESSAGES = 10;

		public static ScreenMessage Instance { get; private set; }

		private void Awake()
		{
			if (Instance == null)
			{
				Instance = this;
				onScreenMessagesQueue = new Queue<Text>();
				messagesContainer = base.transform;
			}
		}

		public void ShowMessage(string message)
		{
			Text text = Object.Instantiate(messagePrefab);
			onScreenMessagesQueue.Enqueue(text);
			text.transform.parent = messagesContainer;
			text.text = message;
			text.transform.localScale = Vector3.one;
			StartCoroutine(DelayMessageFade(text));
			if (onScreenMessagesQueue.Count > 10)
			{
				Text text2 = onScreenMessagesQueue.Dequeue();
				Object.Destroy(text2.gameObject);
			}
		}

		private IEnumerator DelayMessageFade(Text messageObject)
		{
			yield return new WaitForSeconds(timeToFade);
			if (messageObject != null)
			{
				messageObject.CrossFadeAlpha(0f, fadeTime, true);
			}
			yield return new WaitForSeconds(fadeTime);
			if (messageObject != null)
			{
				onScreenMessagesQueue.Dequeue();
				Object.Destroy(messageObject.gameObject);
			}
		}
	}
}

using System.Collections;
using Foranj.SDK.Quests;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestProgressBar : MonoBehaviour
{
	[SerializeField]
	private Text timeText;

	[SerializeField]
	private Text priceText;

	[SerializeField]
	private MainSlider slider;

	[SerializeField]
	private Button speedUpButton;

	private QuestInfo questInfo;

	private int myIndex = -1;

	private float max;

	private long delta;

	private EntityBoard questManager
	{
		get
		{
			return UIOrdersInterface.questManager;
		}
	}

	public void Init(QuestInfo questInfo, int index)
	{
		this.questInfo = questInfo;
		myIndex = index;
		max = questManager.RejectTime;
		SetProgress(questInfo.time);
		speedUpButton.onClick.RemoveAllListeners();
		speedUpButton.onClick.AddListener(SpeedUp);
		StopCoroutine(UpdateProgress());
		StartCoroutine(UpdateProgress());
	}

	private void SpeedUp()
	{
		questManager.SpeedUp(questInfo);
	}

	private void SetProgress(long _seconds)
	{
		delta = _seconds - Clocks.time;
		timeText.text = Clocks.SecToTime(delta);
		slider.value = (max - (float)delta) / max;
		if (questInfo != null)
		{
			priceText.text = GamePricing.SpeedUpPrice(QuestType.Board, questInfo.time).ToString();
		}
	}

	private IEnumerator UpdateProgress()
	{
		while (delta > 0)
		{
			yield return new WaitForSeconds(1f);
			SetProgress(questInfo.time);
		}
	}

	public void SetActive(bool v)
	{
		base.gameObject.SetActive(v);
	}
}

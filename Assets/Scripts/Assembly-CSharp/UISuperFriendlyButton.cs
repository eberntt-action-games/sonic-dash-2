using System;
using UnityEngine;
using UnityEngine.UI;

public class UISuperFriendlyButton : MonoBehaviour
{
	public Text buttonText;

	public Image doneFlag;

	public Button button;

	public int FBType;

	[SerializeField]
	private Text reward;

	[SerializeField]
	private Text description;

	public void Init(Action<int> onClick, int gemReward, string fbName)
	{
		buttonText.text = fbName;
		description.text = fbName;
		button.onClick.RemoveAllListeners();
		reward.text = gemReward.ToString();
		if (UISuperFriendly.QuestStage < FBType)
		{
			doneFlag.gameObject.SetActive(false);
			button.gameObject.SetActive(true);
			button.onClick.AddListener(delegate
			{
				onClick(FBType);
			});
			description.enabled = false;
		}
		else
		{
			doneFlag.gameObject.SetActive(true);
			description.enabled = true;
			button.gameObject.SetActive(false);
		}
	}
}

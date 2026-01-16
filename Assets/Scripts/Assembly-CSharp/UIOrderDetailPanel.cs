using Foranj.SDK;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.UI;

public class UIOrderDetailPanel : MonoBehaviour
{
	public Text title;

	public GUIList rewardList;

	public GUIList needList;

	public Button sendButton;

	public Button deleteButton;

	[Tooltip("Тег посылка для")]
	[SerializeField]
	private string orderFor;

	[Tooltip("Тег для квестодателя")]
	[SerializeField]
	private string giverTag;

	private QuestInfo _currentQuest;

	public Text ReturnText;

	public Button SpeedUpButton;

	public Text SpeedUpPriceText;

	private EntityBoard questManager
	{
		get
		{
			return UIOrdersInterface.questManager;
		}
	}

	public void SetActive(bool v)
	{
		base.gameObject.SetActive(v);
	}

	private void Awake()
	{
		sendButton.onClick.AddListener(Send);
		deleteButton.onClick.AddListener(Delete);
		SpeedUpButton.onClick.AddListener(SpeedUp);
	}

	private void Delete()
	{
		if (questManager.TryRejectQuest(_currentQuest))
		{
			UIOrdersInterface.Instance.Refresh(_currentQuest);
		}
		else
		{
			SoaringText.instance.Init(Language.Get("questCantSkip"));
		}
	}

	private void Send()
	{
		if (!questManager.IsAvailable)
		{
			SoaringText.instance.Init(Language.Get("flyingship_busy"));
		}
		else
		{
			questManager.TryCompleteQuest(_currentQuest, base.gameObject);
		}
	}

	public void Init(QuestInfo currentQuest)
	{
		_currentQuest = currentQuest;
		title.text = orderFor.Localize() + " " + (giverTag + currentQuest.questGiver).Localize();
		int num = 0;
		rewardList.Clear();
		foreach (QuestReward reward in currentQuest.rewards)
		{
			if (reward != null && (int)reward.visibility < 2 && !(reward.Data == null))
			{
				((ItemPrefab)rewardList.getElement(num++)).Init(reward.itemID, reward.itemCount.ToString());
			}
		}
		needList.Clear();
		num = 0;
		foreach (QuestTask task in currentQuest.tasks)
		{
			if (task != null && !(task.Data == null))
			{
				((UIOrderTaskItem)needList.getElement(num)).Set(num++, task.itemID, Player.Current.Items.ItemCount(task.itemID), task.itemCount, task.Data.icon);
			}
		}
		SetSpeedUpPanelActive(false);
	}

	private void SetSpeedUpPanelActive(bool en)
	{
		SpeedUpButton.transform.parent.gameObject.SetActive(en);
		sendButton.gameObject.SetActive(!en);
	}

	private void SpeedUp()
	{
		questManager.SpeedUp(_currentQuest);
	}
}

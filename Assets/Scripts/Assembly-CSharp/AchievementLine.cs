using System;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.UI;

public class AchievementLine : GUIItem, IPooledScrollPanelItem
{
	public class Info
	{
		public Achievement Achievement;

		public Action CheckDone;

		public Info()
		{
		}

		public Info(Achievement _achievement, Action _checkDone)
		{
			Achievement = _achievement;
			CheckDone = _checkDone;
		}
	}

	[SerializeField]
	private Text achievementTitle;

	[SerializeField]
	private Text achievementDescription;

	public Button takeRewardButton;

	[SerializeField]
	private MainSlider progressSlider;

	[SerializeField]
	private GameObject progressPanel;

	[SerializeField]
	private ItemPrefab rewardItem;

	[SerializeField]
	private Text scoreCount;

	[SerializeField]
	private Image[] medals = new Image[3];

	[SerializeField]
	private Sprite[] medalsSprite = new Sprite[4];

	[SerializeField]
	private Image tickDone;

	public Vector3 myPos;

	public Achievement myAchieve;

	private Action checkDone;

	private TweenScaleMulti tweener;

	private Info data;

	public object Data
	{
		get
		{
			return data;
		}
		set
		{
			data = (Info)value;
		}
	}

	GameObject IPooledScrollPanelItem.gameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	Transform IPooledScrollPanelItem.transform
	{
		get
		{
			return base.transform;
		}
	}

	public void Init(Achievement achieve, Action checkDone)
	{
		myPos = base.transform.position;
		this.checkDone = checkDone;
		myAchieve = achieve;
		achievementTitle.text = achieve.name.Localize();
		try
		{
			achievementDescription.text = string.Format(Language.Get(achieve.name + "_info"), achieve.maxProgress);
		}
		catch
		{
			achievementDescription.text = Language.Get(achieve.name + "_info");
		}
		int level = achieve.level;
		float num = achieve.progress;
		float num2 = achieve.maxProgress;
		if (achieve.RewardDone)
		{
			rewardItem.gameObject.SetActive(false);
			tickDone.enabled = true;
			progressPanel.SetActive(false);
			scoreCount.text = "Max";
			progressSlider.value = 1f;
			takeRewardButton.gameObject.SetActive(false);
		}
		else
		{
			tickDone.enabled = false;
			Item[] reward = myAchieve.levels[achieve.level].reward;
			if (reward != null && reward[0] != null)
			{
				rewardItem.gameObject.SetActive(true);
				rewardItem.Init(reward[0].id, ((int)reward[0].Count <= 1) ? string.Empty : ("+" + reward[0].Count));
			}
			else
			{
				rewardItem.gameObject.SetActive(false);
			}
			if (num >= num2)
			{
				progressPanel.SetActive(false);
				takeRewardButton.gameObject.SetActive(true);
			}
			else
			{
				progressPanel.SetActive(true);
				scoreCount.text = num + "/" + num2;
				progressSlider.value = Mathf.Clamp01(num / num2);
				takeRewardButton.gameObject.SetActive(false);
			}
		}
		Image[] array = medals;
		foreach (Image image in array)
		{
			image.sprite = medalsSprite[3];
		}
		for (int j = 0; j < ((!achieve.RewardDone) ? achieve.level : achieve.levels.Count); j++)
		{
			medals[j].sprite = medalsSprite[j];
		}
	}

	public void TakeRewards()
	{
		Player.Current.Items.EffectDelayBegin();
		myAchieve.GetReward();
		PlayerItems.EffectStack effectStack = Player.Current.Items.EffectDelayEnd();
		foreach (PlayerItems.OnItemUpdateStack item in effectStack.Stack)
		{
			item.Object = rewardItem.gameObject;
			item.Type = DisplayType.Drop;
		}
		Player.Current.Items.EffectDelayExecute(effectStack);
		GUIManager.Instance.GetWindow<UIAchievementInterface>().Close();
	}

	private void Awake()
	{
		tweener = base.gameObject.AddComponent<TweenScaleMulti>();
		tweener.Stages = new Vector3[3]
		{
			Vector3.one * 0.1f,
			Vector3.one * 1.1f,
			Vector3.one
		};
		tweener.duration = 0.2f;
	}

	private void OnEnable()
	{
		tweener.ResetToBeginning();
		tweener.PlayForward();
		takeRewardButton.onClick.AddListener(TakeRewards);
	}

	private void OnDisable()
	{
		takeRewardButton.onClick.RemoveAllListeners();
	}

	public void OnShow()
	{
		if (data != null)
		{
			Init(data.Achievement, data.CheckDone);
		}
	}

	public void OnHide()
	{
	}
}

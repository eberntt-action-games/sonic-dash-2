using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.UI;

public class UIAchievementInterface : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Text doneCount;

	public PooledScrollPanel achievementsPool;

	private List<AchievementLine> allAchievments = new List<AchievementLine>();

	private static UIAchievementInterface instance;

	private List<AchievementLine.Info> sortedList;

	private float currentX;

	private float newval;

	private List<Achievement> achievmentsList
	{
		get
		{
			return AchievementManager.Instance.Achivements;
		}
	}

	public AchievementLine GetLine(Achievement _achievement, bool _autoScroll = false)
	{
		foreach (AchievementLine allAchievment in allAchievments)
		{
			if (allAchievment.myAchieve == _achievement)
			{
				return allAchievment;
			}
		}
		if (!_autoScroll)
		{
			return null;
		}
		achievementsPool.ScrollTo(sortedList.Find((AchievementLine.Info t) => t.Achievement == _achievement));
		foreach (AchievementLine allAchievment2 in allAchievments)
		{
			if (allAchievment2.myAchieve == _achievement)
			{
				return allAchievment2;
			}
		}
		return null;
	}

	private void ShowAll()
	{
		isLoading = true;
		allAchievments.Clear();
		StopAllCoroutines();
		StartCoroutine(LoadItemCoroutine());
	}

	private IEnumerator LoadItemCoroutine()
	{
		doneCount.text = string.Empty;
		int done = 0;
		int total = 0;
		sortedList = new List<AchievementLine.Info>(achievmentsList.Count);
		foreach (Achievement achievments in achievmentsList)
		{
			sortedList.Add(new AchievementLine.Info(achievments, ShowAll));
			done += ((!achievments.RewardDone) ? achievments.level : achievments.levels.Count);
			total += achievments.levels.Count;
		}
		sortedList.Sort((AchievementLine.Info _l, AchievementLine.Info _r) => Achievement.compare(_l.Achievement, _r.Achievement));
		achievementsPool.Set(sortedList);
		doneCount.text = done + "/" + total;
		yield return null;
		StopAllCoroutines();
		LoadAll();
	}

	private void OnItemHide(IPooledScrollPanelItem _pooledScrollPanelItem)
	{
		allAchievments.Remove((AchievementLine)_pooledScrollPanelItem);
	}

	private void OnItemShow(IPooledScrollPanelItem _pooledScrollPanelItem)
	{
		allAchievments.Add((AchievementLine)_pooledScrollPanelItem);
	}

	private void LoadAll()
	{
		isLoading = false;
	}

	private List<int> FirstDone()
	{
		int num = 0;
		List<int> list = new List<int>();
		foreach (Achievement achievments in achievmentsList)
		{
			num += achievments.level;
			if (achievments.done && !achievments.RewardDone && achievments.level < achievments.levels.Count)
			{
				list.Add(achievmentsList.IndexOf(achievments));
			}
		}
		doneCount.text = num + "/" + achievmentsList.Count * 3;
		return list;
	}

	private IEnumerator UpdateScroll(RectTransform rect)
	{
		float duration = AnimationDurationByCount(Mathf.Abs(currentX - newval));
		Debug.Log(duration);
		while (currentX < newval)
		{
			currentX += duration;
			rect.localPosition = new Vector3(0f, currentX, 0f);
			if (currentX >= newval)
			{
				StopAllCoroutines();
			}
			yield return new WaitForSeconds(0.05f);
		}
	}

	private float AnimationDurationByCount(float countToUpdate)
	{
		if (countToUpdate < 200f)
		{
			return 42f;
		}
		if (countToUpdate < 800f)
		{
			return 83f;
		}
		return 124f;
	}

	private void CloseWindow()
	{
		Close();
	}

	protected override void Awake()
	{
		instance = this;
		closeButton.onClick.AddListener(CloseWindow);
		achievementsPool.OnItemShow += OnItemShow;
		achievementsPool.OnItemHide += OnItemHide;
		base.Awake();
	}

	public override void OnOpen()
	{
		instance.gameObject.SetActive(true);
		instance.ShowAll();
	}

	public override void OnClose()
	{
		allAchievments.Clear();
	}

	protected override bool TryOpen()
	{
		if (Player.Current.Achievements.IsUnlocked)
		{
			return true;
		}
		Player.Current.Achievements.ShowUnlockMessage();
		return false;
	}
}

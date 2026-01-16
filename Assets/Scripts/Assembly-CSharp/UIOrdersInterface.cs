using System;
using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.UI;

public class UIOrdersInterface : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private GUIList orderList;

	[SerializeField]
	private UIQuestProgressBar timerPanel;

	public UIOrderDetailPanel detailPanel;

	public static UIOrdersInterface Instance;

	private int selected = -1;

	public static EntityBoard questManager { get; private set; }

	private static QuestInfo[] questList
	{
		get
		{
			return questManager.Tasks;
		}
	}

	public static event Action OnAllItemsLoad;

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
		closeButton.onClick.AddListener(base.Close);
	}

	protected override bool TryOpen()
	{
		int num = ((questManager.Station != null) ? questManager.Station.GetUnlockLevel() : 0);
		if (Player.Current.level < num)
		{
			SoaringText.instance.Init(num, 1f);
			return false;
		}
		return !questManager.TakeRewards();
	}

	public override bool Open(EntityBase _entity)
	{
		questManager = _entity as EntityBoard;
		if (questManager == null)
		{
			return false;
		}
		if (Open())
		{
			questManager.OnGenerateTasks += Refresh;
			questManager.OnQuestComplete += Refresh;
			return true;
		}
		return false;
	}

	public override void OnOpen()
	{
		StartCoroutine(Load(-1));
		base.OnOpen();
	}

	public override void OnClose()
	{
		if (questManager != null)
		{
			questManager.OnGenerateTasks -= Refresh;
			questManager.OnQuestComplete -= Refresh;
		}
		timerPanel.SetActive(false);
		detailPanel.SetActive(false);
		orderList.Clear();
		base.OnClose();
	}

	private void Refresh(EntityBoard _entityBoard, QuestInfo _questInfo)
	{
		Close();
	}

	private void Refresh(EntityBoard _entityBoard)
	{
		Refresh(questList.Get(selected));
	}

	public void Refresh(QuestInfo questInfo)
	{
		selected = -1;
		int currentIndex = questList.IndexOf(questInfo);
		StartCoroutine(Load(currentIndex));
	}

	private void LoadAll()
	{
		isLoading = false;
		UIOrdersInterface.OnAllItemsLoad.Execute();
	}

	private IEnumerator Load(int currentIndex)
	{
		isLoading = true;
		orderList.Clear();
		int i = 0;
		while (i < questList.Length)
		{
			UIOrderItem item = (UIOrderItem)orderList.getElement(i);
			item.Set(questList.Get(i), string.Empty);
			item.index = i;
			i++;
			yield return new WaitForSeconds(0.01f / (float)questList.Length);
		}
		LoadAll();
		SelectOrder(currentIndex);
	}

	private int CurrentOrder()
	{
		int num = -1;
		for (int i = 0; i < questList.Length; i++)
		{
			QuestInfo questInfo = questList[i];
			if (questInfo.time <= 0)
			{
				if (num == -1)
				{
					num = i;
				}
				if (questInfo.ready)
				{
					return i;
				}
			}
		}
		return (num >= 0) ? num : 0;
	}

	private void SetAnimation(int index)
	{
		for (int i = 0; i < orderList.count; i++)
		{
			((UIOrderItem)orderList[i]).SetAnimation(i == index);
		}
	}

	public void SelectOrder(QuestInfo _quest)
	{
		SelectOrder(questList.IndexOf(_quest));
	}

	public void SelectOrder(int index)
	{
		if (index < 0)
		{
			index = CurrentOrder();
		}
		if (index == selected && !questList.IsInRange(index))
		{
			return;
		}
		QuestInfo questInfo = questList.Get(index);
		if (questInfo != null)
		{
			selected = index;
			if (questInfo.time <= 0)
			{
				ShowDetail(questInfo);
			}
			else
			{
				ShowTimer(questInfo, index);
			}
			SetAnimation(index);
		}
	}

	private void ShowDetail(QuestInfo currentQuest)
	{
		timerPanel.SetActive(false);
		detailPanel.SetActive(true);
		detailPanel.Init(currentQuest);
	}

	private void ShowTimer(QuestInfo currentQuest, int index)
	{
		timerPanel.SetActive(true);
		detailPanel.SetActive(false);
		timerPanel.Init(currentQuest, index);
	}
}

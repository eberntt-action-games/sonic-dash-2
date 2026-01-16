using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using UnityEngine;

public class UIActiveQuest : MonoBehaviour
{
	[SerializeField]
	private GUIList questGuiList;

	private List<QuestData> _newtList = new List<QuestData>();

	public static UIActiveQuest instance;

	public GUIList QuestGuiList
	{
		get
		{
			return questGuiList;
		}
	}

	private void Awake()
	{
		instance = this;
		Player.OnBeforeLoad += PlayerOnOnBeforeLoad;
		Player.OnAfterLoaded += Player_OnAfterLoaded;
		Player.OnActiveChanged += PlayerOnOnAfterLoaded;
		GUIManager.OnWindowOpened += GUIManager_OnWindowOpened;
		GUIManager.OnWindowClosed += GUIManager_OnWindowClosed;
		CBQuestManager.OnQuestPending += CBQuestManager_OnQuestPending;
		CBQuestManager.OnQuestBegin += CbQuestManagerOnOnQuestBegin;
		CBQuestManager.OnQuestComplete += CBQuestManager_OnQuestComplete;
		CBQuestManager.OnQuestStage += CBQuestManager_OnQuestStage;
	}

	private void PlayerOnOnBeforeLoad(Player _player, bool _b)
	{
		for (int num = questGuiList.count - 1; num >= 0; num--)
		{
			((UiActiveQuestButton)questGuiList[num]).DisableObject();
		}
		_newtList.Clear();
	}

	private void GUIManager_OnWindowClosed(WindowBase obj = null)
	{
		if (!questGuiList.gameObject.activeSelf && !GUIManager.Instance.AnyWindowsOpened(true, true) && (!(obj != null) || !obj.Settings.IsSecondary()) && Player.Active.IsCurrent())
		{
			questGuiList.gameObject.SetActive(true);
		}
	}

	private void GUIManager_OnWindowOpened(WindowBase obj = null)
	{
		if (questGuiList.gameObject.activeSelf && GUIManager.Instance.AnyWindowsOpened() && (!(obj != null) || !obj.Settings.IsSecondary()))
		{
			questGuiList.gameObject.SetActive(false);
		}
	}

	private void PlayerOnOnAfterLoaded(Player player)
	{
		if (player.IsCurrent())
		{
			GUIManager_OnWindowClosed();
		}
		else
		{
			GUIManager_OnWindowOpened();
		}
	}

	private void Player_OnAfterLoaded(Player arg1, bool arg2)
	{
		if (arg1.IsCurrent())
		{
			_newtList.Clear();
			Reset();
		}
		else
		{
			questGuiList.gameObject.SetActive(false);
		}
	}

	private void CBQuestManager_OnQuestStage(QuestActionsOrder questActionsOrder, QuestActions arg2)
	{
		Reset();
	}

	private void CBQuestManager_OnQuestComplete(QuestActionsOrder questActionsOrder)
	{
		if (questActionsOrder != null)
		{
			foreach (UiActiveQuestButton entry in questGuiList.entries)
			{
				if (entry != null && entry.QuestActionsOrder != null && entry.QuestActionsOrder.Equals(questActionsOrder))
				{
					entry.HideAnim();
					return;
				}
			}
		}
		Reset(questActionsOrder);
	}

	private void CBQuestManager_OnQuestPending(QuestData obj)
	{
		Reset(obj.Order);
	}

	private void CbQuestManagerOnOnQuestBegin(QuestActionsOrder questActionsOrder)
	{
		if (!(Time.timeSinceLevelLoad < 5f))
		{
			if (!questActionsOrder.IsLoaded)
			{
				_newtList.AddOnce(questActionsOrder.OwnerQuest);
			}
			Reset();
		}
	}

	public void Reset(QuestActionsOrder current = null)
	{
		int num = 0;
		for (num = questGuiList.count - 1; num >= 0; num--)
		{
			((UiActiveQuestButton)questGuiList[num]).DisableObject();
		}
		questGuiList.Clear();
		List<QuestActionsOrder> list = new List<QuestActionsOrder>();
		CBQuestManager.QuestList[] allQuests = Player.Current.Quests.AllQuests;
		CBQuestManager.QuestList[] array = allQuests;
		foreach (CBQuestManager.QuestList questList in array)
		{
			list.AddRange(questList.GetCurrents());
		}
		num = 0;
		foreach (QuestActionsOrder item in list)
		{
			if (item.Active == null)
			{
				continue;
			}
			bool flag;
			switch (item.Active.WindowStatus)
			{
			case QuestActions.QuestWindowStatus.ForcedHidden:
				flag = false;
				break;
			case QuestActions.QuestWindowStatus.ForcedVisible:
				flag = true;
				break;
			default:
				flag = item.Active.IsConditionalStage;
				break;
			}
			if (flag)
			{
				bool isNew = false;
				if (_newtList != null)
				{
					isNew = _newtList.Contains(item.OwnerQuest);
				}
				((UiActiveQuestButton)questGuiList.getElement(num++)).Init(item, isNew);
			}
		}
	}

	public static void ResetList()
	{
		instance.Reset();
	}

	public void RemoveFromNew(QuestData order)
	{
		_newtList.Remove(order);
	}
}

using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class UiActiveQuestButton : GUIItem
{
	[SerializeField]
	private Image image;

	[SerializeField]
	private Button button;

	[SerializeField]
	private ResourceIndicator indicatorDone;

	[SerializeField]
	private ResourceIndicator indicatorUpdate;

	[SerializeField]
	private GameObject indicatorNew;

	[SerializeField]
	private GameObject shine;

	[SerializeField]
	private Animator anim;

	public UIActiveQuest Owner;

	private QuestActionsOrder __questActionsOrder;

	private bool isInitialized;

	private bool isShown;

	public QuestActionsOrder QuestActionsOrder
	{
		get
		{
			return __questActionsOrder;
		}
		set
		{
			if (!object.ReferenceEquals(__questActionsOrder, value))
			{
				if (__questActionsOrder != null)
				{
					__questActionsOrder.OnStartEvent -= StateChanged;
					__questActionsOrder.OnStopEvent -= Complete;
					CBQuestManager.OnQuestUpdateProgress -= OnQuestUpdated;
					CBQuestManager.OnQuestClaimed -= Complete;
				}
				__questActionsOrder = value;
				if (__questActionsOrder != null)
				{
					__questActionsOrder.OnStartEvent += StateChanged;
					__questActionsOrder.OnStopEvent += Complete;
					CBQuestManager.OnQuestUpdateProgress += OnQuestUpdated;
					CBQuestManager.OnQuestClaimed += Complete;
				}
			}
		}
	}

	private bool isClickable
	{
		get
		{
			return button.interactable;
		}
		set
		{
			button.interactable = value;
		}
	}

	public void Init(QuestActionsOrder _questActionsOrder, bool _isNew)
	{
		QuestActionsOrder = _questActionsOrder;
		isInitialized = true;
		isClickable = true;
		HideAllIndicators();
		image.sprite = _questActionsOrder.OwnerQuest.icon;
		if (IsComplete())
		{
			ShowDone();
		}
		else if (_isNew)
		{
			ShowNew();
		}
		isShown = IsIconVisible();
		if (isShown)
		{
			anim.Play("New");
			return;
		}
		anim.Play("Default");
		base.gameObject.SetActive(false);
	}

	private void HideAllIndicators()
	{
		indicatorNew.SetActive(false);
		shine.SetActive(false);
		indicatorDone.gameObject.SetActive(false);
		indicatorUpdate.gameObject.SetActive(false);
	}

	private void HideIndicators()
	{
		indicatorUpdate.gameObject.SetActive(false);
		if (indicatorNew.activeSelf)
		{
			indicatorNew.SetActive(false);
			UIActiveQuest.instance.RemoveFromNew(QuestActionsOrder.OwnerQuest);
		}
	}

	private void ShowDone()
	{
		HideIndicators();
		shine.SetActive(true);
		indicatorDone.gameObject.SetActive(true);
		indicatorDone.FinalPulseAnimation(0.5f);
	}

	private void ShowUpdate()
	{
		if (indicatorNew.activeSelf)
		{
			indicatorNew.SetActive(false);
			UIActiveQuest.instance.RemoveFromNew(QuestActionsOrder.OwnerQuest);
		}
		indicatorDone.gameObject.SetActive(false);
		indicatorUpdate.gameObject.SetActive(true);
		indicatorUpdate.FinalPulseAnimation(0.5f);
	}

	private void ShowNew()
	{
		indicatorNew.SetActive(true);
	}

	private bool IsComplete()
	{
		List<QuestActions> acts = QuestActionsOrder.Acts;
		foreach (QuestActions item in acts)
		{
			List<QuestActions.Objective> objectives = item.GetObjectives();
			foreach (QuestActions.Objective item2 in objectives)
			{
				if (!item2.IsComplete)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void Awake()
	{
		button.onClick.AddListener(delegate
		{
			if (QuestActionsOrder == null)
			{
				Complete();
			}
			else
			{
				HideIndicators();
				QuestsInterface.Show(QuestActionsOrder);
			}
		});
	}

	private void OnEnable()
	{
		if (isInitialized && QuestActionsOrder == null)
		{
			if (!HideAnim())
			{
				DisableObject();
			}
		}
		else if (!isShown)
		{
			isShown = true;
			anim.Play("New");
		}
	}

	private void OnDestroy()
	{
		QuestActionsOrder = null;
		CBQuestManager.OnQuestUpdateProgress -= OnQuestUpdated;
	}

	private bool IsIconVisible()
	{
		if (QuestActionsOrder == null || QuestActionsOrder.Active == null)
		{
			return false;
		}
		return QuestActionsOrder.Active.IsVisible();
	}

	private bool IsHiddenQuest()
	{
		if (QuestActionsOrder == null)
		{
			return true;
		}
		foreach (QuestActions act in QuestActionsOrder.Acts)
		{
			if (act.IsVisible())
			{
				return false;
			}
		}
		return true;
	}

	private void StateChanged(QuestActions _questActions)
	{
		base.gameObject.SetActive(IsIconVisible());
	}

	private void OnQuestUpdated(QuestActions _quest, QuestLogic _logic)
	{
		if (QuestActionsOrder == null)
		{
			Debug.LogError("Quest Button ( " + base.name + " ) is subscribed even though quest does not exists");
			DisableObject();
		}
		else if (!(QuestActionsOrder.Active != _quest))
		{
			if (IsComplete())
			{
				ShowDone();
			}
			else
			{
				ShowUpdate();
			}
		}
	}

	private void Complete(QuestData _questData, List<Item> _items)
	{
		if (QuestActionsOrder.OwnerQuest == _questData)
		{
			Complete();
		}
	}

	private void Complete()
	{
		ShowDone();
		QuestActionsOrder = null;
		isClickable = false;
		base.gameObject.SetActive(true);
		if (IsHiddenQuest() || !HideAnim())
		{
			DisableObject();
		}
	}

	public void DisableObject()
	{
		CBQuestManager.OnQuestUpdateProgress -= OnQuestUpdated;
		CBQuestManager.OnQuestClaimed -= Complete;
		isInitialized = false;
		isShown = false;
		QuestActionsOrder = null;
		HideAllIndicators();
		base.gameObject.SetActive(false);
	}

	public bool HideAnim()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return false;
		}
		isClickable = false;
		anim.Play("Hide");
		return true;
	}

	public void HideAnimEnd()
	{
		ClickerObjectBase.PlayPuff(GameCamera.instance.ScreenPointToNavCoord(RectTransformUtility.WorldToScreenPoint(HUD.Camera, base.transform.position), GameCamera.CameraActive));
		DisableObject();
	}
}

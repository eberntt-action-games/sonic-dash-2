using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class QuestsInterface : WindowBase
{
	[SerializeField]
	private Text titleText;

	[SerializeField]
	private Text descriptionText;

	[SerializeField]
	private GUIList rewardsItem;

	public GUIList questItem;

	[SerializeField]
	private Button takeRewardButton;

	[SerializeField]
	private Button closeButton;

	private bool _isSkip = true;

	private EntityBase speakerMob;

	private static QuestsInterface _wnd;

	private QuestActionsOrder _questActionsOrder;

	[SerializeField]
	private float animDelay = 8f;

	[SerializeField]
	private GameObject defaultMob;

	public GameObject mobParent;

	private List<GameObject> allMobs = new List<GameObject>();

	private Coroutine animationRoutine;

	public override void OnOpen()
	{
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		base.OnOpen();
	}

	public override void OnClose()
	{
		closeButton.onClick.RemoveAllListeners();
		takeRewardButton.onClick.RemoveAllListeners();
		base.OnClose();
	}

	internal static void Show(QuestActionsOrder _questActionsOrder, bool isSkip = true)
	{
		if (!(_questActionsOrder == null) && !(_questActionsOrder.OwnerQuest == null))
		{
			_wnd = GUIManager.Instance.GetWindow<QuestsInterface>();
			_wnd.Open();
			if (_wnd.IsOpened)
			{
				_wnd.LoadData(_questActionsOrder, isSkip);
			}
		}
	}

	private IEnumerator IenumeratorLoad(QuestActionsOrder questActionsOrder)
	{
		_questActionsOrder = questActionsOrder;
		QuestData questData = _questActionsOrder.OwnerQuest;
		titleText.text = questData.Title;
		descriptionText.text = questData.Description;
		yield return null;
		int i = 0;
		questItem.Clear();
		List<QuestActions> stages = _questActionsOrder.Acts;
		bool allDone = true;
		int skipPrice = 0;
		List<QuestActions.Objective> skipList = new List<QuestActions.Objective>();
		foreach (QuestActions stage in stages)
		{
			List<QuestActions.Objective> objective = stage.GetObjectives();
			foreach (QuestActions.Objective obj in objective)
			{
				((QuestLine)questItem.getElement(i++)).Init(obj);
				if (!obj.IsComplete)
				{
					allDone = false;
					skipList.Add(obj);
					skipPrice += obj.ScalePrice(3);
				}
				yield return null;
			}
		}
		takeRewardButton.GetComponentInChildren<Text>().text = ((!allDone) ? "Ok" : Language.Get("take_reward"));
		takeRewardButton.onClick.AddListener(delegate
		{
			Close();
			if (_isSkip && allDone)
			{
				GetReward();
			}
		});
		SetRewardItems(questActionsOrder.Active.GetReward());
	}

	private void LoadData(QuestActionsOrder questActionsOrder, bool isSkip)
	{
		StopAllCoroutines();
		_isSkip = isSkip;
		StartCoroutine(IenumeratorLoad(questActionsOrder));
		ShowMob(questActionsOrder.OwnerQuest.GiverPrefab);
	}

	private void SetRewardItems(IList<Item> items)
	{
		int num = 0;
		rewardsItem.Clear();
		IEnumerator<Item> enumerator = items.GetEnumerator();
		while (enumerator.MoveNext())
		{
			(rewardsItem.getElement(num++) as ItemPrefab).Init(enumerator.Current.id, enumerator.Current.Count.ToString());
		}
	}

	private void GetReward()
	{
		Player.Current.Quests.GetReward(_questActionsOrder);
	}

	public void ShowMob(GameObject entityCustomer)
	{
		if (entityCustomer == null)
		{
			entityCustomer = defaultMob;
		}
		ShowMobsPrefab(entityCustomer);
	}

	private void HideMobsPrefabs()
	{
		foreach (GameObject allMob in allMobs)
		{
			allMob.SetActive(false);
		}
	}

	private void SetMob(GameObject mob)
	{
		defaultMob = mob;
	}

	private void ShowMobsPrefab(GameObject prefab)
	{
		HideMobsPrefabs();
		foreach (GameObject allMob in allMobs)
		{
			if (prefab.name.Contains(allMob.name) || allMob.name.Contains(prefab.name))
			{
				allMob.gameObject.SetActive(true);
				StartClickerAnim(allMob);
				return;
			}
		}
		SetMobsPrefab(prefab);
	}

	private void SetMobsPrefab(GameObject prefab)
	{
		GameObject gameObject = Object.Instantiate(prefab);
		gameObject.name = gameObject.name.Replace("(Clone)", string.Empty);
		allMobs.Add(gameObject);
		UnitAppearance component = gameObject.GetComponent<UnitAppearance>();
		if (component != null)
		{
			component.enabled = false;
		}
		Billboard component2 = gameObject.GetComponent<Billboard>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		YardUnit component3 = gameObject.GetComponent<YardUnit>();
		if (component3 != null)
		{
			component3.enabled = false;
		}
		BoxCollider component4 = gameObject.GetComponent<BoxCollider>();
		if (component4 != null)
		{
			component4.enabled = false;
		}
		ClickerObject component5 = gameObject.GetComponent<ClickerObject>();
		if (component5 != null)
		{
			component5.enabled = false;
		}
		gameObject.gameObject.layer = 5;
		gameObject.transform.SetParent(mobParent.transform);
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
		gameObject.layer = 5;
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			transform.gameObject.layer = 5;
		}
		gameObject.SetActive(false);
		gameObject.transform.SetParent(mobParent.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
		gameObject.SetActive(true);
		allMobs.Add(gameObject);
		StartClickerAnim(gameObject);
	}

	private void StartClickerAnim(GameObject clicker)
	{
		UnitAppearance.StartAnimationLoop(clicker.GetComponent<UnitAppearance>(), this, ref animationRoutine);
	}
}

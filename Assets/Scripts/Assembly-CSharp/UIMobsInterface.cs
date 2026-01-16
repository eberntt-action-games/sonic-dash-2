using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.UI;

public class UIMobsInterface : WindowBase
{
	[SerializeField]
	private GroupLayoutPool taskItems;

	[SerializeField]
	private GUIList rewardItems;

	public Button waitButton;

	public Button noButton;

	private EntityNPC _entityCustomer;

	private List<Item> _needs;

	public GameObject needs;

	[SerializeField]
	private Text bubbleText;

	[SerializeField]
	private Text bonusText;

	private bool didSell;

	private Vector2 startPosition;

	[SerializeField]
	private float animDelay = 8f;

	private Coroutine animRoutine;

	private List<GameObject> allMobs = new List<GameObject>();

	public GameObject mobParent;

	private void ReciepeDragStart(int itemId)
	{
		startPosition = Input.mousePosition;
	}

	private void ReciepeDragEnd(int _receipeId, bool _isCanceled)
	{
		if (Vector2.Distance(startPosition, Input.mousePosition) > 0f)
		{
			OnRecieptEnter();
		}
	}

	private void OnRecieptEnter()
	{
		TrySell();
	}

	private void TrySell()
	{
		if (_entityCustomer == null || _entityCustomer.Quest == null || (!_entityCustomer.Quest.IsBuyable && !_entityCustomer.Quest.ready))
		{
			return;
		}
		Payment.Pay(_needs, StatisticTag.RECIPE, delegate
		{
			if (_entityCustomer != null && _entityCustomer.TryCompleteQuest())
			{
				didSell = true;
				Close();
			}
			else
			{
				didSell = false;
			}
		}, null, _entityCustomer.ViewGameObject);
	}

	private void StartClickerAnim(GameObject clicker)
	{
		UnitAppearance.StartAnimationLoop(clicker.GetComponent<UnitAppearance>(), this, ref animRoutine);
	}

	private void HideMobsPrefabs()
	{
		foreach (GameObject allMob in allMobs)
		{
			allMob.SetActive(false);
		}
	}

	private void ShowMobsPrefab(GameObject prefab)
	{
		HideMobsPrefabs();
		foreach (GameObject allMob in allMobs)
		{
			if (_entityCustomer.EntityData.name == allMob.name)
			{
				allMob.SetActive(true);
				StartClickerAnim(allMob);
				return;
			}
		}
		SetMobsPrefab(prefab);
	}

	private void SetMobsPrefab(GameObject prefab)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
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
		gameObject.name = _entityCustomer.EntityData.name;
		gameObject.transform.SetParent(mobParent.transform);
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
		gameObject.layer = 5;
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			transform.gameObject.layer = 5;
		}
		SkeletonHandle component6 = gameObject.GetComponent<SkeletonHandle>();
		if (component6 != null)
		{
			component6.Init(_entityCustomer, _entityCustomer.EntityData);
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

	public void ShowMob(GameObject entityCustomer)
	{
		mobParent.SetActive(true);
		ShowMobsPrefab(entityCustomer);
	}

	private void ShowItem()
	{
		Close();
		Item item = ((_needs == null || _needs.Count <= 0) ? null : _needs[0]);
		if (item == null)
		{
			return;
		}
		List<Extensions.Producer> producers = item.GetProducers(Extensions.ProducerType.Entity | Extensions.ProducerType.Clicker | Extensions.ProducerType.NPC | Extensions.ProducerType.Achievement | Extensions.ProducerType.Port | Extensions.ProducerType.Camelcade);
		if (producers.Count > 0)
		{
			List<GameObject> list = new List<GameObject>();
			foreach (Extensions.Producer item2 in producers)
			{
				list.Add(item2.Object);
			}
			if (list.Count > 0)
			{
				GameCamera.instance.ShowObject(GameCamera.instance.FindNearest(list).transform);
			}
			return;
		}
		int[] producers2 = ClickerManager.Instance.GetProducer(item.id);
		if (producers2.Length > 0)
		{
			ClickerManager.PrefabGroup clickerGroup = ClickerManager.Instance.temps.Find((ClickerManager.PrefabGroup x) => producers2.Contains(x.Index));
			StartCoroutine(ClickerManager.Instance.ShowAppearTimer(clickerGroup));
			return;
		}
		List<EntityData> producerTypes = item.GetProducerTypes();
		if (producerTypes.Count > 0)
		{
			ShopWindow.Show(producerTypes[0]);
		}
		else
		{
			if (_entityCustomer.Quest == null || _entityCustomer.Quest.IsSkipable || _entityCustomer.Quest.IsBuyable || Player.Current.Items.ItemCount(item.id) > 0)
			{
				return;
			}
			foreach (TaskData entry in TaskDatabase.instance.entries)
			{
				foreach (PremadeQuest premadeQuest in entry.PremadeQuests)
				{
					if (Player.Current.Tasks.QuestIsComplete(premadeQuest) || !premadeQuest.rewards.Contains((QuestReward t) => t.itemID == item.id))
					{
						continue;
					}
					return;
				}
			}
			Debug.LogError("Spawned " + item.name + " since player can't recieve it anymore.");
			ItemObject itemObject = ItemObject.Create(item, AreaManager.instance.AreasUnlocked.GetRandom().ZoneBorder.GetRandomPoint());
			GameCamera.instance.ShowObject(itemObject.transform);
		}
	}

	private void CancelQuest()
	{
		_entityCustomer.TryRejectQuest();
		Close();
	}

	public override void OnOpen()
	{
		didSell = false;
		UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Combine(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Combine(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
		waitButton.gameObject.SetActive(true);
		waitButton.onClick.AddListener(base.Close);
		noButton.onClick.AddListener(CancelQuest);
		bubbleText.transform.parent.gameObject.SetActive(true);
		mobParent.transform.parent.gameObject.SetActive(true);
	}

	public override void OnClose()
	{
		if (_entityCustomer != null)
		{
			_entityCustomer.Unpause(!didSell);
		}
		UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Remove(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
		HideMobsPrefabs();
		StopAllCoroutines();
		FloatingGUI.Hide(base.gameObject);
		waitButton.onClick.RemoveAllListeners();
		noButton.onClick.RemoveAllListeners();
		waitButton.gameObject.SetActive(false);
		noButton.gameObject.SetActive(false);
		bubbleText.transform.parent.gameObject.SetActive(false);
		mobParent.transform.parent.gameObject.SetActive(false);
	}

	public static void Show(EntityCitizen entity)
	{
		UIMobsInterface window = GUIManager.Instance.GetWindow<UIMobsInterface>();
		window.Open();
		if (window.IsOpened)
		{
			window.Init(entity);
		}
	}

	public override bool Open(EntityBase _entity)
	{
		EntityNPC entityNPC = _entity as EntityNPC;
		if (entityNPC == null || entityNPC.Quest == null)
		{
			return false;
		}
		entityNPC.Pause();
		if (Open())
		{
			Init(entityNPC);
			return true;
		}
		return false;
	}

	private IEnumerator InitTask(IList<QuestTask> tasks, bool _isActive = true)
	{
		int i = 0;
		_needs = new List<Item>();
		foreach (QuestTask task in tasks)
		{
			DragItemPrefab component = taskItems.getElement(i, true).GetComponent<DragItemPrefab>();
			component.Init(task.itemID, Player.Current.Items.ItemCount(task.itemID), task.itemCount);
			component.SetActive(_isActive);
			_needs.Add(new Item(task.itemID, task.itemCount));
			i++;
		}
		yield return null;
	}

	private void Init(EntityNPC entity)
	{
		_entityCustomer = entity;
		bool isActive = true;
		bool flag = true;
		if (_entityCustomer.Quest != null)
		{
			isActive = _entityCustomer.Quest.ready || _entityCustomer.Quest.IsBuyable;
		}
		bonusText.transform.parent.gameObject.SetActive(false);
		needs.SetActive(true);
		rewardItems.gameObject.SetActive(true);
		noButton.gameObject.SetActive(_entityCustomer.Quest == null || _entityCustomer.Quest.IsSkipable);
		bubbleText.text = Language.Get("mob_rewards");
		StopAllCoroutines();
		StartCoroutine(InitTask(entity.Quest.tasks, isActive));
		StartCoroutine(InitReward(entity.Quest.rewards));
		entity.MoveStop();
	}

	private IEnumerator InitReward(IList<QuestReward> rewards)
	{
		rewardItems.Clear();
		int i = 0;
		foreach (QuestReward reward in rewards)
		{
			if (reward.visibility != QuestRewardVisibility.Hidden)
			{
				ItemPrefab itemPrefab = (ItemPrefab)rewardItems.getElement(i);
				itemPrefab.Init(reward.itemID, reward.itemCount.ToString());
				i++;
			}
		}
		yield return null;
		ShowMob(_entityCustomer.EntityData.prefab);
	}
}

using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.UI;

public class UIFeedMermaid : WindowBase
{
	[SerializeField]
	private DragItemPrefab item;

	[SerializeField]
	private Button waitButton;

	private EntityCutsceneMermaid _mermaid;

	[SerializeField]
	private float animDelay = 8f;

	private Coroutine animRoutine;

	private List<GameObject> allMobs = new List<GameObject>();

	public GameObject mobParent;

	private Vector2 startPosition;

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
			if (_mermaid.EntityData.name == allMob.name)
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
		gameObject.name = _mermaid.EntityData.name;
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
			component6.Init(_mermaid, _mermaid.EntityData);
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

	public override bool Open(EntityBase _entity)
	{
		_mermaid = _entity as EntityCutsceneMermaid;
		if (_mermaid == null || _mermaid.Quest == null)
		{
			return false;
		}
		if (Open())
		{
			Init(_mermaid);
			return true;
		}
		return false;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		GameCamera.instance.Zoom(GameCamera.ZoomLevel.Close);
		UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Combine(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Combine(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
		mobParent.transform.parent.gameObject.SetActive(true);
		waitButton.gameObject.SetActive(true);
	}

	public override void OnClose()
	{
		base.OnClose();
		UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Remove(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
		mobParent.transform.parent.gameObject.SetActive(false);
		waitButton.onClick.RemoveAllListeners();
		waitButton.gameObject.SetActive(false);
		HideMobsPrefabs();
	}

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
		if (!_mermaid.Quest.IsBuyable && !_mermaid.Quest.ready)
		{
			return;
		}
		Payment.Pay(_mermaid.Quest.tasks.ToItems(), StatisticTag.RECIPE, delegate
		{
			if (_mermaid != null)
			{
				_mermaid.CompleteQuest();
				Close();
			}
		}, null, _mermaid.ViewGameObject);
	}

	private void Init(EntityCutsceneMermaid mermaid)
	{
		QuestTask questTask = mermaid.Quest.tasks[0];
		item.Init(questTask.itemID, Player.Current.Items.ItemCount(questTask.itemID), questTask.itemCount);
		item.gameObject.SetActive(true);
		bool active = mermaid.Quest.ready || mermaid.Quest.IsBuyable;
		item.SetActive(active);
		ShowMob(_mermaid.EntityData.prefab);
		waitButton.onClick.AddListener(base.Close);
	}
}

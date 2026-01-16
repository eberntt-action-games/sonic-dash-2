using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIShopInTouristZoneInterface : WindowBase
{
	[SerializeField]
	private Text timeText;

	[SerializeField]
	private GroupLayoutPool taskItems;

	[SerializeField]
	private Image mobImage;

	[SerializeField]
	private GameObject myPrefab;

	[SerializeField]
	private Animator arrowAnimator;

	public float animDelay = 8f;

	private EntityNPC entityCustomer;

	private List<Item> needs;

	private Vector2 startPosition;

	private List<GameObject> allMobs = new List<GameObject>();

	private void CancelQuest()
	{
		if (entityCustomer.TryRejectQuest())
		{
			Close();
		}
	}

	private void WaitQuest()
	{
		Close();
	}

	public override void OnOpen()
	{
		UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Combine(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Combine(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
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
		Payment.Pay(needs, StatisticTag.RECIPE, CompleteQuest, null, entityCustomer.ViewGameObject);
	}

	private void CompleteQuest()
	{
		if (entityCustomer.TryCompleteQuest())
		{
			Close();
		}
	}

	public override void OnClose()
	{
		UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Remove(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
		HideMobsPrefabs();
		StopAllCoroutines();
	}

	public static void Show(EntityNPC entity)
	{
		UIShopInTouristZoneInterface window = GUIManager.Instance.GetWindow<UIShopInTouristZoneInterface>();
		window.Open();
		if (window.IsOpened)
		{
			window.Init(entity);
		}
	}

	private IEnumerator InitTask(IList<QuestTask> tasks)
	{
		int i = 0;
		needs = new List<Item>();
		foreach (QuestTask task in tasks)
		{
			DragItemPrefab component = taskItems.getElement(i, true).GetComponent<DragItemPrefab>();
			component.Init(task.itemID, Player.Current.Items.ItemCount(task.itemID), task.itemCount, false);
			needs.Add(new Item(task.itemID, task.itemCount));
			i++;
		}
		yield return new WaitForSeconds(0.05f);
	}

	private void HideMobsPrefabs()
	{
		foreach (GameObject allMob in allMobs)
		{
			allMob.transform.parent.gameObject.SetActive(false);
		}
	}

	private void ShowMobsPrefab(GameObject prefab)
	{
		HideMobsPrefabs();
		foreach (GameObject allMob in allMobs)
		{
			if (prefab.name.Contains(allMob.name))
			{
				allMob.transform.parent.gameObject.SetActive(true);
				StartAnim(allMob.GetComponent<Animator>());
				return;
			}
		}
		SetMobsPrefab(prefab);
	}

	private void SetMobsPrefab(GameObject prefab)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		gameObject.GetComponent<Billboard>().enabled = false;
		gameObject.GetComponent<UnitAppearance>().enabled = false;
		SpriteRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SpriteRenderer>();
		SpriteRenderer[] array = componentsInChildren;
		foreach (SpriteRenderer spriteRenderer in array)
		{
			spriteRenderer.gameObject.layer = 5;
		}
		GameObject gameObject2 = gameObject.GetComponentInChildren<Animator>().gameObject;
		allMobs.Add(gameObject2);
		gameObject.transform.SetParent(myPrefab.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one * (1f / gameObject2.transform.localScale.x);
		gameObject.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
		StartAnim(gameObject2.GetComponent<Animator>());
	}

	private void StartAnim(Animator anim)
	{
		anim.CrossFade("Hello", 0f);
		arrowAnimator.CrossFade("Start", 0f);
		StopAllCoroutines();
		StartCoroutine(UpdateAnimation(anim));
	}

	private IEnumerator UpdateAnimation(Animator myAnimator)
	{
		while (true)
		{
			yield return new WaitForSeconds(animDelay);
			string nextState = ((UnityEngine.Random.Range(0, 2) != 0) ? "Wait" : "Hello");
			myAnimator.CrossFade(nextState, 0f);
			arrowAnimator.CrossFade("Start", 0f);
		}
	}

	private void Init(EntityNPC entity)
	{
		entityCustomer = entity;
		StopAllCoroutines();
		StartCoroutine(InitTask(entityCustomer.Quest.tasks));
		if (entityCustomer.Quest.time > 0)
		{
			timeText.text = Clocks.SecToTime(entityCustomer.Quest.time);
			timeText.gameObject.SetActive(true);
		}
		else
		{
			timeText.gameObject.SetActive(false);
		}
		ShowMobsPrefab(entity.EntityData.prefab);
	}
}

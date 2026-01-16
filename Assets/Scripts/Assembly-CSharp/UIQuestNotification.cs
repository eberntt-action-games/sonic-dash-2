using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIQuestNotification : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public Transform Panel;

	public GameObject ShineEffect;

	private Animator currentAnimator;

	public static UIQuestNotification Instance;

	private GameObject currentPrefab;

	[NonSerialized]
	public QuestData Quest;

	private static readonly Dictionary<object, GameObject> Pool = new Dictionary<object, GameObject>();

	private Coroutine animRoutine;

	private bool CanShow
	{
		get
		{
			return Player.Active.IsCurrent() && (GameCamera.GetRestrictions() & GameCamera.Restrictions.Clicks) <= GameCamera.Restrictions.None && !GUIManager.Instance.AnyWindowsOpened(false);
		}
	}

	private void Awake()
	{
		Instance = this;
		HideAll();
		CBQuestManager.OnQuestPending += OnQuestPending;
		Player.OnBeforeLoad += HideAll;
		TutorialBase.OnGlobalStartEvent += TutorialBaseOnOnGlobalStartEvent;
		GUIManager.OnWindowOpened += GUIManager_OnWindowOpened;
		GUIManager.OnWindowClosed += GUIManager_OnWindowClosed;
	}

	public void HideAll()
	{
		StopAllCoroutines();
		HideMobPrefabs();
		Quest = null;
		currentPrefab = null;
		Panel.gameObject.SetActive(false);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		bool flag = Quest != null;
		HideAll();
		if (flag)
		{
			Quest = null;
			Player.Current.Quests.QuestPendingBegin();
		}
	}

	private void OnQuestPending(QuestData obj)
	{
		StopAllCoroutines();
		if (Quest == null)
		{
			StartCoroutine(WaitPend(obj));
		}
		else
		{
			PendQuest(obj);
		}
	}

	private void HideAll(Player _player, bool _b)
	{
		HideAll();
	}

	private void TutorialBaseOnOnGlobalStartEvent(TutorialBase tutorialBase)
	{
		GUIManager_OnWindowOpened();
	}

	private void GUIManager_OnWindowOpened(WindowBase obj = null)
	{
		if (!(obj != null) || (obj.Settings & WindowBase.WindowSettings.Secondary) == 0)
		{
			Panel.gameObject.SetActive(false);
		}
	}

	private void PlayAppearance()
	{
		if (currentPrefab != null)
		{
			TweenScaleMulti.Begin(currentPrefab, 0.4f, Vector3.one * 100f, Vector3.one * 0.1f, Vector3.one * 1.1f, Vector3.one);
			TweenScaleMulti.Begin(ShineEffect, 3f, Vector3.one, Vector3.one * 0.1f, Vector3.one * 3f, Vector3.one * 3f, Vector3.one * 3f, Vector3.one * 1.2f);
		}
	}

	private void GUIManager_OnWindowClosed(WindowBase obj = null)
	{
		if (CanShow && Quest != null && !Panel.gameObject.activeSelf)
		{
			Panel.gameObject.SetActive(true);
			PlayAppearance();
		}
	}

	private IEnumerator WaitPend(QuestData questData)
	{
		yield return new WaitForSeconds(1f);
		PendQuest(questData);
	}

	private void PendQuest(QuestData obj)
	{
		if (!(obj == null))
		{
			Quest = obj;
			Panel.gameObject.SetActive(CanShow);
			HideMobPrefabs();
			GameObject giverPrefab = Quest.GiverPrefab;
			if (giverPrefab != null)
			{
				ShowPrefab(giverPrefab);
			}
			else
			{
				ShowPrefab(Quest.GiverPrefab);
			}
		}
	}

	private void HideMobPrefabs()
	{
		foreach (GameObject value in Pool.Values)
		{
			value.SetActive(false);
		}
	}

	private void ShowPrefab(GameObject _prefab)
	{
		currentPrefab = GetMobPrefab(_prefab);
		currentPrefab.SetActive(true);
		StartClickerAnim(currentPrefab);
	}

	private void ShowPrefab(Sprite _image)
	{
		currentPrefab = GetMobPrefab(_image);
		currentPrefab.SetActive(true);
	}

	private void DeactivateBehaviour<T>(GameObject _object) where T : MonoBehaviour
	{
		T component = _object.GetComponent<T>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	private GameObject GetMobPrefab(GameObject _prefab)
	{
		GameObject value;
		if (Pool.TryGetValue(_prefab, out value))
		{
			return value;
		}
		value = new GameObject();
		GameObject gameObject = UnityEngine.Object.Instantiate(_prefab);
		Vector3 localScale = gameObject.transform.localScale;
		gameObject.SetActive(true);
		gameObject.transform.SetParent(value.transform, false);
		value.name = gameObject.name.Replace("(Clone)", string.Empty);
		Pool.Add(_prefab, value);
		DeactivateBehaviour<UnitAppearance>(gameObject);
		DeactivateBehaviour<Billboard>(gameObject);
		DeactivateBehaviour<Unit>(gameObject);
		DeactivateBehaviour<ClickerObject>(gameObject);
		Collider[] components = gameObject.GetComponents<Collider>();
		foreach (Collider obj in components)
		{
			UnityEngine.Object.Destroy(obj);
		}
		value.layer = 5;
		value.transform.SetParent(Panel);
		value.transform.localPosition = Vector3.zero;
		value.transform.localScale = Vector3.one * 100f;
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
		gameObject.layer = 5;
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			transform.gameObject.layer = 5;
		}
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.Scale(localScale, Vector3.one * 1.8f).Abs();
		gameObject.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
		return value;
	}

	private GameObject GetMobPrefab(Sprite _image)
	{
		GameObject value;
		if (Pool.TryGetValue(_image, out value))
		{
			return value;
		}
		value = new GameObject(_image.name);
		value.SetActive(false);
		Pool.Add(_image, value);
		value.gameObject.layer = 5;
		value.transform.SetParent(Panel, false);
		value.transform.localPosition = Vector3.zero;
		value.transform.localScale = Vector3.one * 100f;
		GameObject gameObject = new GameObject("img");
		gameObject.transform.SetParent(Panel.transform, false);
		Image image = gameObject.AddComponent<Image>();
		image.sprite = _image;
		image.SetNativeSize();
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.localPosition = Vector3.zero;
		rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, 0f);
		rectTransform.localScale = Vector3.one;
		rectTransform.rotation = new Quaternion(0f, 0f, 0f, 0f);
		gameObject.transform.SetParent(value.transform, true);
		return value;
	}

	private void StartClickerAnim(GameObject _clicker)
	{
		UnitAppearance.StartAnimationLoop(_clicker.GetComponent<UnitAppearance>(), this, ref animRoutine);
	}
}

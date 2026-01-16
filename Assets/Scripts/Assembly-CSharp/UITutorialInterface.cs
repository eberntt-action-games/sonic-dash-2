using System;
using System.Collections;
using System.Collections.Generic;
using Candlelight;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class UITutorialInterface : WindowBase
{
	public enum TutorialPosition
	{
		TopLeft = 0,
		TopRight = 1,
		BottomLeft = 2,
		BottomRight = 3,
		OverHead = 4,
		Top = 5,
		Bottom = 6
	}

	[SerializeField]
	private Button nextButton;

	[SerializeField]
	private Text text;

	[SerializeField]
	private GameObject defaultMob;

	[SerializeField]
	private GameObject place;

	[SerializeField]
	private GameObject dialogBubble;

	[SerializeField]
	private BubbleDialog dialogBubblePrefab;

	[SerializeField]
	private RectTransform tail;

	[SerializeField]
	private GameObject mobPanel;

	private static UITutorialInterface instance;

	private bool justShown;

	private Coroutine CloseRoutine;

	private EntityBase speakerMob;

	private EntityState prevState;

	private Vector3 dialogPosition;

	private RectTransform dialogRect;

	private RectTransform parentRect;

	private Vector3 offset;

	private Vector2 startTailSize;

	public static Action<WindowBase> onTutorialOpen;

	public static Action<WindowBase> onTutorialClose;

	[SerializeField]
	private RectTransform mainPanel;

	[SerializeField]
	[PropertyBackingField("Position")]
	private TutorialPosition position;

	private Coroutine tailRoutine;

	[SerializeField]
	private float animDelay = 8f;

	public GameObject mobParent;

	private List<GameObject> allMobs = new List<GameObject>();

	private Coroutine animationRoutine;

	public static BubbleDialog DialogBubblePrefab
	{
		get
		{
			return instance.dialogBubblePrefab;
		}
	}

	public static Button NextButton
	{
		get
		{
			return instance.nextButton;
		}
	}

	public TutorialPosition Position
	{
		get
		{
			return position;
		}
		set
		{
			SetPosition(value);
		}
	}

	private event Action OnNext;

	private IEnumerator TimeoutClose()
	{
		yield return null;
		yield return null;
		Close(true);
		this.OnNext.Execute();
		this.OnNext = null;
		CloseRoutine = null;
	}

	private IEnumerator JustShownRoutine()
	{
		justShown = true;
		yield return null;
		justShown = false;
	}

	protected override bool TryClose()
	{
		if (base.IsOpened && base.gameObject.activeSelf && CloseRoutine == null)
		{
			CloseRoutine = StartCoroutine(TimeoutClose());
		}
		return false;
	}

	private void CloseCancel()
	{
		if (CloseRoutine != null)
		{
			StopCoroutine(CloseRoutine);
			CloseRoutine = null;
		}
	}

	private void NextStep()
	{
		Close();
		this.OnNext.Execute();
		this.OnNext = null;
	}

	protected override void Awake()
	{
		instance = this;
		dialogPosition = dialogBubble.transform.localPosition;
		dialogRect = (RectTransform)dialogBubble.transform;
		parentRect = (RectTransform)dialogRect.parent;
		startTailSize = tail.sizeDelta;
		nextButton.onClick.AddListener(NextStep);
	}

	public override void OnOpen()
	{
		CloseCancel();
		onTutorialOpen.Execute(this);
		speakerMob = null;
		if (speakerMob == null || speakerMob.ViewGameObject == null)
		{
			mobParent.SetActive(true);
			place.SetActive(true);
			dialogBubble.transform.localPosition = dialogPosition;
			return;
		}
		mobParent.SetActive(false);
		place.SetActive(false);
		prevState = speakerMob.CurrentEntityState;
		speakerMob.StateChange(EntityState.IDLE);
		Animator componentInChildren = speakerMob.ViewGameObject.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			componentInChildren.Play("Hello");
		}
		GameCamera.instance.Follow(speakerMob.ViewObjectTransform);
		GameCamera.instance.Zoom(0f);
	}

	private void LateUpdate()
	{
		if (!(speakerMob == null))
		{
			Vector2 localPoint = RectTransformUtility.WorldToScreenPoint(Camera.main, speakerMob.ViewObjectWorldPosition + offset);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, localPoint, HUD.Camera, out localPoint);
			dialogRect.localPosition = localPoint;
		}
	}

	public override void OnClose()
	{
		if (speakerMob != null)
		{
			GameCamera.instance.Zoom(GameCamera.ZoomLevel.Normal);
			if (Player.Current.level >= 3)
			{
				speakerMob.StateChange(prevState);
			}
		}
		GameCamera.OnClick -= OnClick;
		this.OnNext.Execute();
		this.OnNext = null;
		onTutorialClose.Execute(this);
	}

	private void OnClick(Transform _transform)
	{
		Close();
	}

	public static void Show(string _text, [CanBeNull] Action _onNext, TutorialPosition _position = TutorialPosition.TopLeft, bool _forceButton = false, UnityEngine.Object mob = null, bool _closeOnAnyClick = false)
	{
		UITutorialInterface window = GUIManager.Instance.GetWindow<UITutorialInterface>();
		window.text.text = _text;
		window.OnNext.Execute();
		window.OnNext = _onNext;
		window.nextButton.gameObject.SetActive(_onNext != null);
		GameCamera.OnClick -= window.OnClick;
		if ((_onNext == null && _forceButton) || _closeOnAnyClick)
		{
			GameCamera.OnClick += window.OnClick;
		}
		window.CloseCancel();
		if (!window.IsOpened)
		{
			window.Open();
		}
		window.SetPosition(_position);
		if (window.gameObject.activeSelf)
		{
			window.StartCoroutine(window.JustShownRoutine());
		}
		Transform transform = null;
		EntityBase entityBase = mob as EntityBase;
		if (entityBase != null)
		{
			entityBase.ViewObjectCreate();
			if (entityBase.ViewObject != null && !GUIElement<WindowBase>.Opened.Contains((WindowBase t) => (t.Settings & WindowSettings.HideDarkBack) <= WindowSettings.Normal && (t.Settings & WindowSettings.UseTransparentBack) <= WindowSettings.Normal))
			{
				transform = entityBase.ViewObjectTransform;
			}
			else
			{
				mob = ((EntityBase)mob).EntityData.prefab;
			}
		}
		if (mob == null || mob is GameObject || transform == null)
		{
			window.AttachTail(null);
			window.mobPanel.SetActive(true);
			window.ShowMob(mob as GameObject);
		}
		else
		{
			window.mobPanel.SetActive(false);
			window.HideMobsPrefabs();
			window.AttachTail(transform);
		}
	}

	private void SetPosition(TutorialPosition _position)
	{
		if (position != _position)
		{
			bool flag = _position == TutorialPosition.TopLeft || _position == TutorialPosition.TopRight || _position == TutorialPosition.Top;
			bool flag2 = _position == TutorialPosition.TopLeft || _position == TutorialPosition.BottomLeft || _position == TutorialPosition.Top || _position == TutorialPosition.Bottom;
			mainPanel.anchorMin = new Vector2((!flag2) ? 1f : 0f, (!flag) ? 0f : 1f);
			mainPanel.anchorMax = mainPanel.anchorMin;
			text.rectTransform.localScale = ((!flag2) ? new Vector3(-1f, 1f, 1f) : Vector3.one);
			mainPanel.localScale = text.rectTransform.localScale;
			nextButton.transform.localScale = mainPanel.localScale;
			mainPanel.anchoredPosition = new Vector2(0f, ((!flag) ? mainPanel.pivot.y : (mainPanel.pivot.y - 1f)) * mainPanel.rect.height);
			position = _position;
		}
	}

	private void AttachTail(Transform _target)
	{
		this.StopCoroutine(ref tailRoutine);
		if (_target == null)
		{
			RectTransform rectTransform = (RectTransform)tail.parent;
			Vector3 vector = rectTransform.InverseTransformPoint(place.transform.position);
			tail.localPosition = new Vector3(vector.x, tail.localPosition.y, 0f);
			tail.sizeDelta = startTailSize;
		}
		else
		{
			tailRoutine = StartCoroutine(AttachTailRoutine(_target));
		}
	}

	private IEnumerator AttachTailRoutine(Transform _target)
	{
		RectTransform tailParent = (RectTransform)tail.parent;
		float tailW = tailParent.rect.width;
		float tailHW = tailW * 0.5f;
		float tailHH = (float)Screen.height * 0.5f;
		RectTransform panelParent = (RectTransform)mainPanel.parent;
		float delta = 1000f;
		while (_target != null)
		{
			Vector3 screenPos = GameCamera.instance.camera.WorldToScreenPoint(_target.position);
			Vector3 targetUIPos = HUD.Camera.ScreenToWorldPoint(screenPos);
			if (position == TutorialPosition.Top || position == TutorialPosition.Bottom)
			{
				Vector3 vector = tailParent.InverseTransformPoint(targetUIPos);
				mainPanel.anchoredPosition = Vector3.Lerp(mainPanel.anchoredPosition, new Vector3(Mathf.Clamp(vector.x, 0f, panelParent.rect.width - mainPanel.rect.width), mainPanel.anchoredPosition.y, 0f), 10f * delta);
			}
			Vector3 vector2 = tailParent.InverseTransformPoint(targetUIPos);
			float num = Mathf.Max(0f, 1.5f - Mathf.Abs(vector2.x / tailHW - 1f));
			float num2 = Mathf.Max(0f, 2f - Mathf.Abs(screenPos.y / tailHH - 1f));
			float num3 = Mathf.Clamp01(num * num2);
			if (num3 < 0.5f)
			{
				num3 = 0f;
			}
			tail.localPosition = Vector3.Lerp(tail.localPosition, new Vector3(Mathf.Clamp(vector2.x, 0f, tailW), tail.localPosition.y, 0f), 25f * delta);
			tail.sizeDelta = Vector3.Lerp(tail.sizeDelta, startTailSize * num3, 10f * delta);
			yield return null;
			delta = Time.deltaTime;
		}
		yield return null;
		tail.gameObject.SetActive(false);
	}

	public static void Hide(bool _weak = false)
	{
		UITutorialInterface window = GUIManager.Instance.GetWindow<UITutorialInterface>();
		if (window.IsOpened && (!_weak || !window.justShown))
		{
			window.Close();
		}
	}

	public static bool IsOpen()
	{
		UITutorialInterface window = GUIManager.Instance.GetWindow<UITutorialInterface>();
		return window.gameObject.activeSelf && !window.isClosing;
	}

	public void ShowMob(GameObject entityCustomer)
	{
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
		offset = Vector3.up;
		Collider componentInChildren = mob.GetComponentInChildren<Collider>();
		if (!(componentInChildren == null))
		{
			offset = componentInChildren.bounds.min;
		}
	}

	private void ShowMobsPrefab(GameObject prefab)
	{
		HideMobsPrefabs();
		if (prefab == null)
		{
			return;
		}
		foreach (GameObject allMob in allMobs)
		{
			if (prefab.name == allMob.name)
			{
				allMob.gameObject.SetActive(true);
				UnitAppearance.StartAnimationLoop(allMob.GetComponent<UnitAppearance>(), this, ref animationRoutine);
				return;
			}
		}
		SetMobsPrefab(prefab);
	}

	private void SetMobsPrefab(GameObject prefab)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		gameObject.name = prefab.name;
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
		int sortingLayerID = SortingLayer.NameToID("Overlay");
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
		gameObject.layer = 5;
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			transform.gameObject.layer = 5;
			SpriteRenderer component6 = transform.GetComponent<SpriteRenderer>();
			if (component6 != null)
			{
				component6.sortingLayerID = sortingLayerID;
			}
		}
		gameObject.SetActive(false);
		gameObject.transform.SetParent(mobParent.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = new Vector3(-1f, 1f, 1f);
		gameObject.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
		gameObject.SetActive(true);
		allMobs.Add(gameObject);
		UnitAppearance.StartAnimationLoop(gameObject.GetComponent<UnitAppearance>(), this, ref animationRoutine);
	}
}

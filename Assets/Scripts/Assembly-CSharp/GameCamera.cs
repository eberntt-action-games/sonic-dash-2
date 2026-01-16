using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

[ExecuteInEditMode]
public class GameCamera : MonoBehaviour
{
	[Flags]
	public enum Restrictions
	{
		None = 0,
		Clicks = 1,
		Zoom = 2,
		Move = 4,
		UI = 8,
		Map = 7,
		Everything = 0xF
	}

	public enum ZoomLevel : byte
	{
		Close = 0,
		Normal = 1,
		Far = 2,
		Swipe = 3
	}

	[Serializable]
	public class ZoomInfo
	{
		public float Value;

		[Tooltip("Если выставлен, то параметр будет использоваться при нахождении ближайшего уровня зума для привязки.")]
		public bool UseForSnapping = true;
	}

	public delegate void EventHandler();

	public delegate bool BoolEventHandler();

	public delegate void TransformEventHandler(ref Transform _draggedObject);

	private class Permissions
	{
		public Restrictions Perm;

		public IEnumerable<EntityBase> AllowedObjects;

		public IEnumerable<GameObject> AllowedUI;

		public Permissions(Restrictions _perm, IEnumerable<EntityBase> _allowedObjects, IEnumerable<GameObject> _allowedUI)
		{
			Perm = _perm;
			AllowedObjects = _allowedObjects;
			AllowedUI = _allowedUI;
		}
	}

	public delegate void ChargingLongPressEventHandler(Transform transform, float progress);

	public delegate bool ShowEventHandler(out Vector3 position);

	public static GameCamera instance;

	private static Camera cameraActive;

	[SerializeField]
	[Header("Zoom")]
	private float minZoom = -80f;

	[SerializeField]
	private float maxZoom = -270f;

	public ZoomLevel DefaultZoomLevel = ZoomLevel.Normal;

	[NonSerialized]
	public float DefaultZoom;

	private float minZoomValue;

	private float maxZoomValue;

	private List<float> snapZooms;

	[HideInInspector]
	[Range(0f, 1f)]
	public ZoomInfo[] ZoomLevels;

	private float zoomPrev;

	private float _zoom;

	public float ZoomSpeed = 2f;

	[SerializeField]
	[Header("Audio")]
	private Transform audioListener;

	[SerializeField]
	[Header("Borders")]
	private Vector2 hardBorder = new Vector2(50f, 50f);

	[SerializeField]
	private Vector2 borderMod = new Vector2(-15f, -15f);

	private Vector3 scrollMod;

	private Vector3 scrollOffset;

	private Vector3 cameraOffset;

	private Vector3 shakeOffset;

	private Vector3 dragOrigin;

	private Vector3 dragStartScreenPoint;

	private Vector3 ccCenter = Vector3.zero;

	private float ccWidth = 50f;

	private float ccDepth = 50f;

	private float ccXKoef;

	private float ccZKoef;

	private float ccXKoefInverse;

	private float ccZKoefInverse;

	private static readonly Plane groundPlane;

	[Header("Quality")]
	public int TargetFPS = 40;

	[SerializeField]
	private float quality = 0.75f;

	[SerializeField]
	private Vector3 startingPosition;

	private float heightPerCell;

	private bool borderApplied;

	private static readonly Dictionary<UnityEngine.Object, Restrictions> MapRestrictions;

	private static readonly Dictionary<UnityEngine.Object, Permissions> MapPermissions;

	private static Restrictions currentRestrictions;

	private static readonly List<EntityBase> AllowedEntities;

	private static readonly List<GameObject> AllowedUI;

	private static bool UIBlocked;

	private static Vector3 flatOne;

	private static Vector3 timedOffsetMin;

	private static Vector3 timedOffsetMax;

	private const float offsetTime = 0.15f;

	private bool scrollDragFailed;

	private bool chargingClick;

	private const float longPressDuration = 1f;

	public ChargingLongPressEventHandler onLongPressCharging;

	public Action<Transform> onLongPressStart;

	public EventHandler onLongPressBreak;

	private GameObject prevTarget;

	private int currentDepth;

	public EventHandler onEmptySpaceClick;

	public EventHandler onScroll;

	private static float shakeEndTime;

	private bool shakeFadeDone = true;

	private Vector3 prevShake;

	private static Rect rect;

	[SerializeField]
	[Header("Show Curves")]
	private AnimationCurve showApproachCurve;

	[SerializeField]
	private float showDuration = 0.85f;

	private bool show;

	[HideInInspector]
	public Transform showThis;

	private float zoomBeforeShow = -1f;

	private Transform target;

	private UnityEngine.Object showOwner;

	public Camera camera { get; private set; }

	public static Camera CameraActive
	{
		get
		{
			if (Camera.allCamerasCount <= 2)
			{
				if (cameraActive.enabled && cameraActive.gameObject.activeInHierarchy)
				{
					return cameraActive;
				}
				cameraActive = instance.camera;
				return cameraActive;
			}
			Camera[] allCameras = Camera.allCameras;
			for (int num = allCameras.Length - 1; num >= 0; num--)
			{
				Camera camera = allCameras[num];
				if (camera.tag == "MainCamera")
				{
					CameraActive = camera;
					return camera;
				}
			}
			return instance.camera;
		}
		set
		{
			if (!(cameraActive == value))
			{
				if (cameraActive != null && value != null)
				{
					cameraActive.enabled = false;
				}
				cameraActive = value;
				if (cameraActive != null)
				{
					cameraActive.transparencySortMode = TransparencySortMode.Orthographic;
					cameraActive.depthTextureMode = DepthTextureMode.None;
					cameraActive.enabled = true;
					cameraActive.tag = "MainCamera";
				}
			}
		}
	}

	public float zoom
	{
		get
		{
			return _zoom;
		}
		private set
		{
			if ((currentRestrictions & Restrictions.Zoom) <= Restrictions.None)
			{
				SetZoom(value);
			}
		}
	}

	public bool isOrthographic
	{
		get
		{
			return camera.orthographic;
		}
	}

	public float Quality
	{
		get
		{
			return quality;
		}
		set
		{
			quality = value;
			if (camera.targetTexture != null)
			{
				camera.targetTexture.width = Mathf.CeilToInt((float)Screen.width * quality);
				camera.targetTexture.height = Mathf.CeilToInt((float)Screen.height * quality);
			}
		}
	}

	[NotNull]
	public static List<Transform> CurrentZoomTargets { get; private set; }

	public static event Action OnUpdateRestrictions;

	public static event Action<float> OnZoom;

	public static event Func<Transform, bool, Transform> OnClickEntity;

	public static event Action<List<RaycastResult>, PointerEventData> OnClickUI
	{
		add
		{
			GraphicRaycasterEx.OnRaycast += value;
		}
		remove
		{
			GraphicRaycasterEx.OnRaycast -= value;
		}
	}

	public event Action<Transform> OnDragStart;

	public event EventHandler onDragEnd;

	public event EventHandler preClick;

	public event EventHandler onCameraReach;

	public static event Action<Transform> OnClick;

	public static event Action OnEmptyClick;

	public static event Action OnScrollBegin;

	public event BoolEventHandler onDragCellProgress;

	public event TransformEventHandler onTryObjectDrag;

	public static event Action OnStopFollow;

	static GameCamera()
	{
		groundPlane = new Plane(Vector3.up, Vector3.zero);
		MapRestrictions = new Dictionary<UnityEngine.Object, Restrictions>();
		MapPermissions = new Dictionary<UnityEngine.Object, Permissions>();
		AllowedEntities = new List<EntityBase>();
		AllowedUI = new List<GameObject>();
		UIBlocked = false;
		flatOne = new Vector3(1f, 0f, 1f);
		timedOffsetMin = flatOne * -1f;
		timedOffsetMax = flatOne * -1f;
		rect = new Rect(0f, 0f, 1f, 1f);
		CurrentZoomTargets = new List<Transform>(4);
	}

	public void SetZoom(float min, float max)
	{
		minZoom = min;
		maxZoom = max;
	}

	private void SetZoom(float _value)
	{
		zoomPrev = _zoom;
		_zoom = _value;
		if (camera.orthographic)
		{
			camera.orthographicSize = Mathf.Lerp(1f, 12f, _zoom);
		}
		else
		{
			camera.fieldOfView = 5f;
			cameraOffset = base.transform.forward * Mathf.LerpUnclamped(minZoom, maxZoom, _zoom * _zoom * Mathf.Sign(_zoom));
		}
		GameCamera.OnZoom.Execute(_value);
	}

	public void SetZoomValues(ZoomLevel _level, float value)
	{
		ZoomLevels[(uint)_level].Value = value;
	}

	private void OnValidate()
	{
		camera = GetComponent<Camera>();
		if (camera != null)
		{
			startingPosition = GetPivot();
		}
	}

	private void Awake()
	{
		instance = this;
		camera = GetComponent<Camera>();
		CameraActive = camera;
		float num = Mathf.Cos(base.transform.localEulerAngles.y * ((float)Math.PI / 180f)) / Mathf.Tan(base.transform.localEulerAngles.x * ((float)Math.PI / 180f));
		scrollMod = new Vector3(num, -1f, num);
		DefaultZoom = GetZoomValue(DefaultZoomLevel);
		minZoomValue = ZoomLevels.First((ZoomInfo _t1, ZoomInfo _t2) => _t1.Value < _t2.Value).Value;
		maxZoomValue = ZoomLevels.First((ZoomInfo _t1, ZoomInfo _t2) => _t1.Value > _t2.Value).Value;
		snapZooms = new List<float>(ZoomLevels.Length);
		ZoomInfo[] zoomLevels = ZoomLevels;
		foreach (ZoomInfo zoomInfo in zoomLevels)
		{
			if (zoomInfo.UseForSnapping)
			{
				snapZooms.Add(zoomInfo.Value);
			}
		}
		snapZooms.Sort((float l, float r) => (l - r > 0f) ? 1 : (-1));
		cameraOffset = -50f * base.transform.forward;
		zoom = zoom;
		Map.onGridUpdate = (Map.GridUpdateEventHandler)Delegate.Combine(Map.onGridUpdate, new Map.GridUpdateEventHandler(RefreshCameraConstraints));
		Application.targetFrameRate = TargetFPS;
		QualitySettings.maxQueuedFrames = 3;
		Quality = quality;
		float f = base.transform.rotation.eulerAngles.x * ((float)Math.PI / 180f);
		heightPerCell = Mathf.Sqrt(2f) * (Mathf.Sin(f) / Mathf.Cos(f));
	}

	public IEnumerator Start()
	{
		scrollOffset = startingPosition;
		base.transform.position = scrollOffset + cameraOffset + shakeOffset;
		float weight = 0f;
		while (weight < 1f)
		{
			zoom = Mathf.Lerp(DefaultZoom + 0.25f, DefaultZoom, weight);
			weight += Time.deltaTime * 0.75f;
			yield return null;
		}
		zoom = DefaultZoom;
	}

	private void OnEnable()
	{
		instance = this;
		StartCoroutine(ScrollControlRoutine());
	}

	private void OnDestroy()
	{
		Map.onGridUpdate = (Map.GridUpdateEventHandler)Delegate.Remove(Map.onGridUpdate, new Map.GridUpdateEventHandler(RefreshCameraConstraints));
	}

	public float GetZoomValue(ZoomLevel _level)
	{
		return ZoomLevels[(uint)_level].Value;
	}

	private void OnLevelWasLoaded()
	{
		this.onTryObjectDrag = null;
		this.onDragCellProgress = null;
		GameCamera.OnClick = null;
		this.preClick = null;
	}

	public void RefreshCameraConstraints(Vector3 center, int width, int depth, float _angle)
	{
		borderApplied = true;
		ccCenter = center;
		ccWidth = (float)width * 0.5f;
		ccDepth = (float)depth * 0.5f;
		_angle *= (float)Math.PI / 180f * (_angle + 90f);
		ccXKoef = Mathf.Cos(_angle);
		ccZKoef = Mathf.Sin(_angle);
		_angle = 0f - _angle;
		ccXKoefInverse = Mathf.Cos(_angle);
		ccZKoefInverse = Mathf.Sin(_angle);
	}

	public static void Block(UnityEngine.Object _caller, Restrictions _rectrictions)
	{
		if (_rectrictions != Restrictions.None)
		{
			MapRestrictions.Replace(_caller, _rectrictions);
		}
		else
		{
			MapRestrictions.Remove(_caller);
		}
		UpdateRestrictions();
	}

	public static void Block(Restrictions _rectrictions, bool _forced = false)
	{
		if (_forced)
		{
			MapRestrictions.Clear();
		}
		Block(instance, _rectrictions);
	}

	public static Restrictions GetRestrictions()
	{
		return currentRestrictions;
	}

	public static Restrictions GetRestrictions(UnityEngine.Object _caller)
	{
		return MapRestrictions.ContainsKey(_caller) ? MapRestrictions[_caller] : Restrictions.None;
	}

	public static void Allow(UnityEngine.Object _caller, Restrictions _permissions, IEnumerable<EntityBase> _allowedObjects = null, IEnumerable<GameObject> _allowedUI = null)
	{
		MapPermissions.Replace(_caller, new Permissions(_permissions, _allowedObjects, _allowedUI));
		UpdateRestrictions();
	}

	public static void Disallow(UnityEngine.Object _caller)
	{
		MapPermissions.Remove(_caller);
		UpdateRestrictions();
	}

	public static void Unblock(UnityEngine.Object _caller)
	{
		MapRestrictions.Remove(_caller);
		UpdateRestrictions();
	}

	public static void Unblock(bool _forced = false)
	{
		if (_forced)
		{
			MapRestrictions.Clear();
		}
		Unblock(instance);
	}

	public static void UpdateRestrictions()
	{
		bool flag = false;
		currentRestrictions = Restrictions.None;
		foreach (KeyValuePair<UnityEngine.Object, Restrictions> mapRestriction in MapRestrictions)
		{
			if (mapRestriction.Key != null)
			{
				currentRestrictions |= mapRestriction.Value;
			}
			else
			{
				flag = true;
			}
		}
		AllowedEntities.Clear();
		AllowedUI.Clear();
		foreach (KeyValuePair<UnityEngine.Object, Permissions> mapPermission in MapPermissions)
		{
			if (mapPermission.Key == null)
			{
				flag = true;
				continue;
			}
			currentRestrictions = ~(~currentRestrictions | mapPermission.Value.Perm);
			if (mapPermission.Value.AllowedObjects != null)
			{
				AllowedEntities.AddRange(mapPermission.Value.AllowedObjects);
			}
			if (mapPermission.Value.AllowedUI != null)
			{
				AllowedUI.AddRange(mapPermission.Value.AllowedUI);
			}
		}
		if (flag)
		{
			Debug.LogWarning("Permission owner got destroyed!");
			KeyValuePair<UnityEngine.Object, Permissions>[] array = MapPermissions.ToArray();
			for (int num = array.Length - 1; num >= 0; num--)
			{
				KeyValuePair<UnityEngine.Object, Permissions> keyValuePair = array[num];
				if (!(keyValuePair.Key != null) && !object.ReferenceEquals(keyValuePair.Key, null))
				{
					MapPermissions.Remove(keyValuePair.Key);
				}
			}
			KeyValuePair<UnityEngine.Object, Restrictions>[] array2 = MapRestrictions.ToArray();
			for (int num2 = array2.Length - 1; num2 >= 0; num2--)
			{
				KeyValuePair<UnityEngine.Object, Restrictions> keyValuePair2 = array2[num2];
				if (!(keyValuePair2.Key != null) && !object.ReferenceEquals(keyValuePair2.Key, null))
				{
					MapPermissions.Remove(keyValuePair2.Key);
				}
			}
		}
		bool flag2 = (currentRestrictions & Restrictions.UI) > Restrictions.None;
		if (flag2 != UIBlocked)
		{
			UIBlocked = flag2;
			if (UIBlocked)
			{
				GraphicRaycasterEx.OnRaycast += BlockUI;
			}
			else
			{
				GraphicRaycasterEx.OnRaycast -= BlockUI;
			}
		}
		GameCamera.OnUpdateRestrictions.Execute();
	}

	public static bool CheckUI(GameObject _obj)
	{
		if (_obj == null)
		{
			return true;
		}
		foreach (GameObject item in AllowedUI)
		{
			if (item == null)
			{
				return true;
			}
			if (item == _obj || _obj.transform.IsChildOf(item.transform))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckUINoChild(GameObject _obj)
	{
		if (_obj == null)
		{
			return true;
		}
		foreach (GameObject item in AllowedUI)
		{
			if (item == _obj)
			{
				return false;
			}
		}
		return true;
	}

	private static void BlockUI(List<RaycastResult> _raycastResults, PointerEventData _data)
	{
		if (AllowedUI.Count == 0)
		{
			_raycastResults.Clear();
			return;
		}
		for (int num = _raycastResults.Count - 1; num >= 0; num--)
		{
			if (CheckUI(_raycastResults[num].gameObject))
			{
				_raycastResults.RemoveAt(num);
			}
		}
	}

	private void LateUpdate()
	{
		if (!show)
		{
			ClampScroll();
			base.transform.position = cameraOffset + scrollOffset + shakeOffset;
			audioListener.position = scrollOffset;
		}
	}

	private bool IsPointerOverUIObject()
	{
		if (EventSystem.current == null)
		{
			return true;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		return list.Count > 0;
	}

	private IEnumerator ScrollControlRoutine()
	{
		bool isPressed = false;
		bool isDraggable = false;
		WaitForFixedUpdate fx = null;
		while (true)
		{
			bool isPressedNow = Input.GetMouseButton(0) || Input.touchCount > 0;
			if (isPressedNow && !isPressed)
			{
				isDraggable = !IsPointerOverUIObject();
			}
			isPressed = isPressedNow;
			if (UIRoadEditInterface.Instance != null && UIRoadEditInterface.Instance.isActiveAndEnabled)
			{
				if (isPressedNow)
				{
					Transform draggedObject = null;
					if (this.onTryObjectDrag != null)
					{
						this.onTryObjectDrag(ref draggedObject);
					}
				}
				else if (this.onDragEnd != null)
				{
					this.onDragEnd();
				}
			}
			if (isPressed && isDraggable)
			{
				if ((currentRestrictions & Restrictions.Clicks) == 0 && this.preClick != null)
				{
					this.preClick();
				}
				if (this.onTryObjectDrag != null)
				{
					Transform draggedObject = null;
					this.onTryObjectDrag(ref draggedObject);
					if ((bool)draggedObject && CheckClickedObject(ref draggedObject, true))
					{
						yield return StartCoroutine(ObjectDragRoutine(draggedObject));
						continue;
					}
				}
				yield return StartCoroutine(ScrollDragRoutine());
				if (this.onTryObjectDrag != null)
				{
					Transform draggedObject = null;
					this.onTryObjectDrag(ref draggedObject);
					if ((bool)draggedObject && CheckClickedObject(ref draggedObject, true))
					{
						yield return StartCoroutine(ObjectDragRoutine(draggedObject));
						continue;
					}
				}
			}
			yield return fx;
		}
	}

	private Vector3 GetGroundPlaneHit()
	{
		Ray ray = camera.MouseRay();
		float enter;
		groundPlane.Raycast(ray, out enter);
		return ray.GetPoint(enter);
	}

	public static Vector3 GetGroundPoint()
	{
		Ray ray = Camera.main.MouseRay();
		float enter;
		groundPlane.Raycast(ray, out enter);
		return ray.GetPoint(enter);
	}

	private IEnumerator ObjectDragRoutine(Transform draggedObject)
	{
		if (draggedObject == null)
		{
			yield break;
		}
		if (this.OnDragStart != null)
		{
			this.OnDragStart(draggedObject);
		}
		MapObject mo = draggedObject.GetComponent<MapObject>();
		Vector3 dragOffset = draggedObject.position - GetGroundPlaneHit();
		Vector3 currentPosition = Map.SnapToNavGrid(mo);
		Vector3 mapSize = ((!(mo != null)) ? Vector3.one : mo.MapSize);
		float time = Time.time;
		Vector3 endOffset = timedOffsetMin * Mathf.Max(1f, 2.5f - (mapSize.x + mapSize.z) / 8f);
		float zoomKoef = 0.85f;
		while (Input.GetMouseButton(0) && !(mo == null))
		{
			Vector3 hit = GetGroundPlaneHit();
			Vector3 offset = Vector3.Lerp(dragOffset, endOffset * (1f - zoomKoef * (1f - zoom)), Math.Min((Time.time - time) / 0.15f, 1f));
			Vector3 nextPosition = Map.SnapToNavGrid(hit + offset, mapSize);
			if (nextPosition != currentPosition)
			{
				Transform obj = mo.transform;
				Vector3 position;
				currentPosition = (position = nextPosition);
				obj.position = position;
				if (this.onDragCellProgress != null)
				{
					this.onDragCellProgress();
				}
			}
			Vector3 p = Camera.main.MouseViewport();
			int scrollSpeed = 5;
			if (p.y > 0.9f)
			{
				scrollOffset += new Vector3(base.transform.forward.x, 0f, base.transform.forward.z) * Time.deltaTime * scrollSpeed;
			}
			if (p.y < 0.1f)
			{
				scrollOffset -= new Vector3(base.transform.forward.x, 0f, base.transform.forward.z) * Time.deltaTime * scrollSpeed;
			}
			if (p.x > 0.9f)
			{
				scrollOffset += base.transform.right * Time.deltaTime * scrollSpeed;
			}
			if (p.x < 0.1f)
			{
				scrollOffset -= base.transform.right * Time.deltaTime * scrollSpeed;
			}
			yield return null;
		}
		if (this.onDragEnd != null)
		{
			this.onDragEnd();
		}
	}

	public void GrabMapObject(MapObject mo)
	{
		GrabMapObject(mo.transform);
	}

	public void GrabMapObject(Transform _transform)
	{
		StopCoroutine("ScrollControlRoutine");
		StopCoroutine("ScrollDragRoutine");
		if (this.onTryObjectDrag != null)
		{
			this.onTryObjectDrag(ref _transform);
		}
		StartCoroutine("ObjectDragRoutine", _transform);
	}

	private IEnumerator ScrollDragRoutine()
	{
		Ray ray = Camera.main.MouseRay();
		float dist;
		groundPlane.Raycast(ray, out dist);
		Vector3 dragOrigin = ray.GetPoint(dist);
		int fingerId = -1;
		if (Input.touchCount > 0)
		{
			fingerId = Input.GetTouch(0).fingerId;
		}
		Vector3 scrollVelocity = Vector3.zero;
		chargingClick = false;
		dragStartScreenPoint = Input.mousePosition;
		scrollDragFailed = false;
		if (Input.GetMouseButton(0))
		{
			if (Player.Active.IsCurrent())
			{
				StartLongPress();
			}
			else
			{
				GameObject screenPointObjectAuto = GetScreenPointObjectAuto();
				if (screenPointObjectAuto == null)
				{
					currentDepth = 0;
				}
			}
			chargingClick = true;
		}
		if (onScroll != null)
		{
			onScroll();
		}
		GameCamera.OnScrollBegin.Execute();
		while (Input.GetMouseButton(0))
		{
			if (chargingClick && (Input.mousePosition - dragStartScreenPoint).sqrMagnitude > Screen.dpi)
			{
				BreakLongPress();
				chargingClick = false;
			}
			if (Input.touchCount > 1)
			{
				BreakLongPress();
				yield return StartCoroutine(PitchZoomRoutine());
				yield break;
			}
			if ((currentRestrictions & Restrictions.Move) == 0)
			{
				ray = Camera.main.MouseRay();
				groundPlane.Raycast(ray, out dist);
				Vector3 currentPos = ray.GetPoint(dist);
				Vector3 movePos = dragOrigin - currentPos;
				Vector3 vector = scrollOffset + movePos + scrollMod * movePos.y;
				scrollVelocity = Vector3.ClampMagnitude(Vector3.Lerp(scrollVelocity, (vector - scrollOffset) / Time.deltaTime, Time.deltaTime * 30f), 150f);
				scrollOffset = vector;
			}
			yield return null;
			if (scrollDragFailed)
			{
				chargingClick = false;
				break;
			}
			if (Input.touchCount > 0 && fingerId != Input.GetTouch(0).fingerId)
			{
				BreakLongPress();
				yield break;
			}
		}
		BreakLongPress();
		if (chargingClick)
		{
			Click();
		}
		else
		{
			StartCoroutine(ScrollVelocity(scrollVelocity));
		}
	}

	private IEnumerator PitchZoomRoutine()
	{
		StopCoroutine("ClampZoomRoutine");
		Vector2?[] oldTouchPositions = new Vector2?[2];
		float oldTouchDistance = 0f;
		int[] touchIDs = new int[2]
		{
			Input.GetTouch(0).fingerId,
			Input.GetTouch(1).fingerId
		};
		while (Input.touchCount > 1 && touchIDs[0] == Input.GetTouch(0).fingerId && touchIDs[1] == Input.GetTouch(1).fingerId)
		{
			Vector2? vector = oldTouchPositions[1];
			if (!vector.HasValue)
			{
				oldTouchPositions[0] = Input.GetTouch(0).position;
				oldTouchPositions[1] = Input.GetTouch(1).position;
				Vector2? vector2 = oldTouchPositions[0];
				bool hasValue = vector2.HasValue;
				Vector2? vector3 = oldTouchPositions[1];
				oldTouchDistance = ((!(hasValue & vector3.HasValue)) ? ((Vector2?)null) : new Vector2?(vector2.GetValueOrDefault() - vector3.GetValueOrDefault())).Value.magnitude;
			}
			else
			{
				Vector2 vector4 = new Vector2(camera.pixelWidth, camera.pixelHeight);
				Vector2[] array = new Vector2[2]
				{
					Input.GetTouch(0).position,
					Input.GetTouch(1).position
				};
				float magnitude = (array[0] - array[1]).magnitude;
				Transform obj = base.transform;
				Vector2? vector5 = oldTouchPositions[0];
				bool hasValue2 = vector5.HasValue;
				Vector2? vector6 = oldTouchPositions[1];
				Vector2? vector7 = ((!(hasValue2 & vector6.HasValue)) ? ((Vector2?)null) : new Vector2?(vector5.GetValueOrDefault() + vector6.GetValueOrDefault())) - vector4;
				Vector2? vector8 = ((!vector7.HasValue) ? ((Vector2?)null) : new Vector2?(vector7.GetValueOrDefault() * camera.orthographicSize));
				Vector3 vector9 = obj.TransformDirection(((Vector3?)((!vector8.HasValue) ? ((Vector2?)null) : new Vector2?(vector8.GetValueOrDefault() / vector4.y))) ?? default(Vector3));
				scrollOffset += vector9 + vector9.y * scrollMod;
				zoom = Mathf.Clamp01(zoom * oldTouchDistance / magnitude);
				vector9 = base.transform.TransformDirection((array[0] + array[1] - vector4) * camera.orthographicSize / vector4.y);
				scrollOffset -= vector9 + vector9.y * scrollMod;
				oldTouchPositions[0] = array[0];
				oldTouchPositions[1] = array[1];
				oldTouchDistance = magnitude;
			}
			yield return null;
		}
		ClampZoom();
	}

	public void StartLongPress()
	{
		GameObject screenPointObjectAuto = GetScreenPointObjectAuto();
		if (screenPointObjectAuto != null)
		{
			StopCoroutine("LongPressRoutine");
			StartCoroutine("LongPressRoutine", screenPointObjectAuto.transform);
		}
		else
		{
			currentDepth = 0;
		}
	}

	public void BreakLongPress()
	{
		if (onLongPressBreak != null)
		{
			onLongPressBreak();
		}
		StopCoroutine("LongPressRoutine");
	}

	private bool CheckClickedObject(ref Transform _transform, bool _isLongPress)
	{
		if ((currentRestrictions & Restrictions.Clicks) > Restrictions.None)
		{
			if (AllowedEntities.Count > 0)
			{
				EntityView component = _transform.GetComponent<EntityView>();
				if (component != null && AllowedEntities.Contains(component.Entity))
				{
					goto IL_0078;
				}
			}
			if (AllowedUI.Count <= 0 || !AllowedUI.Contains(_transform.gameObject))
			{
				return false;
			}
		}
		goto IL_0078;
		IL_0078:
		if (GameCamera.OnClickEntity != null)
		{
			Delegate[] invocationList = GameCamera.OnClickEntity.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				_transform = (Transform)invocationList[i].DynamicInvoke(_transform, _isLongPress);
				if (_transform == null)
				{
					return false;
				}
			}
		}
		return true;
	}

	private IEnumerator LongPressRoutine(Transform _transform)
	{
		if (!CheckClickedObject(ref _transform, true) || Map.instance.currentMode == Map.MapControlMode.Drag || !Map.instance.IsDragAvailable)
		{
			yield break;
		}
		onLongPressStart.Execute(_transform);
		float duration = 1f;
		while ((bool)_transform && _transform.gameObject.activeInHierarchy)
		{
			duration = Mathf.Clamp(duration - Time.deltaTime, 0f, 1f);
			if (onLongPressCharging != null)
			{
				float progress = 1f - duration / 1f;
				float num = Mathf.Max(0.2f * Time.smoothDeltaTime * 60f, 0.2f);
				if (progress > num)
				{
					chargingClick = false;
				}
				onLongPressCharging(_transform, progress);
			}
			if (duration <= 0f)
			{
				scrollDragFailed = true;
				currentDepth++;
				ExecuteEvents.Execute(_transform.gameObject, null, delegate(IClickChargeable _handler, BaseEventData _data)
				{
					_handler.OnLongPress();
				});
				break;
			}
			yield return null;
		}
	}

	private IEnumerator ScrollVelocity(Vector3 scrollVelocity)
	{
		while (scrollVelocity.sqrMagnitude > 0.5f)
		{
			scrollOffset += scrollVelocity * Time.deltaTime;
			scrollVelocity = Vector3.Lerp(scrollVelocity, Vector3.zero, Time.deltaTime * 10f);
			yield return null;
		}
	}

	private void ClampZoom()
	{
		StopCoroutine("ClampZoomRoutine");
		StartCoroutine("ClampZoomRoutine");
	}

	private float GetNearestZoomLevel(float _zoom)
	{
		int nearestZoomLevelIndex = GetNearestZoomLevelIndex(_zoom);
		return (nearestZoomLevelIndex < 0) ? _zoom : snapZooms[nearestZoomLevelIndex];
	}

	private int GetNearestZoomLevelIndex(float _zoom)
	{
		float num = float.MaxValue;
		int result = -1;
		for (int num2 = snapZooms.Count - 1; num2 >= 0; num2--)
		{
			float num3 = Mathf.Abs(snapZooms[num2] - _zoom);
			if (num3 < num)
			{
				num = num3;
				result = num2;
			}
		}
		return result;
	}

	public float ClampZoom(float _zoom)
	{
		return Mathf.Clamp01(_zoom);
	}

	private IEnumerator ClampZoomRoutine()
	{
		float zoomStart = zoomPrev;
		zoom = Mathf.Clamp01(zoom);
		yield return null;
		float targetZoom;
		if (snapZooms.Count == 0)
		{
			targetZoom = Mathf.Clamp(zoom, minZoomValue, maxZoomValue);
		}
		else
		{
			int nearestZoomLevelIndex = GetNearestZoomLevelIndex(zoomStart);
			int num = (int)Mathf.Sign(zoom - zoomStart);
			if (num == 0)
			{
				num = 1;
			}
			int index = nearestZoomLevelIndex + num;
			targetZoom = ((!snapZooms.IsInRange(index)) ? snapZooms[nearestZoomLevelIndex] : snapZooms[index]);
		}
		while (Mathf.Abs(targetZoom - zoom) >= 0.001f)
		{
			zoom = Mathf.Lerp(zoom, targetZoom, Time.deltaTime * ZoomSpeed);
			yield return null;
		}
		zoom = targetZoom;
	}

	private void ClampScroll()
	{
		if (borderApplied)
		{
			float num = Mathf.Lerp(borderMod.x, borderMod.y, zoom);
			Vector3 zero = Vector3.zero;
			float num2 = ccWidth - num;
			float num3 = ccDepth - num;
			Vector3 vector = new Vector3(scrollOffset.x * ccXKoef + scrollOffset.z * ccZKoef, 0f, scrollOffset.z * ccXKoef - scrollOffset.x * ccZKoef);
			zero.x = Mathf.Clamp(vector.x, ccCenter.x - num2, ccCenter.x + num2);
			zero.z = Mathf.Clamp(vector.z, ccCenter.z - num3, ccCenter.z + num3);
			vector = zero;
			scrollOffset = new Vector3(vector.x * ccXKoefInverse + vector.z * ccZKoefInverse, 0f, vector.z * ccXKoefInverse - vector.x * ccZKoefInverse);
		}
	}

	private void Click()
	{
		bool flag = (currentRestrictions & Restrictions.Clicks) == 0;
		GameObject gameObject = prevTarget;
		if (gameObject != null)
		{
			Transform _transform = gameObject.transform;
			GameCamera.OnClick.Execute(_transform);
			if (CheckClickedObject(ref _transform, false) && _transform != null)
			{
				ExecuteEvents.Execute(_transform.gameObject, null, delegate(IClickable _handler, BaseEventData _data)
				{
					_handler.OnTap();
				});
			}
			return;
		}
		currentDepth = 0;
		if (flag && onEmptySpaceClick != null)
		{
			onEmptySpaceClick();
		}
		GameCamera.OnClick.Execute(null);
		if (flag)
		{
			GameCamera.OnEmptyClick.Execute();
		}
	}

	public GameObject GetScreenPointObjectAuto()
	{
		Ray ray = camera.MouseRay();
		GameObject gameObject = null;
		GameObject screenPointCollider = GetScreenPointCollider(ray);
		if (screenPointCollider != null)
		{
			currentDepth = 0;
			if (prevTarget != screenPointCollider)
			{
				prevTarget = screenPointCollider;
				return screenPointCollider;
			}
			prevTarget = null;
		}
		int num = 0;
		while (true)
		{
			if (num++ > 100)
			{
				Debug.LogError("Infinite loop detected...");
				return gameObject;
			}
			gameObject = GetScreenPointMapObject(ray, currentDepth);
			if (!(gameObject == prevTarget) || !(gameObject != null))
			{
				break;
			}
			currentDepth++;
		}
		if (gameObject == null)
		{
			prevTarget = GetScreenPointObject(ray, currentDepth = 0);
			return prevTarget ?? screenPointCollider;
		}
		prevTarget = gameObject;
		return gameObject;
	}

	public GameObject GetScreenPointCollider()
	{
		return GetScreenPointCollider(camera.MouseRay());
	}

	public GameObject GetScreenPointMapObject(int _depth = 0)
	{
		return GetScreenPointMapObject(camera.MouseRay(), _depth);
	}

	public GameObject GetScreenPointCollider(Ray _ray)
	{
		RaycastHit hitInfo;
		if (Physics.Raycast(_ray, out hitInfo, 500f, LayersManager.clicker) || Physics.Raycast(_ray, out hitInfo, 2000f, (int)LayersManager.clickable | (int)LayersManager.area))
		{
			return hitInfo.collider.gameObject;
		}
		return null;
	}

	public GameObject GetScreenPointMapObject(Ray _ray, int _depth = 0)
	{
		float enter;
		groundPlane.Raycast(_ray, out enter);
		IMapObject mapObject = MapSimple.Instance.GetObject(_ray.GetPoint(enter), _depth);
		if (mapObject != null)
		{
			return mapObject.gameObject;
		}
		return null;
	}

	public GameObject GetScreenPointObject(int _depth = 0)
	{
		return GetScreenPointObject(camera.MouseRay(), _depth);
	}

	public GameObject GetScreenPointObject(Ray _ray, int _depth = 0)
	{
		RaycastHit hitInfo;
		if (Physics.Raycast(_ray, out hitInfo, 500f, LayersManager.clicker))
		{
			return hitInfo.collider.gameObject;
		}
		if (!Physics.Raycast(_ray, out hitInfo, 2000f, (int)LayersManager.clickable | (int)LayersManager.area))
		{
			float enter;
			groundPlane.Raycast(_ray, out enter);
			IMapObject mapObject = MapSimple.Instance.GetObject(_ray.GetPoint(enter), _depth);
			if (mapObject != null)
			{
				return mapObject.gameObject;
			}
			return null;
		}
		return hitInfo.collider.gameObject;
	}

	public GameObject[] GetScreenPointObjects(int _depth = 0)
	{
		Ray ray = camera.MouseRay();
		float enter;
		groundPlane.Raycast(ray, out enter);
		List<IMapObject> objects = MapSimple.Instance.GetObjects(ray.GetPoint(enter), _depth);
		RaycastHit[] array = Physics.RaycastAll(ray, 500f, LayersManager.clickable);
		GameObject[] array2 = new GameObject[array.Length + objects.Count];
		int num = 0;
		RaycastHit[] array3 = array;
		foreach (RaycastHit raycastHit in array3)
		{
			array2[num++] = raycastHit.transform.gameObject;
		}
		foreach (IMapObject item in objects)
		{
			array2[num++] = item.gameObject;
		}
		return array2;
	}

	public bool PointRayContainsObject(GameObject go)
	{
		Ray ray = camera.MouseRay();
		RaycastHit[] array = Physics.RaycastAll(ray, 500f, LayersManager.clickable);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].collider.gameObject == go)
			{
				return true;
			}
		}
		return false;
	}

	public Vector3 ScreenPointToNavCoord()
	{
		return ScreenPointToNavCoord(Input.mousePosition);
	}

	public Vector3 ScreenPointToNavCoord(Vector2 _screenPoint, Camera _camera = null)
	{
		if (_camera == null)
		{
			_camera = camera;
		}
		Ray ray = _camera.ViewportPointToRay(new Vector3(_screenPoint.x / (float)Screen.width, _screenPoint.y / (float)Screen.height));
		float enter;
		groundPlane.Raycast(ray, out enter);
		Vector3 point = ray.GetPoint(enter);
		point.y = 0f;
		return point;
	}

	public Vector3 GetPivot()
	{
		Ray ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
		float enter;
		groundPlane.Raycast(ray, out enter);
		return ray.GetPoint(enter);
	}

	public T FindNearest<T>(IList<T> _list) where T : EntityBase
	{
		Vector3 pivot = GetPivot();
		T result = (T)null;
		float num = float.MaxValue;
		foreach (T item in _list)
		{
			T current = item;
			float sqrMagnitude = (pivot - current.ViewObjectWorldPosition).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				result = current;
				num = sqrMagnitude;
			}
		}
		return result;
	}

	public GameObject FindNearest(IList<GameObject> _list)
	{
		Vector3 pivot = GetPivot();
		GameObject result = null;
		float num = float.MaxValue;
		foreach (GameObject item in _list)
		{
			if (!(item == null))
			{
				float sqrMagnitude = (pivot - item.transform.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					result = item;
					num = sqrMagnitude;
				}
			}
		}
		return result;
	}

	public static Vector3 PointViewport2World(Vector2 _viewportPoint, Camera _camera = null)
	{
		if (_camera == null)
		{
			_camera = instance.camera;
		}
		Ray ray = _camera.ViewportPointToRay(_viewportPoint);
		float enter;
		groundPlane.Raycast(ray, out enter);
		Vector3 point = ray.GetPoint(enter);
		point.y = 0f;
		return point;
	}

	public static Vector3 PointCamera()
	{
		return instance.scrollOffset;
	}

	public void SortByDistance(List<EntityBase> _list)
	{
		SortByDistance(_list, PointCamera());
	}

	public void SortByDistance(List<EntityBase> _list, Vector3 _center)
	{
		_list.Sort((EntityBase _e1, EntityBase _e2) => SortByDistance(_e1, _e2, _center));
	}

	private int SortByDistance(EntityBase _e1, EntityBase _e2, Vector3 _center)
	{
		float value = (_center - _e1.ViewObjectPosition).sqrMagnitude - (_center - _e2.ViewObjectPosition).sqrMagnitude;
		return Math.Sign(value);
	}

	public static void SetCameraShake(float force, bool stackShake, float duration)
	{
		shakeEndTime = Time.time + duration;
		if (!stackShake)
		{
			instance.InterruptShakeRoutines();
		}
		instance.StartCoroutine("CameraShake", force);
	}

	private void InterruptShakeRoutines()
	{
		StopCoroutine("CameraShakeFadeAway");
		StopCoroutine("CameraShake");
		shakeFadeDone = true;
	}

	private IEnumerator CameraShake(float force)
	{
		while (Time.time < shakeEndTime)
		{
			shakeOffset = Vector3.Lerp(shakeOffset, new Vector3(Mathf.PerlinNoise(0f, Time.time * force) * 0.1f - 0.05f, 0f, Mathf.PerlinNoise(Time.time * force, Time.time * force) * 0.1f - 0.05f), Time.deltaTime * force);
			ApplyCurrentShake();
			yield return null;
		}
		if (shakeFadeDone)
		{
			StartCoroutine("CameraShakeFadeAway");
		}
	}

	private IEnumerator CameraShakeFadeAway()
	{
		shakeFadeDone = false;
		while (shakeOffset.sqrMagnitude > 0.001f)
		{
			shakeOffset = Vector3.Lerp(shakeOffset, Vector3.zero, Time.deltaTime);
			ApplyCurrentShake();
			yield return null;
		}
		shakeOffset = Vector3.zero;
		shakeFadeDone = true;
	}

	private void ApplyCurrentShake()
	{
		if (prevShake != Vector3.zero)
		{
			base.transform.position -= prevShake;
			prevShake = Vector3.zero;
		}
		if (shakeOffset != Vector3.zero)
		{
			base.transform.position += shakeOffset;
			prevShake = shakeOffset;
		}
	}

	public void Shake()
	{
		StopCoroutine("ShakeRoutine");
		StartCoroutine("ShakeRoutine");
	}

	private IEnumerator ShakeRoutine()
	{
		float shakeEndTime = Time.time + 0.33f;
		while (Time.time < shakeEndTime)
		{
			shakeOffset = UnityEngine.Random.insideUnitCircle.normalized * 0.25f;
			yield return new WaitForFixedUpdate();
			yield return new WaitForFixedUpdate();
			yield return new WaitForFixedUpdate();
		}
		yield return new WaitForFixedUpdate();
		shakeOffset = Vector3.zero;
	}

	public static bool ScreenContainsPoint(Vector3 point)
	{
		return rect.Contains(instance.camera.WorldToViewportPoint(point));
	}

	public void Show(RectTransform rect)
	{
		float num = rect.rect.width / HUD.rect.rect.width;
		float num2 = rect.rect.height / HUD.rect.rect.height;
		float xBorder = (float)Screen.width * num * 0.5f;
		float yBorder = (float)Screen.height * num2 * 0.5f;
		Ray ray;
		float dist;
		if (camera.orthographic)
		{
			Vector2 vector = RectTransformUtility.WorldToScreenPoint(HUD.Camera, rect.position);
			Vector2 vector2 = vector;
			vector2.x = Mathf.Clamp(vector2.x, xBorder, (float)Screen.width - xBorder);
			vector2.y = Mathf.Clamp(vector2.y, yBorder, (float)Screen.height - yBorder);
			if (!(vector2 == vector))
			{
				Vector2 vector3 = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
				vector3 += vector - vector2;
				ray = Camera.main.ScreenPointToRay(vector3);
				groundPlane.Raycast(ray, out dist);
				Show(ray.GetPoint(dist));
			}
			return;
		}
		Show(Vector3.zero, delegate(out Vector3 position)
		{
			Vector2 vector4 = RectTransformUtility.WorldToScreenPoint(HUD.Camera, rect.position);
			Vector2 vector5 = vector4;
			vector5.x = Mathf.Clamp(vector5.x, xBorder, (float)Screen.width - xBorder);
			vector5.y = Mathf.Clamp(vector5.y, yBorder, (float)Screen.height - yBorder);
			if (vector5 == vector4)
			{
				position = Vector3.zero;
				return false;
			}
			Vector2 vector6 = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
			vector6 += vector4 - vector5;
			ray = Camera.main.ScreenPointToRay(vector6);
			groundPlane.Raycast(ray, out dist);
			position = ray.GetPoint(dist);
			return true;
		});
	}

	public void Zoom(ZoomLevel _level, bool _instant = false)
	{
		Zoom(GetZoomValue(_level), _instant);
	}

	public void Zoom(float _level, bool _instant = false)
	{
		_level = ClampZoom(_level);
		StopCoroutine("doZoom");
		if (!_instant)
		{
			StartCoroutine("doZoom", _level);
		}
		else
		{
			SetZoom(_level);
		}
	}

	private IEnumerator doZoom(float _level)
	{
		Block(this, GetRestrictions(this) | Restrictions.Zoom);
		float prog = 0f;
		float zoomStart = zoom;
		while (prog < 1f)
		{
			SetZoom(Easing.easeInOutSine(zoomStart, _level, prog));
			prog += Time.deltaTime;
			yield return new WaitForFixedUpdate();
		}
		SetZoom(_level);
		Block(this, GetRestrictions(this) & ~Restrictions.Zoom);
	}

	public void Show(Vector3 point, ShowEventHandler onShowPositionCalculate = null, float _showDuration = 0f)
	{
		CurrentZoomTargets.Clear();
		Unblock(this);
		StopAllCoroutines();
		if (show)
		{
			scrollOffset = base.transform.position - cameraOffset - shakeOffset;
		}
		StartCoroutine(ShowRoutine(GetCameraPosition(point), onShowPositionCalculate, _showDuration));
	}

	public void Show(MapObject _target, ShowEventHandler onShowPositionCalculate = null, float _showDuration = 0f)
	{
		if (!(_target == null))
		{
			CurrentZoomTargets.Clear();
			CurrentZoomTargets.Add(_target.transform);
			Vector3 point = _target.transform.position + GetCenterOffset(_target);
			Show(point, onShowPositionCalculate, _showDuration);
		}
	}

	public void ShowInstant(Vector3 point)
	{
		Unblock(this);
		StopAllCoroutines();
		CurrentZoomTargets.Clear();
		base.transform.position = point + cameraOffset;
		scrollOffset = point;
		show = false;
		OnEnable();
	}

	public void MoveTo(Vector3 _position, bool _finaliseZoom = true)
	{
		CurrentZoomTargets.Clear();
		base.transform.position = _position;
		Ray ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
		float enter;
		groundPlane.Raycast(ray, out enter);
		enter += 1f;
		_zoom = (0f - enter - minZoom) / (maxZoom - minZoom);
		_zoom = Mathf.Sqrt(Mathf.Abs(_zoom)) * Mathf.Sign(_zoom);
		zoomPrev = _zoom;
		if (!camera.orthographic)
		{
			camera.fieldOfView = 5f;
			cameraOffset = base.transform.forward * (0f - enter);
		}
		scrollOffset = _position - cameraOffset - shakeOffset;
		GameCamera.OnZoom.Execute(_zoom);
		if (_finaliseZoom)
		{
			Zoom(_zoom);
		}
	}

	public void Follow(Transform _target)
	{
		CurrentZoomTargets.Clear();
		CurrentZoomTargets.Add(_target);
		Unblock(this);
		StopAllCoroutines();
		if (show)
		{
			scrollOffset = base.transform.position - cameraOffset - shakeOffset;
		}
		StartCoroutine(FollowRoutine(_target));
	}

	public void ClearTarget()
	{
		CurrentZoomTargets.Clear();
		StopCoroutine("FollowRoutine");
		target = null;
	}

	private IEnumerator ShowRoutine(Vector3 point, ShowEventHandler onShowPositionCalculate = null, float _showDuration = 0f)
	{
		Block(this, GetRestrictions(this) | Restrictions.Move);
		float curveProgress = 0f;
		show = true;
		yield return null;
		if (_showDuration <= 0f)
		{
			_showDuration = showDuration + Mathf.Max(0f, (GetCameraPosition(point) + cameraOffset - base.transform.position).magnitude - 10f) * 0.25f;
		}
		_showDuration = 1f / _showDuration;
		while (curveProgress < 1f && (point + cameraOffset - base.transform.position).sqrMagnitude > 0.25f)
		{
			yield return new WaitForEndOfFrame();
			if (onShowPositionCalculate != null && !onShowPositionCalculate(out point))
			{
				break;
			}
			point.y = 0f;
			curveProgress += Time.deltaTime * _showDuration;
			base.transform.position = Vector3.Lerp(base.transform.position, point + cameraOffset, showApproachCurve.Evaluate(Mathf.Clamp01(curveProgress))) + shakeOffset;
		}
		scrollOffset = base.transform.position - cameraOffset - shakeOffset;
		Block(this, GetRestrictions(this) & ~Restrictions.Move);
		show = false;
		OnEnable();
		if (this.onCameraReach != null)
		{
			this.onCameraReach();
		}
	}

	public Vector3 GetHeightOffset(float _height)
	{
		float num = (0f - _height) / heightPerCell;
		return new Vector3(num, 0f, num);
	}

	public Vector3 GetCenterOffset(MapObject _object)
	{
		if (_object == null)
		{
			return Vector3.zero;
		}
		return GetHeightOffset(0.5f * _object.MapSize.y);
	}

	private Vector3 GetCameraPosition(Vector3 _worldPosition)
	{
		return new Vector3(_worldPosition.x, 0f, _worldPosition.z) + GetHeightOffset(_worldPosition.y);
	}

	public void StopFollow()
	{
		if (CurrentZoomTargets.Count != 0)
		{
			CurrentZoomTargets.Clear();
			Unblock(this);
			StopAllCoroutines();
			GameCamera.OnStopFollow.Execute();
			show = false;
			OnEnable();
		}
	}

	private IEnumerator FollowRoutine(Transform _target)
	{
		if (_target == null)
		{
			yield break;
		}
		Block(this, GetRestrictions(this) | Restrictions.Move);
		float curveProgress = 0f;
		show = true;
		Transform transSelf = base.transform;
		Vector3 offset = Vector3.zero;
		MapObject component = _target.GetComponent<MapObject>();
		if (component != null)
		{
			offset = GetCenterOffset(component);
		}
		else
		{
			BoxCollider component2 = _target.GetComponent<BoxCollider>();
			if (component2 != null)
			{
				offset = GetHeightOffset(component2.size.y * 0.5f);
			}
		}
		yield return null;
		bool reached = false;
		float showDuration = this.showDuration + Mathf.Max(0f, (GetCameraPosition(_target.position) + cameraOffset + offset - base.transform.position).magnitude - 10f) * 0.25f;
		while (true)
		{
			yield return new WaitForEndOfFrame();
			if (_target == null)
			{
				break;
			}
			Vector3 endPos = GetCameraPosition(_target.position) + cameraOffset + offset;
			bool progressCondition = curveProgress >= 1f || (endPos - transSelf.position).sqrMagnitude < 0.25f;
			if (progressCondition && !reached)
			{
				reached = true;
				Block(this, GetRestrictions(this) & ~Restrictions.Move);
				OnEnable();
				if (this.onCameraReach != null)
				{
					this.onCameraReach();
				}
			}
			if (progressCondition && Input.GetMouseButton(0) && (GetRestrictions() & Restrictions.Map) == 0)
			{
				break;
			}
			curveProgress = Mathf.Min(1f, curveProgress + Time.deltaTime / showDuration);
			if (curveProgress < 1f)
			{
				base.transform.position = Vector3.Lerp(base.transform.position, endPos, showApproachCurve.Evaluate(Mathf.Clamp01(curveProgress))) + shakeOffset;
			}
			else
			{
				base.transform.position = Vector3.Lerp(base.transform.position, endPos, Time.deltaTime * 5f) + shakeOffset;
			}
		}
		if (_target != null)
		{
			scrollOffset = GetCameraPosition(_target.position) + offset;
		}
		else
		{
			scrollOffset = base.transform.position - cameraOffset - shakeOffset;
		}
		CurrentZoomTargets.Clear();
		GameCamera.OnStopFollow.Execute();
		show = false;
	}

	public void Follow(IList<Transform> _targets)
	{
		CurrentZoomTargets.Clear();
		CurrentZoomTargets.AddRange(_targets);
		Unblock(this);
		StopAllCoroutines();
		if (show)
		{
			scrollOffset = base.transform.position - cameraOffset - shakeOffset;
		}
		StartCoroutine(FollowRoutine(_targets));
	}

	private IEnumerator FollowRoutine(IList<Transform> _targets)
	{
		Vector3 targetPoint;
		if (_targets == null || !GetCenterPoint(_targets, out targetPoint))
		{
			yield break;
		}
		Block(this, GetRestrictions(this) | Restrictions.Move);
		float curveProgress = 0f;
		show = true;
		Transform transSelf = base.transform;
		float cnt = 0f;
		Vector3 offset = Vector3.zero;
		foreach (Transform _target in _targets)
		{
			MapObject component = _target.GetComponent<MapObject>();
			if (component != null)
			{
				offset *= cnt++;
				offset = (offset + GetCenterOffset(component)) / cnt;
			}
		}
		yield return null;
		float showDuration = this.showDuration + Mathf.Max(0f, (GetCameraPosition(targetPoint) + cameraOffset + offset - base.transform.position).magnitude - 10f) * 0.25f;
		bool reached = false;
		while (true)
		{
			bool progressCondition = curveProgress >= 1f || (targetPoint + cameraOffset + offset - transSelf.position).sqrMagnitude < 0.25f;
			if (progressCondition && !reached)
			{
				reached = true;
				Block(this, GetRestrictions(this) & ~Restrictions.Move);
				OnEnable();
				if (this.onCameraReach != null)
				{
					this.onCameraReach();
				}
			}
			if (progressCondition && Input.GetMouseButton(0) && (GetRestrictions() & Restrictions.Map) == 0)
			{
				break;
			}
			yield return new WaitForEndOfFrame();
			if (!GetCenterPoint(_targets, out targetPoint))
			{
				yield break;
			}
			curveProgress = Mathf.Min(1f, curveProgress + Time.deltaTime / showDuration);
			if (curveProgress < 1f)
			{
				base.transform.position = Vector3.Lerp(base.transform.position, targetPoint + cameraOffset + offset, showApproachCurve.Evaluate(Mathf.Clamp01(curveProgress))) + shakeOffset;
			}
			else
			{
				base.transform.position = Vector3.Lerp(base.transform.position, targetPoint + cameraOffset + offset, Time.deltaTime * 5f) + shakeOffset;
			}
		}
		scrollOffset = base.transform.position - cameraOffset - shakeOffset;
		CurrentZoomTargets.Clear();
		GameCamera.OnStopFollow.Execute();
		show = false;
	}

	private bool GetCenterPoint(IList<Transform> _targets, out Vector3 _output)
	{
		int num = 0;
		Vector3 zero = Vector3.zero;
		for (int num2 = _targets.Count - 1; num2 >= 0; num2--)
		{
			Transform transform = _targets[num2];
			if (transform != null)
			{
				zero += transform.position.SetY(0f);
				num++;
			}
		}
		_output = zero / num;
		return num > 0;
	}

	public static void StartDragOverObserving(MonoBehaviour target, GameObject gameObject, EventHandler onDragOver)
	{
		target.StartCoroutine(DragHandlerRoutine(gameObject, onDragOver));
	}

	private static IEnumerator DragHandlerRoutine(GameObject gameObject, EventHandler onDragOver)
	{
		while (Input.GetMouseButton(0))
		{
			if (gameObject == instance.GetScreenPointObject())
			{
				if (onDragOver != null)
				{
					onDragOver();
				}
				break;
			}
			yield return null;
		}
	}

	public void ShowObject(Transform _trans, UnityEngine.Object _owner = null, bool _showVignette = true, Vector3 offset = default(Vector3), bool needGetBackZoom = true)
	{
		if (_owner == null)
		{
			_owner = this;
		}
		showOwner = _owner;
		GUIManager.Instance.CloseAllWindows(true);
		if (FloatingGUI.GetTarget(_owner) != _trans)
		{
			EntityView component = _trans.GetComponent<EntityView>();
			if (component == null)
			{
				FloatingGUI.ArrowShow(_owner, _trans, (!(offset == default(Vector3))) ? offset : Vector3.up);
			}
			else
			{
				FloatingGUI.ArrowShow(_owner, component.Entity, (!(offset == default(Vector3))) ? offset : Vector3.up);
			}
		}
		FloatingGUI.SetVisible(_owner, true);
		if (target != null)
		{
			ClickTarget();
		}
		target = _trans;
		if (!(target == null))
		{
			if (needGetBackZoom)
			{
				zoomBeforeShow = instance.zoom;
			}
			Allow(_owner, Restrictions.None, null, new GameObject[1] { target.gameObject });
			OnClick += OnClickAnywhere;
			OnStopFollow += ClickTarget;
			instance.Follow(_trans);
			Collider component2 = _trans.GetComponent<Collider>();
			if (component2 != null)
			{
				float level = (component2.bounds.size.x * 0.7f + component2.bounds.size.z * 0.7f) * 0.05f;
				instance.Zoom(level);
			}
			else
			{
				instance.Zoom(ZoomLevel.Close);
			}
			if (_showVignette)
			{
				GUIVignette.Show();
			}
		}
	}

	private void OnClickAnywhere(Transform _transform)
	{
		bool flag = (currentRestrictions & Restrictions.Clicks) == 0;
		FloatingGUI.SetVisible(showOwner, false);
		if (flag)
		{
			ClickTarget();
		}
	}

	private void ClickTarget()
	{
		OnStopFollow -= ClickTarget;
		if (showOwner == null)
		{
			showOwner = this;
		}
		OnClick -= OnClickAnywhere;
		Disallow(showOwner);
		if (zoomBeforeShow >= 0f)
		{
			float value = zoomBeforeShow;
			GUIManager.Instance.CallTimeout(delegate
			{
				instance.Zoom(value);
			}, 0.15f);
		}
		zoomBeforeShow = -1f;
		GUIVignette.Hide();
		FloatingGUI.Hide(showOwner);
		FloatingGUI.SetVisible(showOwner, false);
		target = null;
	}
}

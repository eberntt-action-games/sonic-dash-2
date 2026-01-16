using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Fences;
using Foranj.SDK.GUI;
using Pathfinding;
using UnityEngine;

public class Map : MonoBehaviour
{
	public delegate void MapObjectEventHandler(MapObject mapObject);

	public delegate void GridUpdateEventHandler(Vector3 center, int onGridUpdatewidth, int depth, float _angle);

	public delegate void ConfirmationDelegate(ref bool isAllowed);

	public delegate void CancelDelegate(ref bool isAllowed, bool _failedToAccept);

	public delegate void DargEndDelegate(ref bool _showConfirm);

	public enum MapControlMode
	{
		Normal = 0,
		Tutorial = 1,
		Drag = 2
	}

	public static Map instance;

	[Header("Editor Grid Drawing")]
	public int width = 50;

	public int height = 50;

	public int GridSize = 12;

	protected MapObject currentMapObject;

	[HideInInspector]
	public Bounds sceneBounds;

	public static GridUpdateEventHandler onGridUpdate;

	private Action OnDragConfirm;

	private Action OnDragCancel;

	public const uint basePenalty = 0u;

	private Coroutine deselectRoutione;

	public static bool a;

	[Header("Camera Borders")]
	public BoxCollider MapBorders;

	private Vector3 objectOrigin;

	private bool flipOrigin;

	[Header("Entity movement")]
	[SerializeField]
	private int minDragLevel = 4;

	private Vector3 lastAllowedPoint;

	private bool allow;

	private bool dragInProgress;

	private float DragModeTimer;

	private static int[] dirs = new int[4] { 1, 2, 3, 0 };

	private static int[] side = new int[4]
	{
		(dirs[0] + 3) % 4,
		(dirs[1] + 3) % 4,
		(dirs[2] + 3) % 4,
		(dirs[3] + 3) % 4
	};

	private static int[] steps = new int[4];

	protected GameCamera gameCamera
	{
		get
		{
			return GameCamera.instance;
		}
	}

	public bool IsDragAvailable
	{
		get
		{
			return Player.Current.level >= minDragLevel;
		}
	}

	public MapControlMode currentMode { get; private set; }

	public MapObject CurrenltyDragged
	{
		get
		{
			return (currentMode != MapControlMode.Drag) ? null : currentMapObject;
		}
	}

	public event MapObjectEventHandler onObjectSelect;

	public event MapObjectEventHandler onObjectDeselect;

	public static event ConfirmationDelegate BeforeDragConfirm;

	public static event CancelDelegate BeforeDragCancel;

	public static event DargEndDelegate BeforeDragEnd;

	public static event Action<MapObject> OnDragEnd;

	public static event Action<MapObject> OnDragFinalize;

	public static event Action<MapObject> OnApplyNavArea;

	private void Awake()
	{
		instance = this;
		GUIManager.OnWindowClosed += TimeoutDeselect;
		GUIManager.OnWindowOpened += CancelDeselect;
		GameCamera.instance.onDragEnd += onDragEnd;
		Player.OnBeforeLoad += Reset;
	}

	private void Reset(Player _player, bool _isFirstLoad)
	{
		if (!_player.IsCurrent() || !_isFirstLoad)
		{
			DragCancel();
			DeselectCurrentMapObject(null);
			Clear();
		}
	}

	private void CancelDeselect(WindowBase _windowBase)
	{
		if (deselectRoutione != null)
		{
			StopCoroutine(deselectRoutione);
			deselectRoutione = null;
		}
	}

	private void TimeoutDeselect(WindowBase _windowBase)
	{
		if (deselectRoutione == null && !GUIManager.Instance.AnyWindowsOpened())
		{
			deselectRoutione = StartCoroutine(Deselection());
		}
	}

	private IEnumerator Deselection()
	{
		yield return null;
		SelectionHighlight.instance.Hide();
		RoadHighlight.instance.Hide();
		deselectRoutione = null;
	}

	private IEnumerator Start()
	{
		yield return null;
		InitNav();
		yield return null;
		a = true;
		NormalMode();
		ApplyTownUnitsToGrid();
	}

	private void OnDestroy()
	{
		instance = null;
	}

	public void InitNav()
	{
		GridGraph gridGraph = AstarPath.active.astarData.graphs[0] as GridGraph;
		sceneBounds = default(Bounds);
		sceneBounds.extents = new Vector3(gridGraph.Width, 1f, gridGraph.Depth);
		sceneBounds.center = gridGraph.center;
		float angle = 0f;
		Bounds bounds;
		if (MapBorders != null)
		{
			bounds = new Bounds(MapBorders.transform.position + MapBorders.center, MapBorders.size);
			angle = MapBorders.transform.rotation.eulerAngles.y;
		}
		else
		{
			bounds = sceneBounds;
		}
		if (onGridUpdate != null)
		{
			onGridUpdate(bounds.center, (int)bounds.size.x, (int)bounds.size.z, angle);
		}
	}

	public virtual void SelectMapObject(MapObject mapObject)
	{
		if ((bool)currentMapObject)
		{
			DeselectCurrentMapObject(null, true);
		}
		if (this.onObjectSelect != null)
		{
			this.onObjectSelect(mapObject);
		}
		if (mapObject.Draggable)
		{
			gameCamera.onTryObjectDrag += OnTryObjectDrag;
			gameCamera.onDragCellProgress += OnObjectDragProgress;
			gameCamera.onDragEnd += OnObjectDragEnd;
			GameCamera.OnClick += delegate(Transform _target)
			{
				if ((GameCamera.GetRestrictions() & GameCamera.Restrictions.Clicks) == 0)
				{
					DeselectCurrentMapObject(_target, true);
				}
			};
		}
		currentMapObject = mapObject;
		ShowBubble(currentMapObject);
	}

	public void DeselectCurrentMapObject(Transform _target)
	{
		DeselectCurrentMapObject(_target, false);
	}

	public virtual void DeselectCurrentMapObject(Transform _target, bool _forced)
	{
		if ((bool)currentMapObject && (!(_target != null) || (!(_target == currentMapObject.transform) && !_target.IsChildOf(currentMapObject.transform))) && DragAccept(_forced))
		{
			if ((bool)currentMapObject)
			{
				currentMapObject.Deselect();
			}
			if (this.onObjectDeselect != null)
			{
				this.onObjectDeselect(currentMapObject);
			}
			gameCamera.onTryObjectDrag -= OnTryObjectDrag;
			gameCamera.onDragCellProgress -= OnObjectDragProgress;
			gameCamera.onDragEnd -= OnObjectDragEnd;
			GameCamera.OnClick -= DeselectCurrentMapObject;
			currentMapObject = null;
		}
	}

	protected void Clear()
	{
		GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
		GridNode[] nodes = gridGraph.nodes;
		foreach (GridNode gridNode in nodes)
		{
			gridNode.mapObject = null;
			gridNode.Penalty = 0u;
		}
	}

	protected void ApplyTownUnitsToGrid(MapObject exeption = null)
	{
		if (AstarPath.active == null || AstarPath.active.astarData == null)
		{
			Debug.LogError("AstarPath is inactive");
			return;
		}
		GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
		if (gridGraph == null)
		{
			Debug.LogError("No GripGraph found for AstarPath");
			return;
		}
		List<GraphNode> nodesInArea = gridGraph.GetNodesInArea(sceneBounds);
		if (nodesInArea == null || nodesInArea.Count == 0)
		{
			Debug.LogError("No nodes found.");
			return;
		}
		foreach (GraphNode item in nodesInArea)
		{
			item.mapObject = null;
			item.Penalty = 0u;
		}
		foreach (MapObject @object in MapObject.objectList)
		{
			MapObject.Type objectType = @object.ObjectType;
			if (objectType != MapObject.Type.YardUnit && objectType != MapObject.Type.FreeWalker)
			{
				ApplyNavArea(@object.BoundingBoxCeiled, @object, exeption != @object);
			}
		}
	}

	public static bool FindFreeSpace(MapObject _object, Vector3 _position, out Vector3 _result, int _radius = -1)
	{
		_position = SnapToNavGrid(_position, _object.MapSize);
		_result = _position;
		if (CheckFreeSpace(_object, _position))
		{
			return true;
		}
		float num2;
		float num = (num2 = _position.x);
		float num4;
		float num3 = (num4 = _position.z);
		if (_radius <= 0)
		{
			_radius = Mathf.Clamp((int)Mathf.Max(_object.MapSize.x, _object.MapSize.y) - 1, 1, 4);
		}
		while (_radius > 0)
		{
			_radius--;
			num -= 1f;
			num3 -= 1f;
			num2 += 1f;
			num4 += 1f;
			float z = num3;
			float num5;
			for (num5 = _position.x; num5 <= num2; num5 += 1f)
			{
				if (CheckFreeSpace(_object, new Vector3(num5, 0f, z)))
				{
					_result = new Vector3(num5, 0f, z);
					return true;
				}
			}
			for (num5 = _position.x; num5 >= num; num5 -= 1f)
			{
				if (CheckFreeSpace(_object, new Vector3(num5, 0f, z)))
				{
					_result = new Vector3(num5, 0f, z);
					return true;
				}
			}
			z = num4;
			for (num5 = _position.x; num5 <= num2; num5 += 1f)
			{
				if (CheckFreeSpace(_object, new Vector3(num5, 0f, z)))
				{
					_result = new Vector3(num5, 0f, z);
					return true;
				}
			}
			for (num5 = _position.x; num5 >= num; num5 -= 1f)
			{
				if (CheckFreeSpace(_object, new Vector3(num5, 0f, z)))
				{
					_result = new Vector3(num5, 0f, z);
					return true;
				}
			}
			num5 = num;
			for (z = _position.z; z <= num4; z += 1f)
			{
				if (CheckFreeSpace(_object, new Vector3(num5, 0f, z)))
				{
					_result = new Vector3(num5, 0f, z);
					return true;
				}
			}
			for (z = _position.z; z >= num3; z -= 1f)
			{
				if (CheckFreeSpace(_object, new Vector3(num5, 0f, z)))
				{
					_result = new Vector3(num5, 0f, z);
					return true;
				}
			}
			num5 = num2;
			for (z = _position.z; z <= num4; z += 1f)
			{
				if (CheckFreeSpace(_object, new Vector3(num5, 0f, z)))
				{
					_result = new Vector3(num5, 0f, z);
					return true;
				}
			}
			for (z = _position.z; z >= num3; z -= 1f)
			{
				if (CheckFreeSpace(_object, new Vector3(num5, 0f, z)))
				{
					_result = new Vector3(num5, 0f, z);
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckFreeSpace(MapObject _object, Vector3 _position)
	{
		EntityView viewObject = _object.data.Entity.ViewObject;
		if (viewObject == null)
		{
			return false;
		}
		GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
		List<GraphNode> nodesInArea = gridGraph.GetNodesInArea(_object.BoundingBoxCeiledFor(_position));
		bool result = true;
		if ((int)_object.MapSize.x * (int)_object.MapSize.z != nodesInArea.Count)
		{
			result = false;
		}
		else
		{
			foreach (GraphNode item in nodesInArea)
			{
				if (!NodeIsAvailable(_object, item))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	protected void OnTryObjectDrag(ref Transform _draggedObject)
	{
		Transform transform = OnTryObjectDrag(false);
		if (transform != null)
		{
			_draggedObject = transform;
		}
	}

	protected Transform OnTryObjectDrag(bool _noRaycast)
	{
		if (!currentMapObject || currentMode != MapControlMode.Drag)
		{
			return null;
		}
		if (!Player.Active.IsCurrent())
		{
			return currentMapObject.transform;
		}
		EntityBuilder entityBuilder = currentMapObject.data.Entity as EntityBuilder;
		EntityCategory entityCategory = ((!(entityBuilder != null)) ? currentMapObject.data.Entity.EntityData.Category : entityBuilder.Entity.Category);
		if (entityCategory != EntityCategory.Fence)
		{
			ApplyNavArea(CurrenltyDragged.BoundingBoxCeiled, CurrenltyDragged);
		}
		if (_noRaycast)
		{
			_OnTryObjectDrag();
			return currentMapObject.transform;
		}
		GameObject[] screenPointObjects = GameCamera.instance.GetScreenPointObjects();
		GameObject[] array = screenPointObjects;
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject != currentMapObject.gameObject))
			{
				_OnTryObjectDrag();
				return currentMapObject.transform;
			}
		}
		return null;
	}

	private void _OnTryObjectDrag()
	{
		if (!dragInProgress)
		{
			objectOrigin = (lastAllowedPoint = currentMapObject.transform.position);
			flipOrigin = currentMapObject.IsFlipped;
			dragInProgress = true;
		}
		OnObjectDragProgress();
	}

	protected bool OnObjectDragProgress()
	{
		if (currentMapObject == null)
		{
			return false;
		}
		GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
		List<GraphNode> nodesInArea = gridGraph.GetNodesInArea(currentMapObject.BoundingBoxCeiled);
		EntityView viewObject = currentMapObject.data.Entity.ViewObject;
		EntityBuilder entityBuilder = currentMapObject.data.Entity as EntityBuilder;
		EntityCategory entityCategory = ((!(entityBuilder != null)) ? viewObject.Entity.EntityData.Category : entityBuilder.Entity.Category);
		CollisionHighlight.instance.ShowCollisions(currentMapObject, nodesInArea);
		allow = true;
		if ((int)currentMapObject.MapSize.x * (int)currentMapObject.MapSize.z != nodesInArea.Count)
		{
			allow = false;
		}
		else
		{
			foreach (GraphNode item in nodesInArea)
			{
				if (!NodeIsAvailable(currentMapObject, item))
				{
					allow = false;
					break;
				}
			}
		}
		if (allow)
		{
			lastAllowedPoint = currentMapObject.transform.position;
		}
		if (!allow)
		{
			SoaringText.instance.Init(Language.Get("DragNotAllowed"));
			SelectionHighlight.instance.Hide();
		}
		else
		{
			if (entityCategory != EntityCategory.Fence)
			{
				ApplyNavArea(currentMapObject.BoundingBoxCeiled, currentMapObject);
			}
			else
			{
				MapObject mapObject = nodesInArea.First().mapObject;
				if (mapObject == null || mapObject.data.Entity.EntityData.Category != EntityCategory.House)
				{
					mapObject = nodesInArea.First().GetMapObjectBySafetyNode();
				}
				if (mapObject != null)
				{
					SelectionHighlight.instance.ShowHighlight(mapObject.transform.position, new Vector2(mapObject.MapSize.x + 2f, mapObject.MapSize.z + 2f));
				}
			}
			SoaringText.instance.Hide();
		}
		return allow;
	}

	private void ShowConfirm()
	{
		if (currentMapObject.data.Entity.EntityData.Category != EntityCategory.Road)
		{
			EntityView view = currentMapObject.View;
			if (!(view.Entity is EntityBuilder) || ((EntityBuilder)view.Entity).IsSet)
			{
				UIConfirmBuyEntity.instance.Open(view.Entity);
			}
			Bubbles.ShowConfirm(currentMapObject.BubbleNode, delegate
			{
				DragAccept();
				Player.Current.Entities.FoundationsOn = false;
			}, delegate
			{
				DragCancel();
				Player.Current.Entities.FoundationsOn = false;
			}, DoFlip);
		}
		else
		{
			DragAccept();
		}
	}

	public void DoFlip()
	{
		if (currentMapObject != null)
		{
			currentMapObject.data.IsFlipped = !currentMapObject.data.IsFlipped;
		}
	}

	public bool DragAccept()
	{
		return DragAccept(false);
	}

	public bool DragAccept(bool _forced)
	{
		if (!dragInProgress || currentMapObject == null)
		{
			return true;
		}
		if (currentMapObject.data.Entity is EntityBuilder)
		{
			EntityData entity = (currentMapObject.data.Entity as EntityBuilder).Entity;
			EntityYard entityYard = EntityAnimal.FindYard(entity, currentMapObject.transform.position);
			allow = entityYard != null;
		}
		if (!allow && currentMapObject != null)
		{
			Vector3 _result = currentMapObject.transform.position;
			allow = FindFreeSpace(currentMapObject, _result, out _result);
			if (allow)
			{
				currentMapObject.transform.position = _result;
			}
		}
		bool isAllowed = true;
		if (!allow && currentMapObject != null)
		{
			if (Map.BeforeDragCancel != null)
			{
				Map.BeforeDragCancel(ref isAllowed, true);
			}
			if (!isAllowed && !_forced)
			{
				ShowConfirm();
				return false;
			}
			objectOrigin = lastAllowedPoint;
			DragCancel(_forced);
			return true;
		}
		if (Map.BeforeDragConfirm != null)
		{
			Map.BeforeDragConfirm(ref isAllowed);
		}
		if (!isAllowed && !_forced)
		{
			return true;
		}
		DragFinalize();
		OnDragConfirm.Execute();
		OnDragConfirm = null;
		OnDragCancel = null;
		return true;
	}

	public bool DragCancel()
	{
		return DragCancel(false);
	}

	public bool DragCancel(bool _forced)
	{
		if (!dragInProgress)
		{
			return true;
		}
		bool isAllowed = true;
		if (Map.BeforeDragCancel != null)
		{
			Map.BeforeDragCancel(ref isAllowed, false);
		}
		if (!isAllowed && !_forced)
		{
			return false;
		}
		if (currentMapObject != null)
		{
			currentMapObject.transform.position = objectOrigin;
			currentMapObject.data.SetFlipped(flipOrigin, false);
		}
		DragFinalize();
		OnDragCancel.Execute();
		return true;
	}

	protected void DragFinalize()
	{
		if ((bool)CollisionHighlight.instance)
		{
			CollisionHighlight.instance.HideCollisions();
		}
		SoaringText.instance.Hide();
		MapObject a = currentMapObject;
		if (currentMapObject != null)
		{
			HideBubble();
			if (dragInProgress)
			{
				EntityBuilder entityBuilder = currentMapObject.data.Entity as EntityBuilder;
				EntityCategory entityCategory = ((!(entityBuilder != null)) ? currentMapObject.data.Entity.EntityData.Category : entityBuilder.Entity.Category);
				if (entityCategory != EntityCategory.Fence)
				{
					ApplyNavArea(currentMapObject.BoundingBoxCeiled, currentMapObject, true);
				}
			}
			if (HouseFenceBuilder.Instance != null)
			{
				HouseFenceBuilder.Instance.ReBuild(currentMapObject.data.Entity.ID);
			}
			dragInProgress = false;
			if (currentMode == MapControlMode.Drag)
			{
				NormalMode();
				DeselectCurrentMapObject(null);
			}
		}
		Map.OnDragFinalize.Execute(a);
	}

	protected void OnObjectDragEnd()
	{
		Map.OnDragEnd.Execute(currentMapObject);
	}

	private void ShowBubble(MapObject mapObject)
	{
		if (!(mapObject == null) && currentMode == MapControlMode.Drag)
		{
			GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
			List<GraphNode> nodesInArea = gridGraph.GetNodesInArea(mapObject.BoundingBox);
			CollisionHighlight.instance.ShowCollisions(mapObject, nodesInArea);
		}
	}

	private void HideBubble()
	{
		if (currentMapObject != null)
		{
			Bubbles.HideConfirm(currentMapObject.BubbleNode);
		}
	}

	protected void CutCorners(List<GraphNode> nodes)
	{
		if (nodes != null && nodes.Count != 0)
		{
			int num = (int)Mathf.Sqrt(nodes.Count);
			nodes.RemoveAt(nodes.Count - 1);
			nodes.RemoveAt(nodes.Count - num + 1);
			nodes.RemoveAt(num - 1);
			nodes.RemoveAt(0);
		}
	}

	public void NormalMode()
	{
		currentMode = MapControlMode.Normal;
		DragAccept();
		MapObject.onMapObjectSelect = (MapObject mapObject) => true;
		MapObject.onMapObjectLongPress = delegate(MapObject mapObject)
		{
			DragMode();
			SelectMapObject(mapObject);
			return true;
		};
		SetupBuildingLongPress();
		GameCamera.instance.onEmptySpaceClick = delegate
		{
			SelectionHighlight.instance.Hide();
			RoadHighlight.instance.Hide();
		};
		GameCamera.instance.onScroll = delegate
		{
			SelectionHighlight.instance.Hide();
			RoadHighlight.instance.Hide();
		};
	}

	public void TutorialMode()
	{
		currentMode = MapControlMode.Tutorial;
		MapObject.onMapObjectSelect = (MapObject mapObject) => true;
		MapObject.onMapObjectLongPress = (MapObject mapObject) => true;
		GameCamera.instance.onLongPressStart = null;
		GameCamera.instance.onLongPressCharging = null;
		GameCamera.instance.onLongPressBreak = null;
		GameCamera.instance.onEmptySpaceClick = delegate
		{
		};
	}

	public void SwitchDrag(MapObject _object)
	{
		if (currentMode != MapControlMode.Drag)
		{
			StartDrag(_object);
			return;
		}
		SnapToNavGrid(_object);
		OnTryObjectDrag(true);
		GameCamera.instance.GrabMapObject(_object);
		_object.Select();
	}

	public void StartDrag(MapObject _object, Action _onDragConfirm = null, Action _onDragCancel = null)
	{
		if (_object != currentMapObject)
		{
			DeselectCurrentMapObject(null, true);
		}
		DragMode(_onDragConfirm, _onDragCancel);
		SelectMapObject(_object);
		SnapToNavGrid(_object);
		OnTryObjectDrag(true);
		GameCamera.instance.GrabMapObject(_object);
		_object.Select();
	}

	public void DragMode(Action _onDragConfirm = null, Action _onDragCancel = null)
	{
		currentMode = MapControlMode.Drag;
		OnDragConfirm = _onDragConfirm;
		OnDragCancel = _onDragCancel;
		DragModeTimer = Time.time;
		ShowBubble(currentMapObject);
		MapObject.onMapObjectSelect = delegate(MapObject mapObject)
		{
			SelectMapObject(mapObject);
			return false;
		};
		MapObject.onMapObjectLongPress = (MapObject mapObject) => false;
		GameCamera.instance.onLongPressStart = null;
		GameCamera.instance.onLongPressCharging = null;
		GameCamera.instance.onLongPressBreak = null;
		GameCamera.instance.onEmptySpaceClick = delegate
		{
			NormalMode();
			DeselectCurrentMapObject(null);
		};
	}

	private static GridNode GetNode(GridGraph _gg, int x, int y)
	{
		if (x < 0 || x >= _gg.Width || y < 0 || y >= _gg.Depth)
		{
			return null;
		}
		return _gg.nodes[x + y * _gg.Width];
	}

	public static void ApplyNavArea(Bounds bounds, MapObject mapObject = null, bool _override = false, bool _forceClear = false)
	{
		if (AstarPath.active == null)
		{
			return;
		}
		bounds.extents = new Vector3(bounds.extents.x + 0.05f, bounds.extents.y, bounds.extents.z + 0.05f);
		GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
		List<GraphNode> nodesInArea;
		if (mapObject != null)
		{
			Map.OnApplyNavArea.Execute(mapObject);
			if (mapObject.ObjectType == MapObject.Type.YardUnit || mapObject.ObjectType == MapObject.Type.FreeWalker)
			{
				if (!_forceClear)
				{
					return;
				}
				nodesInArea = gridGraph.GetNodesInArea(bounds);
				if (nodesInArea == null)
				{
					return;
				}
				foreach (GraphNode node3 in mapObject.Nodes)
				{
					if (node3.mapObject == mapObject)
					{
						node3.mapObject = null;
						node3.Penalty = 0u;
					}
				}
				{
					foreach (GridNode item in nodesInArea)
					{
						if (item.mapObject == null || _override)
						{
							item.mapObject = mapObject;
							item.Penalty = (mapObject ? ((uint)mapObject.Penalty) : 0u);
						}
					}
					return;
				}
			}
		}
		nodesInArea = gridGraph.GetNodesInArea(bounds);
		if (nodesInArea == null)
		{
			return;
		}
		int num = int.MaxValue;
		int num2 = int.MinValue;
		if (mapObject != null)
		{
			foreach (GraphNode node4 in mapObject.Nodes)
			{
				if (node4.mapObject == mapObject)
				{
					node4.mapObject = null;
					node4.Penalty = 0u;
				}
			}
		}
		foreach (GridNode item2 in nodesInArea)
		{
			if (item2.mapObject == null || _override)
			{
				item2.mapObject = mapObject;
				item2.Penalty = (mapObject ? ((uint)mapObject.Penalty) : 0u);
				if (item2.NodeInGridIndex < num)
				{
					num = item2.NodeInGridIndex;
				}
				if (item2.NodeInGridIndex > num2)
				{
					num2 = item2.NodeInGridIndex;
				}
			}
		}
		if (mapObject == null)
		{
			return;
		}
		mapObject.Nodes = nodesInArea;
		if (!mapObject.UseSafety)
		{
			return;
		}
		int num3 = num % gridGraph.Width;
		int num4 = num2 % gridGraph.Width;
		int num5 = num / gridGraph.Width;
		int num6 = num2 / gridGraph.Width;
		int num7 = num4 - num3 + 3;
		int num8 = num6 - num5 + 3;
		steps[0] = num7;
		steps[1] = num8;
		steps[2] = num7;
		steps[3] = num8;
		foreach (GraphNode safetyNode in mapObject.SafetyNodes)
		{
			safetyNode.SafetyZones.Remove(mapObject);
			if (safetyNode.SafetyZones.Count == 0)
			{
				safetyNode.SafetyZones = null;
			}
		}
		mapObject.SafetyNodes.Clear();
		mapObject.BonusNodes.Clear();
		int num9 = num3 - 1;
		int num10 = num5 - 1;
		sbyte b = 0;
		do
		{
			int num11 = 0;
			while (num11++ < steps[b])
			{
				GridNode node = GetNode(gridGraph, num9, num10);
				GridNode node2 = GetNode(gridGraph, num9 + gridGraph.neighbourXOffsets[side[b]], num10 + gridGraph.neighbourZOffsets[side[b]]);
				if (node2 != null)
				{
					mapObject.BonusNodes.Add(node2);
				}
				if (node != null && !mapObject.SafetyNodes.Contains(node))
				{
					mapObject.BonusNodes.Add(node);
					mapObject.SafetyNodes.Add(node);
					if (node.SafetyZones == null)
					{
						node.SafetyZones = new List<MapObject>(4);
					}
					node.SafetyZones.Add(mapObject);
				}
				if (num11 != steps[b])
				{
					num9 += gridGraph.neighbourXOffsets[dirs[b]];
					num10 += gridGraph.neighbourZOffsets[dirs[b]];
				}
			}
			b++;
		}
		while (b < 4);
	}

	public static List<GridNode> GetSafetyNodes(Bounds _bounds)
	{
		if (AstarPath.active == null || AstarPath.active.astarData == null)
		{
			return null;
		}
		if (AstarPath.active.astarData.gridGraph == null)
		{
			AstarPath.active.astarData.Awake();
			AstarPath.active.Scan();
		}
		GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
		if (gridGraph == null)
		{
			return null;
		}
		List<GraphNode> nodesInArea = gridGraph.GetNodesInArea(_bounds);
		if (nodesInArea == null || nodesInArea.Count == 0)
		{
			return null;
		}
		int num = int.MaxValue;
		int num2 = int.MinValue;
		foreach (GridNode item in nodesInArea)
		{
			if (item.NodeInGridIndex < num)
			{
				num = item.NodeInGridIndex;
			}
			if (item.NodeInGridIndex > num2)
			{
				num2 = item.NodeInGridIndex;
			}
		}
		int num3 = num % gridGraph.Width;
		int num4 = num2 % gridGraph.Width;
		int num5 = num / gridGraph.Width;
		int num6 = num2 / gridGraph.Width;
		int num7 = num4 - num3 + 3;
		int num8 = num6 - num5 + 3;
		steps[0] = num7;
		steps[1] = num8;
		steps[2] = num7;
		steps[3] = num8;
		int num9 = num3 - 1;
		int num10 = num5 - 1;
		sbyte b = 0;
		List<GridNode> list = new List<GridNode>(num7 * 2 + num8 * 2 + 4);
		do
		{
			int num11 = 0;
			while (num11++ < steps[b])
			{
				GridNode node = GetNode(gridGraph, num9, num10);
				if (node != null && !list.Contains(node))
				{
					list.Add(node);
				}
				if (num11 != steps[b])
				{
					num9 += gridGraph.neighbourXOffsets[dirs[b]];
					num10 += gridGraph.neighbourZOffsets[dirs[b]];
				}
			}
			b++;
		}
		while (b < 4);
		return list;
	}

	public void HideBonusBubble(List<Transform> transforms)
	{
		if (transforms == null)
		{
			return;
		}
		foreach (Transform transform in transforms)
		{
			Bubbles.Hide(transform, "bonus");
		}
	}

	private void SetupBuildingLongPress()
	{
		GameCamera.instance.onLongPressStart = delegate(Transform _longPressTarget)
		{
			MapObject mo = _longPressTarget.GetComponent<MapObject>();
			if (mo == null || !mo.Draggable)
			{
				GameCamera.instance.onLongPressCharging = null;
				GameCamera.instance.onLongPressBreak = null;
			}
			else
			{
				ProgressBubble pb = null;
				GameCamera.instance.onLongPressCharging = delegate(Transform _unused, float progress)
				{
					if (!(mo == null))
					{
						if (progress >= 1f)
						{
							Bubbles.Hide(mo.BubbleNode, "longpress");
						}
						else if (progress > 0.2f)
						{
							if (pb == null)
							{
								pb = Bubbles.BProgress();
								Bubbles.ShowCustom(mo.BubbleNode, "longpress", pb);
							}
							pb.Set((progress - 0.2f) * 1.25f, null);
						}
					}
				};
				GameCamera.instance.onLongPressBreak = delegate
				{
					if ((bool)pb && mo != null)
					{
						Bubbles.Hide(mo.BubbleNode, "longpress");
					}
				};
			}
		};
	}

	private void onDragEnd()
	{
		if (currentMode == MapControlMode.Drag && (bool)currentMapObject)
		{
			bool _showConfirm = true;
			if (Map.BeforeDragEnd != null)
			{
				Map.BeforeDragEnd(ref _showConfirm);
			}
			if (HouseFenceBuilder.Instance != null)
			{
				HouseFenceBuilder.Instance.ReBuild(currentMapObject.data.Entity.ID);
			}
			if (!_showConfirm)
			{
				DeselectCurrentMapObject(null);
			}
			else
			{
				ShowConfirm();
			}
			DragModeTimer = -1f;
		}
	}

	public static bool NodeIsAvailableDefault(MapObject mo, GraphNode node)
	{
		return node.Walkable && (node.SafetyZones.CountSafe() == 0 || (node.SafetyZones.Count <= 1 && node.SafetyZones.Contains(mo)) || mo.data.Entity.EntityData.Category == EntityCategory.Road) && (!node.mapObject || node.mapObject == mo);
	}

	public static bool NodeIsAvailable(MapObject mo, GraphNode node)
	{
		Area area = AreaManager.GetArea(node.area);
		if (area == null || !area.Unlocked || area.Mode != Area.AreaMode.Normal)
		{
			return false;
		}
		EntityBuilder entityBuilder = mo.data.Entity as EntityBuilder;
		EntityCategory entityCategory = ((!(entityBuilder != null)) ? mo.data.Entity.EntityData.Category : entityBuilder.Entity.Category);
		if (entityCategory == EntityCategory.Fence)
		{
			if ((node.mapObject != null && node.mapObject.data.Entity.EntityData.Category == EntityCategory.House) || node.GetMapObjectBySafetyNode() != null)
			{
				return true;
			}
			return false;
		}
		if (node.Tag != 0 && node.Tag != 3)
		{
			return false;
		}
		if (mo.NodeIsAvailable != null)
		{
			return mo.NodeIsAvailable(mo, mo.data.Entity.EntityData, node);
		}
		return node.Walkable && (node.SafetyZones.CountSafe() == 0 || (node.SafetyZones.Count <= 1 && node.SafetyZones.Contains(mo))) && (!node.mapObject || node.mapObject == mo);
	}

	public static Vector3 SnapToNavGrid(Vector3 p, Vector3 _size)
	{
		p.y = 0f;
		p.x = ((Mathf.CeilToInt(_size.x) % 2 != 0) ? ((float)Mathf.FloorToInt(p.x) + 0.5f) : Mathf.Round(p.x));
		p.z = ((Mathf.CeilToInt(_size.z) % 2 != 0) ? ((float)Mathf.FloorToInt(p.z) + 0.5f) : Mathf.Round(p.z));
		return p;
	}

	public static Vector3 SnapToNavGrid(MapObject mapObject)
	{
		if (mapObject != null)
		{
			Vector3 vector = SnapToNavGrid(mapObject.transform.position, mapObject.MapSize);
			mapObject.transform.position = vector;
			return vector;
		}
		return Vector3.zero;
	}

	private void OnDrawGizmos()
	{
		Vector3 vector = -Camera.main.transform.forward;
		int num = width / GridSize * GridSize / 2;
		int num2 = height / GridSize * GridSize / 2;
		Gizmos.color = new Color(1f, 1f, 1f, 0.5f);
		for (int i = -num; i <= num; i += GridSize)
		{
			Gizmos.DrawLine(new Vector3(i, 0f, -num2) + vector, new Vector3(i, 0f, num2) + vector);
		}
		for (int j = -num2; j <= num2; j += GridSize)
		{
			Gizmos.DrawLine(new Vector3(-num, 0f, j) + vector, new Vector3(num, 0f, j) + vector);
		}
	}
}

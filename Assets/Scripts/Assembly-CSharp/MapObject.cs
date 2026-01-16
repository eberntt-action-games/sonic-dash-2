using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Pathfinding;
using UnityEngine;
using UnityEngine.EventSystems;

public class MapObject : MonoBehaviour, IMapObject, IClickChargeable, IClickable, IEventSystemHandler
{
	public enum Type
	{
		Normal = 0,
		YardUnit = 1,
		Yard = 2,
		FreeWalker = 3
	}

	public enum AreaType
	{
		Normal = 0,
		NoCheck = 1,
		Clicker = 2
	}

	public delegate bool EventHandler(MapObject mapObject);

	public static Action<MapObject> OnInit;

	public static Action<MapObject> OnRemove;

	public const float ColliderSinkHeight = 0.2f;

	public static readonly List<MapObject> objectList = new List<MapObject>();

	private static List<MapObject> ActivationQueue = new List<MapObject>(150);

	private BoxCollider[] colliders;

	private BoxCollider collider;

	[NonSerialized]
	public ComponentMapObjectData data;

	[NonSerialized]
	public EntityView View;

	[HideInInspector]
	public GraphNode node;

	public bool Draggable = true;

	private bool initialized;

	private bool _isClickable;

	private bool isFlipped;

	public uint GroupMask = 1u;

	public int Penalty = 500;

	public bool Is2DRoot;

	public Transform ScalingRoot;

	private Vector3 baseScale;

	public static EventHandler onMapObjectSelect;

	public static EventHandler onMapObjectLongPress;

	public Func<MapObject, EntityData, GraphNode, bool> NodeIsAvailable;

	public List<GraphNode> Nodes;

	public List<GraphNode> SafetyNodes;

	public List<GraphNode> BonusNodes;

	private bool isInitialized;

	private float animationKoef = 1f;

	private static Coroutine routine;

	private Action OnDeselect;

	private SpriteRenderer[] srs;

	private string[] layers;

	private FloatLinearTweener tweener;

	public Vector3 MapSize { get; private set; }

	public Type ObjectType
	{
		get
		{
			return (data == null) ? Type.FreeWalker : data.ObjectType;
		}
	}

	public AreaType AreaMethod
	{
		get
		{
			return (data == null) ? AreaType.NoCheck : data.AreaMethod;
		}
	}

	public bool UseSafety
	{
		get
		{
			return data != null && data.UseSafety;
		}
	}

	public bool Storeable
	{
		get
		{
			return data != null && data.Storeable;
		}
	}

	public BoxCollider Collider
	{
		get
		{
			if (collider == null)
			{
				SetCollider();
			}
			return collider;
		}
	}

	public bool IsClickable
	{
		get
		{
			return _isClickable;
		}
		set
		{
			if (_isClickable == value)
			{
				return;
			}
			_isClickable = value;
			if (colliders == null)
			{
				if (initialized)
				{
					SetCollider();
				}
				return;
			}
			BoxCollider[] array = colliders;
			foreach (BoxCollider boxCollider in array)
			{
				boxCollider.enabled = value;
			}
		}
	}

	public bool IsFlipped
	{
		get
		{
			return isFlipped;
		}
		set
		{
			SetFlipped(value);
		}
	}

	public Vector3 Size
	{
		get
		{
			return data.MapSize;
		}
	}

	public bool IsDynamic
	{
		get
		{
			return data.IsDynamic || data.ObjectType == Type.FreeWalker || data.ObjectType == Type.YardUnit;
		}
	}

	public Transform BubbleNode
	{
		get
		{
			return View.BubbleNode;
		}
	}

	public Bounds BoundingBox
	{
		get
		{
			return BoundingBoxCeiled;
		}
	}

	public Bounds BoundingBoxCeiled
	{
		get
		{
			return BoundingBoxCeiledFor(base.transform.position);
		}
	}

	[Obsolete("Use Draggable instead")]
	public bool draggable
	{
		get
		{
			return Draggable;
		}
		set
		{
			Draggable = value;
		}
	}

	[Obsolete("Use IsClickable instead")]
	public bool isClickable
	{
		get
		{
			return IsClickable;
		}
		set
		{
			IsClickable = value;
		}
	}

	[Obsolete("Use BoundingBox instead")]
	public Bounds boundingBox
	{
		get
		{
			return BoundingBox;
		}
	}

	[Obsolete("Use BubbleNode instead")]
	public Transform bubbleNode
	{
		get
		{
			return BubbleNode;
		}
	}

	GameObject IMapObject.gameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	Transform IMapObject.transform
	{
		get
		{
			return base.transform;
		}
	}

	public static event Action OnAllCollidersActivated;

	public void SetFlipped(bool _isFlipped, bool _applyToMap = true)
	{
		if (isFlipped == _isFlipped)
		{
			return;
		}
		isFlipped = _isFlipped;
		if (Is2DRoot)
		{
			ScalingRoot.localScale = baseScale.SetX(Mathf.Abs(baseScale.x) * ((!isFlipped) ? 1f : (-1f)));
		}
		if (data != null)
		{
			MapSize = data.MapSize.CeilXZ();
		}
		Map.SnapToNavGrid(this);
		if (!_applyToMap)
		{
			return;
		}
		if (Map.instance.currentMode != Map.MapControlMode.Drag)
		{
			if (isInitialized)
			{
				ApplyToMap();
			}
		}
		else
		{
			Map.instance.SwitchDrag(this);
		}
	}

	public Bounds BoundingBoxCeiledFor(Vector3 _position)
	{
		return new Bounds(_position + Vector3.up * ((-0.2f + MapSize.y) * 0.5f), MapSize + Vector3.up * 0.2f);
	}

	public Bounds BoundingBoxCeiledWithSafetyFor(Vector3 _position)
	{
		return new Bounds(_position + Vector3.up * ((-0.2f + MapSize.y) * 0.5f), MapSize + new Vector3(2f, 0f, 2f) + Vector3.up * 0.2f);
	}

	private static T GetComponentInChildren<T>(Transform _object, int _maxDepth, string _nodeRestricted) where T : Component
	{
		T component = _object.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		if (--_maxDepth >= 0)
		{
			foreach (Transform item in _object)
			{
				if (!(item.name == _nodeRestricted))
				{
					T componentInChildren = GetComponentInChildren<T>(item, _maxDepth, _nodeRestricted);
					if (componentInChildren != null)
					{
						return componentInChildren;
					}
				}
			}
		}
		return (T)null;
	}

	protected virtual void Awake()
	{
		base.gameObject.layer = LayersManager.clickableLayer;
		if (ScalingRoot == null)
		{
			Billboard componentInChildren = GetComponentInChildren<Billboard>(base.transform, 2, "childs");
			if (componentInChildren != null)
			{
				Is2DRoot = componentInChildren.enabled;
				ScalingRoot = componentInChildren.transform;
				baseScale = ScalingRoot.transform.localScale.Abs();
			}
			else
			{
				Is2DRoot = false;
				ScalingRoot = base.transform.transform;
				baseScale = Vector3.one;
			}
		}
		else
		{
			baseScale = ScalingRoot.transform.localScale.Abs();
		}
	}

	public void Init()
	{
		if (isInitialized)
		{
			ScalingRoot.localScale = Vector3.Scale(baseScale, ScalingRoot.localScale.Sign());
			Nodes.Clear();
			SafetyNodes.Clear();
			BonusNodes.Clear();
			ApplyToMap();
			PlayAppearance();
			return;
		}
		View = data.Entity.ViewObject;
		isInitialized = true;
		data.Entity.OnThisEntityDestroy += OnBeforeDestroy;
		MapSize = data.MapSize.CeilXZ();
		animationKoef = Mathf.Min(1f, 3f / (0.5f * MapSize.x + 0.5f * MapSize.z));
		Nodes = new List<GraphNode>((int)MapSize.x * (int)MapSize.z);
		SafetyNodes = new List<GraphNode>(((int)MapSize.x + (int)MapSize.z) * 2 + 4);
		BonusNodes = new List<GraphNode>(SafetyNodes.Capacity + ((int)MapSize.x + (int)MapSize.z + 4) * 2);
		if (data.Entity.IsDefault & (data.Entity.EntityData.Category != EntityCategory.None))
		{
			ActivationQueue.Add(this);
		}
		else
		{
			ActivationQueue.Insert(0, this);
		}
		if (routine == null)
		{
			routine = Map.instance.StartCoroutine(ActQueue());
		}
		PlayAppearance();
	}

	private void OnBeforeDestroy(bool _b)
	{
		if (_b)
		{
			return;
		}
		if (colliders != null)
		{
			BoxCollider[] array = colliders;
			foreach (BoxCollider obj in array)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
		UnityEngine.Object.Destroy(this);
	}

	private static IEnumerator ActQueue()
	{
		yield return new WaitForSeconds(0.15f);
		int i = 0;
		while (ActivationQueue.Count > 0)
		{
			MapObject obj = ActivationQueue[0];
			if (obj != null)
			{
				obj.InitColliders();
				if (i++ >= 3)
				{
					i = 0;
					yield return null;
				}
			}
			else
			{
				ActivationQueue.RemoveAt(0);
			}
		}
		MapObject.OnAllCollidersActivated.Execute();
		routine = null;
	}

	private void InitColliders()
	{
		initialized = true;
		if (IsClickable)
		{
			SetCollider();
			return;
		}
		BoxCollider[] components = GetComponents<BoxCollider>();
		foreach (BoxCollider boxCollider in components)
		{
			boxCollider.enabled = false;
		}
		ActivationQueue.Remove(this);
	}

	public void RequestColliders()
	{
		if (colliders == null)
		{
			SetCollider();
		}
	}

	public void ResetCollider()
	{
		if (collider != null)
		{
			Vector3 mapSize = data.MapSize;
			if (Is2DRoot && ScalingRoot.gameObject == base.gameObject)
			{
				float x = mapSize.x;
				float y = mapSize.y;
				float num = Mathf.Sqrt(x * x + y * y);
				float num2 = num / mapSize.x;
				mapSize *= num2;
				collider.center = Vector3.zero + Vector3.up * (data.MapSize.y * 0.5f);
				collider.size = mapSize;
			}
			else
			{
				collider.center = Vector3.up * ((-0.2f + mapSize.y) * 0.5f);
				collider.size = mapSize + Vector3.up * 0.2f;
			}
		}
		ApplyToMap();
	}

	private void SetCollider()
	{
		if (IsDynamic)
		{
			if (collider == null)
			{
				collider = base.gameObject.AddComponent<BoxCollider>();
				Rigidbody rigidbody = base.gameObject.AddComponent<Rigidbody>();
				if (rigidbody != null)
				{
					rigidbody.isKinematic = true;
					rigidbody.useGravity = false;
				}
			}
			collider.isTrigger = true;
			Vector3 mapSize = data.MapSize;
			if (Is2DRoot && ScalingRoot.gameObject == base.gameObject)
			{
				float x = mapSize.x;
				float y = mapSize.y;
				float num = Mathf.Sqrt(x * x + y * y);
				float num2 = num / mapSize.x;
				mapSize *= num2;
				collider.center = Vector3.zero + Vector3.up * (data.MapSize.y * 0.5f);
				collider.size = mapSize;
			}
			else
			{
				collider.center = Vector3.up * ((-0.2f + mapSize.y) * 0.5f);
				collider.size = mapSize + Vector3.up * 0.2f;
			}
		}
		colliders = GetComponents<BoxCollider>();
		BoxCollider[] array = colliders;
		foreach (BoxCollider boxCollider in array)
		{
			boxCollider.enabled = IsClickable;
		}
		ActivationQueue.Remove(this);
		ApplyToMap();
		OnInit.Execute(this);
	}

	public void ApplyToMap(bool _forceClear = false)
	{
		EntityBuilder entityBuilder = data.Entity as EntityBuilder;
		EntityCategory entityCategory = ((!(entityBuilder != null)) ? data.Entity.EntityData.Category : entityBuilder.Entity.Category);
		if (entityCategory != EntityCategory.Fence)
		{
			Map.ApplyNavArea(BoundingBox, this, false, _forceClear);
		}
	}

	protected virtual void OnEnable()
	{
		objectList.Add(this);
	}

	protected virtual void OnDisable()
	{
		if (ScalingRoot != null)
		{
			ScalingRoot.localScale = Vector3.Scale(baseScale, ScalingRoot.localScale.Sign());
		}
		objectList.Remove(this);
		if (SafetyNodes != null)
		{
			foreach (GraphNode safetyNode in SafetyNodes)
			{
				if (safetyNode != null && safetyNode.SafetyZones != null)
				{
					safetyNode.SafetyZones.Remove(this);
				}
			}
			SafetyNodes.Clear();
		}
		if (Nodes != null)
		{
			foreach (GraphNode node in Nodes)
			{
				node.Penalty = 0u;
				node.mapObject = null;
			}
			Nodes.Clear();
		}
		if (BonusNodes != null)
		{
			BonusNodes.Clear();
		}
		ActivationQueue.Remove(this);
		OnRemove.Execute(this);
	}

	protected virtual void OnDestroy()
	{
	}

	public virtual void OnTap()
	{
		if (data != null)
		{
			data.OnObjectSelect();
		}
	}

	public virtual void OnLongPress()
	{
		if (Draggable)
		{
			if (onMapObjectLongPress != null)
			{
				onMapObjectLongPress(this);
			}
			Select();
		}
	}

	public void StartDrag(Action _onDragConfirm = null, Action _onDragCancel = null)
	{
		Map.instance.StartDrag(this, _onDragConfirm, _onDragCancel);
	}

	public virtual void Select()
	{
		Pump();
		SelectionHighlight.instance.Hide();
		RoadHighlight.instance.Hide();
		SetupSelectionTweener();
		if (layers == null)
		{
			ChangeSortingLayer();
		}
		if ((bool)tweener)
		{
			tweener.PlayForward();
		}
	}

	public virtual void Deselect()
	{
		OnDeselect.Execute();
		SelectionHighlight.instance.Hide();
		if ((bool)tweener)
		{
			tweener.PlayReverse();
		}
	}

	private void ChangeSortingLayer()
	{
		srs = base.gameObject.GetComponentsInChildren<SpriteRenderer>(true);
		layers = new string[srs.Length];
		for (int i = 0; i < srs.Length; i++)
		{
			layers[i] = srs[i].sortingLayerName;
			srs[i].sortingLayerName = "Overlay";
		}
		OnDeselect = (Action)Delegate.Combine(OnDeselect, new Action(RecoverSortLayer));
	}

	private void RecoverSortLayer()
	{
		for (int i = 0; i < srs.Length; i++)
		{
			if (srs[i] != null)
			{
				srs[i].sortingLayerName = layers[i];
			}
		}
		srs = null;
		layers = null;
		OnDeselect = (Action)Delegate.Remove(OnDeselect, new Action(RecoverSortLayer));
	}

	public void SelectSkipToEnd()
	{
		if (tweener != null)
		{
			tweener.value = tweener.to;
		}
	}

	public void OnDrawGizmos()
	{
		if (data == null)
		{
			return;
		}
		Color green = Color.green;
		green.a = 0.5f;
		Gizmos.color = green;
		foreach (GraphNode node in Nodes)
		{
			Vector3 center = (Vector3)node.position;
			Gizmos.DrawCube(center, new Vector3(1f, 0.05f, 1f));
		}
		green = Color.yellow;
		green.a = 0.5f;
		Gizmos.color = green;
		foreach (GraphNode bonusNode in BonusNodes)
		{
			Vector3 center2 = (Vector3)bonusNode.position;
			Gizmos.DrawWireCube(center2, new Vector3(1f, 0.05f, 1f));
		}
		green = Color.red;
		green.a = 0.5f;
		Gizmos.color = green;
		foreach (GraphNode safetyNode in SafetyNodes)
		{
			Vector3 center3 = (Vector3)safetyNode.position;
			Gizmos.DrawWireCube(center3, new Vector3(1f, 0.05f, 1f));
		}
	}

	public void OnDrawGizmosSelected()
	{
		if (data != null)
		{
			Vector3 size = BoundingBox.size - Vector3.up * 0.2f;
			Vector3 vector = BoundingBox.center + Vector3.up * 0.2f * 0.5f;
			Gizmos.color = Color.green;
			Gizmos.DrawWireCube(vector, size);
			Gizmos.color = Color.white;
			Gizmos.DrawWireCube(vector - new Vector3(0f, size.y * 0.5f, 0f), new Vector3(BoundingBox.size.x, 0f, BoundingBox.size.z));
		}
	}

	private Vector3 AnimKoef(Vector3 _vec)
	{
		return Vector3.one + (_vec - Vector3.one) * animationKoef;
	}

	public void Pump()
	{
		if (!Is2DRoot)
		{
			TweenScaleMulti.Begin(ScalingRoot.gameObject, 0.3f, Vector3.one, Vector3.one, AnimKoef(new Vector3(1.1f, 0.8f, 1.1f)), AnimKoef(new Vector3(0.95f, 1.1f, 0.95f)), Vector3.one);
		}
		else
		{
			TweenScaleMulti.Begin(ScalingRoot.gameObject, 0.3f, baseScale, Vector3.one, AnimKoef(new Vector3(1.1f, 0.8f, 1f)), AnimKoef(new Vector3(0.95f, 1.1f, 1f)), Vector3.one);
		}
	}

	public void PlayAppearance()
	{
		if (!Is2DRoot)
		{
			TweenScaleMulti.Begin(ScalingRoot.gameObject, 0.3f, Vector3.one, Vector3.one * 0.2f, AnimKoef(new Vector3(1.1f, 0.8f, 1.1f)), AnimKoef(new Vector3(0.95f, 1.1f, 0.95f)), Vector3.one);
		}
		else
		{
			TweenScaleMulti.Begin(ScalingRoot.gameObject, 0.3f, baseScale, new Vector3(0.2f, 0.2f, 1f), AnimKoef(new Vector3(1.1f, 0.8f, 1f)), AnimKoef(new Vector3(0.95f, 1.1f, 1f)), Vector3.one);
		}
	}

	public void StartDisney(GameObject obj)
	{
		TweenScaleDisney.Begin(obj, 2f, baseScale, Vector3.one, new Vector3(1.05f, 0.95f, 1.05f), new Vector3(0.95f, 1.05f, 0.95f), Vector3.one);
	}

	public void StopDisney(GameObject obj)
	{
		TweenScaleDisney.Stop(obj);
	}

	public void StartDisney()
	{
		if (!Is2DRoot)
		{
			TweenScaleDisney.Begin(ScalingRoot.gameObject, 2f, Vector3.one, Vector3.one, new Vector3(1.05f, 0.95f, 1.05f), new Vector3(0.95f, 1.05f, 0.95f), Vector3.one);
		}
		else
		{
			TweenScaleDisney.Begin(ScalingRoot.gameObject, 2f, baseScale, Vector3.one, new Vector3(1.05f, 0.95f, 1.05f), new Vector3(0.95f, 1.05f, 0.95f), Vector3.one);
		}
	}

	public void StopDisney()
	{
		TweenScaleDisney.Stop(ScalingRoot.gameObject);
	}

	private void SetupSelectionTweener()
	{
		if ((bool)tweener)
		{
			return;
		}
		tweener = base.gameObject.AddComponent<FloatLinearTweener>();
		if (base.transform.childCount <= 0)
		{
			return;
		}
		SpriteRenderer[] srs = base.gameObject.GetComponentsInChildren<SpriteRenderer>(true);
		Transform t = base.transform.GetChild(0);
		Vector3 op = t.localPosition;
		Vector3 tp = op + Vector3.up;
		tweener.Set(1f, 1f, 0.6f, 2.5f, 2.5f, delegate(float value)
		{
			foreach (SpriteRenderer spriteRenderer in srs)
			{
				if (!(spriteRenderer == null))
				{
					Color color = spriteRenderer.color;
					color.a = value;
					spriteRenderer.color = color;
				}
			}
			t.localPosition = Vector3.Lerp(tp, op, value * value);
		}, delegate
		{
			if (!tweener.direction)
			{
				data.Pump();
				UnityEngine.Object.Destroy(tweener);
			}
		});
	}
}

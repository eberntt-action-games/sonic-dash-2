using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Pathfinding;
using UnityEngine;

[SelectionBase]
public class EntityView : MonoBehaviour, IEntityView
{
	[NonSerialized]
	public EntityBase Entity;

	[NonSerialized]
	public Transform Transform;

	[NonSerialized]
	private Transform bubbleNode;

	[NonSerialized]
	private Transform childNode;

	private IEntityView[] viewInterfaces;

	private BubbleGroup editModeBubble;

	private List<GameObject> visibleParts = new List<GameObject>();

	private List<GameObject> foundationTiles = new List<GameObject>();

	private bool foundationMode;

	public Transform BubbleNode
	{
		get
		{
			return (!(bubbleNode != null)) ? (bubbleNode = Bubbles.GetBubbleNode(Transform)) : bubbleNode;
		}
	}

	public Transform ChildNode
	{
		get
		{
			if (childNode == null)
			{
				GameObject gameObject = new GameObject("childs");
				childNode = gameObject.transform;
				Transform parent = Transform;
				childNode.SetParent(parent, false);
				if (Transform.childCount > 0)
				{
					childNode.SetParent(Transform.GetChild(0), true);
				}
			}
			return childNode;
		}
	}

	public IEntityView[] ViewInterfaces
	{
		get
		{
			return viewInterfaces ?? (viewInterfaces = GetComponentsInChildren<IEntityView>(true));
		}
	}

	protected virtual void Awake()
	{
		Transform = base.gameObject.transform;
	}

	protected virtual void Start()
	{
	}

	public virtual void Init(EntityBase _base, EntityData _data)
	{
	}

	public void ShowFoundation()
	{
		if (foundationMode)
		{
			return;
		}
		foundationMode = true;
		ComponentMapObjectData data = Entity.GetData<ComponentMapObjectData>();
		ComponentMapObjectSettings settings = data.Settings;
		if (settings.Size == Vector3.zero)
		{
			return;
		}
		for (int i = 0; i < Transform.childCount; i++)
		{
			GameObject gameObject = Transform.GetChild(i).gameObject;
			if (gameObject.activeSelf && gameObject != BubbleNode.gameObject)
			{
				visibleParts.Add(gameObject);
				gameObject.SetActive(false);
			}
		}
		editModeBubble = Bubbles.ShowIcon(BubbleNode, settings.EditModeIcon ?? Icons.coinIcon.GetSprite(), null);
		List<GraphNode> nodes = data.mapObject.Nodes;
		foreach (GraphNode item in nodes)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(settings.Foundation);
			Transform transform = gameObject2.transform;
			Vector3 localScale = transform.localScale;
			transform.transform.position = (Vector3)item.position;
			transform.SetParent(Transform, true);
			transform.localScale = localScale;
			foundationTiles.Add(gameObject2);
		}
	}

	public void HideFoundation()
	{
		if (!foundationMode)
		{
			return;
		}
		foundationMode = false;
		Bubbles.Hide(editModeBubble);
		foreach (GameObject visiblePart in visibleParts)
		{
			if (visiblePart != null)
			{
				visiblePart.SetActive(true);
			}
		}
		foreach (GameObject foundationTile in foundationTiles)
		{
			UnityEngine.Object.Destroy(foundationTile);
		}
		foundationTiles.Clear();
		visibleParts.Clear();
	}
}

using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using JetBrains.Annotations;
using Pathfinding;
using UnityEngine;

public class BuyableClickersManager : MonoBehaviour
{
	[Serializable]
	public class BuyableClickerSettings
	{
		public EntityData Clicker;

		public List<BoxCollider> Areas = new List<BoxCollider>();

		[NonSerialized]
		public List<Bounds> Bounds = new List<Bounds>();

		[NonSerialized]
		public List<GraphNode> Nodes = new List<GraphNode>();
	}

	[SerializeField]
	private List<BuyableClickerSettings> clickerSettings = new List<BuyableClickerSettings>();

	public static BuyableClickersManager Instance;

	private BuyableClickerSettings[] settingsCache;

	private List<Bounds> unlockedAreas = new List<Bounds>();

	private void Awake()
	{
		Instance = this;
		settingsCache = new BuyableClickerSettings[EntityDatabase.instance.maxID + 1];
		for (int num = clickerSettings.Count - 1; num >= 0; num--)
		{
			BuyableClickerSettings buyableClickerSettings = clickerSettings[num];
			foreach (BoxCollider area in buyableClickerSettings.Areas)
			{
				area.enabled = false;
				Bounds bounds = new Bounds(area.center + area.transform.position, area.size);
				buyableClickerSettings.Bounds.Add(bounds);
				buyableClickerSettings.Nodes.AddRange(AstarPath.active.astarData.gridGraph.GetNodesInArea(bounds));
			}
			settingsCache[buyableClickerSettings.Clicker.id] = buyableClickerSettings;
		}
		AreaManager.OnAreasApplied += RecreateColliderCache;
	}

	private void OnDestroy()
	{
		AreaManager.OnAreasApplied -= RecreateColliderCache;
	}

	private void RecreateColliderCache()
	{
		unlockedAreas.Clear();
		foreach (Area item in AreaManager.instance.AreasUnlocked)
		{
			unlockedAreas.Add(item.ZoneBorder);
		}
	}

	public List<GraphNode> GetClickerNodes(EntityData _clicker)
	{
		BuyableClickerSettings buyableClickerSettings = ((!(_clicker != null) || !settingsCache.IsInRange(_clicker.id)) ? null : settingsCache[_clicker.id]);
		return (buyableClickerSettings == null) ? null : buyableClickerSettings.Nodes;
	}

	[NotNull]
	public List<Bounds> GetClickerAreas(EntityData _clicker)
	{
		BuyableClickerSettings buyableClickerSettings = ((!(_clicker != null) || !settingsCache.IsInRange(_clicker.id)) ? null : settingsCache[_clicker.id]);
		return (buyableClickerSettings == null) ? unlockedAreas : buyableClickerSettings.Bounds;
	}

	public Bounds GetClickerArea(EntityData _clicker)
	{
		return GetClickerAreas(_clicker).GetRandom();
	}

	public Bounds GetNearestArea(EntityBase _entity)
	{
		List<Bounds> clickerAreas = GetClickerAreas(_entity.EntityData);
		Vector3 viewObjectPosition = _entity.ViewObjectPosition;
		foreach (Bounds item in clickerAreas)
		{
			if (item.Contains(viewObjectPosition))
			{
				return item;
			}
		}
		Bounds? bounds = null;
		float num = float.MaxValue;
		foreach (Bounds item2 in clickerAreas)
		{
			float sqrMagnitude = (item2.center - viewObjectPosition).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				bounds = item2;
				num = sqrMagnitude;
			}
		}
		return (!bounds.HasValue) ? default(Bounds) : bounds.Value;
	}
}

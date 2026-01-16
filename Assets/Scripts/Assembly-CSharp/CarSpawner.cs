using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Road;
using Pathfinding;
using UnityEngine;

public class CarSpawner : MonoBehaviour
{
	[Serializable]
	private class CarLevelSettings
	{
		public int Level;

		public int MaxUnits;

		public CarLevelSettings(int _level, int _maxUnits)
		{
			Level = _level;
			MaxUnits = _maxUnits;
		}
	}

	public int UnitsOnStart = 2;

	[SerializeField]
	private CarLevelSettings[] Settings;

	public TownUnit[] Cars = new TownUnit[0];

	[NonSerialized]
	public List<Unit> Existing;

	public EntityCategory[] PossibleTargets = new EntityCategory[0];

	[VectorPositioner]
	public Vector3 InPoint;

	[VectorPositioner]
	public Vector3 OutPoint;

	public static CarSpawner Instance;

	private bool isEnabled = true;

	[NonSerialized]
	public List<EntityView> Targets = new List<EntityView>();

	private Coroutine routine;

	public int CommonCount
	{
		get
		{
			return Existing.Count;
		}
	}

	public int CurrentCount
	{
		get
		{
			for (int num = Settings.Length - 1; num >= 0; num--)
			{
				if (Player.Current.level >= Settings[num].Level)
				{
					return Settings[num].MaxUnits;
				}
			}
			return 1;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			if (isEnabled != value)
			{
				isEnabled = value;
				if (!isEnabled)
				{
					Clear();
					return;
				}
				StartCoroutine(InitCarSpawn());
				Respawn();
			}
		}
	}

	private void Awake()
	{
		Instance = this;
		Existing = new List<Unit>(CurrentCount);
		EntityBase.OnEntityVisibility += OnVisible;
		Player.OnBeforeLoad += delegate
		{
			Targets.Clear();
		};
		Player.OnAfterLoaded += OnLoad;
	}

	private void OnVisible(EntityView _entityView, bool _b)
	{
		if (PossibleTargets.IndexOf(_entityView.Entity.EntityData.Category) >= 0)
		{
			if (_b)
			{
				Targets.Add(_entityView);
			}
			else
			{
				Targets.Remove(_entityView);
			}
		}
	}

	private void Clear()
	{
		StopAllCoroutines();
		routine = null;
		for (int num = Existing.Count - 1; num >= 0; num--)
		{
			Despawn(Existing[num]);
		}
		Existing.Clear();
	}

	private void OnLoad(Player _player, bool _b)
	{
		Clear();
		Existing = new List<Unit>(CurrentCount + 5);
		StartCoroutine(InitCarSpawn());
		Respawn();
	}

	private IEnumerator InitCarSpawn()
	{
		RoadPoint[] points = TheRoad.Instance.Points.Values.ToArray();
		yield return new WaitForSeconds(1f);
		for (int i = UnitsOnStart - 1; i >= 0; i--)
		{
			SpawnUnit(points.GetRandom().PointToWorld3D);
			yield return new WaitForSeconds(2f);
		}
	}

	private TownUnit GetRandomPrefab()
	{
		return Cars.GetRandom();
	}

	private void Respawn()
	{
		if (routine == null && base.gameObject != null && base.gameObject.activeInHierarchy)
		{
			routine = StartCoroutine(Respanwer());
		}
	}

	private void SpawnUnit(Vector3? _position = null)
	{
		if (CommonCount >= CurrentCount)
		{
			return;
		}
		EntityView random = Targets.GetRandom();
		if (!(random == null))
		{
			TownUnit randomPrefab = GetRandomPrefab();
			if (randomPrefab != null)
			{
				TownUnit townUnit = Spawn(randomPrefab);
				Existing.Add(townUnit);
				townUnit.OnStop += OnStop;
				townUnit.transform.position = ((!_position.HasValue) ? InPoint : _position.Value);
				GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
				Vector3 nearestRoadPoint = TheRoad.GetNearestRoadPoint(gridGraph.GetNearest(random.Transform.position).node);
				townUnit.Move(nearestRoadPoint, OutPoint);
			}
		}
	}

	private IEnumerator Respanwer()
	{
		yield return new WaitForSeconds(1f);
		while (CommonCount < CurrentCount)
		{
			SpawnUnit();
			yield return new WaitForSeconds(UnityEngine.Random.Range(20f, 50f));
		}
		routine = null;
	}

	private void OnStop(Unit _townUnit)
	{
		if (!(this == null))
		{
			Despawn(_townUnit);
			Existing.Remove(_townUnit);
			if (_townUnit != null)
			{
				Respawn();
			}
		}
	}

	private TownUnit Spawn(TownUnit _prefab)
	{
		SpawnPool spawnPool;
		if (!PoolManager.Pools.TryGetValue("Mobs", out spawnPool))
		{
			spawnPool = PoolManager.Pools.Create("Mobs");
		}
		PrefabPool value;
		if (!spawnPool.prefabPools.TryGetValue(_prefab.name, out value))
		{
			PrefabPool prefabPool = new PrefabPool(_prefab.transform);
			prefabPool.preloadAmount = 1;
			value = prefabPool;
			spawnPool.CreatePrefabPool(value);
		}
		Transform transform = value.SpawnInstance(Vector3.zero, Quaternion.identity);
		TownUnit component = transform.GetComponent<TownUnit>();
		component.InitManual();
		return component;
	}

	private void Despawn(Unit _instance)
	{
		_instance.OnStop -= OnStop;
		if (PoolManager.Pools.ContainsKey("Mobs"))
		{
			PoolManager.Pools["Mobs"].Despawn(_instance.transform);
		}
		else
		{
			UnityEngine.Object.Destroy(_instance.gameObject);
		}
	}
}

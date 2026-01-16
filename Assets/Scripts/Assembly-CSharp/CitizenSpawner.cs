using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Road;
using Pathfinding;
using UnityEngine;

public class CitizenSpawner : MonoBehaviour
{
	[Serializable]
	private class MobKind
	{
		[DatabaseEntryFilter("Customer")]
		[Tooltip("Тип моба")]
		public EntityData Entity;

		[Tooltip("Уровень игрока, необходимый чтобы данный тип мобов начал появляться")]
		public int Level = 1;

		[Tooltip("Квесты, которые необходимо завершить, чтобы данный тип мобов начал появляться")]
		public QuestData[] NeededQuests;

		[Tooltip("Максимальное число мобов данного типа на карте.")]
		public int MaxCount = 3;

		[Tooltip("Здания, которые игрок должен иметь на карте прежде чем данный тип мобов появится. Должны быть ВСЕ хотя бы по одному.")]
		public EntityData[] PlayerGot = new EntityData[0];

		[NonSerialized]
		public List<EntityBase> Existing;
	}

	[Tooltip("Максимальное число мобов на карте")]
	public int MaxMobs = 10;

	[Tooltip("Через каждые N уровней увеличивать макс число мобов на один.")]
	public int IncreaseByOnePerLevels = 7;

	public static CitizenSpawner Instance;

	[SerializeField]
	private MobKind[] forcedMobs = new MobKind[0];

	[SerializeField]
	private MobKind[] mobs = new MobKind[0];

	private List<EntityBase> existing;

	private bool isEnabled = true;

	private Coroutine loading;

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
					StopAllCoroutines();
					CleanupMobs();
				}
				else
				{
					DoSpawn(Player.Active);
				}
			}
		}
	}

	public int MaxMobsFinal(Player _player)
	{
		return MaxMobs + _player.level / IncreaseByOnePerLevels;
	}

	private void Awake()
	{
		Instance = this;
		Player.OnAfterLoaded += delegate(Player _player, bool _b)
		{
			existing = new List<EntityBase>(MaxMobsFinal(_player) + 1);
			DoSpawn(_player);
		};
		Player.OnLevelUp += DoSpawn;
		Player.OnBeforeLoad += delegate
		{
			CleanupMobs();
		};
	}

	private void CleanupMobs()
	{
		if (loading != null)
		{
			StopCoroutine(loading);
			loading = null;
		}
		MobKind[] array = forcedMobs;
		foreach (MobKind mobKind in array)
		{
			if (mobKind.Existing != null)
			{
				mobKind.Existing.Clear();
			}
		}
		MobKind[] array2 = mobs;
		foreach (MobKind mobKind2 in array2)
		{
			if (mobKind2.Existing != null)
			{
				mobKind2.Existing.Clear();
			}
		}
		foreach (EntityBase item in existing)
		{
			item.Destroy();
		}
	}

	private void CreateMob(IList<MobKind> _kinds, Player _player)
	{
		MobKind random = _kinds.GetRandom();
		if (random == null || (random.Existing != null && random.Existing.Count >= random.MaxCount))
		{
			return;
		}
		int num = Foranj.SDK.Road.Path.Instance.Points.Count + TheRoad.Instance.Points.Count;
		Vector3 vector;
		if (num > 0)
		{
			float num2 = (float)Foranj.SDK.Road.Path.Instance.Points.Count / ((float)Foranj.SDK.Road.Path.Instance.Points.Count + (float)TheRoad.Instance.Points.Count * 0.5f);
			if (UnityEngine.Random.value < num2)
			{
				vector = Foranj.SDK.Road.Path.Instance.Points.Values.ToArray().GetRandom().PointToWorld3D;
			}
			else
			{
				vector = AreaManager.instance.AreasUnlocked.GetRandom().ZoneBorder.GetRandomPoint();
				RoadPoint nearestRoad = TheRoad.GetNearestRoad(vector);
				if (nearestRoad != null)
				{
					GraphNode random2 = nearestRoad.GetPointNodes().FindAll((GraphNode t) => t.Tag == 2).GetRandom();
					vector = ((random2 == null) ? vector : ((Vector3)random2.position));
				}
			}
		}
		else
		{
			vector = AreaManager.instance.AreasUnlocked.GetRandom().ZoneBorder.GetRandomPoint();
		}
		EntityBase item = EntityBase.Create(random.Entity, vector, null, _player.Entities);
		if (random.Existing == null)
		{
			random.Existing = new List<EntityBase>(random.MaxCount);
		}
		random.Existing.Add(item);
		if (random.Existing.Count >= random.MaxCount)
		{
			_kinds.Remove(random);
		}
	}

	private void DoSpawn(Player _player)
	{
		if (loading != null)
		{
			StopCoroutine(loading);
		}
		loading = StartCoroutine(MobSpawnRoutine(_player));
	}

	private IEnumerator MobSpawnRoutine(Player _player)
	{
		List<MobKind> kndForced = FilterMobs(_player, forcedMobs);
		yield return new WaitForSeconds(1f);
		List<MobKind> kndRandom = FilterMobs(_player, mobs);
		yield return new WaitForSeconds(1f);
		for (int i = MaxMobsFinal(_player) - 1 - _player.Entities.GetEntities<EntityCitizen>(EntityCategory.Customer).Count; i >= 0; i--)
		{
			CreateMob((kndForced.Count <= 0) ? kndRandom : kndForced, _player);
			yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 4f));
		}
		loading = null;
	}

	private static List<MobKind> FilterMobs(Player _player, MobKind[] _list)
	{
		List<MobKind> list = new List<MobKind>(_list.Length);
		foreach (MobKind mobKind in _list)
		{
			if (_player.level < mobKind.Level)
			{
				continue;
			}
			bool flag = true;
			QuestData[] neededQuests = mobKind.NeededQuests;
			foreach (QuestData quest in neededQuests)
			{
				if (!_player.Quests.IsComplete(quest))
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			bool flag2 = true;
			EntityData[] playerGot = mobKind.PlayerGot;
			foreach (EntityData shopItem in playerGot)
			{
				if (_player.Entities.GetEntities(shopItem).Count == 0)
				{
					flag2 = false;
				}
				if (!flag2)
				{
					break;
				}
			}
			if (flag2)
			{
				list.Add(mobKind);
			}
		}
		return list;
	}
}

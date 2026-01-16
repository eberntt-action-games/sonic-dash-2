using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

public class TouristSpawner : MonoBehaviour
{
	[Serializable]
	private class MobKind
	{
		[Tooltip("Тип моба")]
		public EntityData Entity;

		[Tooltip("Уровень игрока, необходимый чтобы данный тип мобов начал появляться")]
		public int Level = 1;

		[Tooltip("Максимальное число мобов данного типа на карте.")]
		public int MaxCount = 3;

		[Tooltip("Здания, которые игрок должен иметь на карте прежде чем данный тип мобов появится. Должны быть ВСЕ хотя бы по одному.")]
		public EntityData[] PlayerGot = new EntityData[0];

		[NonSerialized]
		public List<EntityBase> Existing;

		public void Add(EntityBase _entity)
		{
			if (Existing == null)
			{
				Existing = new List<EntityBase>(MaxCount);
			}
			Existing.Add(_entity);
		}

		public void Remove(EntityBase _entity)
		{
			if (Existing != null)
			{
				Existing.Remove(_entity);
			}
		}
	}

	[Tooltip("Максимальное число мобов на карте")]
	[ExpressionArgument("L", 16.0, "Уровень игрока")]
	public Expression MaxMobs = new Expression("ceil(S * 0.5 + A * 0.5 + D * 0.1)");

	public static TouristSpawner Instance;

	[VectorPositioner]
	public Vector3 EnterPoint;

	[VectorPositioner]
	public Vector3 ExitPoint;

	[Tooltip("Сколько максимум турист попросит предметов прежде чем уйдет")]
	public int MaxTaskAsked = 1;

	[Tooltip("Сколько должно пройти времени прежде чем турист попросит следующий заказ, секунды")]
	public int TimeBetweenTasks = 120;

	[Tooltip("Сколько должно пройти времени прежде чем турист вернется после выполнения всех его запросов, секунды")]
	public int TimeBeforeReturn = 7200;

	[Tooltip("Расписание прибытия и убытия туристов.")]
	public IntPair[] Shedule = new IntPair[3]
	{
		new IntPair(10, 14),
		new IntPair(15, 19),
		new IntPair(20, 9)
	};

	private bool[] sheduleParsed = new bool[24];

	[SerializeField]
	private MobKind[] forcedMobs = new MobKind[0];

	[SerializeField]
	private MobKind[] mobs = new MobKind[0];

	private List<EntityBase> existing;

	private bool isEnabled = true;

	private DateTime? invalidTill;

	private DateTime lastUpdate;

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
		return MaxMobs.EvaluateToInt(new Expression.Arg("L", _player.level));
	}

	public int MaxMobsComplex(Player _player)
	{
		return Mathf.Min(MaxMobsFinal(_player), MaxMobsComplex(_player, forcedMobs) + MaxMobsComplex(_player, mobs));
	}

	private int MaxMobsComplex(Player _player, MobKind[] _kinds)
	{
		int num = 0;
		for (int num2 = _kinds.Length - 1; num2 >= 0; num2--)
		{
			if (_player.level >= _kinds[num2].Level)
			{
				num += _kinds[num2].MaxCount;
			}
		}
		return num;
	}

	private MobKind GetKind(EntityData _data)
	{
		MobKind[] array = forcedMobs;
		foreach (MobKind mobKind in array)
		{
			if (mobKind.Entity == _data)
			{
				return mobKind;
			}
		}
		MobKind[] array2 = mobs;
		foreach (MobKind mobKind2 in array2)
		{
			if (mobKind2.Entity == _data)
			{
				return mobKind2;
			}
		}
		return null;
	}

	private void Awake()
	{
		EntityNPC.OnNPCCreate += UseNPC;
		EntityNPC.OnNPCDestroy += FreeNPC;
		existing = new List<EntityBase>(10);
		IntPair[] shedule = Shedule;
		foreach (IntPair intPair in shedule)
		{
			if (intPair.Left <= intPair.Right)
			{
				for (int j = Math.Max(0, intPair.Left); j < Math.Min(intPair.Right, 24); j++)
				{
					sheduleParsed[j] = true;
				}
				continue;
			}
			for (int k = 0; k < intPair.Right; k++)
			{
				sheduleParsed[k] = true;
			}
			for (int l = intPair.Left; l < 24; l++)
			{
				sheduleParsed[l] = true;
			}
		}
		Instance = this;
		Player.OnAfterLoaded += delegate(Player _player, bool _b)
		{
			lastUpdate = _player.LastSave;
			SpawnByShedule();
		};
		Player.OnSaved += delegate(Player _player)
		{
			if (_player == Player.Active)
			{
				SpawnByShedule();
			}
		};
		Player.OnLevelUp += DoSpawn;
		Player.OnBeforeLoad += delegate
		{
			CleanupMobs();
		};
		PlayerData.SerializationSubscribe("tspw", OnSerialize, OnDeserialize);
	}

	private void OnDestroy()
	{
		PlayerData.SerializationUnsubscribe("tspw");
		EntityNPC.OnNPCCreate -= UseNPC;
		EntityNPC.OnNPCDestroy -= FreeNPC;
	}

	private void UseNPC(EntityNPC _entityNpc)
	{
		MobKind kind = GetKind(_entityNpc.EntityData);
		if (kind != null)
		{
			kind.Add(_entityNpc);
			existing.Add(_entityNpc);
		}
	}

	private void FreeNPC(EntityNPC _entityNpc)
	{
		MobKind kind = GetKind(_entityNpc.EntityData);
		if (kind != null)
		{
			kind.Remove(_entityNpc);
			existing.Remove(_entityNpc);
		}
	}

	private void OnDeserialize(Player _player, string _data)
	{
		invalidTill = null;
		long result;
		if (!string.IsNullOrEmpty(_data) && long.TryParse(_data, out result))
		{
			invalidTill = DateTime.FromBinary(result);
		}
	}

	private string OnSerialize(Player _player)
	{
		DateTime? dateTime = invalidTill;
		if (!dateTime.HasValue || DateTime.Now >= invalidTill.Value)
		{
			return null;
		}
		return invalidTill.Value.ToBinary().ToString();
	}

	private void SpawnByShedule()
	{
		if (existing == null)
		{
			return;
		}
		DateTime? dateTime = invalidTill;
		if (dateTime.HasValue && DateTime.Now < dateTime.GetValueOrDefault())
		{
			DoSpawn(Player.Active);
			return;
		}
		int hour = lastUpdate.Hour;
		lastUpdate = DateTime.Now;
		int hour2 = lastUpdate.Hour;
		if (hour < hour2)
		{
			for (int i = hour; i < hour2; i++)
			{
				if (!sheduleParsed[i])
				{
					CleanupMobs();
					break;
				}
			}
		}
		else if (hour > hour2)
		{
			for (int j = 0; j < hour2; j++)
			{
				if (!sheduleParsed[j])
				{
					CleanupMobs();
					break;
				}
			}
			for (int k = hour; k < 24; k++)
			{
				if (!sheduleParsed[k])
				{
					CleanupMobs();
					break;
				}
			}
		}
		if (sheduleParsed[hour2])
		{
			DoSpawn(Player.Active);
		}
		else
		{
			if (existing.Count <= 0)
			{
				return;
			}
			foreach (EntityBase item in existing)
			{
				EntityTourist entityTourist = item as EntityTourist;
				if (entityTourist == null)
				{
					item.Destroy();
				}
				else
				{
					entityTourist.Leave();
				}
			}
			CleanupMobs(false);
		}
	}

	private void CleanupMobs(bool _doDestroy = true)
	{
		if (loading != null)
		{
			StopCoroutine(loading);
			loading = null;
		}
		if (!_doDestroy)
		{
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
			existing.Clear();
			return;
		}
		while (existing.Count > 0)
		{
			EntityBase entityBase = existing[0];
			if (entityBase == null)
			{
				existing.RemoveAt(0);
				continue;
			}
			entityBase.Destroy();
			EntityBase entityBase2 = existing.First();
			if (entityBase == entityBase2)
			{
				Debug.LogError(string.Concat(entityBase, " is not removed from the list automatically! Some error during destroy event?"));
				existing.RemoveAt(0);
			}
		}
	}

	private void CreateMob(IList<MobKind> _kinds, Player _player)
	{
		MobKind random = _kinds.GetRandom();
		if (random != null && (random.Existing == null || random.Existing.Count < random.MaxCount))
		{
			EntityBase.Create(random.Entity, EnterPoint, null, _player.Entities);
			if (random.Existing.Count >= random.MaxCount)
			{
				_kinds.Remove(random);
			}
		}
	}

	public static void SpeedUp()
	{
		Instance.invalidTill = DateTime.Now + new TimeSpan(2, 0, 0);
		Instance.DoSpawn(Player.Current);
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
		yield return new WaitForSeconds(0.15f);
		List<MobKind> kndRandom = FilterMobs(_player, mobs);
		yield return new WaitForSeconds(0.15f);
		for (int i = MaxMobsFinal(_player) - 1 - existing.Count; i >= 0; i--)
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
			EntityData[] playerGot = mobKind.PlayerGot;
			foreach (EntityData shopItem in playerGot)
			{
				if (_player.Entities.GetEntities(shopItem).Count == 0)
				{
					flag = false;
				}
				if (!flag)
				{
					break;
				}
			}
			if (flag)
			{
				list.Add(mobKind);
			}
		}
		return list;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using Pathfinding;
using UnityEngine;

[ExecuteInEditMode]
[SelectionBase]
public class Area : MonoBehaviour
{
	public enum AreaMode
	{
		Normal = 0,
		Frozen = 1,
		Blocker = 2
	}

	[SerializeField]
	private int index = -1;

	public AreaMode Mode;

	[Tooltip("Если проставлена, то зона будет открыта по-умолчанию.")]
	public bool UnlockedByDefault;

	[Tooltip("Минимальный уровень для покупки")]
	public byte Level = 1;

	[Tooltip("Необходимый уровень населения для покупки")]
	public short Population;

	[SerializeField]
	[Tooltip("Стоимость разблокирования")]
	private List<Item> price = new List<Item>
	{
		new Item(0, 100)
	};

	[SerializeField]
	[Tooltip("Награда за разблокирование")]
	private List<Item> reward = new List<Item>();

	[SerializeField]
	[Tooltip("Время на открытие территории")]
	private int unlockTime;

	private int unlockTimeCached = -1;

	[Tooltip("По зоне можно кликать, даже если соседи не открыты")]
	public bool EnabledForClick;

	[HideInInspector]
	[Tooltip("Группы, к которым относится территория")]
	public uint GroupMask = 1u;

	[SerializeField]
	[Tooltip("Связанные зоны, которые не контактируют напрямую")]
	private Area[] CustomNeighbours = new Area[0];

	public List<Area> Neighbours = new List<Area>(0);

	public ushort[] OwnedEntities = new ushort[0];

	public static readonly Dictionary<ushort, Area> entity2area;

	public static Action<Area> OnTimerBegin;

	public static Action<Area> OnTimerEnd;

	private long unlockFinishTime;

	[SerializeField]
	private int[] nodesSerialized = new int[0];

	private List<GridNode> nodes;

	[NonSerialized]
	public Transform Transform;

	public Vector3 Size;

	public static AreaManager AreaManager
	{
		get
		{
			return AreaManager.instance;
		}
	}

	public int Index
	{
		get
		{
			if (index == -1)
			{
				index = AreaManager.instance.GetFreeID();
			}
			return index;
		}
	}

	public List<Item> Price
	{
		get
		{
			return AreaManager.Controller.GetAreaPrice(this, price);
		}
	}

	public List<Item> Reward
	{
		get
		{
			return AreaManager.Controller.GetAreaReward(this, reward);
		}
	}

	public int UnlockTime
	{
		get
		{
			if (unlockTimeCached > 0)
			{
				return unlockTimeCached;
			}
			return AreaManager.Controller.GetAreaUnlockTime(this, unlockTime);
		}
	}

	public bool EnabledForOpen
	{
		get
		{
			return !Unlocked && (bool)Neighbours.Find((Area _a) => _a.Unlocked);
		}
	}

	public bool Unlocked { get; private set; }

	public long UnlockFinishTime
	{
		get
		{
			return unlockFinishTime;
		}
		set
		{
			unlockFinishTime = value;
			if (value > Clocks.time)
			{
				OnTimerBegin.Execute(this);
				StartCoroutine(RWaitForTimer());
			}
			else
			{
				StopAllCoroutines();
			}
		}
	}

	[Obsolete("Use Price instead")]
	public List<Item> ItemPrice
	{
		get
		{
			return Price;
		}
	}

	public int BasicPrice
	{
		get
		{
			int num = 0;
			foreach (Item item in Price)
			{
				num += item.Data.BasicPrice * (int)item.Count;
			}
			return num;
		}
	}

	public List<GridNode> Nodes
	{
		get
		{
			return nodes;
		}
	}

	public Vector3 Center
	{
		get
		{
			return Transform.position;
		}
		set
		{
			Transform.position = value;
		}
	}

	public Bounds ZoneBorder
	{
		get
		{
			return new Bounds(Transform.position, Size);
		}
		set
		{
			Transform.position = value.center;
			Size = value.size;
		}
	}

	public bool IsClickable { get; private set; }

	public event Action<bool> OnUnlocked;

	public static event Action<Area, bool> OnGlobalUnlocked;

	static Area()
	{
		entity2area = new Dictionary<ushort, Area>(200);
		OnGlobalUnlocked += ReenableEntities;
	}

	public bool HaveError()
	{
		return !AreaManager.Controller.GetAreaUnlockable(this);
	}

	public static Area GetDefaultArea(ushort _istanceId)
	{
		return entity2area.GetOrDefault(_istanceId);
	}

	private void Awake()
	{
		Transform = base.transform;
		ushort[] ownedEntities = OwnedEntities;
		foreach (ushort key in ownedEntities)
		{
			entity2area.Replace(key, this);
		}
	}

	private static void ReenableEntities(Area _area, bool _b)
	{
		EntitiesController entities = Player.Active.Entities;
		ushort[] ownedEntities = _area.OwnedEntities;
		foreach (ushort id in ownedEntities)
		{
			EntityBase entityByID = entities.GetEntityByID(id);
			if (entityByID == null)
			{
				continue;
			}
			ComponentMapObjectData data = entityByID.GetData<ComponentMapObjectData>();
			if (data != null)
			{
				data.IsClickableSet(_area, _b, 1);
				if (_area.Mode == AreaMode.Frozen)
				{
					data.IsDraggable = false;
				}
			}
		}
	}

	public bool DoUnlock()
	{
		if (Unlocked)
		{
			return false;
		}
		if (UnlockFinishTime > 0)
		{
			if (Clocks.time >= UnlockFinishTime)
			{
				UnlockFinishTime = 0L;
				unlockTimeCached = 0;
				Set(true);
				ToggleHighlight(false);
				if (Unlocked)
				{
					ClickerObjectBase.PlayPuff(base.transform.position);
				}
				TakeReward();
				return true;
			}
			return false;
		}
		List<Item> list = Price;
		Payment.Pay(list, StatisticTag.SLOTBUY, delegate
		{
			int num = UnlockTime;
			unlockTimeCached = UnlockTime;
			if (num > 0)
			{
				UnlockFinishTime = Clocks.time + UnlockTime;
			}
			else
			{
				UnlockFinishTime = 0L;
				Set(true);
				ToggleHighlight(false);
				TakeReward();
			}
		}, null, AreaManager.instance.gameObject);
		return true;
	}

	private void TakeReward()
	{
		Player.Current.Items.EffectDelayBegin();
		Player.Current.Items.AddItems(Reward, AreaManager.instance.gameObject, StatisticTag.SLOTBUY, ProcessMethod.NoCheck);
		PlayerItems.EffectStack effectStack = Player.Current.Items.EffectDelayEnd();
		foreach (PlayerItems.OnItemUpdateStack item in effectStack.Stack)
		{
			item.Object = base.gameObject;
		}
		Player.Current.Items.EffectDelayExecute(effectStack);
	}

	public void Set(bool _unlocked, bool _applyColliders = true)
	{
		Unlocked = _unlocked;
		if (nodes == null)
		{
			GetNodes();
			ApplyNavArea(index);
		}
		if (_applyColliders)
		{
			Apply();
		}
	}

	private IEnumerator RWaitForTimer()
	{
		yield return null;
		WaitForSeconds waiter = new WaitForSeconds(1f);
		while (Clocks.time < UnlockFinishTime)
		{
			yield return waiter;
		}
		OnTimerEnd.Execute(this);
	}

	public void SpeedUp()
	{
		if (UnlockFinishTime > 0 && Clocks.time < UnlockFinishTime)
		{
			Item item = new Item(ItemDatabase.instance.bankCurrency, (!AreaManager.IsFirstArea()) ? GamePricing.SpeedUpPrice(UnlockFinishTime) : 0);
			if (!Player.Current.Items.RemoveItem(item, AreaManager.instance.gameObject, StatisticTag.RECIPE_SPEEDUP))
			{
				UIBank.ShowPage(item.id, StatisticTag.RECIPE_SPEEDUP);
				return;
			}
			UnlockFinishTime = Clocks.time;
			StopAllCoroutines();
			OnTimerEnd.Execute(this);
		}
	}

	public void ToggleHighlight(bool show)
	{
		if (show)
		{
			AreaHighlight.instance.ShowHighlight(nodes);
		}
		else
		{
			AreaHighlight.instance.HideHighlight();
		}
	}

	public void Apply(bool _recursive = true)
	{
		ApplyUnlockStatus();
		if (!_recursive)
		{
			return;
		}
		foreach (Area neighbour in Neighbours)
		{
			neighbour.ApplyUnlockStatus();
		}
	}

	private void ApplyUnlockStatus()
	{
		IsClickable = (!Unlocked && EnabledForClick) || EnabledForOpen;
		base.gameObject.SetActive(IsClickable);
		if (Mode == AreaMode.Normal)
		{
			if (Unlocked)
			{
				AreaManager.instance.AreasUnlocked.AddOnce(this);
			}
			else
			{
				AreaManager.instance.AreasUnlocked.Remove(this);
			}
		}
		this.OnUnlocked.Execute(Unlocked);
		Area.OnGlobalUnlocked.Execute(this, Unlocked);
	}

	public JsonObject Serialize()
	{
		if (UnlockedByDefault)
		{
			return null;
		}
		if (!Unlocked && UnlockFinishTime <= 0)
		{
			return null;
		}
		JsonObject jsonObject = new JsonObject();
		jsonObject["i"] = Index;
		if (UnlockFinishTime > 0)
		{
			jsonObject["t"] = UnlockFinishTime;
			jsonObject["tc"] = unlockTimeCached;
		}
		return jsonObject;
	}

	public void BeforeDeserialize()
	{
		UnlockFinishTime = 0L;
		unlockTimeCached = 0;
		Set(UnlockedByDefault, false);
	}

	public static void Deserialize(object _data)
	{
		JsonObject jsonObject = _data as JsonObject;
		Area area;
		long num;
		if (jsonObject != null)
		{
			area = AreaManager.instance[jsonObject.Get("i", -1)];
			num = jsonObject.Get("t", 0L);
		}
		else
		{
			area = AreaManager.instance[_data.Cast(-1)];
			num = 0L;
		}
		if (area != null)
		{
			if (num > 0)
			{
				area.UnlockFinishTime = num;
			}
			else
			{
				area.Set(true, false);
			}
		}
	}

	public void Deserialize()
	{
		UnlockFinishTime = 0L;
		unlockTimeCached = 0;
		Set(true, false);
	}

	private void GetNodes()
	{
		GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
		nodes = new List<GridNode>(nodesSerialized.Length);
		int[] array = nodesSerialized;
		foreach (int num in array)
		{
			nodes.Add(gridGraph.nodes[num]);
		}
	}

	private void ApplyNavArea(int index)
	{
		foreach (GridNode node in nodes)
		{
			node.area = index;
		}
		MapSimple.Instance.AreaSet(ZoneBorder, index);
	}

	public bool IsInside(Vector3 _position)
	{
		return _position.IsInside(ZoneBorder);
	}

	public bool IsInside(Bounds _bounds)
	{
		return ZoneBorder.Intersects(new Bounds(_bounds.center, _bounds.size - Vector3.one * 0.05f));
	}
}

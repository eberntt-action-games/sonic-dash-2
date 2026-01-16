using System;
using System.Collections;
using System.Collections.Generic;
using B83.ExpressionParser;
using Candlelight;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Tools;
using Pathfinding;
using UnityEngine;

[ExecuteInEditMode]
public class ClickerManager : MonoBehaviour, ISerializationCallbackReceiver
{
	[Serializable]
	private class Producer
	{
		public int[] List;

		public static implicit operator int[](Producer _prod)
		{
			return (_prod == null) ? new int[0] : _prod.List;
		}

		public static implicit operator Producer(int[] _list)
		{
			Producer producer = new Producer();
			producer.List = _list;
			return producer;
		}
	}

	[Serializable]
	public abstract class ClickerGroup
	{
		[Serializable]
		public class ExpressionCache
		{
			[SerializeField]
			public string Expression = "20";

			[SerializeField]
			[HideInInspector]
			private int[] values = new int[1];

			private string expressionPrevCurve;

			private AnimationCurve curve;

			private string expressionPrevExp;

			private B83.ExpressionParser.Expression exp;

			public int Value
			{
				get
				{
					return ValueFor(Player.Current.level);
				}
			}

			public ExpressionCache()
			{
			}

			public ExpressionCache(string _expression)
			{
				Expression = _expression;
			}

			public static implicit operator int(ExpressionCache _cache)
			{
				return (_cache == null) ? (-1) : _cache.Value;
			}

			public int ValueFor(int _level)
			{
				if (values == null || values.Length == 0)
				{
					return -1;
				}
				return values[Mathf.Clamp(_level - 1, 0, values.Length - 1)];
			}

			public void Refresh(int _unlockLevel)
			{
				int num = ((PlayerExperience.instance != null) ? PlayerExperience.instance.levels.Length : ((values == null) ? 20 : values.Length));
				values = new int[num];
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					values[num2] = Mathf.FloorToInt((float)Evaluate(num2 + 1, _unlockLevel));
				}
			}

			public AnimationCurve GetCurve()
			{
				if (curve == null || expressionPrevCurve != Expression)
				{
					curve = new AnimationCurve();
					for (int num = values.Length - 1; num >= 0; num--)
					{
						curve.AddKey(num + 1, values[num]);
						if (num > 0)
						{
							curve.AddKey((float)num + 0.999f, values[num]);
						}
					}
				}
				return curve;
			}

			private double Evaluate(int _level, int _unlockLevel)
			{
				try
				{
					if (exp == null || Expression != expressionPrevExp)
					{
						expressionPrevExp = Expression;
						exp = B83.ExpressionParser.Expression.Parse(Expression);
					}
					if (exp.Parameters.ContainsKey("L"))
					{
						exp.Parameters["L"].Value = _level;
					}
					if (exp.Parameters.ContainsKey("U"))
					{
						exp.Parameters["U"].Value = _unlockLevel;
					}
					return exp.Value;
				}
				catch
				{
					return -1.0;
				}
			}
		}

		public ClickerManager Owner;

		[SerializeField]
		[PropertyBackingField("Index")]
		public int index = -1;

		[SerializeField]
		[PropertyBackingField("Name")]
		private string name;

		[NonSerialized]
		public int Usages;

		public int MaxCount = 10;

		public int UnlockLevel = 1;

		public bool NeedUnlockArea;

		public QuestData QuestRequired;

		[Header("L - Player Level;U - unlock Level;Elementary arithmetic [ + - * / ];Power [ ^ ];Brackets ( );Most function from System.Math (abs, sin, round, floor, min, ...);Constants ( e, PI )")]
		[Tooltip("Число доступных сборов")]
		public ExpressionCache CollectCount = new ExpressionCache("15 + L * 2");

		[Tooltip("Интервалы восстановления сборов в минутах. Меньше - быстрее.")]
		public ExpressionCache RestoreSpeed = new ExpressionCache("2");

		public int Index
		{
			get
			{
				if (index <= 0 && Owner != null)
				{
					index = ++Owner.maxGroup;
				}
				return index;
			}
		}

		public string Name
		{
			get
			{
				return (!string.IsNullOrEmpty(name)) ? name : Autoname;
			}
			set
			{
				name = ((!string.IsNullOrEmpty(value) && !(value == Autoname)) ? value : null);
			}
		}

		protected virtual string Autoname
		{
			get
			{
				return "New Group";
			}
		}

		public int AvailableCount
		{
			get
			{
				return Math.Max(0, Math.Min(MaxCount, CollectCount.Value - Player.Current.Clickers.GetClicks(this)) - Usages);
			}
		}
	}

	[Serializable]
	public class ClickerGroup<T> : ClickerGroup where T : class
	{
		public List<T> Clickers = new List<T>();
	}

	[Serializable]
	public class EntityGroup : ClickerGroup<EntityData>
	{
		protected override string Autoname
		{
			get
			{
				foreach (EntityData clicker in Clickers)
				{
					if (clicker != null)
					{
						return clicker.name;
					}
				}
				return base.Autoname;
			}
		}
	}

	[Serializable]
	public class ClickerObjectInfo
	{
		public enum Mode
		{
			Item = 0,
			Object = 1
		}

		public Mode ObjectMode;

		public string Postfix = string.Empty;

		public UnityEngine.Object Object;

		public Sprite Icon;
	}

	[Serializable]
	public class PrefabGroup : ClickerGroup<ClickerObjectInfo>
	{
	}

	[Serializable]
	private struct TempLinkElem
	{
		public int GroupId;

		public int[] AreaId;

		public TempLinkElem(int _groupId, int[] _areaId)
		{
			GroupId = _groupId;
			AreaId = _areaId;
		}
	}

	[SerializeField]
	[HideInInspector]
	private int maxId = -1;

	[SerializeField]
	[HideInInspector]
	private int maxGroup;

	[SerializeField]
	[HideInInspector]
	private List<ClickerArea> areas = new List<ClickerArea>();

	[SerializeField]
	[HideInInspector]
	private Producer[] producers = new Producer[0];

	[HideInInspector]
	public List<EntityGroup> groups = new List<EntityGroup>();

	[SerializeField]
	[HideInInspector]
	private List<EntityData> _groupLinks_keys = new List<EntityData>();

	[SerializeField]
	[HideInInspector]
	private List<int> _groupLinks_values = new List<int>();

	private Dictionary<EntityData, EntityGroup> groupLinks;

	[HideInInspector]
	public List<PrefabGroup> temps = new List<PrefabGroup>();

	[SerializeField]
	[HideInInspector]
	private List<TempLinkElem> _tempsLinksSaved = new List<TempLinkElem>();

	private Dictionary<PrefabGroup, ClickerArea[]> group2Areas;

	private List<ClickerGroup> subscribed = new List<ClickerGroup>();

	private List<int> indexList = new List<int>(32);

	private static ClickerManager instance;

	public ClickerObject DefaultObject;

	public List<ClickerArea> Areas
	{
		get
		{
			return areas;
		}
	}

	public ClickerArea this[int _index]
	{
		get
		{
			return areas.Find((ClickerArea t) => t.Index == _index);
		}
	}

	private Dictionary<PrefabGroup, ClickerArea[]> Group2Areas
	{
		get
		{
			if (group2Areas == null)
			{
				group2Areas = new Dictionary<PrefabGroup, ClickerArea[]>(_tempsLinksSaved.Count);
				foreach (TempLinkElem elem in _tempsLinksSaved)
				{
					ClickerArea[] array = new ClickerArea[elem.AreaId.Length];
					for (int i = array.Length - 1; i >= 0; i--)
					{
						array[i] = areas.Find((ClickerArea t) => t.Index == elem.AreaId[i]);
					}
					group2Areas.Add(FindGroup<PrefabGroup>(elem.GroupId), array);
				}
			}
			return group2Areas;
		}
		set
		{
			group2Areas = value;
		}
	}

	public static ClickerManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = UnityEngine.Object.FindObjectOfType<ClickerManager>();
			}
			return instance;
		}
		private set
		{
			instance = value;
		}
	}

	public static event Func<ClickerGroup, object, GameObject, bool> OnClicked;

	public int GetNextId()
	{
		return ++maxId;
	}

	public int[] GetProducer(int _itemId)
	{
		if (producers.IsInRange(_itemId))
		{
			return producers[_itemId];
		}
		return FindProducer(ItemDatabase.instance[_itemId]);
	}

	private void FindProducers()
	{
		ItemDatabase itemDatabase = ItemDatabase.instance;
		if (!(itemDatabase == null))
		{
			producers = new Producer[itemDatabase.maxID + 1];
			for (int num = producers.Length - 1; num >= 0; num--)
			{
				producers[num] = FindProducer(itemDatabase[num]);
			}
		}
	}

	private int[] FindProducer(ItemData _item)
	{
		if (_item == null)
		{
			return new int[0];
		}
		List<string> list = new List<string>(ToolsDropper.GetDropperKeys(_item));
		if (list.Count == 0)
		{
			return new int[0];
		}
		List<int> list2 = new List<int>();
		foreach (EntityGroup group in groups)
		{
			if (list.Contains(group.Index.ToString()))
			{
				list2.AddOnce(group.Index);
			}
		}
		foreach (PrefabGroup temp in temps)
		{
			if (list.Contains(temp.Index.ToString()))
			{
				list2.AddOnce(temp.Index);
			}
		}
		return list2.ToArray();
	}

	public EntityGroup FindGroup(EntityData _entity)
	{
		if (_entity == null)
		{
			return null;
		}
		return groupLinks.GetOrDefault(_entity);
	}

	public T FindGroup<T>(int _index) where T : ClickerGroup
	{
		T val = temps.Find((PrefabGroup t) => t.Index == _index) as T;
		if (val == null)
		{
			val = groups.Find((EntityGroup t) => t.Index == _index) as T;
		}
		return val;
	}

	public List<EntityClicker> GetGroupEntities(EntityData _entity)
	{
		return GetGroupEntities(FindGroup(_entity));
	}

	public List<EntityClicker> GetGroupEntities(EntityGroup _group)
	{
		if (_group == null)
		{
			return new List<EntityClicker>(0);
		}
		List<EntityClicker> list = new List<EntityClicker>();
		foreach (EntityData clicker in _group.Clickers)
		{
			list.AddRange(Player.Current.Entities.GetEntities<EntityClicker>(clicker));
		}
		return list;
	}

	public List<ClickerObject> GetGroupEntities(PrefabGroup _group)
	{
		if (_group == null)
		{
			return new List<ClickerObject>(0);
		}
		List<ClickerObject> list = new List<ClickerObject>();
		foreach (ClickerObject item in ClickerObject.Existing)
		{
			if (item.Group == _group)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<GameObject> GetGroupEntities(ItemData _item, bool _readyOnly = true)
	{
		return GetGroupEntities(GetProducer(_item.id), _readyOnly);
	}

	public List<GameObject> GetGroupEntities(IEnumerable<int> _indexes, bool _readyOnly = true)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (int _index in _indexes)
		{
			list.AddRange(GetGroupEntities(_index, _readyOnly));
		}
		return list;
	}

	public List<GameObject> GetGroupEntities(int _index, bool _readyOnly = true)
	{
		List<GameObject> list = new List<GameObject>();
		EntityGroup entityGroup = groups.Find((EntityGroup t) => t.index == _index);
		if (entityGroup != null)
		{
			List<EntityClicker> groupEntities = GetGroupEntities(entityGroup);
			{
				foreach (EntityClicker item in groupEntities)
				{
					if (!_readyOnly || item.IsActive)
					{
						list.Add(item.ViewGameObject);
					}
				}
				return list;
			}
		}
		PrefabGroup prefabGroup = temps.Find((PrefabGroup t) => t.index == _index);
		if (prefabGroup != null)
		{
			List<ClickerObject> groupEntities2 = GetGroupEntities(prefabGroup);
			{
				foreach (ClickerObject item2 in groupEntities2)
				{
					list.Add(item2.gameObject);
				}
				return list;
			}
		}
		return list;
	}

	public ClickerArea[] GetSpawner(int _index)
	{
		PrefabGroup prefabGroup = FindGroup<PrefabGroup>(_index);
		if (prefabGroup == null)
		{
			return null;
		}
		return Group2Areas.GetOrDefault(prefabGroup);
	}

	public int GetMaxCount(EntityData _entity)
	{
		EntityGroup entityGroup = FindGroup(_entity);
		return (entityGroup != null) ? entityGroup.MaxCount : 0;
	}

	public bool DoClick(EntityClicker _entity)
	{
		EntityGroup entityGroup = FindGroup(_entity.EntityData);
		if (entityGroup == null)
		{
			Debug.LogWarning("Clicker " + _entity.EntityData.name + " is not in any groups!");
			return false;
		}
		if (!ClickerManager.OnClicked.Execute(entityGroup, _entity, _entity.ViewGameObject, Extensions.FuncMode.All, true))
		{
			return false;
		}
		Deactivate(entityGroup);
		Player.Current.Clickers.AddClick(entityGroup);
		Activate(entityGroup, _entity);
		return true;
	}

	public bool DoClick(ClickerObject _object)
	{
		if (_object.Group == null)
		{
			return false;
		}
		if (_object.Group.NeedUnlockArea)
		{
			GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
			BoxCollider component = _object.GetComponent<BoxCollider>();
			Vector3 center = Map.SnapToNavGrid(_object.transform.position, component.size);
			List<GraphNode> nodesInArea = gridGraph.GetNodesInArea(new Bounds(center, component.size));
			if (nodesInArea.Count > 0 && !AreaManager.GetUnlocked(nodesInArea.First().area))
			{
				return false;
			}
		}
		if (!ClickerManager.OnClicked.Execute(_object.Group, _object.Info, _object.gameObject, Extensions.FuncMode.All, true))
		{
			return false;
		}
		Deactivate(_object.Group);
		_object.Area.Deactivate(_object);
		Player.Current.Clickers.AddClick(_object.Group);
		this.CallTimeout(delegate
		{
			ActivateOne(_object.Group);
		}, UnityEngine.Random.Range(5f, 10f));
		return true;
	}

	public void Activate()
	{
		foreach (EntityGroup group in groups)
		{
			Activate(group);
		}
		foreach (PrefabGroup temp in temps)
		{
			Activate(temp);
		}
	}

	public void Activate(EntityClicker _exception)
	{
		Activate(_exception.EntityData, _exception);
	}

	public void Activate(EntityData _data, EntityClicker _exception = null)
	{
		EntityGroup entityGroup = FindGroup(_data);
		if (entityGroup == null)
		{
			Debug.LogWarning("Clicker " + _data.name + " is not in any groups!");
		}
		else
		{
			Activate(entityGroup, _exception);
		}
	}

	private bool CheckConditions(ClickerGroup _group)
	{
		if (Player.Current.level < _group.UnlockLevel)
		{
			return false;
		}
		if (_group.QuestRequired != null)
		{
			bool flag = false;
			CBQuestManager.QuestList[] allQuests = Player.Current.Quests.AllQuests;
			foreach (CBQuestManager.QuestList questList in allQuests)
			{
				if (questList.IsComplete(_group.QuestRequired) || (bool)questList.GetActive(_group.QuestRequired))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (!subscribed.Contains(_group))
				{
					if (subscribed.Count == 0)
					{
						CBQuestManager.OnQuestBegin += TryLaunch;
					}
					subscribed.Add(_group);
				}
				return false;
			}
		}
		return true;
	}

	private void TryLaunch(QuestActionsOrder _questActionsOrder)
	{
		for (int num = subscribed.Count - 1; num >= 0; num--)
		{
			ClickerGroup clickerGroup = subscribed[num];
			if (CheckConditions(clickerGroup))
			{
				ActivateAuto(clickerGroup);
				subscribed.RemoveAt(num);
			}
		}
		if (subscribed.Count == 0)
		{
			CBQuestManager.OnQuestBegin -= TryLaunch;
		}
	}

	public void Activate(EntityGroup _group, EntityClicker _exception = null)
	{
		if (!CheckConditions(_group))
		{
			return;
		}
		int num = _group.AvailableCount;
		if (num <= 0)
		{
			return;
		}
		List<EntityClicker> groupEntities = GetGroupEntities(_group);
		if (_exception != null)
		{
			groupEntities.Remove(_exception);
		}
		if (groupEntities.Count == 0)
		{
			return;
		}
		for (int num2 = groupEntities.Count - 1; num2 >= 0; num2--)
		{
			if (groupEntities[num2].IsActive || !groupEntities[num2].IsAvailable)
			{
				groupEntities.RemoveAt(num2);
			}
		}
		EntityClicker[] array = new EntityClicker[num];
		while (num > 0)
		{
			EntityClicker random = groupEntities.GetRandom();
			if (random == null)
			{
				break;
			}
			groupEntities.Remove(random);
			array[--num] = random;
		}
		for (int num3 = array.Length - 1; num3 >= 0; num3--)
		{
			if (array[num3] != null)
			{
				array[num3].IsActive = true;
				_group.Usages++;
			}
		}
	}

	public void Deactivate(ClickerGroup _group)
	{
		if (_group != null)
		{
			_group.Usages = Math.Max(_group.Usages - 1, 0);
		}
	}

	public void Activate(PrefabGroup _group, EntityClicker _exception = null)
	{
		if (!CheckConditions(_group))
		{
			return;
		}
		ClickerArea[] orDefault = Group2Areas.GetOrDefault(_group);
		if (orDefault == null || orDefault.Length == 0)
		{
			return;
		}
		indexList.Clear();
		for (int num = orDefault.Length - 1; num >= 0; num--)
		{
			indexList.Add(num);
		}
		while (indexList.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, indexList.Count);
			int num2 = indexList[index];
			if (orDefault.Length < 1)
			{
				Debug.LogError("Link lenght = 0 ");
			}
			else if (orDefault[num2] == null)
			{
				Debug.Log("link not initialized");
			}
			else
			{
				orDefault[num2].Activate();
			}
			indexList.RemoveAt(index);
		}
	}

	public void ActivateOne(PrefabGroup _group, EntityClicker _exception = null)
	{
		if (CheckConditions(_group))
		{
			ClickerArea[] orDefault = Group2Areas.GetOrDefault(_group);
			if (orDefault != null && orDefault.Length != 0)
			{
				orDefault.GetRandom().Activate(true);
			}
		}
	}

	public void ActivateAuto(ClickerGroup _group, EntityClicker _exception = null)
	{
		EntityGroup entityGroup = _group as EntityGroup;
		if (entityGroup != null)
		{
			Activate(entityGroup);
			return;
		}
		PrefabGroup prefabGroup = _group as PrefabGroup;
		if (prefabGroup != null)
		{
			Activate(prefabGroup);
		}
	}

	private void Awake()
	{
		Instance = this;
		Player.OnBeforeLoad += DoClear;
	}

	private void Start()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		SpawnPool spawnPool = null;
		if (!PoolManager.Pools.ContainsKey("clickers"))
		{
			SpawnPool[] array = UnityEngine.Object.FindObjectsOfType<SpawnPool>();
			SpawnPool[] array2 = array;
			foreach (SpawnPool spawnPool2 in array2)
			{
				if (spawnPool2.poolName == "clicker")
				{
					spawnPool = spawnPool2;
					break;
				}
			}
			if (spawnPool == null)
			{
				spawnPool = PoolManager.Pools.Create("clickers");
			}
		}
		else
		{
			spawnPool = PoolManager.Pools["clickers"];
		}
		spawnPool.dontReparent = false;
		foreach (PrefabGroup temp in temps)
		{
			foreach (ClickerObjectInfo clicker in temp.Clickers)
			{
				if (!(clicker.Object == null))
				{
					MonoBehaviour monoBehaviour = (clicker.Object as MonoBehaviour) ?? DefaultObject;
					if (monoBehaviour != null && spawnPool.GetPrefabPool(monoBehaviour.gameObject) == null)
					{
						spawnPool.CreatePrefabPool(new PrefabPool(monoBehaviour.transform)
						{
							preloadAmount = 2
						});
					}
				}
			}
		}
	}

	private void DoClear(Player _player, bool _b)
	{
		foreach (EntityGroup group in groups)
		{
			group.Usages = 0;
		}
		foreach (PrefabGroup temp in temps)
		{
			temp.Usages = 0;
		}
		foreach (ClickerArea area in Areas)
		{
			area.Clear();
		}
	}

	public IEnumerator ShowAppearTimer(PrefabGroup clickerGroup)
	{
		if (clickerGroup == null)
		{
			yield break;
		}
		float nextTime = Player.Current.Clickers.GetNextTimeAppear(clickerGroup);
		if (nextTime < Time.time)
		{
			yield break;
		}
		SoaringText.instance.Init(string.Format(Language.Get("clickers_not_found"), Clocks.SecToTime(nextTime - Time.time)));
		while (SoaringText.instance.IsActive())
		{
			yield return null;
			if (!SoaringText.instance.IsActive())
			{
				break;
			}
			SoaringText.instance.UpdateText(string.Format(Language.Get("clickers_not_found"), Clocks.SecToTime(nextTime - Time.time)));
		}
	}

	public void OnBeforeSerialize()
	{
		_groupLinks_keys = new List<EntityData>(groupLinks.Count);
		_groupLinks_values = new List<int>(groupLinks.Count);
		foreach (KeyValuePair<EntityData, EntityGroup> groupLink in groupLinks)
		{
			_groupLinks_keys.Add(groupLink.Key);
			_groupLinks_values.Add(groups.IndexOf(groupLink.Value));
		}
		_tempsLinksSaved = new List<TempLinkElem>(group2Areas.Count);
		foreach (KeyValuePair<PrefabGroup, ClickerArea[]> group2Area in group2Areas)
		{
			int[] array = new int[group2Area.Value.Length];
			for (int num = group2Area.Value.Length - 1; num >= 0; num--)
			{
				array[num] = group2Area.Value[num].Index;
			}
			_tempsLinksSaved.Add(new TempLinkElem(group2Area.Key.Index, array));
		}
	}

	public void OnAfterDeserialize()
	{
		foreach (EntityGroup group in groups)
		{
			group.Owner = this;
		}
		foreach (PrefabGroup temp in temps)
		{
			temp.Owner = this;
		}
		if (_groupLinks_keys.Count != _groupLinks_values.Count)
		{
			Debug.LogError("groupLinks deserialization error!");
			return;
		}
		groupLinks = new Dictionary<EntityData, EntityGroup>(_groupLinks_keys.Count);
		for (int num = _groupLinks_keys.Count - 1; num >= 0; num--)
		{
			EntityGroup entityGroup = groups.Get(_groupLinks_values[num]);
			if (entityGroup == null)
			{
				Debug.LogWarning("Group got lost somewhere during serialization!");
			}
			else
			{
				groupLinks.Add(_groupLinks_keys[num], entityGroup);
			}
		}
	}
}

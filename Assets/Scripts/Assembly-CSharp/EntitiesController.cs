using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

public class EntitiesController : PlayerStored
{
	public enum ProduceableResult
	{
		Unknown = 0,
		Available = 1,
		Unavailable = 2
	}

	[Serializable]
	public class EntityDefault
	{
		public ushort ID;

		public EntityData Entity;

		public Vector3 Position;

		public bool IsFlipped;

		public GameVersion OnlyFromVersion;

		public Transform HierarchyParent;

		public string SerializedInfo;

		public ushort[] Owns;

		public ushort Parent;
	}

	[HideInInspector]
	public Transform Transform;

	public const ushort START_ID = 10;

	[SerializeField]
	[HideInInspector]
	private ushort maxId = 10;

	[SerializeField]
	[HideInInspector]
	private ushort maxIdDef = 10;

	private readonly List<ushort> freeIDs = new List<ushort>(32);

	public new const string NameShort = "en";

	public new const string NameFull = "Entities";

	private readonly List<EntityData> entitiesInStorage = new List<EntityData>();

	private readonly List<EntityBase> entities = new List<EntityBase>();

	private readonly List<ushort> removed = new List<ushort>();

	private int[] itemProducers;

	private List<iComponent> components;

	private static Coroutine startRoutine;

	private static Coroutine showRoutine;

	private List<EntityBase> entitiesToStart = new List<EntityBase>(100);

	private List<EntityBase> entitiesToShow = new List<EntityBase>(100);

	private List<EntityBase> entitiesToShowLast = new List<EntityBase>(20);

	private bool noInsert;

	[SerializeField]
	[HideInInspector]
	private EntityDefault[] defaults;

	private Action onDestroyEvent;

	private static Dictionary<ushort, EntityDefault> defaultsSearch;

	public static bool Loading
	{
		get
		{
			if (showRoutine != null)
			{
				return true;
			}
			return false;
		}
	}

	private static EntityDefault[] Defaults
	{
		get
		{
			return Player.Current.Entities.defaults;
		}
	}

	public bool FoundationsOn { get; set; }

	public static event Action<EntitiesController> OnLoaded;

	public ushort GetNextID(bool _isDefault)
	{
		ushort num;
		if (_isDefault)
		{
			num = maxIdDef++;
		}
		else if (freeIDs.Count > 0)
		{
			num = freeIDs[0];
			freeIDs.RemoveAt(0);
			foreach (EntityBase entity in entities)
			{
				if (!entity.IsDefault && entity.IDLocal == num)
				{
					Debug.LogError("Entity with ID " + num + " already exists (" + entity.EntityData.name + "). Searching for another free ID...");
					return GetNextID(false);
				}
			}
		}
		else
		{
			num = maxId++;
		}
		return EntityID.GetValue(num, _isDefault);
	}

	public override string GetNameShort()
	{
		return "en";
	}

	public override string GetNameFull()
	{
		return "Entities";
	}

	public int storageCount()
	{
		return entitiesInStorage.Count;
	}

	public List<EntityData> GetEntitiesInStorage(Predicate<EntityData> _match)
	{
		return entitiesInStorage.FindAll(_match);
	}

	public List<EntityData> GetEntitiesInStorage(EntityCategory _category)
	{
		return entitiesInStorage.FindAll((EntityData _e) => _e.Category == _category);
	}

	public List<EntityData> GetEntitiesInStorage(int id)
	{
		return entitiesInStorage.FindAll((EntityData _e) => _e.id == id);
	}

	public List<EntityData> GetEntitiesInStorage()
	{
		return entitiesInStorage;
	}

	public bool AddEntityInStorage(EntityBase entity, bool _forced = false)
	{
		entitiesInStorage.Add(entity.EntityData);
		entity.Destroy();
		return true;
	}

	public void RemoveEntityFromStorage(EntityBase entity)
	{
		entitiesInStorage.Remove(entity.EntityData);
	}

	public void RemoveEntityFromStorage(EntityData entity)
	{
		entitiesInStorage.Remove(entity);
	}

	public void SaleEntity(EntityBase entity, Item priceItem, bool isClearing = false)
	{
		entity.Destroy(isClearing);
		Player.Items.AddItem(priceItem, entity.ViewGameObject, StatisticTag.SALE, ProcessMethod.NoCheck);
	}

	public void AddEntity(EntityBase _entity)
	{
		if (_entity.ID == 0)
		{
			_entity.ID = GetNextID(_entity.IsDefault);
		}
		entities.Add(_entity);
	}

	public int GetEntityNo(EntityBase pEntity)
	{
		List<EntityBase> list = GetEntities(pEntity.EntityData.id);
		int num = 0;
		string text = string.Empty;
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			if (list[num2].ID < pEntity.ID)
			{
				num++;
				string text2 = text;
				text = text2 + " " + list[num2].ID + " ";
			}
			else if (list[num2].ID == pEntity.ID)
			{
				num++;
				string text2 = text;
				text = text2 + " [" + list[num2].ID + "] ";
			}
			else
			{
				string text2 = text;
				text = text2 + " (" + list[num2].ID + ") ";
			}
		}
		return num;
	}

	public void RemoveEntity(EntityBase _entity, bool _isClearing = false)
	{
		if (!_isClearing)
		{
			if (_entity.IsDefault)
			{
				removed.Add(_entity.ID);
			}
			else
			{
				ushort iDLocal = _entity.IDLocal;
				freeIDs.AddOnce(iDLocal);
			}
		}
		entities.Remove(_entity);
	}

	public EntityBase GetEntityByID(ushort _id)
	{
		return entities.Find((EntityBase _e) => _e.ID == _id);
	}

	public List<EntityBase> GetEntities()
	{
		return entities;
	}

	public EntityBase GetEntity(string _name)
	{
		return entities.Find((EntityBase t) => t.EntityData.name == _name);
	}

	public EntityBase GetEntity(EntityData _data)
	{
		return entities.Find((EntityBase t) => t.EntityData == _data);
	}

	public EntityBase GetEntity(EntityCategory _category)
	{
		return entities.Find((EntityBase t) => t.EntityData.Category == _category);
	}

	public T GetEntity<T>() where T : EntityBase
	{
		return (T)entities.Find((EntityBase t) => t is T);
	}

	public T GetEntity<T>(EntityCategory _category) where T : EntityBase
	{
		return (T)entities.Find((EntityBase t) => t.EntityData.Category == _category && t is T);
	}

	public List<EntityBase> GetEntities(int id)
	{
		return entities.FindAll((EntityBase _e) => _e.EntityData.id == id);
	}

	public List<EntityBase> GetEntities(EntityCategory _category)
	{
		return entities.FindAll((EntityBase _e) => _e.EntityData.Category == _category);
	}

	public List<EntityBase> GetEntities(EntityCategory _category, int _tagMask)
	{
		if (_tagMask != 0)
		{
			return entities.FindAll((EntityBase _e) => _e.EntityData.Category == _category && _e.GetData<ComponentJobQueueData>().Settings.RecipeList.Find((ItemCraftData t) => (t.Item.Data.TagMask & _tagMask) > 0) != null);
		}
		return entities.FindAll((EntityBase _e) => _e.EntityData.Category == _category && _e.GetData<ComponentJobQueueData>().Settings.RecipeList.Find((ItemCraftData t) => t.Item.Data.TagMask == _tagMask) != null);
	}

	public List<EntityBase> GetEntities(DatabaseEntry _shopItem)
	{
		if (_shopItem == null)
		{
			return new List<EntityBase>(0);
		}
		return entities.FindAll((EntityBase _e) => _e.EntityData == _shopItem);
	}

	public List<TBehaviour> GetEntities<TBehaviour>(DatabaseEntry _shopItem) where TBehaviour : class
	{
		List<TBehaviour> list = new List<TBehaviour>();
		foreach (EntityBase entity in entities)
		{
			if (!(entity.EntityData != _shopItem))
			{
				TBehaviour val = entity as TBehaviour;
				if (val != null)
				{
					list.Add(val);
				}
			}
		}
		return list;
	}

	public List<TBehaviour> GetEntities<TBehaviour>(EntityCategory _category) where TBehaviour : class
	{
		List<TBehaviour> list = new List<TBehaviour>();
		foreach (EntityBase entity in entities)
		{
			if (entity.EntityData.Category == _category)
			{
				TBehaviour val = entity as TBehaviour;
				if (val != null)
				{
					list.Add(val);
				}
			}
		}
		return list;
	}

	public List<TBehaviour> GetEntities<TBehaviour>() where TBehaviour : class
	{
		List<TBehaviour> list = new List<TBehaviour>();
		foreach (EntityBase entity in entities)
		{
			TBehaviour val = entity as TBehaviour;
			if (val != null)
			{
				list.Add(val);
			}
		}
		return list;
	}

	public List<EntityBase> GetEntities(Type _type)
	{
		return entities.FindAll(_type.IsInstanceOfType);
	}

	public List<EntityBase> GetEntities(Predicate<EntityBase> _match)
	{
		return entities.FindAll(_match);
	}

	public EntityBase GetEntity(Predicate<EntityBase> _match)
	{
		return entities.Find(_match);
	}

	public int CountEntities(Predicate<EntityBase> _predicate)
	{
		int num = 0;
		for (int num2 = entities.Count - 1; num2 >= 0; num2--)
		{
			if (_predicate(entities[num2]))
			{
				num++;
			}
		}
		return num;
	}

	public ProduceableResult IsProduceable(ItemData _item)
	{
		if (_item == null)
		{
			return ProduceableResult.Unknown;
		}
		if (itemProducers == null)
		{
			EntityBase.OnEntityCreate += EntityCreated;
			EntityBase.OnEntityDestroy -= EntityDestroyed;
			onDestroyEvent = (Action)Delegate.Combine(onDestroyEvent, (Action)delegate
			{
				EntityBase.OnEntityCreate -= EntityCreated;
				EntityBase.OnEntityDestroy -= EntityDestroyed;
				itemProducers = null;
			});
			itemProducers = new int[ItemDatabase.instance.maxID + 1];
			for (int num = itemProducers.Length - 1; num >= 0; num--)
			{
				itemProducers[num] = -2;
			}
		}
		int num2 = itemProducers[_item.id];
		if (num2 == -2)
		{
			IsProduceableInit(_item.id);
			num2 = itemProducers[_item.id];
		}
		if (num2 == -1)
		{
			return ProduceableResult.Unknown;
		}
		return (num2 > 0) ? ProduceableResult.Available : ProduceableResult.Unavailable;
	}

	private void IsProduceableInit(int _itemId)
	{
		List<EntityData> producers = EntityDatabase.instance.GetProducers(_itemId);
		if (producers == null || producers.Count == 0)
		{
			itemProducers[_itemId] = -1;
			return;
		}
		itemProducers[_itemId] = 0;
		for (int num = producers.Count - 1; num >= 0; num--)
		{
			EntityData data = producers[num];
			itemProducers[_itemId] += CountEntities(delegate(EntityBase _base)
			{
				if (_base.EntityDataActual != data)
				{
					return false;
				}
				EntityDatabase.IUnlockable unlockable = _base as EntityDatabase.IUnlockable;
				if (unlockable != null && !unlockable.IsRepaired)
				{
					unlockable.OnRepaired -= RecheckRepairable;
					unlockable.OnRepaired += RecheckRepairable;
					return false;
				}
				return true;
			});
		}
	}

	private void RecheckRepairable(EntityDatabase.IUnlockable _item)
	{
		_item.OnRepaired -= RecheckRepairable;
		IsProduceableChanged((EntityBase)_item, 1);
	}

	private void EntityCreated(EntityBase _entityBase)
	{
		EntityDatabase.IUnlockable unlockable = _entityBase as EntityDatabase.IUnlockable;
		if (unlockable != null)
		{
			unlockable.OnRepaired -= RecheckRepairable;
			unlockable.OnRepaired += RecheckRepairable;
		}
		IsProduceableChanged(_entityBase, 1);
	}

	private void EntityDestroyed(EntityBase _entityBase, bool _b)
	{
		EntityDatabase.IUnlockable unlockable = _entityBase as EntityDatabase.IUnlockable;
		if (unlockable != null)
		{
			unlockable.OnRepaired -= RecheckRepairable;
		}
		IsProduceableChanged(_entityBase, -1);
	}

	private void IsProduceableChanged(EntityBase _entityBase, int _mod)
	{
		List<ItemData> produced = EntityDatabase.instance.GetProduced(_entityBase.EntityDataActual.id);
		for (int num = produced.Count - 1; num >= 0; num--)
		{
			int id = produced[num].id;
			if (itemProducers[id] == -2)
			{
				IsProduceableInit(id);
			}
			else
			{
				EntityDatabase.IUnlockable unlockable = _entityBase as EntityDatabase.IUnlockable;
				if (unlockable == null || unlockable.IsRepaired)
				{
					itemProducers[id] += _mod;
				}
			}
		}
	}

	private void Awake()
	{
		Transform = base.transform;
		components = EntityDatabase.instance.Components.GetComponents();
		foreach (iComponent component in components)
		{
			component.Init();
		}
	}

	public void RegisterStart(EntityBase _entity)
	{
		if (showRoutine == null)
		{
			showRoutine = StartCoroutine(CallShow());
		}
		if (startRoutine == null)
		{
			startRoutine = StartCoroutine(CallStart());
		}
		entitiesToStart.Add(_entity);
		EntityCategory category = _entity.EntityData.Category;
		if (category == EntityCategory.Animal || category == EntityCategory.Customer)
		{
			entitiesToShowLast.Add(_entity);
		}
		else if (noInsert || (_entity.IsDefault && _entity.EntityData.Category != EntityCategory.None))
		{
			entitiesToShow.Add(_entity);
		}
		else
		{
			entitiesToShow.Insert(0, _entity);
		}
	}

	private IEnumerator CallStart()
	{
		yield return new WaitForEndOfFrame();
		yield return null;
		for (int i = 0; i < entitiesToStart.Count; i++)
		{
			if (entitiesToStart[i] != null)
			{
				try
				{
					entitiesToStart[i].Start();
				}
				catch (Exception ex)
				{
					Debug.LogError(entitiesToStart[i].EntityData.name + ": " + ex);
				}
			}
		}
		entitiesToStart.Clear();
		startRoutine = null;
	}

	private IEnumerator CallShow()
	{
		noInsert = false;
		yield return null;
		noInsert = true;
		while (entitiesToShow.Count > 0 || entitiesToShowLast.Count > 0)
		{
			int cnt = 0;
			for (int i = 0; i < entitiesToShow.Count; i++)
			{
				if (!(entitiesToShow[i] == null))
				{
					try
					{
						entitiesToShow[i].ViewObjectCreate();
					}
					catch (Exception ex)
					{
						Debug.LogError(entitiesToShow[i].EntityData.name + ": " + ex);
					}
					int num;
					cnt = (num = cnt + 1);
					if (num >= 5)
					{
						cnt = 0;
						yield return null;
					}
				}
			}
			entitiesToShow.Clear();
			for (int j = 0; j < entitiesToShowLast.Count; j++)
			{
				if (!(entitiesToShowLast[j] == null))
				{
					try
					{
						entitiesToShowLast[j].ViewObjectCreate();
					}
					catch (Exception ex2)
					{
						Debug.LogError(entitiesToShow[j].EntityData.name + ": " + ex2);
					}
					int num;
					cnt = (num = cnt + 1);
					if (num >= 5)
					{
						cnt = 0;
						yield return null;
					}
				}
			}
			entitiesToShowLast.Clear();
		}
		entitiesToShowLast.Clear();
		entitiesToShow.Clear();
		showRoutine = null;
		noInsert = false;
		EntitiesController.OnLoaded.Execute(this);
	}

	private void Update()
	{
		foreach (iComponent component in components)
		{
			component.Update();
		}
	}

	private void ForceUpdate()
	{
		foreach (iComponent component in components)
		{
			component.ForceUpdate();
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject["max"] = maxId;
		List<ushort> list = new List<ushort>();
		JsonArray jsonArray = new JsonArray(entities.Count);
		foreach (EntityBase entity in entities)
		{
			if (!entity.IsDefault && entity.IsTemporary)
			{
				list.Add(entity.IDLocal);
			}
			else
			{
				entity.BeforeSerialize();
			}
		}
		foreach (EntityBase entity2 in entities)
		{
			if (entity2.IsTemporary)
			{
				if (entity2.IsDefault)
				{
					removed.AddOnce(entity2.ID);
				}
				continue;
			}
			JsonObject jsonObject2 = entity2.Serialize();
			if (jsonObject2 != null)
			{
				jsonArray.Add(jsonObject2);
			}
		}
		jsonObject["list"] = jsonArray;
		jsonArray = new JsonArray(entitiesInStorage.Count);
		foreach (EntityData item in entitiesInStorage)
		{
			jsonArray.Add(item.id);
		}
		jsonObject["stlist"] = jsonArray;
		jsonArray = new JsonArray(removed.Count);
		foreach (ushort item2 in removed)
		{
			jsonArray.Add(item2);
		}
		jsonObject["rem"] = jsonArray;
		jsonArray = new JsonArray(freeIDs.Count + list.Count);
		foreach (ushort freeID in freeIDs)
		{
			jsonArray.Add(freeID);
		}
		foreach (ushort item3 in list)
		{
			jsonArray.Add(item3);
		}
		jsonObject["fid"] = jsonArray;
		jsonObject["v"] = 3;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		int num = _data.Get("v", 1);
		maxId = _data.Get("max", (ushort)10);
		if (num < 4)
		{
			JsonArray forced = _data.GetForced<JsonArray>("fid");
			foreach (object item in forced)
			{
				freeIDs.AddOnce(item.Cast((ushort)0));
			}
			forced = _data.GetForced<JsonArray>("rem");
			foreach (object item2 in forced)
			{
				removed.AddOnce(item2.Cast((ushort)0));
			}
		}
		else
		{
			JsonArray forced = _data.GetForced<JsonArray>("fid");
			foreach (object item3 in forced)
			{
				freeIDs.Add(item3.Cast((ushort)0));
			}
			forced = _data.GetForced<JsonArray>("rem");
			foreach (object item4 in forced)
			{
				removed.Add(item4.Cast((ushort)0));
			}
		}
		EntityDefault[] array = Defaults;
		foreach (EntityDefault entityDefault in array)
		{
			if (!removed.Contains(entityDefault.ID))
			{
				if (entityDefault.OnlyFromVersion.IsDefined() && Player.VersionLoaded < entityDefault.OnlyFromVersion && _data != null)
				{
					removed.Add(entityDefault.ID);
				}
				else if (entityDefault.Parent <= 0 || removed.Contains(entityDefault.Parent))
				{
					EntityBase entityBase = EntityBase.Create(entityDefault.Entity, entityDefault.Position, entityDefault.ID, this);
					entityBase.Defaults = entityDefault;
				}
			}
		}
		JsonArray jsonArray = _data.Get<JsonArray>("stlist");
		entitiesInStorage.Clear();
		if (jsonArray != null)
		{
			foreach (object item5 in jsonArray)
			{
				EntityData entityData = EntityDatabase.instance[item5.Cast(-1)];
				if (entityData != null)
				{
					entitiesInStorage.Add(entityData);
				}
			}
		}
		JsonArray jsonArray2 = _data.Get<JsonArray>("list");
		if (jsonArray2 != null)
		{
			if (num < 3)
			{
				foreach (JsonObject item6 in jsonArray2)
				{
					ushort num2 = item6.Get("eId", (ushort)0);
					if (EntityID.GetDefault(num2))
					{
						continue;
					}
					ushort iD = EntityID.GetID(num2);
					int num3 = freeIDs.IndexOf(iD);
					if (num3 < 0)
					{
						continue;
					}
					int id = item6.Get("sId", -1);
					EntityData entityData2 = EntityDatabase.instance[id];
					if (entityData2 == null)
					{
						EntityBase entityByID = GetEntityByID(num2);
						if (entityByID != null)
						{
							entityData2 = entityByID.EntityData;
						}
					}
					Debug.LogError("Fixing existing ID found in FreeIDs: " + iD + " for entity " + ((!(entityData2 != null)) ? "null" : entityData2.name));
					freeIDs.RemoveAt(num3);
				}
			}
			foreach (JsonObject item7 in jsonArray2)
			{
				EntityBase.Create(item7, this);
			}
			foreach (EntityBase entity in entities)
			{
				if (entity.JSONData != null)
				{
					entity.AfterDeserialize(entity.JSONData);
				}
			}
		}
		ForceUpdate();
	}

	public override void BeforeDeserialize()
	{
		EntityBase[] array = entities.ToArray();
		EntityBase[] array2 = array;
		foreach (EntityBase entityBase in array2)
		{
			entityBase.Destroy(true);
		}
		entities.Clear();
		removed.Clear();
		freeIDs.Clear();
		entitiesToStart.Clear();
		entitiesToShow.Clear();
		entitiesToShowLast.Clear();
		this.StopCoroutine(ref startRoutine);
		this.StopCoroutine(ref showRoutine);
	}

	private void OnDestroy()
	{
		BeforeDeserialize();
		onDestroyEvent.Execute();
		onDestroyEvent = null;
	}

	public override void OnDeactivated()
	{
		foreach (EntityBase entity in entities)
		{
			entity.ViewObjectDestroy();
		}
	}

	public override void OnActivated()
	{
	}

	private void OnDisable()
	{
		if (Application.isPlaying)
		{
			EntityBase.OnEntityDestroy -= UpdateHiddens;
		}
	}

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			EntityBase.OnEntityDestroy -= UpdateHiddens;
			EntityBase.OnEntityDestroy += UpdateHiddens;
		}
	}

	private void UpdateHiddens(EntityBase _entityBase, bool _isClearing)
	{
		if (!_isClearing)
		{
			EntityDefault def = GetDefaults(_entityBase.ID);
			UpdateHiddens(def);
		}
	}

	private void UpdateHiddens(EntityDefault _def)
	{
		if (_def == null || _def.Owns.CountSafe() == 0)
		{
			return;
		}
		ushort[] owns = _def.Owns;
		foreach (ushort num in owns)
		{
			if (!removed.Contains(num))
			{
				EntityDefault entityDefault = GetDefaults(num);
				EntityBase.Create(entityDefault.Entity, entityDefault.Position, num, this);
			}
		}
	}

	public void RecalculateMaxID()
	{
		maxId = 9;
		foreach (EntityBase entity in entities)
		{
			maxId = (ushort)Mathf.Max(maxId, entity.IDLocal);
		}
		maxId++;
	}

	public static Vector3? GetDefaultPosition(ushort _id)
	{
		EntityDefault entityDefault = GetDefaults(_id);
		return (entityDefault != null) ? new Vector3?(entityDefault.Position) : ((Vector3?)null);
	}

	public static Transform GetOriginalParent(ushort _id)
	{
		EntityDefault entityDefault = GetDefaults(_id);
		return (entityDefault != null) ? entityDefault.HierarchyParent : null;
	}

	public static bool GetOriginalFlipped(ushort _id)
	{
		EntityDefault entityDefault = GetDefaults(_id);
		return entityDefault != null && entityDefault.IsFlipped;
	}

	public static string GetSerializedJSON(ushort _id)
	{
		EntityDefault entityDefault = GetDefaults(_id);
		return (entityDefault != null) ? entityDefault.SerializedInfo : null;
	}

	private static EntityDefault GetDefaults(ushort _id)
	{
		if (defaultsSearch == null)
		{
			EntityDefault[] array = Defaults;
			defaultsSearch = new Dictionary<ushort, EntityDefault>(array.Length);
			for (int num = array.Length - 1; num >= 0; num--)
			{
				defaultsSearch.Add(array[num].ID, array[num]);
			}
		}
		EntityDefault value;
		if (defaultsSearch.TryGetValue(_id, out value))
		{
			return value;
		}
		return null;
	}

	public void ShowFoundations(EntityBase currentEntity = null)
	{
		foreach (EntityBase entity in GetEntities((EntityBase x) => x.EntityData.Category != EntityCategory.Farm))
		{
			if ((!(currentEntity != null) || !(entity == currentEntity)) && entity.ViewObject != null)
			{
				entity.ViewObject.ShowFoundation();
			}
		}
		FoundationsOn = true;
	}

	public void HideFoundations()
	{
		foreach (EntityBase entity in GetEntities())
		{
			if (entity.ViewObject != null)
			{
				entity.ViewObject.HideFoundation();
			}
		}
	}
}

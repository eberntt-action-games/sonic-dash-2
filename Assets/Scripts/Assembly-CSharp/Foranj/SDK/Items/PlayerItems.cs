using System;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using Foranj.SDK.IAP;
using Foranj.SDK.Plugins;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Serialization;

namespace Foranj.SDK.Items
{
	public class PlayerItems : PlayerStored
	{
		public interface IItemRequester
		{
			event Action OnUpdate;

			int GetItemRequested(int _itemId);
		}

		public class OnItemUpdateStack
		{
			public int ID;

			public int Count;

			public GameObject Object;

			public DisplayType Type;

			public bool IsFirstItem;

			public OnItemUpdateStack(int _id, int _count, GameObject _o, DisplayType _type, bool _isFirstItem)
			{
				ID = _id;
				Count = _count;
				Object = _o;
				Type = _type;
				IsFirstItem = _isFirstItem;
			}
		}

		public class EffectStack
		{
			public List<OnItemUpdateStack> Stack = new List<OnItemUpdateStack>();
		}

		[Serializable]
		public class Storage
		{
			[Serializable]
			public class UpgradeItemsLevel
			{
				public int Level;

				public bool Inherited = true;

				public List<Item> UpgradeItems = new List<Item>();
			}

			[NonSerialized]
			public PlayerItems Owner;

			public StringLocale StorageName = string.Empty;

			public Sprite StorageIcon;

			public int CategoryMask;

			[SerializeField]
			private List<Item> Items = new List<Item>();

			private int currentAmount;

			[Tooltip("Начальная вместимость склада")]
			[SerializeField]
			private int defaultSize = 60;

			[Tooltip("Дополнительное место при улучшении")]
			[SerializeField]
			private int bonusSize = 20;

			[Tooltip("Уровень склада")]
			public int StorageLevel;

			[Tooltip("Ресурсы необходимые для улучшения склада")]
			public List<UpgradeItemsLevel> StorageUpgradeItems = new List<UpgradeItemsLevel>();

			private JsonObject jsonData;

			public int CurrentAmount
			{
				get
				{
					return currentAmount;
				}
				private set
				{
					currentAmount = value;
				}
			}

			public int Size
			{
				get
				{
					return defaultSize + bonusSize * StorageLevel;
				}
			}

			public int MaxCapacity
			{
				get
				{
					return Size + 1;
				}
			}

			public int NextSize
			{
				get
				{
					return defaultSize + bonusSize * (StorageLevel + 1);
				}
			}

			public static event Action<Storage, GameObject> OnStorageUpdate;

			public List<Item> UpgradePrice()
			{
				List<Item> list = new List<Item>();
				if (StorageUpgradeItems.Count == 0)
				{
					return null;
				}
				int a = int.MaxValue;
				bool flag = true;
				for (int num = StorageUpgradeItems.Count - 1; num >= 0; num--)
				{
					UpgradeItemsLevel upgradeItemsLevel = StorageUpgradeItems[num];
					if (upgradeItemsLevel.Level <= StorageLevel && (upgradeItemsLevel.Inherited || flag))
					{
						int num2 = Mathf.Min(a, StorageLevel) - upgradeItemsLevel.Level + 1;
						if (num2 > 0)
						{
							foreach (Item upgradeItem in upgradeItemsLevel.UpgradeItems)
							{
								AddItemsToListWithoutDuplicates(new Item(upgradeItem.Data, (int)upgradeItem.Count * num2), list);
							}
							flag = false;
						}
					}
					a = upgradeItemsLevel.Level - 1;
				}
				return list;
			}

			public bool TryUpgrade(GameObject _mapObject = null)
			{
				if (Owner.RemoveItems(UpgradePrice(), null, StatisticTag.RECIPE))
				{
					StorageLevel++;
					if (_mapObject != null)
					{
						ClickerObjectBase.PlayPuff(_mapObject.transform.position);
					}
					Storage.OnStorageUpdate.Execute(this, _mapObject);
					return true;
				}
				return false;
			}

			[CanBeNull]
			public Item GetItem(string _name)
			{
				foreach (Item item in Items)
				{
					if (item.name == _name)
					{
						return item;
					}
				}
				return null;
			}

			[CanBeNull]
			public Item GetItem(int _id)
			{
				foreach (Item item in Items)
				{
					if (item.id == _id)
					{
						return item;
					}
				}
				return null;
			}

			[NotNull]
			public Item GetItemForced(int _id)
			{
				Item item = GetItem(_id);
				if (item == null)
				{
					item = new Item(_id, 0);
					Items.Add(item);
				}
				return item;
			}

			[NotNull]
			public List<Item> GetItems()
			{
				return Items;
			}

			[NotNull]
			public List<Item> GetItems(ItemCategory _category)
			{
				List<Item> list = new List<Item>(Items.Count / 2);
				foreach (Item item in Items)
				{
					if (item.Data.Category == _category)
					{
						list.Add(item);
					}
				}
				return list;
			}

			public bool CanAdd(int _id, int _count, ProcessMethod _method = ProcessMethod.Reject)
			{
				switch (_method)
				{
				case ProcessMethod.NoCheck:
					return true;
				case ProcessMethod.Truncate:
				{
					Item itemForced = GetItemForced(_id);
					if (itemForced.Data == null || itemForced.IsWeightless)
					{
						return true;
					}
					return MaxCapacity <= 0 || MaxCapacity - CurrentAmount > 0;
				}
				case ProcessMethod.Reject:
				{
					Item itemForced = GetItemForced(_id);
					if (itemForced.Data == null || itemForced.IsWeightless)
					{
						return true;
					}
					return MaxCapacity <= 0 || CurrentAmount + _count < MaxCapacity;
				}
				default:
					Debug.LogError("Unknown method: " + _method);
					return false;
				}
			}

			public bool CanRemove(int _id, int _count)
			{
				if (_count == 0)
				{
					return true;
				}
				Item item = GetItem(_id);
				return item != null && (int)item.Count >= _count;
			}

			public bool Add(int _id, int _count, ProcessMethod _method = ProcessMethod.Reject)
			{
				Item itemForced = GetItemForced(_id);
				if (_method != ProcessMethod.NoCheck && !itemForced.IsWeightless)
				{
					int num = CurrentAmount + _count;
					if (num > MaxCapacity)
					{
						if (_method != ProcessMethod.Truncate)
						{
							if (Player.Current.IsCurrent())
							{
								Player.Current.Items.ExtendStorage(this);
							}
							return false;
						}
						_count = MaxCapacity - CurrentAmount;
						if (_count <= 0)
						{
							if (Player.Current.IsCurrent())
							{
								Player.Current.Items.ExtendStorage(this);
							}
							return false;
						}
					}
					if (num > Size && Player.Current.IsCurrent())
					{
						Player.Current.Items.ExtendStorage(this);
					}
				}
				itemForced += _count;
				if (!itemForced.IsWeightless)
				{
					CurrentAmount += _count;
				}
				return true;
			}

			public bool Add(ItemData _item, int _count, ProcessMethod _method = ProcessMethod.Reject)
			{
				if (_item == null)
				{
					return false;
				}
				return Add(_item.id, _count, _method);
			}

			public bool Add(Item _item, ProcessMethod _method = ProcessMethod.Reject)
			{
				if (_item == null)
				{
					return true;
				}
				return Add(_item.id, _item.Count, _method);
			}

			public bool Remove(int _id, int _count)
			{
				Item item = GetItem(_id);
				if (item != null && (int)item.Count - _count >= 0)
				{
					item -= _count;
					if (!item.IsWeightless)
					{
						CurrentAmount -= _count;
					}
					return true;
				}
				return false;
			}

			public bool Remove(ItemData _item, int _count)
			{
				if (_item == null)
				{
					return true;
				}
				return Remove(_item.id, _count);
			}

			public bool Remove(Item _item)
			{
				if (_item == null)
				{
					return true;
				}
				return Remove(_item.id, _item.Count);
			}

			public void Clear()
			{
				Items.Clear();
				CurrentAmount = 0;
				jsonData = null;
			}

			public JsonObject Serialize()
			{
				JsonObject jsonObject = new JsonObject();
				JsonArray jsonArray = new JsonArray(Items.Count);
				foreach (Item item in Items)
				{
					if (item != null && (int)item.Count > 0)
					{
						jsonArray.Add(item.Serialize());
					}
				}
				jsonObject["i"] = jsonArray;
				jsonObject["lv"] = StorageLevel;
				jsonObject["n"] = StorageName.Tag;
				return jsonObject;
			}

			public void BeforeDeserialize(JsonObject _data)
			{
				jsonData = _data;
			}

			public void DeserializeStorage()
			{
				StorageLevel = jsonData.Get("lv", 0);
			}

			public void DeserializeItems()
			{
				JsonArray jsonArray = jsonData.Get<JsonArray>("i");
				if (jsonArray != null)
				{
					foreach (JsonObject item2 in jsonArray)
					{
						Item item = new Item(item2);
						if (item.Data != null)
						{
							Owner.GetStorage(item.id).Add(item, ProcessMethod.NoCheck);
						}
					}
				}
				jsonData = null;
			}
		}

		public new const string NameShort = "it";

		public new const string NameFull = "Items";

		[Tooltip("Список ресурсов")]
		[ContextMenuItem("Sort by Names", "SortByName")]
		[SerializeField]
		private List<Item> itemsDefault = new List<Item>();

		private bool[] shownItems;

		[FormerlySerializedAs("storages")]
		public Storage[] Storages = new Storage[1];

		private Storage[] storageBindings;

		private int[] requestCount;

		private IItemRequester[] requesters;

		private static Stack<EffectStack> tempStack = new Stack<EffectStack>();

		public static Action<VirtualGood> OnGlobalPurchased;

		public Item Coins
		{
			get
			{
				return GetItemForced(ItemDatabase.instance.basicCurrencyId);
			}
		}

		public Item Experience
		{
			get
			{
				return GetItemForced(ItemDatabase.instance.expId);
			}
		}

		public Item Gems
		{
			get
			{
				return GetItemForced(ItemDatabase.instance.bankCurrencyId);
			}
		}

		private static bool delayEffects
		{
			get
			{
				return tempStack.Count > 0;
			}
		}

		public static event Action<GameObject, int> OnGlobalStorageUp;

		public event PlayerItemsHandler ItemsUpdatedEvent;

		public event PlayerItemsHandlerVisual ItemUpdatedEventEnd;

		public static event Action<int, int, GameObject, StatisticTag> OnGlobalItemsUpdate;

		public static event Action<Player, int, int, StatisticTag> ItemsUpdatedEventGlobal;

		public static event PlayerItemsHandlerVisualGlobal ItemUpdatedEventEndGlobal;

		public override string GetNameShort()
		{
			return "it";
		}

		public override string GetNameFull()
		{
			return "Items";
		}

		public override bool CanSave()
		{
			return true;
		}

		private void Awake()
		{
			InitCache();
			ItemsUpdatedEvent += delegate(int _id, int _count, StatisticTag _tag)
			{
				if (PlayerItems.ItemsUpdatedEventGlobal != null)
				{
					PlayerItems.ItemsUpdatedEventGlobal(Player, _id, _count, _tag);
				}
			};
			ItemUpdatedEventEnd += delegate(int _id, int _count, GameObject _o, DisplayType _type, bool _time)
			{
				if (PlayerItems.ItemUpdatedEventEndGlobal != null)
				{
					PlayerItems.ItemUpdatedEventEndGlobal(Player, _id, _count, _o, _type, _time);
				}
			};
		}

		public void InitCache(bool _forced = false)
		{
			if (!_forced && shownItems != null && shownItems.Length > 0)
			{
				return;
			}
			shownItems = new bool[ItemDatabase.instance.maxID + 1];
			storageBindings = new Storage[shownItems.Length];
			Storage[] storages = Storages;
			foreach (Storage storage in storages)
			{
				storage.Owner = this;
			}
			foreach (ItemData entry in ItemDatabase.instance.entries)
			{
				int num = Storages.Length - 1;
				while (true)
				{
					if (num >= 0)
					{
						Storage storage2 = Storages[num];
						if ((storage2.CategoryMask & (1 << (int)entry.Category)) > 0)
						{
							storageBindings[entry.id] = storage2;
							break;
						}
						num--;
						continue;
					}
					storageBindings[entry.id] = Storages[0];
					break;
				}
			}
		}

		private void Start()
		{
			requesters = Player.GetComponents<IItemRequester>();
			IItemRequester[] array = requesters;
			foreach (IItemRequester itemRequester in array)
			{
				itemRequester.OnUpdate += RefreshRequestList;
			}
			requestCount = new int[ItemDatabase.instance.maxID + 1];
			Player.OnBeforeLoad += ResetRequesters;
		}

		private void OnDestroy()
		{
			Player.OnBeforeLoad -= ResetRequesters;
		}

		private void ResetRequesters(Player _player, bool _b)
		{
			for (int num = requestCount.Length - 1; num >= 0; num--)
			{
				requestCount[num] = 0;
			}
		}

		private void RefreshRequestList()
		{
			for (int num = requestCount.Length - 1; num >= 0; num--)
			{
				requestCount[num] = 0;
			}
			for (int num2 = requesters.Length - 1; num2 >= 0; num2--)
			{
				for (int num3 = requestCount.Length - 1; num3 >= 0; num3--)
				{
					requestCount[num3] += requesters[num2].GetItemRequested(num3);
				}
			}
		}

		public int GetItemRequested(int _itemId)
		{
			return (requestCount != null) ? requestCount.Get(_itemId, 0) : 0;
		}

		public int GetItemRequested(IItemRequester _requester, int _itemId)
		{
			return _requester.GetItemRequested(_itemId);
		}

		public static void MultResources(List<Item> _resources, float _multiplier)
		{
			Item.BoostItems(_resources, _multiplier, false);
		}

		[NotNull]
		public static List<Item> AddItemsToListWithoutDuplicates(IList<Item> addItems, List<Item> destinationList = null)
		{
			if (addItems == null || addItems.Count == 0)
			{
				return destinationList ?? new List<Item>();
			}
			if (destinationList == null)
			{
				destinationList = new List<Item>();
				destinationList.AddRange(addItems);
			}
			else
			{
				for (int i = 0; i < addItems.Count; i++)
				{
					bool flag = false;
					for (int j = 0; j < destinationList.Count; j++)
					{
						if (destinationList[j] == addItems[i])
						{
							destinationList[j] += addItems[i];
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						destinationList.Add(addItems[i].Clone());
					}
				}
			}
			return destinationList;
		}

		[NotNull]
		public static List<Item> AddItemsToListWithoutDuplicates(Item _item, [CanBeNull] List<Item> _destinationList = null)
		{
			if (_item == null)
			{
				return _destinationList ?? new List<Item>();
			}
			if (_destinationList == null)
			{
				List<Item> list = new List<Item>();
				list.Add(_item);
				_destinationList = list;
			}
			else
			{
				for (int i = 0; i < _destinationList.Count; i++)
				{
					if (_destinationList[i] == _item)
					{
						_destinationList[i] += _item;
						return _destinationList;
					}
				}
				_destinationList.Add(new Item(_item));
			}
			return _destinationList;
		}

		private void OnItemsUpdate(int pId, int pCount, GameObject pObject, StatisticTag pStatisticTag, DisplayType _type = DisplayType.Normal, bool _isFirstItem = false)
		{
			PlayerItems.OnGlobalItemsUpdate.Execute(pId, pCount, pObject, pStatisticTag);
			if (this.ItemsUpdatedEvent != null)
			{
				this.ItemsUpdatedEvent(pId, pCount, pStatisticTag);
			}
			if (!delayEffects)
			{
				if (this.ItemUpdatedEventEnd != null)
				{
					this.ItemUpdatedEventEnd(pId, pCount, pObject, _type, _isFirstItem);
				}
			}
			else
			{
				tempStack.Peek().Stack.Add(new OnItemUpdateStack(pId, pCount, pObject, _type, _isFirstItem));
			}
		}

		public void EffectDelayBegin()
		{
			tempStack.Push(new EffectStack());
		}

		public EffectStack EffectDelayEnd()
		{
			return tempStack.Pop();
		}

		public void EffectDelayExecute(EffectStack _stack)
		{
			if (this.ItemUpdatedEventEnd == null)
			{
				return;
			}
			foreach (OnItemUpdateStack item in _stack.Stack)
			{
				this.ItemUpdatedEventEnd(item.ID, item.Count, item.Object, item.Type, item.IsFirstItem);
			}
		}

		[Obsolete("Use Purchase instead")]
		public static void purchase(string _sku)
		{
			Purchase(_sku);
		}

		public static void Purchase(string _sku)
		{
			VirtualGood bySKU = BankBundles.getBySKU(_sku);
			if (bySKU == null)
			{
				Debug.LogError("Not found good for " + _sku);
				return;
			}
			Player.Current.Items.AddItem(bySKU.id, bySKU.amount, null, StatisticTag.PURCHASE, ProcessMethod.NoCheck);
			GUIManager.Instance.CloseAllWindows();
			BankBundles.AddBuy(_sku);
			Player.Current.Save();
			OnGlobalPurchased.Execute(bySKU);
		}

		public Item GetItem(string _name)
		{
			ItemData itemData = ItemDatabase.instance[_name];
			return (!(itemData == null)) ? GetItem(itemData.id) : null;
		}

		public Item GetItem(int _id)
		{
			return GetStorage(_id).GetItem(_id);
		}

		[NotNull]
		protected Item GetItemForced(int _id)
		{
			return GetStorage(_id).GetItemForced(_id);
		}

		[Obsolete("Use GetItems() instead")]
		public List<Item> GetItemTypesByCategory(ItemCategory _category)
		{
			return GetItems(_category);
		}

		[NotNull]
		public List<Item> GetItems(ItemCategory _category)
		{
			List<Item> list = new List<Item>();
			Storage[] storages = Storages;
			foreach (Storage storage in storages)
			{
				if ((storage.CategoryMask & (1 << (int)_category)) > 0)
				{
					list.AddRange(storage.GetItems(_category));
				}
			}
			return list;
		}

		public bool AddItem(int _id, int _count, GameObject _object, StatisticTag _statisticTag, ProcessMethod _method = ProcessMethod.Reject, DisplayType _display = DisplayType.Normal)
		{
			if (!shownItems.IsInRange(_id))
			{
				Debug.LogError("Item with ID " + _id + " is out of bounds");
				return true;
			}
			if (!GetStorage(_id).Add(_id, _count, _method))
			{
				return false;
			}
			bool isFirstItem = !shownItems[_id];
			shownItems[_id] = true;
			OnItemsUpdate(_id, _count, _object, _statisticTag, _display, isFirstItem);
			if (_id == ItemDatabase.instance.expId)
			{
				PlayerExperience.check();
			}
			return true;
		}

		public bool AddItem(Item _item, GameObject _object, StatisticTag _statisticTag, ProcessMethod _method = ProcessMethod.Reject, DisplayType _display = DisplayType.Normal)
		{
			if (_item == null)
			{
				return false;
			}
			return AddItem(_item.id, _item.Count, _object, _statisticTag, _method, _display);
		}

		public bool AddItems(IList<Item> _itemList, GameObject _object, StatisticTag _statisticTag, ProcessMethod _method = ProcessMethod.Reject, DisplayType _display = DisplayType.Normal)
		{
			if (_itemList == null || _itemList.Count == 0)
			{
				return true;
			}
			if (!CanAddItems(_itemList, _method, true))
			{
				return false;
			}
			foreach (Item _item in _itemList)
			{
				if (!(_item == null) && (int)_item.Count > 0)
				{
					AddItem(_item.id, _item.Count, _object, _statisticTag, _method, _display);
				}
			}
			return true;
		}

		public bool RemoveItem(int _id, int _count, GameObject _object, StatisticTag _statisticTag)
		{
			if (!GetStorage(_id).Remove(_id, _count))
			{
				return false;
			}
			OnItemsUpdate(_id, -_count, _object, _statisticTag);
			return true;
		}

		public bool RemoveItem(ItemData _item, int _count, GameObject _object, StatisticTag _statisticTag)
		{
			if (_item == null)
			{
				return false;
			}
			return RemoveItem(_item.id, _count, _object, _statisticTag);
		}

		public bool RemoveItem(Item _item, GameObject _object, StatisticTag _statisticTag)
		{
			if (_item == null)
			{
				return false;
			}
			return RemoveItem(_item.id, _item.Count, _object, _statisticTag);
		}

		public bool RemoveItems(IList<Item> _itemList, GameObject _object, StatisticTag _statisticTag)
		{
			if (!CanRemoveItems(_itemList))
			{
				return false;
			}
			foreach (Item _item in _itemList)
			{
				RemoveItem(_item.id, _item.Count, _object, _statisticTag);
			}
			return true;
		}

		public int ItemCount(int _id)
		{
			Item item = GetItem(_id);
			return (item != null) ? ((int)item.Count) : 0;
		}

		public int ItemCount(string _name)
		{
			Item item = GetItem(_name);
			return (item != null) ? ((int)item.Count) : 0;
		}

		public bool CanAddItem(int _id, int _count, ProcessMethod _method = ProcessMethod.Reject)
		{
			return GetStorageTight(_id, _count, _method) == null;
		}

		public bool CanAddItems(IList<Item> _itemList, ProcessMethod _method = ProcessMethod.Reject, bool _showExtentMessage = false)
		{
			Storage storageTight = GetStorageTight(_itemList, _method);
			if (storageTight == null)
			{
				return true;
			}
			if (_showExtentMessage)
			{
				Player.Current.Items.ExtendStorage(storageTight);
			}
			return false;
		}

		public bool CanRemoveItem(int _id, int _count)
		{
			return ItemCount(_id) >= _count;
		}

		public bool CanRemoveItem(Item _item)
		{
			return _item != null && CanRemoveItem(_item.id, _item.Count);
		}

		public bool CanRemoveItems(IList<Item> _itemList)
		{
			if (_itemList == null)
			{
				return true;
			}
			foreach (Item _item in _itemList)
			{
				if (!CanRemoveItem(_item))
				{
					return false;
				}
			}
			return true;
		}

		public int NotEnought(int _id, int _count)
		{
			int num = _count - ItemCount(_id);
			return (num > 0) ? num : 0;
		}

		public int NotEnought(Item _item)
		{
			return (!(_item == null)) ? NotEnought(_item.id, _item.Count) : 0;
		}

		[CanBeNull]
		public List<Item> NotEnought(IList<Item> _itemList)
		{
			List<Item> list = null;
			for (int num = _itemList.Count - 1; num >= 0; num--)
			{
				Item item = _itemList[num];
				int num2 = (int)item.Count - ItemCount(item.id);
				if (num2 > 0)
				{
					if (list == null)
					{
						list = new List<Item>(num + 1);
					}
					list.Add(new Item(item.id, num2));
				}
			}
			return list;
		}

		public override void BeforeDeserialize()
		{
			Storage[] storages = Storages;
			foreach (Storage storage in storages)
			{
				storage.Clear();
			}
			if (shownItems != null)
			{
				for (int num = shownItems.Length - 1; num >= 0; num--)
				{
					shownItems[num] = false;
				}
			}
		}

		public override void Deserialize(JsonObject _data)
		{
			Storage[] storages = Storages;
			foreach (Storage storage in storages)
			{
				storage.Clear();
			}
			JsonArray jsonArray = _data.Get<JsonArray>("st");
			if (jsonArray != null)
			{
				for (int num = jsonArray.Count - 1; num >= 0; num--)
				{
					JsonObject jsonObject = (JsonObject)jsonArray[num];
					string storageTag = jsonObject.Get<string>("n");
					Storage storage2 = Array.Find(Storages, (Storage _storage) => _storage.StorageName.Tag == storageTag);
					if (storage2 != null)
					{
						storage2.BeforeDeserialize(jsonObject);
					}
					else
					{
						Debug.LogError("Storage with tag " + storageTag + " not found");
					}
				}
			}
			Storage[] storages2 = Storages;
			foreach (Storage storage3 in storages2)
			{
				storage3.DeserializeStorage();
			}
			int num3 = _data.Get("lv", -1);
			if (num3 >= 0)
			{
				Storages[0].StorageLevel = num3;
			}
			JsonArray jsonArray2 = _data.Get<JsonArray>("i");
			if (jsonArray2 != null)
			{
				Storage[] storages3 = Storages;
				foreach (Storage storage4 in storages3)
				{
					storage4.Clear();
				}
				foreach (JsonObject item2 in jsonArray2)
				{
					Item item = new Item(item2);
					if (item.Data != null)
					{
						GetStorage(item.id).Add(item.id, item.Count, ProcessMethod.NoCheck);
					}
				}
			}
			if (jsonArray != null)
			{
				Storage[] storages4 = Storages;
				foreach (Storage storage5 in storages4)
				{
					storage5.DeserializeItems();
				}
			}
			else
			{
				foreach (Item item3 in itemsDefault)
				{
					GetStorage(item3.id).Add(item3, ProcessMethod.NoCheck);
				}
			}
			JsonArray jsonArray3 = _data.Get<JsonArray>("s");
			if (jsonArray3 == null || jsonArray3.Count == 0)
			{
				shownItems[ItemDatabase.instance.expId] = true;
				shownItems[ItemDatabase.instance.bankCurrencyId] = true;
				shownItems[ItemDatabase.instance.basicCurrencyId] = true;
				Storage[] storages5 = Storages;
				foreach (Storage storage6 in storages5)
				{
					foreach (Item item4 in storage6.GetItems())
					{
						shownItems[item4.id] = true;
					}
				}
				return;
			}
			foreach (object item5 in jsonArray3)
			{
				int num7 = item5.Cast(0);
				if (shownItems.IsInRange(num7))
				{
					shownItems[num7] = true;
				}
			}
		}

		public override JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			JsonArray jsonArray = new JsonArray();
			Storage[] storages = Storages;
			foreach (Storage storage in storages)
			{
				jsonArray.Add(storage.Serialize());
			}
			jsonObject["st"] = jsonArray;
			jsonArray = new JsonArray(shownItems.Length);
			for (int num = shownItems.Length - 1; num >= 0; num--)
			{
				if (shownItems[num])
				{
					jsonArray.Add(num);
				}
			}
			jsonObject["s"] = jsonArray;
			return jsonObject;
		}

		[NotNull]
		public Storage GetStorage(int _itemId)
		{
			if (storageBindings.IsInRange(_itemId))
			{
				return storageBindings[_itemId];
			}
			return Storages[0];
		}

		public Storage GetStorage(string _tag = null)
		{
			if (string.IsNullOrEmpty(_tag))
			{
				return Storages[0];
			}
			return Array.Find(Storages, (Storage _storage) => _storage.StorageName.Tag == _tag) ?? Storages[0];
		}

		[CanBeNull]
		public Storage GetStorageTight(int _id, int _count, ProcessMethod _method = ProcessMethod.Reject)
		{
			Storage storage = GetStorage(_id);
			return (!storage.CanAdd(_id, _count, _method)) ? storage : null;
		}

		[CanBeNull]
		public Storage GetStorageTight(IList<Item> _itemsAdding, ProcessMethod _method = ProcessMethod.Reject)
		{
			if (_itemsAdding == null || _method == ProcessMethod.NoCheck)
			{
				return null;
			}
			int[] array = new int[Storages.Length];
			foreach (Item item in _itemsAdding)
			{
				if (!(item == null) && !item.IsWeightless)
				{
					int num = Storages.IndexOf(GetStorage(item.id));
					array[num] += ((_method != ProcessMethod.Reject) ? 1 : ((int)item.Count));
				}
			}
			for (int i = 0; i < array.Length; i++)
			{
				Storage storage = Storages[i];
				int num2 = array[i];
				if (num2 > 0 && storage.CurrentAmount + num2 > storage.Size)
				{
					return storage;
				}
			}
			return null;
		}

		public void RecalcStorage(int _capacity)
		{
			_capacity = Mathf.CeilToInt((float)_capacity * 0.7f);
			Storage[] storages = Storages;
			foreach (Storage storage in storages)
			{
				int num = Mathf.Max(storage.CurrentAmount, _capacity);
				while (storage.Size < num)
				{
					storage.StorageLevel++;
				}
			}
		}

		public void ExtendStorage(Item _itemAdding)
		{
			ExtendStorage(Player.Current.Items.GetStorageTight(_itemAdding.id, _itemAdding.Count));
		}

		public void ExtendStorage(IList<Item> _itemsAdding)
		{
			ExtendStorage(Player.Current.Items.GetStorageTight(_itemsAdding));
		}

		public void ExtendStorage(Storage _storage)
		{
			List<Item> list = _storage.UpgradePrice();
			Item item = list.Find((Item it) => it.Category != ItemCategory.Currency && (int)it.Count > ItemCount(it.id));
			if (item != null)
			{
				UIDialog.Show("storage".Localize(), new UIDialog.StorageProgressbar(_storage.CurrentAmount, _storage.Size, _storage.NextSize - _storage.Size), new UIDialog.ItemListBuy(list, Language.Get("storage_upgrade", _storage.NextSize.ToString())), new UIDialog.VideoButton(new Item(item.id, 1)), new UIDialog.ButtonConfirm(delegate
				{
					if (!_storage.TryUpgrade())
					{
						Payment.PurchaseShortage(_storage.UpgradePrice(), StatisticTag.SLOTBUY, delegate
						{
							ExtendStorage(_storage);
						}, null, base.gameObject);
					}
				}));
				return;
			}
			UIDialog.Show("storage".Localize(), new UIDialog.StorageProgressbar(_storage.CurrentAmount, _storage.Size, _storage.NextSize - _storage.Size), new UIDialog.ItemListBuy(list, Language.Get("storage_upgrade", _storage.NextSize.ToString())), new UIDialog.ButtonConfirm(delegate
			{
				if (!_storage.TryUpgrade())
				{
					Payment.PurchaseShortage(_storage.UpgradePrice(), StatisticTag.SLOTBUY, delegate
					{
						ExtendStorage(_storage);
					}, null, base.gameObject);
				}
			}));
		}
	}
}

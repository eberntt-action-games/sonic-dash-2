using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using Foranj.SDK.SocialPlatforms;
using Foranj.SDK.Tools;
using JetBrains.Annotations;
using UnityEngine;

public class EntityTrader : EntityRepairable
{
	[Serializable]
	public class HirePrice
	{
		public int Hours = 24;

		public ItemLight Price;
	}

	public class ItemFlagged : Item
	{
		public bool IsBought;

		public float PriceKoef = 1f;

		public ItemFlagged(int id, int pCount)
			: base(id, pCount)
		{
		}

		public ItemFlagged(Item _item)
			: base(_item)
		{
		}

		public ItemFlagged(ItemData _data, int _count)
			: base(_data, _count)
		{
		}

		public ItemFlagged(JsonObject jData)
			: base(jData)
		{
			IsBought = jData.Get("b", false);
			PriceKoef = jData.Get("k", 1f);
		}

		public void Init(EntityTrader _owner)
		{
			PriceKoef = Mathf.Lerp(_owner.buyKoef.Left, _owner.buyKoef.Right, UnityEngine.Random.value);
		}

		public override JsonObject Serialize()
		{
			JsonObject jsonObject = base.Serialize();
			jsonObject["b"] = IsBought;
			jsonObject["k"] = PriceKoef;
			return jsonObject;
		}
	}

	public class ItemPriced : ISerializable<JsonObject>
	{
		public Item Item;

		public Item Price;

		public ItemPriced()
		{
		}

		public ItemPriced(Item _item, Item _price)
		{
			Item = _item;
			Price = _price;
		}

		public JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject["f"] = Item.Serialize();
			jsonObject["p"] = Price.Serialize();
			return jsonObject;
		}

		public void Deserialize(JsonObject _data)
		{
			Item = new Item(_data.Get<JsonObject>("f"));
			Price = new Item(_data.Get<JsonObject>("p"));
		}
	}

	public enum Result
	{
		Success = 0,
		NotInTheList = 1,
		NotEnoughSpace = 2,
		NotEnoughMoney = 3
	}

	[Tooltip("Транспортная логика торговца")]
	private Vehicle _targetObject;

	[Header("Player Buying")]
	[Tooltip("Генератор товаров у торговца")]
	[Id(typeof(TaskDatabase))]
	public int StockGenerator;

	[Tooltip("Время обновления товаров у торговца")]
	public int[] RestockHours;

	[SerializeField]
	[Tooltip("Количество предметов, которые продает торговец.")]
	[ExpressionArgument("L", 1.0, "Уровень игрока")]
	[ExpressionArgument("F", 0.0, "Количество друзей у игрока")]
	private Expression buyItems = new Expression("2 + L * 0.25");

	[SerializeField]
	[Tooltip("Пределы, в которых варьируется нацена торговца на продаваемые им товары")]
	private FloatPair buyKoef = new FloatPair(1f, 1.2f);

	[SerializeField]
	[Tooltip("Стоимость обновления списка товаров")]
	private int RestockPrice = 5;

	[SerializeField]
	[Tooltip("Цена покупки слота для покупки товаров")]
	[ExpressionArgument("C", 0.0, "Количество уже купленных слотов")]
	private Expression buyPaidSlotPrice = new Expression("C * 2 + 1");

	[NonSerialized]
	public int BuyPaidSlotCount;

	[Header("Searcher")]
	public HirePrice[] HirePrices = new HirePrice[0];

	[NonSerialized]
	public long ContractEndTime;

	[NonSerialized]
	public ItemPriced[] FoundItems;

	[Tooltip("Таймаут до следующего поиска в секундах")]
	public int SearchTimeout = 3600;

	[NonSerialized]
	public long NextSearchTime;

	[SerializeField]
	[Tooltip("Количество предметов, которые находит торговец. От скольки и до скольки. Количество элементов в массиве - количество найденных предметов.")]
	private IntPair[] searchItemCount = new IntPair[0];

	[SerializeField]
	[Tooltip("Формула коэффициента, изменяющего количество предметов в слоте в зависимости от товара")]
	[ExpressionArgument("P", 15.0, "Цена одного предмета")]
	private Expression searchItemCountKoef = new Expression("clamp(5-(P-11)*0.1,1,5)");

	[SerializeField]
	private FloatPair foundItemPrices = new FloatPair(2f, 2.5f);

	[Header("Player Selling")]
	[SerializeField]
	[Tooltip("Максимальное количество предметов, которые можно продать торговцу.")]
	[ExpressionArgument("L", 1.0, "Уровень игрока")]
	private Expression maxSellItems = new Expression("4");

	[HideInInspector]
	public int[] MaxCountByCategory;

	[SerializeField]
	private float sellKoef = 0.9f;

	[SerializeField]
	[Tooltip("Цена покупки слота для продажи товаров")]
	[ExpressionArgument("C", 0.0, "Количество уже купленных слотов")]
	private Expression sellPaidSlotPrice = new Expression("C * 2 + 1");

	[NonSerialized]
	public int SellPaidSlotCount;

	[Tooltip("Формула для нахождения времени прибытия торговца после продажи.")]
	[ExpressionArgument("p", 100.0, "Общая выручка с товаров")]
	[ExpressionArgument("l", 1.0, "Уровень игрока")]
	public Expression WaitTime = new Expression("round(p / (1 + 0.1 * l)) * 30");

	protected List<ItemFlagged> items;

	public readonly List<Item> Reward = new List<Item>();

	public DateTime NextAvailable = DateTime.Now;

	[NonSerialized]
	public int NextAvailableDuration;

	private Coroutine routine;

	public static readonly List<EntityTrader> Traders = new List<EntityTrader>();

	public Action OnHired;

	public int BuyItems
	{
		get
		{
			return Mathf.RoundToInt((float)buyItems.Evaluate(new Expression.Arg("L", base.Player.level), new Expression.Arg("F", SocialManager.friends.Count))) + BuyPaidSlotCount;
		}
	}

	public bool IsHired
	{
		get
		{
			return ContractEndTime > Clocks.time;
		}
	}

	public bool IsSearchAvailable
	{
		get
		{
			return NextSearchTime <= 0 || Clocks.time > NextSearchTime;
		}
	}

	public int MaxSellItems
	{
		get
		{
			return Mathf.RoundToInt((float)maxSellItems.Evaluate(new Expression.Arg("L", base.Player.level))) + SellPaidSlotCount;
		}
	}

	public List<ItemFlagged> Items
	{
		get
		{
			return items ?? (items = new List<ItemFlagged>());
		}
	}

	public bool IsAvailable
	{
		get
		{
			return NextAvailable <= DateTime.Now && (_targetObject == null || _targetObject.available);
		}
	}

	public bool IsPendingReward
	{
		get
		{
			return Reward.Count > 0;
		}
	}

	public event Action OnSend;

	public event Action OnAvailable;

	public event Action<Item> OnGotReward;

	public bool CanDepart(IList<Item> _items)
	{
		foreach (Item _item in _items)
		{
			if (_item.Category != ItemCategory.Currency)
			{
				return true;
			}
		}
		return false;
	}

	protected override void Init()
	{
		base.Init();
		Traders.Add(this);
		if (_targetObject != null)
		{
			_targetObject.onReturn += OnReturn;
		}
		Player.OnLevelUp += Refresh;
		base.OnRepaired += delegate
		{
			GenerateItems();
			TryCall();
		};
		if (base.IsRepaired && Items.Count == 0)
		{
			GenerateItems();
		}
	}

	private void Refresh(Player _player)
	{
		if (_player == base.Player && base.IsRepaired)
		{
			GenerateItems(false);
		}
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		Player.OnLevelUp -= Refresh;
		Traders.Remove(this);
		if (_targetObject != null)
		{
			_targetObject.onReturn -= OnReturn;
		}
		base.Destroy(_isClearing, _removeViewObject);
	}

	private void SendVehicle()
	{
		if (IsAvailable)
		{
			NextAvailableDuration = GetWaitTimeForReward();
			NextAvailable = DateTime.Now.AddSeconds(NextAvailableDuration);
			if (_targetObject != null)
			{
				_targetObject.Send();
			}
			this.OnSend.Execute();
			StartTimer();
		}
	}

	public int GetWaitTime(IList<Item> _items)
	{
		Item[] array = new Item[_items.Count];
		for (int num = _items.Count - 1; num >= 0; num--)
		{
			array[num] = GetSellPrice(_items[num]);
		}
		return GetWaitTimeForReward(array);
	}

	private int GetWaitTimeForReward()
	{
		return GetWaitTimeForReward(Reward);
	}

	private int GetWaitTimeForReward(IList<Item> _rewards)
	{
		int num = 0;
		foreach (Item _reward in _rewards)
		{
			num += _reward.Data.BasicPrice * (int)_reward.Count;
		}
		int b = (int)WaitTime.Evaluate(new Expression.Arg("p", num), new Expression.Arg("l", Player.Current.level));
		return Mathf.Max(1, b);
	}

	private void StartTimer()
	{
		if (NextAvailable > DateTime.Now && routine == null)
		{
			routine = base.Player.StartCoroutine(Timer());
		}
	}

	private IEnumerator Timer()
	{
		WaitForSeconds waiter = new WaitForSeconds(1f);
		while (NextAvailable > DateTime.Now)
		{
			yield return waiter;
		}
		routine = null;
		if (_targetObject != null)
		{
			_targetObject.Summon();
		}
		else
		{
			this.OnAvailable.Execute();
		}
	}

	public int GetMaxBuyCount(ItemData _item)
	{
		if (_item == null)
		{
			return 0;
		}
		return MaxCountByCategory[(uint)_item.Category];
	}

	public Item GetBuyPrice(ItemFlagged _item)
	{
		return new Item(ItemDatabase.instance.basicCurrencyId, Mathf.Max(1, Mathf.RoundToInt((float)_item.Data.BasicPrice * _item.PriceKoef * (float)(int)_item.Count), _item.Count));
	}

	public Item GetSellPrice(Item _item)
	{
		return new Item(ItemDatabase.instance.basicCurrencyId, Mathf.Max(1, Mathf.RoundToInt((float)_item.Data.BasicPrice * sellKoef * (float)(int)_item.Count), _item.Count));
	}

	public Result CanBuy(ItemFlagged _item)
	{
		if (!Items.Contains(_item))
		{
			return Result.NotInTheList;
		}
		Item buyPrice = GetBuyPrice(_item);
		if (!Player.Current.Items.CanAddItem(_item.id, _item.Count))
		{
			return Result.NotEnoughSpace;
		}
		if (!Player.Current.Items.CanRemoveItem(buyPrice))
		{
			return Result.NotEnoughMoney;
		}
		return Result.Success;
	}

	public bool Buy(ItemFlagged _item, bool _forced = false, GameObject _object = null)
	{
		Item buyPrice = GetBuyPrice(_item);
		if (!_forced)
		{
			switch (CanBuy(_item))
			{
			case Result.NotEnoughMoney:
				Payment.Pay(buyPrice, StatisticTag.RECIPE, delegate
				{
					Buy(_item, true, _object);
				}, null, base.ViewGameObject);
				return false;
			case Result.NotEnoughSpace:
				Player.Current.Items.ExtendStorage(_item);
				return false;
			case Result.NotInTheList:
				return false;
			}
		}
		if (_object == null)
		{
			_object = base.ViewGameObject;
		}
		Player.Current.Items.AddItem(_item, _object, StatisticTag.BUY, ProcessMethod.NoCheck);
		if (!_forced)
		{
			Player.Current.Items.RemoveItem(buyPrice, _object, StatisticTag.BUY);
		}
		_item.IsBought = true;
		return true;
	}

	public Item GetBuySlotPrice()
	{
		float f = (float)buyPaidSlotPrice.Evaluate(new Expression.Arg("C", BuyPaidSlotCount));
		return new Item(ItemDatabase.instance.bankCurrency, Mathf.RoundToInt(f));
	}

	public void BuyStockSlot()
	{
		Payment.Pay(GetBuySlotPrice(), StatisticTag.SLOTBUY, delegate
		{
			BuyPaidSlotCount++;
			GenerateItems(false);
		}, null, base.ViewGameObject);
	}

	public bool CanSell(Item _item)
	{
		return Player.Current.Items.CanRemoveItem(_item);
	}

	public bool CanSell(IList<Item> _item)
	{
		if (_item.Count == 0)
		{
			return false;
		}
		List<Item> list = PlayerItems.AddItemsToListWithoutDuplicates(_item);
		foreach (Item item in list)
		{
			if (!CanSell(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool Sell(IList<Item> _items, bool _forced = false)
	{
		if (!_forced && !CanSell(_items))
		{
			return false;
		}
		foreach (Item _item in _items)
		{
			Item sellPrice = GetSellPrice(_item);
			Player.Current.Items.RemoveItem(_item, base.ViewGameObject, StatisticTag.RECIPE);
			Reward.Add(sellPrice);
		}
		SendVehicle();
		return true;
	}

	public void SellSpeedup()
	{
		Payment.Pay(new Item(ItemDatabase.instance.bankCurrency, SellSpeedupPrice()), StatisticTag.RECIPE_SPEEDUP, SpeedUp, null, base.ViewGameObject);
	}

	public int SellSpeedupPrice()
	{
		return GamePricing.SpeedUpPrice(Clocks.ToTime(NextAvailable));
	}

	public Item GetSellSlotPrice()
	{
		float f = (float)sellPaidSlotPrice.Evaluate(new Expression.Arg("C", SellPaidSlotCount));
		return new Item(ItemDatabase.instance.bankCurrency, Mathf.RoundToInt(f));
	}

	public void BuySellSlot()
	{
		Payment.Pay(GetSellSlotPrice(), StatisticTag.SLOTBUY, delegate
		{
			SellPaidSlotCount++;
		}, null, base.ViewGameObject);
	}

	public bool GetReward(Item _item)
	{
		if (!Player.Current.Items.AddItem(_item, base.ViewGameObject, StatisticTag.RECIPE))
		{
			return false;
		}
		Reward.Remove(_item);
		this.OnGotReward.Execute(_item);
		return true;
	}

	public void SpeedUp()
	{
		if (NextAvailable < DateTime.Now)
		{
			return;
		}
		NextAvailable = DateTime.Now;
		if (routine != null)
		{
			base.Player.StopCoroutine(routine);
			routine = null;
			if (_targetObject != null)
			{
				_targetObject.Summon();
			}
			else
			{
				this.OnAvailable.Execute();
			}
		}
	}

	public void GenerateItems(bool _clearExisting = true)
	{
		if (_clearExisting)
		{
			Items.Clear();
		}
		int num = BuyItems;
		while (Items.Count < num)
		{
			QuestInfo questInfo = Player.Current.Tasks.AddQuest(TaskDatabase.instance[StockGenerator]);
			Player.Current.Tasks.QuestComplete(questInfo);
			foreach (QuestTask task in questInfo.tasks)
			{
				ItemFlagged itemFlagged = new ItemFlagged(task.itemID, task.itemCount);
				itemFlagged.Init(this);
				Items.Add(itemFlagged);
				if (Items.Count >= num)
				{
					return;
				}
			}
		}
	}

	public void Hire(HirePrice _contract)
	{
		Payment.Pay(_contract.Price, StatisticTag.HIRE, delegate
		{
			if (!IsHired)
			{
				ContractEndTime = Clocks.time;
			}
			ContractEndTime += _contract.Hours * 3600;
			OnHired.Execute();
		}, null, base.ViewGameObject);
	}

	[CanBeNull]
	public ItemPriced[] Search(ItemData _item)
	{
		if (!IsHired || !IsSearchAvailable)
		{
			return null;
		}
		FoundItems = new ItemPriced[searchItemCount.Length];
		for (int num = FoundItems.Length - 1; num >= 0; num--)
		{
			int num2 = UnityEngine.Random.Range(searchItemCount[num].Left, searchItemCount[num].Right + 1);
			num2 = Mathf.RoundToInt((float)num2 * (float)searchItemCountKoef.Evaluate(new Expression.Arg("P", _item.BasicPrice)));
			ItemPriced itemPriced = new ItemPriced(new Item(_item, num2), new Item(ItemDatabase.instance.basicCurrency, Mathf.RoundToInt((float)(_item.BasicPrice * num2) * UnityEngine.Random.Range(foundItemPrices.Left, foundItemPrices.Right))));
			FoundItems[num] = itemPriced;
		}
		NextSearchTime = Clocks.time + SearchTimeout;
		return FoundItems;
	}

	public void Buy(ItemPriced _item)
	{
		if (!base.Player.Items.CanAddItem(_item.Item.id, _item.Item.Count))
		{
			Player.Current.Items.ExtendStorage(_item.Item);
			return;
		}
		Payment.Pay(_item.Price, StatisticTag.RECIPE, delegate
		{
			base.Player.Items.AddItem(_item.Item, base.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.NoCheck);
			FoundItems = null;
		}, null, base.ViewGameObject);
	}

	public void BuySpeedup()
	{
		Payment.Pay(new Item(ItemDatabase.instance.bankCurrency, BuySpeedupPrice()), StatisticTag.REFRESH, delegate
		{
			GenerateItems();
		}, null, base.ViewGameObject);
	}

	public int BuySpeedupPrice()
	{
		return RestockPrice;
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		if (!base.IsRepaired)
		{
			return jsonObject;
		}
		if (jsonObject == null)
		{
			jsonObject = new JsonObject();
		}
		if (NextAvailable > DateTime.Now)
		{
			jsonObject["t"] = NextAvailable.ToBinary();
			jsonObject["tl"] = NextAvailableDuration;
		}
		int[] restockHours = RestockHours;
		foreach (int hour in restockHours)
		{
			if (base.Player.IsTimeReachedNow(hour))
			{
				GenerateItems();
				break;
			}
		}
		if (items.CountSafe() > 0)
		{
			jsonObject["g"] = items.Serialize();
		}
		if (Reward.Count > 0)
		{
			jsonObject["rw"] = Reward.Serialize();
		}
		if (BuyPaidSlotCount > 0)
		{
			jsonObject["p"] = BuyPaidSlotCount;
		}
		if (SellPaidSlotCount > 0)
		{
			jsonObject["sp"] = SellPaidSlotCount;
		}
		if (IsHired)
		{
			jsonObject["c"] = ContractEndTime;
		}
		if (NextSearchTime > 0 && Clocks.time < NextSearchTime)
		{
			jsonObject["s"] = NextSearchTime;
		}
		if (FoundItems.CountSafe() > 0)
		{
			jsonObject["f"] = FoundItems.Serialize();
		}
		return jsonObject;
	}

	public override void Deserialize(JsonObject _jsonObject)
	{
		base.Deserialize(_jsonObject);
		if (routine != null)
		{
			base.Player.StopCoroutine(routine);
			routine = null;
		}
		NextAvailable = ((_jsonObject == null || !_jsonObject.ContainsKey("t")) ? DateTime.Now : DateTime.FromBinary(_jsonObject.Get("t", 0L)));
		NextAvailableDuration = _jsonObject.Get("tl", 0);
		if (!base.IsRepaired && _jsonObject != null && _jsonObject.ContainsKey("g"))
		{
			base.IsRepaired = true;
			_jsonObject["rw"] = _jsonObject["r"];
			base.Player.Items.AddItem(new Item(ItemDatabase.instance.bankCurrency, 10), null, StatisticTag.REPAIR, ProcessMethod.NoCheck, DisplayType.Popup);
		}
		if (!base.IsRepaired)
		{
			return;
		}
		bool flag = false;
		int[] restockHours = RestockHours;
		foreach (int hour in restockHours)
		{
			if (base.Player.IsTimeReachedOffline(hour))
			{
				flag = true;
				break;
			}
		}
		BuyPaidSlotCount = _jsonObject.Get("p", 0);
		SellPaidSlotCount = _jsonObject.Get("sp", 0);
		JsonArray jsonArray;
		if (!flag && _jsonObject != null && _jsonObject.ContainsKey("g"))
		{
			Items.Clear();
			jsonArray = _jsonObject.Get<JsonArray>("g");
			if (jsonArray != null)
			{
				foreach (JsonObject item in jsonArray)
				{
					Items.Add(new ItemFlagged(item));
				}
			}
		}
		else
		{
			GenerateItems();
		}
		Reward.Clear();
		jsonArray = _jsonObject.Get<JsonArray>("rw");
		if (jsonArray != null)
		{
			foreach (JsonObject item2 in jsonArray)
			{
				Reward.Add(new Item(item2));
			}
		}
		ContractEndTime = _jsonObject.Get("c", 0L);
		NextSearchTime = _jsonObject.Get("s", 0L);
		JsonArray jsonArray2 = _jsonObject.Get<JsonArray>("f");
		FoundItems = ((jsonArray2 == null) ? null : jsonArray2.Deserialize<ItemPriced>());
		TryCall();
	}

	private void TryCall()
	{
		if (!base.IsRepaired)
		{
			if (_targetObject != null && _targetObject.available)
			{
				_targetObject.Send();
			}
			return;
		}
		if (NextAvailable > DateTime.Now)
		{
			StartTimer();
			return;
		}
		if (Items == null || Items.Count == 0)
		{
			GenerateItems();
		}
		if (_targetObject != null && !_targetObject.available)
		{
			_targetObject.Summon();
		}
		else
		{
			this.OnAvailable.Execute();
		}
	}

	private void OnReturn()
	{
		this.OnAvailable.Execute();
	}
}

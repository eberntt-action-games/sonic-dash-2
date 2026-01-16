using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;

[Serializable]
public class TaskData : DatabaseEntry
{
	[Serializable]
	public class TagItem
	{
		public ItemData Item;

		public int TagMask = -1;
	}

	public abstract class WeightedItemBase
	{
		public float Weight = 1f;

		public short MaxCount = 1;

		public List<Expression.Arg> Arguments = new List<Expression.Arg>();

		public float WeightLeft;

		public float WeightRight;

		public WeightedItemBase()
		{
		}

		public WeightedItemBase(WeightedItemBase _item)
		{
			Weight = _item.Weight;
			Arguments = _item.Arguments;
			WeightLeft = _item.WeightLeft;
			WeightRight = _item.WeightRight;
			MaxCount = _item.MaxCount;
		}

		public abstract IList<ItemData> GetItems();
	}

	[Serializable]
	public class WeightedItems : WeightedItemBase
	{
		public List<TagItem> Items = new List<TagItem>();

		public float Size = 1f;

		public QuestRewardVisibility Visibility = QuestRewardVisibility.Normal;

		public override IList<ItemData> GetItems()
		{
			List<ItemData> list = new List<ItemData>();
			if (Items == null)
			{
				return list;
			}
			foreach (TagItem item in Items)
			{
				if (item.Item != null)
				{
					list.Add(item.Item);
				}
				else
				{
					list.AddRange(ItemDatabase.instance.GetByTag(item.TagMask));
				}
			}
			return list;
		}
	}

	public class WeightedItem : WeightedItemBase
	{
		public WeightedItems SourceList;

		public ItemData Item;

		public WeightedItem()
		{
		}

		public WeightedItem(WeightedItem _item)
			: base(_item)
		{
			Item = _item.Item;
			SourceList = _item.SourceList;
		}

		public override IList<ItemData> GetItems()
		{
			return new ItemData[1] { Item };
		}
	}

	[Serializable]
	public class WeightedList
	{
		public class ParsedList
		{
			public List<WeightedItem> List = new List<WeightedItem>();

			public float MaxWeight;

			public ParsedList()
			{
			}

			public ParsedList(ParsedList _list)
			{
				MaxWeight = _list.MaxWeight;
				List = new List<WeightedItem>(_list.List.Count);
				foreach (WeightedItem item in _list.List)
				{
					List.Add(new WeightedItem(item));
				}
			}

			public void Use(WeightedItem _item)
			{
				for (int num = List.Count - 1; num >= 0; num--)
				{
					WeightedItem weightedItem = List[num];
					if (weightedItem == _item || (weightedItem.SourceList == _item.SourceList && --weightedItem.MaxCount <= 0))
					{
						float weight = weightedItem.Weight;
						MaxWeight -= weight;
						for (int num2 = List.Count - 1; num2 > num; num2--)
						{
							List[num2].WeightRight -= weight;
							List[num2].WeightLeft -= weight;
						}
						List.RemoveAt(num);
					}
				}
			}
		}

		[Tooltip("\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd")]
		public bool CheckItemLevels = true;

		[Tooltip("\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd \ufffd\ufffd \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd \ufffd\ufffd\ufffd \ufffd\ufffd\ufffd\ufffd \ufffd \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd")]
		public bool CheckProduceable;

		public List<WeightedItems> SourceList = new List<WeightedItems>();

		private int levelParsed = -1;

		private ParsedList defaultList;

		public List<ItemData> GetItems()
		{
			List<ItemData> list = new List<ItemData>();
			foreach (WeightedItems source in SourceList)
			{
				foreach (ItemData item in source.GetItems())
				{
					if (CheckItemAvailable(item))
					{
						list.Add(item);
					}
				}
			}
			return list;
		}

		private bool CheckItemAvailable(ItemData _item)
		{
			if (CheckItemLevels && _item.Level > Player.Current.level)
			{
				return false;
			}
			if (CheckProduceable && Player.Current.Entities.IsProduceable(_item) == EntitiesController.ProduceableResult.Unavailable)
			{
				return false;
			}
			return true;
		}

		private ParsedList ParseListCached(Expression _weightFormula = null, Expression.Arg[] _customArguments = null)
		{
			if (levelParsed != Player.Current.level || CheckProduceable)
			{
				defaultList = null;
			}
			bool flag = _weightFormula != null && _weightFormula.IsDefined();
			if (!flag && defaultList != null)
			{
				return defaultList;
			}
			levelParsed = Player.Current.level;
			float num = 0f;
			List<WeightedItem> list = new List<WeightedItem>();
			foreach (WeightedItems source in SourceList)
			{
				source.WeightLeft = num;
				foreach (ItemData item2 in source.GetItems())
				{
					if (CheckItemAvailable(item2))
					{
						float num2 = ((_customArguments == null) ? ((!flag) ? source.Weight : CalculateWeight(_weightFormula, item2, source)) : ((!flag) ? source.Weight : CalculateWeight(_weightFormula, item2, source, _customArguments)));
						if (!(num2 <= 0f))
						{
							WeightedItem weightedItem = new WeightedItem();
							weightedItem.Item = item2;
							weightedItem.Weight = num2;
							weightedItem.WeightLeft = num;
							weightedItem.WeightRight = num + num2;
							weightedItem.SourceList = source;
							weightedItem.MaxCount = source.MaxCount;
							WeightedItem item = weightedItem;
							num += num2;
							list.Add(item);
						}
					}
				}
				source.WeightRight = num;
			}
			ParsedList parsedList = new ParsedList();
			parsedList.List = list;
			parsedList.MaxWeight = num;
			ParsedList result = parsedList;
			if (!flag)
			{
				defaultList = result;
			}
			return result;
		}

		public ParsedList ParseList(Expression _weightFormula = null, Expression.Arg[] _customArguments = null)
		{
			ParsedList parsedList = ParseListCached(_weightFormula, _customArguments);
			return (parsedList != defaultList) ? parsedList : new ParsedList(parsedList);
		}

		public float GetTotalWeight(Expression _weightFormula = null)
		{
			return ParseListCached(_weightFormula).MaxWeight;
		}

		public ItemData FindRandom(Expression _weightFormula = null)
		{
			return FindRandom(ParseListCached(_weightFormula)).Item;
		}

		public WeightedItem Find(ItemData _item, Expression _weightFormula = null)
		{
			return Find(ParseListCached(_weightFormula), _item);
		}

		public WeightedItem Find(ParsedList _cache, ItemData _item)
		{
			return _cache.List.Find((WeightedItem t) => t.Item == _item);
		}

		public WeightedItem FindRandom(ParsedList _cache)
		{
			if (_cache.List.Count == 0)
			{
				return null;
			}
			float num = UnityEngine.Random.Range(0f, _cache.MaxWeight);
			int num2 = 0;
			int num3 = _cache.List.Count - 1;
			WeightedItem weightedItem;
			while (true)
			{
				int num4 = (num2 + num3) / 2;
				weightedItem = _cache.List[num4];
				if (num >= weightedItem.WeightLeft && num < weightedItem.WeightRight)
				{
					break;
				}
				if (num >= weightedItem.WeightRight)
				{
					num2 = num4 + 1;
				}
				else
				{
					num3 = num4;
				}
			}
			return weightedItem;
		}
	}

	private class TempItem
	{
		public Item Item;

		public WeightedItem Source;

		public float CalculatedPriceTask;

		public float CalculatedPriceReward;

		public TempItem(WeightedItem _source)
		{
			Source = _source;
		}

		public TempItem(WeightedItem _source, TaskDatabase.CategorySettings _settings)
		{
			Source = _source;
			CalculatedPriceTask = Source.Item.BasicPrice;
			CalculatedPriceReward = CalculatedPriceTask;
			Calculate(_settings);
		}

		public void Calculate(TaskDatabase.CategorySettings _settings)
		{
			if (_settings.TaskPositionPrice.IsDefined() || _settings.RewardPositionPrice.IsDefined())
			{
				Expression.Arg[] itemInfo = GetItemInfo(Source.Item);
				if (_settings.TaskPositionPrice.IsDefined())
				{
					CalculatedPriceTask = (float)_settings.TaskPositionPrice.Evaluate(_settings.TaskPositionPrice.SavedArguments, Source.SourceList.Arguments, itemInfo);
				}
				if (_settings.RewardPositionPrice.IsDefined())
				{
					CalculatedPriceReward = (float)_settings.RewardPositionPrice.Evaluate(_settings.RewardPositionPrice.SavedArguments, Source.SourceList.Arguments, itemInfo);
				}
			}
		}
	}

	public WeightedList RequestList = new WeightedList
	{
		CheckItemLevels = true
	};

	public WeightedList RewardList = new WeightedList
	{
		CheckItemLevels = false
	};

	public List<PremadeQuest> PremadeQuests = new List<PremadeQuest>();

	public int PremadeQuestMaxID = -1;

	public List<Expression.Arg> Arguments = new List<Expression.Arg>();

	private static Dictionary<Expression, float[]> weightCaches;

	[SerializeField]
	private QuestType category;

	public QuestType Category
	{
		get
		{
			return category;
		}
		set
		{
			if (category != value)
			{
				SettingsFree();
				category = value;
				SetChanged();
			}
		}
	}

	static TaskData()
	{
		weightCaches = new Dictionary<Expression, float[]>();
		PlayerItems.ItemsUpdatedEventGlobal += delegate(Player _player, int _id, int _count, StatisticTag _tag)
		{
			foreach (KeyValuePair<Expression, float[]> weightCache in weightCaches)
			{
				if (weightCache.Value.IsInRange(_id))
				{
					weightCache.Value[_id] = -1f;
				}
			}
		};
	}

	private static Expression.Arg[] GetItemInfo(Item _item)
	{
		return new Expression.Arg[5]
		{
			new Expression.Arg("l", _item.Data.Level),
			new Expression.Arg("L", Player.Current.level),
			new Expression.Arg("P", _item.Data.BasicPrice),
			new Expression.Arg("E", _item.Data.ExpOnUse),
			new Expression.Arg("C", (int)_item.Count)
		};
	}

	private static Expression.Arg[] GetItemInfo(ItemData _item)
	{
		return new Expression.Arg[5]
		{
			new Expression.Arg("l", _item.Level),
			new Expression.Arg("L", Player.Current.level),
			new Expression.Arg("P", _item.BasicPrice),
			new Expression.Arg("E", _item.ExpOnUse),
			new Expression.Arg("C", Player.Current.Items.ItemCount(_item.id))
		};
	}

	public static int CalculateForItem(Expression _formula, Item _item, WeightedItemBase _group, params IList<Expression.Arg>[] _additionalArguments)
	{
		IList<Expression.Arg>[] array = new IList<Expression.Arg>[3 + ((_additionalArguments != null) ? _additionalArguments.Length : 0)];
		array[0] = _formula.SavedArguments;
		array[1] = _group.Arguments;
		array[2] = GetItemInfo(_item);
		if (_additionalArguments != null)
		{
			for (int num = _additionalArguments.Length - 1; num >= 0; num--)
			{
				array[3 + num] = _additionalArguments[num];
			}
		}
		return Mathf.RoundToInt((float)_formula.Evaluate(array));
	}

	public static int CalculateForItem(Expression _formula, ItemData _item, WeightedItemBase _group, params IList<Expression.Arg>[] _additionalArguments)
	{
		IList<Expression.Arg>[] array = new IList<Expression.Arg>[3 + ((_additionalArguments != null) ? _additionalArguments.Length : 0)];
		array[0] = _formula.SavedArguments;
		array[1] = _group.Arguments;
		array[2] = GetItemInfo(_item);
		if (_additionalArguments != null)
		{
			for (int num = _additionalArguments.Length - 1; num >= 0; num--)
			{
				array[3 + num] = _additionalArguments[num];
			}
		}
		return Mathf.RoundToInt((float)_formula.Evaluate(array));
	}

	public static int Calculate(Expression _formula, WeightedItemBase _group, params IList<Expression.Arg>[] _additionalArguments)
	{
		IList<Expression.Arg>[] array = new IList<Expression.Arg>[2 + ((_additionalArguments != null) ? _additionalArguments.Length : 0)];
		array[0] = _formula.SavedArguments;
		array[1] = _group.Arguments;
		if (_additionalArguments != null)
		{
			for (int num = _additionalArguments.Length - 1; num >= 0; num--)
			{
				array[2 + num] = _additionalArguments[num];
			}
		}
		return Mathf.RoundToInt((float)_formula.Evaluate(array));
	}

	public static float Calculate(Expression _formula, params IList<Expression.Arg>[] _additionalArguments)
	{
		IList<Expression.Arg>[] array = new IList<Expression.Arg>[1 + ((_additionalArguments != null) ? _additionalArguments.Length : 0)];
		array[0] = _formula.SavedArguments;
		if (_additionalArguments != null)
		{
			for (int num = _additionalArguments.Length - 1; num >= 0; num--)
			{
				array[1 + num] = _additionalArguments[num];
			}
		}
		return (float)_formula.Evaluate(array);
	}

	public static float CalculateWeight(Expression _weightFormula, ItemData _item, WeightedItemBase _group)
	{
		float[] value;
		float num;
		if (weightCaches.TryGetValue(_weightFormula, out value))
		{
			num = value[_item.id];
			if (num >= 0f)
			{
				return num;
			}
		}
		else
		{
			value = new float[ItemDatabase.instance.maxID + 1];
			for (int num2 = value.Length - 1; num2 >= 0; num2--)
			{
				value[num2] = -1f;
			}
			weightCaches.Add(_weightFormula, value);
		}
		num = (float)_weightFormula.Evaluate(_weightFormula.SavedArguments, _group.Arguments, new Expression.Arg[4]
		{
			new Expression.Arg("W", _group.Weight),
			new Expression.Arg("l", _item.Level),
			new Expression.Arg("C", Player.Current.Items.ItemCount(_item.id)),
			new Expression.Arg("L", Player.Current.level)
		});
		value[_item.id] = num;
		return num;
	}

	public static float CalculateWeight(Expression _weightFormula, ItemData _item, WeightedItemBase _group, Expression.Arg[] _additionalArguments)
	{
		return (float)_weightFormula.Evaluate(_weightFormula.SavedArguments, _group.Arguments, _additionalArguments, new Expression.Arg[4]
		{
			new Expression.Arg("W", _group.Weight),
			new Expression.Arg("l", _item.Level),
			new Expression.Arg("C", Player.Current.Items.ItemCount(_item.id)),
			new Expression.Arg("L", Player.Current.level)
		});
	}

	public QuestInfo Generate(ItemData _targetItem = null, params Expression.Arg[] _customArguments)
	{
		QuestInfo questInfo = new QuestInfo();
		questInfo.Owner = this;
		questInfo.state = QuestState.Active;
		TaskDatabase.CategorySettings categorySettings = ((TaskDatabase)base.Owner).Settings.Find((TaskDatabase.CategorySettings t) => t.Category == Category);
		Expression.Arg arg = new Expression.Arg("R", UnityEngine.Random.value);
		Expression.Arg[] array = new Expression.Arg[Arguments.Count + ((_customArguments != null) ? _customArguments.Length : 0) + 2];
		int num = 0;
		foreach (Expression.Arg argument in Arguments)
		{
			array[num++] = argument;
		}
		if (_customArguments != null)
		{
			foreach (Expression.Arg arg2 in _customArguments)
			{
				array[num++] = arg2;
			}
		}
		array[num++] = arg;
		array[num] = new Expression.Arg("L", Player.Current.level);
		float num3 = Calculate(categorySettings.TaskPrice, array);
		float num4 = Calculate(categorySettings.TaskSize, array);
		int num5 = Mathf.RoundToInt(Calculate(categorySettings.TaskPositionsMax, array));
		Expression.Arg arg3 = new Expression.Arg("PF", num3);
		float num6 = 0f;
		List<TempItem> list = new List<TempItem>();
		WeightedList.ParsedList parsedList = RequestList.ParseList(categorySettings.TaskWeightFormula, _customArguments);
		if (_targetItem == null)
		{
			while (list.Count < num5)
			{
				WeightedItem weightedItem = RequestList.FindRandom(parsedList);
				if (weightedItem == null)
				{
					break;
				}
				parsedList.Use(weightedItem);
				float num7 = num6 + weightedItem.SourceList.Size;
				if (!(num7 > num4))
				{
					list.Add(new TempItem(weightedItem, categorySettings));
					num6 = num7;
				}
			}
		}
		else
		{
			WeightedItem weightedItem2 = parsedList.List.Find((WeightedItem t) => t.Item == _targetItem);
			if (weightedItem2 == null)
			{
				return null;
			}
			list.Add(new TempItem(weightedItem2, categorySettings));
			num6 = weightedItem2.SourceList.Size;
		}
		for (int num8 = 0; num8 < list.Count; num8++)
		{
			TempItem tempItem = list[num8];
			WeightedItem source = tempItem.Source;
			int num9 = Mathf.Max(Mathf.RoundToInt(num3 * source.SourceList.Size / (num6 * tempItem.CalculatedPriceTask)), 1);
			int num10 = Math.Max(1, CalculateForItem(categorySettings.TaskItemCount, source.Item, source.SourceList, array, new Expression.Arg[4]
			{
				arg3,
				new Expression.Arg("S", source.SourceList.Size),
				new Expression.Arg("SF", num6),
				new Expression.Arg("P", tempItem.CalculatedPriceTask)
			}));
			tempItem.Item = new Item(source.Item, num10);
			if (num10 != num9)
			{
				num6 += source.SourceList.Size * (((float)num10 - (float)num9) / (float)num9);
				for (int num11 = num8 - 1; num11 >= 0; num11--)
				{
					TempItem tempItem2 = list[num11];
					tempItem2.Item.Count = Math.Max(1, CalculateForItem(categorySettings.TaskItemCount, tempItem2.Source.Item, tempItem2.Source.SourceList, array, new Expression.Arg[4]
					{
						arg3,
						new Expression.Arg("S", tempItem2.Source.SourceList.Size),
						new Expression.Arg("SF", num6),
						new Expression.Arg("P", tempItem2.CalculatedPriceTask)
					}));
				}
			}
		}
		Item[] array2 = new Item[categorySettings.CurrencyRewards.Count];
		for (int num12 = array2.Length - 1; num12 >= 0; num12--)
		{
			array2[num12] = new Item(categorySettings.CurrencyRewards[num12].Type, 0);
		}
		foreach (TempItem item2 in list)
		{
			questInfo.tasks.Add(new QuestTask
			{
				itemCount = item2.Item.Count,
				itemID = item2.Item.id,
				type = QuestTaskType.Items_Get
			});
			for (int num13 = array2.Length - 1; num13 >= 0; num13--)
			{
				Item obj = array2[num13];
				obj.Count = (int)obj.Count + CalculateForItem(categorySettings.CurrencyRewards[num13].PriceFormula, item2.Item, item2.Source.SourceList, array);
			}
		}
		int num14 = 0;
		for (int num15 = 0; num15 < array2.Length; num15++)
		{
			Item item = array2[num15];
			if (item.id == ItemDatabase.instance.basicCurrencyId)
			{
				num14 = item.Count;
			}
			if ((int)item.Count > 0)
			{
				questInfo.rewards.Add(new QuestReward
				{
					itemID = item.id,
					itemCount = item.Count,
					type = QuestRewardType.Items,
					visibility = categorySettings.CurrencyRewards[num15].Visibility
				});
			}
		}
		float num16 = Calculate(categorySettings.ItemDropProbability, array, new Expression.Arg[2]
		{
			new Expression.Arg("P", num14),
			arg3
		});
		if (UnityEngine.Random.value > num16)
		{
			return questInfo;
		}
		list.Clear();
		num6 = 0f;
		num4 = Calculate(categorySettings.RewardSize, array);
		num5 = Mathf.RoundToInt(Calculate(categorySettings.RewardPositionsMax, array));
		parsedList = RewardList.ParseList(categorySettings.RewardWeightFormula);
		while (list.Count < num5)
		{
			WeightedItem weightedItem3 = RewardList.FindRandom(parsedList);
			if (weightedItem3 == null)
			{
				break;
			}
			parsedList.Use(weightedItem3);
			float num17 = num6 + weightedItem3.SourceList.Size;
			if (!(num17 > num4))
			{
				list.Add(new TempItem(weightedItem3));
				num6 = num17;
			}
		}
		foreach (TempItem item3 in list)
		{
			int itemCount = Math.Max(1, CalculateForItem(categorySettings.RewardItemCount, item3.Source.Item, item3.Source.SourceList, array, new Expression.Arg[4]
			{
				arg3,
				new Expression.Arg("S", item3.Source.SourceList.Size),
				new Expression.Arg("SF", num6),
				new Expression.Arg("P", item3.CalculatedPriceReward)
			}));
			questInfo.rewards.Add(new QuestReward
			{
				itemID = item3.Source.Item.id,
				itemCount = itemCount,
				visibility = item3.Source.SourceList.Visibility,
				type = QuestRewardType.Items
			});
		}
		return questInfo;
	}

	public override List<ScriptableObject> ComponentList()
	{
		return null;
	}

	public override DatabaseEntry Duplicate(int _id)
	{
		DatabaseEntry databaseEntry = base.Duplicate(_id);
		((TaskData)databaseEntry).Category = Category;
		return databaseEntry;
	}

	public override string GetCategoryKey()
	{
		return Category.ToString();
	}

	public override byte GetCategoryID()
	{
		return (byte)Category;
	}

	public override void SetCategory(byte _categoryID)
	{
		Category = (QuestType)_categoryID;
	}
}

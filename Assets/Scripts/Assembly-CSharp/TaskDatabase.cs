using System;
using System.Collections.Generic;
using Foranj.SDK.Quests;
using UnityEngine;

public class TaskDatabase : Database
{
	[Serializable]
	public class CurrencyReward
	{
		public ItemData Type;

		[ExpressionArgument("P", 10.0, "Цена текущего товара")]
		[ExpressionArgument("E", 10.0, "Опыт текущего товара")]
		[ExpressionArgument("C", 1.0, "Количество текущих товаров")]
		[ExpressionArgument("l", 1.0, "Уровень товара")]
		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		public Expression PriceFormula = new Expression("P * C");

		public QuestRewardVisibility Visibility = QuestRewardVisibility.Normal;

		public CurrencyReward()
		{
		}

		public CurrencyReward(ItemData _item, string _expression)
		{
			Type = _item;
			PriceFormula = new Expression(_expression);
		}
	}

	[Serializable]
	public class CategorySettings
	{
		public QuestType Category;

		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		public Expression TaskPrice = new Expression("50 + 25*(R*3+L^1.3)");

		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		public Expression TaskSize = new Expression("3 + 0.5*(L^0.5)");

		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		public Expression TaskPositionsMax = new Expression("4");

		[ExpressionArgument("P", 10.0, "Цена текущего товара")]
		[ExpressionArgument("PF", 100.0, "Ориентировачная стоимость всего заказа")]
		[ExpressionArgument("S", 1.0, "Место, занимаемое данным товаром в заказе")]
		[ExpressionArgument("SF", 4.0, "Общее количество места в заказе")]
		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		[ExpressionArgument("E", 10.0, "Опыт текущего товара")]
		[ExpressionArgument("l", 1.0, "Уровень товара")]
		public Expression TaskItemCount = new Expression("PF * S / (SF * P)");

		[Tooltip("Расчетная цена единицы товара. Нестандартные значения могут увеличить или уменьшить количество товаров в заказе в обход оптимизации цены.")]
		[ExpressionArgument("P", 10.0, "Цена текущего товара")]
		[ExpressionArgument("S", 1.0, "Место, занимаемое данным товаром в заказе")]
		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		[ExpressionArgument("E", 10.0, "Опыт текущего товара")]
		[ExpressionArgument("l", 1.0, "Уровень товара")]
		public Expression TaskPositionPrice = new Expression(string.Empty);

		[Tooltip("Общая формула для расчета веса товара при выборе случаного из списка. Её задание может вызывать подтормаживания.")]
		[ExpressionArgument("W", 1.0, "Вес товара")]
		[ExpressionArgument("l", 1.0, "Уровень товара")]
		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("C", 1.0, "Количество данного товара на складе")]
		public Expression TaskWeightFormula = new Expression(string.Empty);

		public List<CurrencyReward> CurrencyRewards = new List<CurrencyReward>();

		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		[ExpressionArgument("P", 65.0, "Общая цена заказа.")]
		[ExpressionArgument("PF", 75.0, "Расчетная цена заказа.")]
		public Expression ItemDropProbability = new Expression("0.25 + R*0.25");

		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		public Expression RewardSize = new Expression("2 + R * 2");

		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		public Expression RewardPositionsMax = new Expression("1");

		[ExpressionArgument("P", 10.0, "Цена текущего товара")]
		[ExpressionArgument("PF", 100.0, "Ориентировачная стоимость всего заказа")]
		[ExpressionArgument("S", 1.0, "Место, занимаемое данным товаром в заказе")]
		[ExpressionArgument("SF", 4.0, "Общее количество места в заказе")]
		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		[ExpressionArgument("E", 10.0, "Опыт текущего товара")]
		[ExpressionArgument("l", 1.0, "Уровень товара")]
		public Expression RewardItemCount = new Expression("1");

		[Tooltip("Расчетная цена единицы товара. Нестандартные значения могут увеличить или уменьшить количество товаров в заказе в обход оптимизации цены.")]
		[ExpressionArgument("P", 10.0, "Цена текущего товара")]
		[ExpressionArgument("S", 1.0, "Место, занимаемое данным товаром в заказе")]
		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("R", 1.0, "Фиксированная для данного заказа случайная величина.")]
		[ExpressionArgument("E", 10.0, "Опыт текущего товара")]
		[ExpressionArgument("l", 1.0, "Уровень товара")]
		public Expression RewardPositionPrice = new Expression(string.Empty);

		[Tooltip("Общая формула для расчета веса товара при выборе случаного из списка. Её задание может вызывать подтормаживания.")]
		[ExpressionArgument("W", 1.0, "Вес товара")]
		[ExpressionArgument("l", 1.0, "Уровень товара")]
		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		[ExpressionArgument("C", 1.0, "Количество данного товара на складе")]
		public Expression RewardWeightFormula = new Expression(string.Empty);
	}

	public List<CategorySettings> Settings = new List<CategorySettings>();

	public new TaskData this[int id]
	{
		get
		{
			return (TaskData)base[id];
		}
	}

	public static TaskDatabase instance
	{
		get
		{
			return DataManager.tasks;
		}
	}

	public List<DatabaseEntry> GetByCategory(QuestType cat)
	{
		return entries.FindAll((DatabaseEntry e) => ((TaskData)e).Category == cat);
	}

	public List<DatabaseEntry> GetByCategory(params QuestType[] cat)
	{
		return entries.FindAll((DatabaseEntry e) => cat.Contains(((TaskData)e).Category));
	}

	public List<TaskData> GetProducers(ItemData _item)
	{
		List<TaskData> list = new List<TaskData>();
		foreach (TaskData entry in entries)
		{
			if (entry.RequestList.GetItems().Contains(_item))
			{
				list.Add(entry);
			}
		}
		return list;
	}

	public override string GetCategory(byte _index)
	{
		QuestType questType = (QuestType)_index;
		return questType.ToString();
	}
}

using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Quests;
using Foranj.SDK.Tools;
using UnityEngine;

[ExecuteInEditMode]
public class GamePricing : MonoBehaviour
{
	[Serializable]
	public class ValuePrice
	{
		public int Value;

		public int Price;

		[ExpressionArgument("V", 1.0, "Выходное значение")]
		[ExpressionArgument("L", 1.0, "Уровень игрока")]
		public Expression Expression = new Expression(string.Empty);

		public int GetFinalPrice(float _value)
		{
			if (Expression.IsDefined())
			{
				return Mathf.RoundToInt((float)Expression.Evaluate(new Expression.Arg("L", Player.Current.level), new Expression.Arg("V", _value)));
			}
			return Price;
		}
	}

	public delegate void SpeedUpPriceDelegate(ref int _price);

	[Tooltip("Преобразование времени в рубины")]
	public List<ValuePrice> TimeToGems = new List<ValuePrice>();

	public Expression[] CategoryFormula = new Expression[0];

	public Expression[] QuestFormula = new Expression[0];

	[Tooltip("Преобразование монет в рубины")]
	public List<ValuePrice> CoinToGems = new List<ValuePrice>();

	public Expression MassDiscountDefault = new Expression("0.2");

	private static GamePricing instance;

	private static SpeedUpPriceDelegate coinPriceCalculate;

	private static SpeedUpPriceDelegate timePriceCalculate;

	public static event Action PriceCalculationModified;

	public static event SpeedUpPriceDelegate CoinPriceCalculate
	{
		add
		{
			coinPriceCalculate = (SpeedUpPriceDelegate)Delegate.Combine(coinPriceCalculate, value);
			GamePricing.PriceCalculationModified.Execute();
		}
		remove
		{
			coinPriceCalculate = (SpeedUpPriceDelegate)Delegate.Remove(coinPriceCalculate, value);
			GamePricing.PriceCalculationModified.Execute();
		}
	}

	public static event SpeedUpPriceDelegate TimePriceCalculate
	{
		add
		{
			timePriceCalculate = (SpeedUpPriceDelegate)Delegate.Combine(timePriceCalculate, value);
			GamePricing.PriceCalculationModified.Execute();
		}
		remove
		{
			timePriceCalculate = (SpeedUpPriceDelegate)Delegate.Remove(timePriceCalculate, value);
			GamePricing.PriceCalculationModified.Execute();
		}
	}

	private void OnEnable()
	{
		instance = this;
		for (int num = CategoryFormula.Length - 1; num >= 0; num--)
		{
			if (CategoryFormula[num] != null && !CategoryFormula[num].IsDefined())
			{
				CategoryFormula[num] = null;
			}
		}
		for (int num2 = QuestFormula.Length - 1; num2 >= 0; num2--)
		{
			if (QuestFormula[num2] != null && !QuestFormula[num2].IsDefined())
			{
				QuestFormula[num2] = null;
			}
		}
	}

	public static int FindValue(List<ValuePrice> _source, float _value)
	{
		if (_source.Count == 0 || _value <= 0f)
		{
			return 0;
		}
		for (int i = 0; i < _source.Count; i++)
		{
			if (_value <= (float)_source[i].Value)
			{
				return _source[i].GetFinalPrice(_value);
			}
		}
		return _source.Last().GetFinalPrice(_value);
	}

	public static int SpeedUpPrice(EntityJob _job)
	{
		if (_job == null)
		{
			return 0;
		}
		return SpeedUpPrice(_job.endingTime);
	}

	public static int SpeedUpPrice(ComponentJobQueueData _job)
	{
		return (_job != null) ? SpeedUpPrice(_job.GetCurrentJob(), _job.Entity.EntityDataActual.Category) : 0;
	}

	public static int SpeedUpPrice(EntityJob _job, EntityCategory _entity)
	{
		return (_job != null) ? SpeedUpPrice(_job.endingTime) : 0;
	}

	public static int SpeedUpPrice(ComponentJobQueueData[] _jobs)
	{
		float num = 0f;
		foreach (ComponentJobQueueData job in _jobs)
		{
			num += (float)SpeedUpPrice(job);
		}
		return (!(num <= 0.1f)) ? Mathf.Max(0, Mathf.FloorToInt(num * (1f - MassSpeedUpDiscount(_jobs)))) : 0;
	}

	public static int SpeedUpPrice(long _endingTime)
	{
		int _price = SpeedUpPrice(QuestType.None, _endingTime);
		if (timePriceCalculate != null)
		{
			timePriceCalculate(ref _price);
		}
		return _price;
	}

	public static int SpeedUpPrice(QuestType _qType, long _endingTime)
	{
		return FindValue(instance.TimeToGems, _endingTime - Clocks.time);
	}

	public static int CoinPrice(int _coinCount)
	{
		int _price = FindValue(instance.CoinToGems, _coinCount);
		if (coinPriceCalculate != null)
		{
			coinPriceCalculate(ref _price);
		}
		return _price;
	}

	public static float MassSpeedUpDiscount(ComponentJobQueueData[] _jobs)
	{
		if (_jobs == null || _jobs.Length == 0)
		{
			return 0f;
		}
		for (int num = _jobs.Length - 1; num >= 0; num--)
		{
			if (_jobs[num] != null)
			{
				return MassSpeedUpDiscount(_jobs, _jobs[num].Entity.EntityDataActual.Category);
			}
		}
		return 0f;
	}

	public static float MassSpeedUpDiscount(ComponentJobQueueData[] _jobs, EntityCategory _category)
	{
		if (_jobs == null)
		{
			return 0f;
		}
		Expression expression = instance.CategoryFormula[(uint)_category];
		return (float)((expression != null) ? expression : instance.MassDiscountDefault).Evaluate(new Expression.Arg("NUM", (double)_jobs.Length));
	}
}

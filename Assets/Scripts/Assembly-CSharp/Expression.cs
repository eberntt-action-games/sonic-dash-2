using System;
using System.Collections.Generic;
using B83.ExpressionParser;
using Candlelight;
using UnityEngine;

[Serializable]
public class Expression
{
	[Serializable]
	public struct Arg
	{
		public string Key;

		public float Value;

		public Arg(string _key, double _value)
			: this(_key, (float)_value)
		{
		}

		public Arg(string _key, float _value)
		{
			Key = _key;
			Value = _value;
		}

		public static Arg Make(string _key, double _value)
		{
			return new Arg(_key, _value);
		}
	}

	[SerializeField]
	[PropertyBackingField("Formula")]
	private string formula;

	public List<Arg> SavedArguments = new List<Arg>();

	private B83.ExpressionParser.Expression exp;

	public string Formula
	{
		get
		{
			return formula;
		}
		set
		{
			if (formula != value)
			{
				exp = null;
			}
			formula = value;
		}
	}

	public Expression(string _formula)
	{
		formula = _formula;
	}

	public bool IsDefined()
	{
		return !string.IsNullOrEmpty(formula);
	}

	public double Evaluate(params Arg[] _arguments)
	{
		return Evaluate(SavedArguments, _arguments);
	}

	public double Evaluate(params IList<Arg>[] _arguments)
	{
		try
		{
			if (exp == null)
			{
				exp = B83.ExpressionParser.Expression.Parse(Formula);
			}
			foreach (IList<Arg> list in _arguments)
			{
				if (list == null)
				{
					continue;
				}
				foreach (Arg item in list)
				{
					if (exp.Parameters.ContainsKey(item.Key))
					{
						exp.Parameters[item.Key].Value = item.Value;
					}
				}
			}
			return exp.Value;
		}
		catch
		{
			return 0.0;
		}
	}

	public int EvaluateToInt(params Arg[] _arguments)
	{
		return EvaluateToInt(SavedArguments, _arguments);
	}

	public int EvaluateToInt(params IList<Arg>[] _arguments)
	{
		return Mathf.RoundToInt((float)Evaluate(_arguments));
	}
}

using System;
using System.Collections.Generic;
using Candlelight;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

public class Population : PlayerStored
{
	public struct PopulationInfo
	{
		public bool isFilled;

		public int Value;

		public int Limit;

		public PopulationInfo(DatabaseEntry _entry)
		{
			FilterValuesLocalData locals = Filter<FilterValuesGlobalData, FilterValuesLocalData>.GetLocals(_entry);
			if (locals != null)
			{
				Value = locals.GetValue("population", 0);
				Limit = locals.GetValue("maxPopulation", 0);
				isFilled = Value != 0 || Limit != 0;
			}
			else
			{
				isFilled = false;
				Value = 0;
				Limit = 0;
			}
		}

		public PopulationInfo(int _value, int _limit)
		{
			Value = _value;
			Limit = _limit;
			isFilled = Value != 0 || Limit != 0;
		}

		public static PopulationInfo operator +(PopulationInfo _lhs, PopulationInfo _rhs)
		{
			return new PopulationInfo(_lhs.Value + _rhs.Value, _lhs.Limit + _rhs.Limit);
		}
	}

	public new const string NameShort = "ppl";

	public new const string NameFull = "Population";

	private static Dictionary<EntityData, PopulationInfo> infos;

	private static PopulationInfo? incompleteInfo;

	[SerializeField]
	[PropertyBackingField("Value")]
	private int value;

	[Tooltip("Начальный лимит населения")]
	public int LimitStart = 100;

	[SerializeField]
	[PropertyBackingField("Limit")]
	private int limit;

	public static PopulationInfo IncompletePopulationInfo
	{
		get
		{
			PopulationInfo? populationInfo = incompleteInfo;
			if (!populationInfo.HasValue)
			{
				List<EntityBuilder> entities = Player.Current.Entities.GetEntities<EntityBuilder>();
				incompleteInfo = default(PopulationInfo);
				foreach (EntityBuilder item in entities)
				{
					PopulationInfo? populationInfo2 = incompleteInfo;
					incompleteInfo = ((!populationInfo2.HasValue) ? ((PopulationInfo?)null) : new PopulationInfo?(populationInfo2.GetValueOrDefault() + GetPopulationInfo(item.Entity)));
				}
			}
			return incompleteInfo.Value;
		}
	}

	public int Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
			this.OnValuesChanged.Execute();
		}
	}

	public int Limit
	{
		get
		{
			return limit;
		}
		set
		{
			limit = value;
			this.OnValuesChanged.Execute();
		}
	}

	public static event Action<Population> OnValuesGlobalChanged;

	public static event Action<int> OnValuesDown;

	public static event Action<int> OnValuesUP;

	public static event Action<int> OnLimitUP;

	public event Action OnValuesChanged;

	static Population()
	{
		EntityBuilder.OnGlobalConfirm += delegate
		{
			incompleteInfo = null;
		};
		EntityBuilder.OnGlobalBuilt += delegate
		{
			incompleteInfo = null;
		};
		EntityBase.OnEntityCreate += delegate(EntityBase _e)
		{
			OnEntityAppear(_e, 1);
		};
		EntityBase.OnEntityDestroy += delegate(EntityBase _base, bool _b)
		{
			if (!_b)
			{
				OnEntityAppear(_base, -1);
			}
		};
		EntityRepairable.OnEntityRepaired += delegate(EntityBase _entity)
		{
			OnEntityAppear(_entity, 1);
		};
		EntityData.OnCanBuy += delegate(EntityData _entity, ref bool _buy, ref string _msg)
		{
			PopulationInfo populationInfo = GetPopulationInfo(_entity);
			if (populationInfo.isFilled && populationInfo.Value > 0 && Player.Current.Population.Value + IncompletePopulationInfo.Value + populationInfo.Value > Player.Current.Population.Limit)
			{
				_buy = false;
				_msg = "FailPopulationLimit";
			}
		};
	}

	public static PopulationInfo GetPopulationInfo(EntityData _entity)
	{
		if (_entity == null)
		{
			return default(PopulationInfo);
		}
		if (infos == null)
		{
			infos = new Dictionary<EntityData, PopulationInfo>(EntityDatabase.instance.maxID + 1);
			foreach (EntityData entry in EntityDatabase.instance.entries)
			{
				infos.Add(entry, new PopulationInfo(entry));
			}
		}
		return infos[_entity];
	}

	private static void OnEntityAppear(EntityBase _entityBase, int _mlt)
	{
		if (_entityBase is EntityBuilder)
		{
			return;
		}
		PopulationInfo populationInfo = GetPopulationInfo(_entityBase.EntityData);
		EntityRepairable entityRepairable = _entityBase as EntityRepairable;
		if ((!(entityRepairable != null) || entityRepairable.IsRepaired) && populationInfo.isFilled)
		{
			Player player = _entityBase.Player;
			player.Population.value += populationInfo.Value * _mlt;
			player.Population.limit += populationInfo.Limit * _mlt;
			player.Population.OnValuesChanged.Execute();
			if (populationInfo.Limit * _mlt > 0)
			{
				Population.OnLimitUP.Execute(populationInfo.Limit);
			}
			else
			{
				Population.OnValuesDown.Execute(populationInfo.Limit);
			}
			if (populationInfo.Value * _mlt > 0)
			{
				Population.OnValuesUP.Execute(populationInfo.Value);
			}
			else
			{
				Population.OnValuesDown.Execute(populationInfo.Value);
			}
		}
	}

	private void Awake()
	{
		OnValuesChanged += delegate
		{
			Population.OnValuesGlobalChanged.Execute(this);
		};
	}

	public override void BeforeDeserialize()
	{
		value = 0;
		limit = LimitStart;
	}

	public override JsonObject Serialize()
	{
		return null;
	}

	public override void Deserialize(JsonObject _data)
	{
	}
}

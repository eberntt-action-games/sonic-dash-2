using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionSetTarget : TutorialAction
{
	public enum SortType : byte
	{
		ByEntity = 0,
		ByID = 1,
		ByCategory = 2
	}

	public enum OrderType : byte
	{
		NoChanged = 0,
		Reversed = 4,
		LeftToRight = 1,
		RightToLeft = 2,
		Random = 3,
		CameraDistance = 5
	}

	public new const string Name = "Targets/EntitySelect";

	public new const string Description = "Выбирает сущность/сущности на карте по определённому условию. Найденные сущности используются в других функциях.";

	public SortType Type;

	public ushort[] Data = new ushort[1];

	public OrderType Order;

	[Tooltip("Автоматически обновлять список целей при изменении их числа на карте")]
	public bool AutoUpdate;

	private static readonly Dictionary<ITutorialStageController, TutorialActionSetTarget> Listeners;

	static TutorialActionSetTarget()
	{
		Listeners = new Dictionary<ITutorialStageController, TutorialActionSetTarget>(32);
		EntityBase.OnEntityCreate += OnCreate;
		EntityBase.OnEntityDestroy += OnDestroy;
	}

	protected override string Autoname()
	{
		if (Data.Length == 0)
		{
			return base.Autoname();
		}
		switch (Type)
		{
		case SortType.ByID:
			return base.Autoname() + ": " + Data[0];
		case SortType.ByEntity:
			return base.Autoname() + ": " + EntityDatabase.instance[Data[0]];
		case SortType.ByCategory:
			return base.Autoname() + ": " + (EntityCategory)Data[0];
		default:
			return base.Autoname();
		}
	}

	protected override void Begin()
	{
		GetTargets(Owner.Targets, Type, Order, Data);
		foreach (EntityBase target in Owner.Targets)
		{
			target.ViewObjectCreate();
			if (!(target.ViewObject == null))
			{
				ComponentMapObjectData data = target.GetData<ComponentMapObjectData>();
				if (data != null)
				{
					data.mapObject.RequestColliders();
				}
			}
		}
		GameCamera.UpdateRestrictions();
		Complete();
		if (!AutoUpdate)
		{
			base.Root.OnStopEvent -= OnStop;
			Listeners.Remove(base.Root);
		}
		else
		{
			base.Root.OnStopEvent += OnStop;
			Listeners.Replace(base.Root, this);
		}
	}

	private static void OnDestroy(EntityBase _entityBase, bool _b)
	{
		UpdateTargets();
	}

	private static void OnCreate(EntityBase _entityBase)
	{
		UpdateTargets();
	}

	private static void OnStop(ITutorialStageController _tutorialStageController)
	{
		Listeners.Remove(_tutorialStageController);
		_tutorialStageController.OnStopEvent -= OnStop;
	}

	private static void UpdateTargets()
	{
		foreach (TutorialActionSetTarget value in Listeners.Values)
		{
			GetTargets(value.Owner.Targets, value.Type, value.Order, value.Data);
		}
	}

	public static void GetTargets(List<EntityBase> _list, SortType Type, params ushort[] Data)
	{
		_list.Clear();
		foreach (ushort num in Data)
		{
			switch (Type)
			{
			case SortType.ByID:
			{
				EntityBase entityByID = Player.Current.Entities.GetEntityByID(num);
				if (entityByID != null)
				{
					_list.Add(entityByID);
				}
				break;
			}
			case SortType.ByEntity:
			{
				List<EntityBase> entities2 = Player.Current.Entities.GetEntities(EntityDatabase.instance[num]);
				if (entities2 != null)
				{
					_list.AddRange(entities2);
				}
				break;
			}
			case SortType.ByCategory:
			{
				List<EntityBase> entities = Player.Current.Entities.GetEntities((EntityCategory)num);
				if (entities != null)
				{
					_list.AddRange(entities);
				}
				break;
			}
			}
		}
	}

	public static void GetTargets(List<EntityBase> _list, SortType Type, OrderType _order, params ushort[] Data)
	{
		GetTargets(_list, Type, Data);
		SortTargets(_list, _order);
	}

	public static void SortTargets(List<EntityBase> _list, OrderType _order)
	{
		if (_order == OrderType.NoChanged)
		{
			return;
		}
		switch (_order)
		{
		case OrderType.Random:
		{
			List<EntityBase> list2 = new List<EntityBase>(_list);
			_list.Clear();
			while (list2.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list2.Count - 1);
				_list.Add(list2[index]);
				list2.RemoveAt(index);
			}
			break;
		}
		case OrderType.Reversed:
		{
			List<EntityBase> list = new List<EntityBase>(_list);
			_list.Clear();
			for (int num = list.Count - 1; num >= 0; num--)
			{
				_list.Add(list[num]);
			}
			break;
		}
		case OrderType.CameraDistance:
		{
			Vector3 pivot = GameCamera.instance.GetPivot();
			_list.Sort((EntityBase _l, EntityBase _r) => SortByDistance(_l, _r, pivot));
			break;
		}
		case OrderType.LeftToRight:
			_list.Sort(SortL2R);
			break;
		case OrderType.RightToLeft:
			_list.Sort((EntityBase e1, EntityBase e2) => SortL2R(e2, e1));
			break;
		}
	}

	public static void SortTargets(List<GameObject> _list, OrderType _order)
	{
		if (_order == OrderType.NoChanged)
		{
			return;
		}
		switch (_order)
		{
		case OrderType.Random:
		{
			List<GameObject> list2 = new List<GameObject>(_list);
			_list.Clear();
			while (list2.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list2.Count - 1);
				_list.Add(list2[index]);
				list2.RemoveAt(index);
			}
			break;
		}
		case OrderType.Reversed:
		{
			List<GameObject> list = new List<GameObject>(_list);
			_list.Clear();
			for (int num = list.Count - 1; num >= 0; num--)
			{
				_list.Add(list[num]);
			}
			break;
		}
		case OrderType.CameraDistance:
		{
			Vector3 pivot = GameCamera.instance.GetPivot();
			_list.Sort((GameObject _l, GameObject _r) => SortByDistance(_l, _r, pivot));
			break;
		}
		case OrderType.LeftToRight:
			_list.Sort(SortL2R);
			break;
		case OrderType.RightToLeft:
			_list.Sort((GameObject e1, GameObject e2) => SortL2R(e2, e1));
			break;
		}
	}

	private static int SortL2R(GameObject _e1, GameObject _e2)
	{
		Vector3 right = GameCamera.instance.camera.transform.right;
		float value = Vector3.Dot(right, _e1.transform.position) - Vector3.Dot(right, _e2.transform.position);
		return Math.Sign(value);
	}

	private static int SortByDistance(GameObject _e1, GameObject _e2, Vector3 _center)
	{
		float value = (_center - _e1.transform.position).sqrMagnitude - (_center - _e2.transform.position).sqrMagnitude;
		return Math.Sign(value);
	}

	private static int SortL2R(EntityBase _e1, EntityBase _e2)
	{
		Vector3 right = GameCamera.instance.camera.transform.right;
		float value = Vector3.Dot(right, _e1.ViewObjectPosition) - Vector3.Dot(right, _e2.ViewObjectPosition);
		return Math.Sign(value);
	}

	private static int SortByDistance(EntityBase _e1, EntityBase _e2, Vector3 _center)
	{
		float value = (_center - _e1.ViewObjectPosition).sqrMagnitude - (_center - _e2.ViewObjectPosition).sqrMagnitude;
		return Math.Sign(value);
	}
}

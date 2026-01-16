using System;
using Pathfinding;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	public class ComponentMapObjectSettings : ComponentSettingsBase
	{
		[SettingCategoryGlobal]
		public MapObject.Type ObjectType;

		[SettingCategoryGlobal]
		public MapObject.AreaType AreaMethod;

		[SettingCategoryGlobal]
		public bool UseSafety;

		[SettingCategoryGlobal]
		public bool Storeable;

		public Vector3 Size;

		[SerializeField]
		private float tentHeight;

		[SerializeField]
		private bool IsUsedTentHeight;

		[SettingCategoryGlobal]
		public bool SpecifyEntrance;

		[SettingCategoryGlobal]
		public GameObject Foundation;

		[SettingCategoryGlobal]
		public Sprite EditModeIcon;

		public Vector3 EntrancePosition = Vector3.zero;

		public Vector3 PreEntrancePosition = Vector3.zero;

		public Vector3 WorldSize
		{
			get
			{
				return new Vector3(Size.x, TentHeight, Size.z);
			}
		}

		public float TentHeight
		{
			get
			{
				return (!IsUsedTentHeight) ? Size.y : tentHeight;
			}
		}

		public Func<MapObject, EntityData, GraphNode, bool> GetDragLogic()
		{
			MapObject.Type objectType = ObjectType;
			if (objectType == MapObject.Type.YardUnit)
			{
				return ByYard;
			}
			EntityCategory category = ((EntityData)base.Data).Category;
			if (category == EntityCategory.Decoration || category == EntityCategory.Farm || category == EntityCategory.Road)
			{
				return IgnoreSafety;
			}
			return null;
		}

		private static bool IgnoreSafety(MapObject _objectDragging, EntityData _entityDragging, GraphNode _nodeUnder)
		{
			return _nodeUnder.mapObject == _objectDragging || _nodeUnder.mapObject == null;
		}

		private static bool Yard(MapObject _objectDragging, EntityData _entityDragging, GraphNode _nodeUnder)
		{
			if (!_nodeUnder.mapObject)
			{
				return true;
			}
			return _nodeUnder.mapObject.data.Entity is EntityAnimal || _nodeUnder.mapObject == _objectDragging;
		}

		private static bool ByYard(MapObject _objectDragging, EntityData _entityDragging, GraphNode _nodeUnder)
		{
			if (_nodeUnder.mapObject == null)
			{
				return false;
			}
			EntityYard entityYard = _nodeUnder.mapObject.data.Entity as EntityYard;
			if (entityYard == null)
			{
				return false;
			}
			if (entityYard.UnitType != _entityDragging)
			{
				return false;
			}
			int value = FilterValues.GetValue(entityYard.EntityData, "max", -1);
			return value <= 0 || entityYard.Units.Count < value;
		}
	}
}

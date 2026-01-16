using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	[RequireComponent(typeof(MapObject))]
	public class ComponentMapObjectData : ComponentDataBase<ComponentMapObject, ComponentMapObjectSettings>
	{
		private class ClickableInfo
		{
			public readonly bool IsClickable;

			public readonly byte Priority;

			public ClickableInfo(bool _isClickable, byte _priorty)
			{
				IsClickable = _isClickable;
				Priority = _priorty;
			}
		}

		public bool FocusOnTap = true;

		public MapObject.Type ObjectType;

		public MapObject.AreaType AreaMethod;

		public bool UseSafety;

		public bool Storeable;

		public Vector3? CustomMapSize;

		private Func<MapObject, EntityData, GraphNode, bool> isNodeAvailable;

		public bool IsDynamic;

		private bool isFlipped;

		public bool AllowOtherPlayerClicks;

		private Dictionary<UnityEngine.Object, ClickableInfo> clickableMap;

		private bool isDraggable = true;

		private bool isFlippedDefault;

		public MapObject mapObject { get; private set; }

		public Vector3 MapSize
		{
			get
			{
				Vector3? customMapSize = CustomMapSize;
				Vector3 result = ((!customMapSize.HasValue) ? base.Settings.Size : customMapSize.Value);
				if (!IsFlipped)
				{
					return result;
				}
				return new Vector3(result.z, result.y, result.x);
			}
			set
			{
				if (base.Settings.Size == value)
				{
					CustomMapSize = null;
				}
				else
				{
					CustomMapSize = value;
				}
			}
		}

		public Func<MapObject, EntityData, GraphNode, bool> IsNodeAvailable
		{
			get
			{
				return isNodeAvailable;
			}
			set
			{
				isNodeAvailable = value;
				mapObject = GetComponent<MapObject>();
				if (mapObject != null)
				{
					mapObject.NodeIsAvailable = value;
				}
			}
		}

		public bool IsClickable { get; private set; }

		public bool IsFlipped
		{
			get
			{
				return isFlipped;
			}
			set
			{
				isFlipped = value;
				IsFlippedUpdate();
			}
		}

		public bool IsDraggable
		{
			get
			{
				return isDraggable;
			}
			set
			{
				isDraggable = value;
				IsDraggableUpdate();
			}
		}

		public bool GotEntrance
		{
			get
			{
				return base.Settings.SpecifyEntrance;
			}
		}

		public event Func<bool, bool> OnSelectFirst;

		public event Action<bool> OnSelectSecond;

		private void IsClickableUpdate()
		{
			if (clickableMap == null)
			{
				IsClickable = true;
			}
			else
			{
				IsClickable = true;
				byte b = 0;
				foreach (ClickableInfo value in clickableMap.Values)
				{
					if (value.Priority >= b)
					{
						b = value.Priority;
						IsClickable = value.IsClickable;
					}
				}
			}
			if (mapObject != null)
			{
				mapObject.IsClickable = IsClickable;
			}
		}

		public void SetFlipped(bool _isFlipped, bool _applyToMap = true)
		{
			isFlipped = _isFlipped;
			if (mapObject != null)
			{
				mapObject.SetFlipped(_isFlipped, _applyToMap);
			}
		}

		private void IsFlippedUpdate()
		{
			if (mapObject != null)
			{
				mapObject.IsFlipped = isFlipped;
			}
		}

		public void IsClickableSet(UnityEngine.Object _blocker, bool _isClickable, byte _priorty = 5)
		{
			if (clickableMap == null)
			{
				clickableMap = new Dictionary<UnityEngine.Object, ClickableInfo>();
			}
			clickableMap.Replace(_blocker, new ClickableInfo(_isClickable, _priorty));
			IsClickableUpdate();
		}

		public void IsClickableReset(UnityEngine.Object _blocker)
		{
			if (clickableMap != null)
			{
				clickableMap.Remove(_blocker);
				if (clickableMap.Count == 0)
				{
					clickableMap = null;
				}
				IsClickableUpdate();
			}
		}

		private void IsDraggableUpdate()
		{
			if (mapObject != null)
			{
				mapObject.Draggable = IsDraggable;
			}
		}

		public static Vector3 EntrancePosition(Vector3 _position, Vector3 _entrancePosition, bool _isFlipped)
		{
			return _position + ((!_isFlipped) ? _entrancePosition : new Vector3(_entrancePosition.z, _entrancePosition.y, _entrancePosition.x));
		}

		public Vector3 EntrancePosition()
		{
			return EntrancePosition(base.Entity.ViewObjectPosition, base.Settings.EntrancePosition, IsFlipped);
		}

		public Vector3 PreEntrancePosition()
		{
			return EntrancePosition(base.Entity.ViewObjectPosition, base.Settings.PreEntrancePosition, IsFlipped);
		}

		protected override void OnInit()
		{
			base.OnInit();
			IsClickable = true;
			ObjectType = base.Settings.ObjectType;
			AreaMethod = base.Settings.AreaMethod;
			UseSafety = base.Settings.UseSafety;
			Storeable = base.Settings.Storeable;
			if (base.Entity.IsDefault)
			{
				isFlippedDefault = EntitiesController.GetOriginalFlipped(base.Entity.ID);
				isFlipped = isFlippedDefault;
			}
		}

		public override void OnViewEnable(EntityView _viewObject)
		{
			base.OnViewEnable(_viewObject);
			mapObject = GetComponent<MapObject>();
			mapObject.data = this;
			mapObject.NodeIsAvailable = ((IsNodeAvailable != null) ? IsNodeAvailable : base.Settings.GetDragLogic());
			mapObject.Init();
			IsDraggableUpdate();
			IsClickableUpdate();
			IsFlippedUpdate();
		}

		public void OnObjectSelect()
		{
			if (FocusOnTap)
			{
				if (!IsDynamic)
				{
					GameCamera.instance.Show(mapObject);
				}
				else
				{
					GameCamera.instance.Follow(mapObject.transform);
				}
			}
			Pump();
			if (MapObject.onMapObjectSelect == null || !MapObject.onMapObjectSelect(mapObject))
			{
				return;
			}
			if (FocusOnTap)
			{
				SelectionHighlight.instance.ShowHighlight(mapObject, IsDynamic);
			}
			bool flag = base.Entity.Player.IsCurrent();
			if (!flag && !AllowOtherPlayerClicks)
			{
				return;
			}
			bool flag2 = false;
			if (this.OnSelectFirst != null)
			{
				Delegate[] invocationList = this.OnSelectFirst.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					flag2 |= (bool)invocationList[i].DynamicInvoke(flag);
				}
			}
			if (!flag2 && this.OnSelectSecond != null)
			{
				this.OnSelectSecond(flag);
			}
		}

		public void Pump()
		{
			if ((bool)mapObject)
			{
				mapObject.Pump();
			}
		}

		public void StartDisney(GameObject obj)
		{
			if ((bool)mapObject)
			{
				mapObject.StartDisney(obj);
			}
		}

		public void StopDisney(GameObject obj)
		{
			if ((bool)mapObject)
			{
				mapObject.StopDisney(obj);
			}
		}

		public void StartDisney()
		{
			if ((bool)mapObject)
			{
				mapObject.StartDisney();
			}
		}

		public void StopDisney()
		{
			if ((bool)mapObject)
			{
				mapObject.StopDisney();
			}
		}

		public override JsonObject Serialize()
		{
			Vector3? customMapSize = CustomMapSize;
			if (!customMapSize.HasValue && IsFlipped == isFlippedDefault)
			{
				return null;
			}
			JsonObject jsonObject = new JsonObject();
			Vector3? customMapSize2 = CustomMapSize;
			if (customMapSize2.HasValue)
			{
				jsonObject["x"] = CustomMapSize.Value.x;
				jsonObject["y"] = CustomMapSize.Value.y;
				jsonObject["z"] = CustomMapSize.Value.z;
			}
			if (isFlipped != isFlippedDefault)
			{
				jsonObject["f"] = isFlipped;
			}
			return jsonObject;
		}

		public override void Deserialize(JsonObject _data)
		{
			if (_data != null)
			{
				if (_data.ContainsKey("x"))
				{
					CustomMapSize = new Vector3(_data.Get("x", 0f), _data.Get("y", 0f), _data.Get("z", 0f));
				}
				IsFlipped = _data.Get("f", isFlippedDefault);
			}
		}
	}
}

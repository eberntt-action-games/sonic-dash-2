using UnityEngine;

namespace Foranj.SDK.Entities
{
	[RequireComponent(typeof(MapObject), typeof(BoxCollider))]
	public class ComponentMapObject : ComponentBase<ComponentMapObjectSettings, ComponentMapObjectData>
	{
		public override string NameShort()
		{
			return "MAP";
		}

		public override string NameFull()
		{
			return "Map Object";
		}

		public static Vector3? GetSize(EntityData _entity)
		{
			if (_entity == null)
			{
				return null;
			}
			ComponentMapObjectSettings settings = _entity.GetSettings<ComponentMapObjectSettings>();
			if (settings == null)
			{
				return null;
			}
			return settings.Size;
		}

		public static Vector3? GetSize(EntityBase _entity)
		{
			if (_entity == null)
			{
				return null;
			}
			return GetSize(_entity.EntityData);
		}

		public static Bounds? GetBounds(EntityData _entity, Vector3 _position, bool _isFlipped = false)
		{
			Vector3? size = GetSize(_entity);
			if (size.HasValue)
			{
				return new Bounds(_position, _isFlipped ? new Vector3(size.Value.z, size.Value.y, size.Value.x) : size.Value);
			}
			return null;
		}

		public static Bounds? GetBounds(EntityBase _entity, bool _isFlipped = false)
		{
			return GetBounds(_entity.EntityData, _entity.ViewObjectPosition, _isFlipped);
		}
	}
}

using UnityEngine;
using UnityEngine.EventSystems;

public interface IMapObject : IClickable, IEventSystemHandler
{
	GameObject gameObject { get; }

	Transform transform { get; }

	Vector3 Size { get; }

	bool IsClickable { get; }

	bool IsDynamic { get; }
}

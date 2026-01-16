using UnityEngine;

namespace Foranj.SDK.Road
{
	public abstract class RoadFlagBase : MonoBehaviour
	{
		protected Vector3 lastMousePosition;

		public Vector3 defaultPosition;

		public void OnEnable()
		{
			if (GameCamera.instance != null)
			{
				GameCamera.instance.onTryObjectDrag += Drag;
				GameCamera.instance.onDragEnd += EndDrag;
			}
		}

		public void OnDisable()
		{
			if (GameCamera.instance != null)
			{
				GameCamera.instance.onTryObjectDrag -= Drag;
				GameCamera.instance.onDragEnd -= EndDrag;
			}
		}

		private void EndDrag()
		{
		}

		protected abstract void Drag(ref Transform _draggedObject);

		public abstract void MoveToDefault();
	}
}

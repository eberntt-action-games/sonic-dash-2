using UnityEngine;
using UnityEngine.EventSystems;

namespace Foranj.SDK.Fences
{
	public class FenceView : MonoBehaviour, IMapObject, IClickable, IEventSystemHandler
	{
		[SerializeField]
		private Sprite Door;

		[SerializeField]
		private Sprite Fence;

		public FenceTile Tile;

		private static Vector3 size = new Vector3(0.5f, 0f, 0.5f);

		public Vector3 Size
		{
			get
			{
				return size;
			}
		}

		public bool IsClickable
		{
			get
			{
				return true;
			}
		}

		public bool IsDynamic
		{
			get
			{
				return false;
			}
		}

		GameObject IMapObject.gameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		Transform IMapObject.transform
		{
			get
			{
				return base.transform;
			}
		}

		private void OnTap()
		{
			HouseFenceBuilder.Instance.OnClick(this);
		}

		public bool SetDoor()
		{
			if (Door != null)
			{
				GetComponentInChildren<SpriteRenderer>().sprite = Door;
				return true;
			}
			return false;
		}

		public void SetFence()
		{
			if (Fence != null)
			{
				GetComponentInChildren<SpriteRenderer>().sprite = Fence;
			}
		}

		public void Set()
		{
			MapSimple.Instance.ObjectPut(this, (Vector3)Tile.Node.position, -1);
		}

		private void OnDestroy()
		{
			MapSimple.Instance.ObjectRemove(this);
		}

		void IClickable.OnTap()
		{
			OnTap();
		}
	}
}

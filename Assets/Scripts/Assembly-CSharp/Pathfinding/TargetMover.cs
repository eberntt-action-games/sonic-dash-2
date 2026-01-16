using UnityEngine;

namespace Pathfinding
{
	public class TargetMover : MonoBehaviour
	{
		public LayerMask mask;

		public Transform target;

		private AIPath[] ais2;

		public bool onlyOnDoubleClick;

		private Camera cam;

		public void Start()
		{
			cam = Camera.main;
			ais2 = Object.FindObjectsOfType(typeof(AIPath)) as AIPath[];
		}

		public void OnGUI()
		{
			if (onlyOnDoubleClick && cam != null && Event.current.type == EventType.MouseDown && Event.current.clickCount == 2)
			{
				UpdateTargetPosition();
			}
		}

		private void Update()
		{
			if (!onlyOnDoubleClick && cam != null)
			{
				UpdateTargetPosition();
			}
		}

		public void UpdateTargetPosition()
		{
			RaycastHit hitInfo;
			if (!Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out hitInfo, float.PositiveInfinity, mask) || !(hitInfo.point != target.position))
			{
				return;
			}
			target.position = hitInfo.point;
			if (ais2 == null || !onlyOnDoubleClick)
			{
				return;
			}
			for (int i = 0; i < ais2.Length; i++)
			{
				if (ais2[i] != null)
				{
					ais2[i].SearchPath();
				}
			}
		}
	}
}

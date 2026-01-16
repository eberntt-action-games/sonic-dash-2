using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.Tools
{
	public static class Helper
	{
		public static void SetActiveGameObjects(IList<GameObject> objects, bool active)
		{
			foreach (GameObject @object in objects)
			{
				if (@object.activeSelf != active)
				{
					@object.SetActive(active);
				}
			}
		}

		public static void DestroyChildsOfGameObject<T>(GameObject go) where T : MonoBehaviour
		{
			T[] componentsInChildren = go.GetComponentsInChildren<T>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Object.Destroy(componentsInChildren[i].gameObject);
			}
		}
	}
}

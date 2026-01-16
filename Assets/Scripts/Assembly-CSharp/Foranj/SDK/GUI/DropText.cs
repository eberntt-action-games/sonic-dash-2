using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Foranj.SDK.GUI
{
	public class DropText : MonoBehaviour
	{
		[SerializeField]
		private Text dropText;

		private GameObject anchorGameObject;

		private Vector3 randomOffset;

		private const float RANDOM_OFFSET = 20f;

		private static Stack<DropText> dropTextPool;

		public static DropText Instantiate(DropText dropTextPrefab)
		{
			if (dropTextPool == null || dropTextPool.Pop() == null)
			{
				return Object.Instantiate(dropTextPrefab);
			}
			return dropTextPool.Pop();
		}

		public void Initialize(string text, GameObject go)
		{
			if (go != null)
			{
				dropText.text = text;
				anchorGameObject = go;
				randomOffset = new Vector3(Random.Range(-20f, 20f), Random.Range(-20f, 20f), 0f);
				if (anchorGameObject.layer == 5)
				{
					base.transform.localPosition = randomOffset;
				}
			}
			else
			{
				Destroy();
			}
		}

		public void Destroy()
		{
			if (dropTextPool == null)
			{
				dropTextPool = new Stack<DropText>();
			}
			dropText.gameObject.SetActive(false);
			dropTextPool.Push(this);
		}

		private void LateUpdate()
		{
			if (anchorGameObject != null && anchorGameObject.layer != 5)
			{
				base.transform.position = randomOffset + Camera.main.WorldToScreenPoint(anchorGameObject.transform.position);
			}
		}
	}
}

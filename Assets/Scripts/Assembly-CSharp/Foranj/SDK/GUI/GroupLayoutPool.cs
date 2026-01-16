using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Foranj.SDK.GUI
{
	public class GroupLayoutPool : MonoBehaviour
	{
		[SerializeField]
		private LayoutElement elementPrefab;

		private Stack<LayoutElement> m_stack;

		private List<LayoutElement> activeElements;

		private Stack<LayoutElement> ElementsStack
		{
			get
			{
				if (m_stack == null)
				{
					m_stack = new Stack<LayoutElement>();
				}
				return m_stack;
			}
		}

		private void Awake()
		{
			if (activeElements == null)
			{
				activeElements = new List<LayoutElement>();
			}
			if (elementPrefab != null && elementPrefab.transform.parent == base.transform)
			{
				DestroyElement(elementPrefab);
			}
		}

		public LayoutElement InstantiateElement(bool gameObjActive = true)
		{
			LayoutElement layoutElement;
			if (ElementsStack.Count > 0)
			{
				layoutElement = ElementsStack.Pop();
			}
			else
			{
				layoutElement = Object.Instantiate(elementPrefab);
				layoutElement.transform.SetParent(base.transform, true);
			}
			if (activeElements == null)
			{
				activeElements = new List<LayoutElement>();
			}
			activeElements.Add(layoutElement);
			layoutElement.transform.SetAsLastSibling();
			layoutElement.transform.localScale = Vector3.one;
			layoutElement.transform.localRotation = Quaternion.identity;
			GUIItem component = layoutElement.GetComponent<GUIItem>();
			if (component != null)
			{
				component.index = activeElements.Count - 1;
			}
			layoutElement.gameObject.SetActive(gameObjActive);
			return layoutElement;
		}

		public void DestroyElement(LayoutElement element)
		{
			ElementsStack.Push(element);
			activeElements.Remove(element);
			element.gameObject.SetActive(false);
		}

		public LayoutElement getElement(int pNo, bool recreate = false, bool gameObjActive = true)
		{
			if (activeElements.Count > pNo)
			{
				return activeElements[pNo];
			}
			if (recreate)
			{
				return InstantiateElement(gameObjActive);
			}
			return null;
		}

		public void Clear()
		{
			if (activeElements != null)
			{
				while (activeElements.Count > 0)
				{
					DestroyElement(activeElements[0]);
				}
			}
		}
	}
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Foranj.SDK.GUI
{
	[RequireComponent(typeof(Image))]
	public class WindowBackground : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public delegate void MapClickHandler(Vector2 worldPoint);

		private Image backImage;

		private static Color shadow = Color.white;

		private static Color transparent = new Color(0f, 0f, 0f, 0f);

		private TweenAlpha alphaTweener;

		public static WindowBackground Instance { get; private set; }

		public event MapClickHandler MapClick;

		private void Awake()
		{
			if (Instance == null)
			{
				Instance = this;
				backImage = GetComponent<Image>();
			}
			alphaTweener = GetComponent<TweenAlpha>();
			alphaTweener.duration = 0.2f;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (!GUIManager.Instance.GetWindow<UIRoadEditInterface>().IsOpened)
			{
				if (GUIManager.Instance.AnyWindowsOpened())
				{
					GUIManager.Instance.CloseAllWindows();
					Close();
				}
			}
			else
			{
				this.MapClick(eventData.position);
			}
		}

		public void Show(RectTransform windowTransform, bool black)
		{
			if (!base.gameObject.activeInHierarchy)
			{
				base.gameObject.SetActive(true);
				alphaTweener.ResetToBeginning();
			}
			backImage.enabled = true;
			backImage.color = ((!black) ? transparent : shadow);
			alphaTweener.onFinished = null;
			alphaTweener.PlayForward();
			Instance.transform.SetParent(windowTransform.parent);
			Instance.transform.SetSiblingIndex(windowTransform.GetSiblingIndex() - 1);
		}

		public static void Show(bool show, WindowBase window)
		{
			if (!show)
			{
				Close();
				return;
			}
			if (Instance == null)
			{
				WindowBackground[] componentsInChildren = GUIManager.Instance.gameObject.GetComponentsInChildren<WindowBackground>(true);
				if (componentsInChildren == null || componentsInChildren.Length <= 0)
				{
					return;
				}
				Instance = componentsInChildren[0];
				Instance.backImage = Instance.gameObject.GetComponent<Image>();
			}
			RectTransform windowTransform = window.transform as RectTransform;
			Instance.Show(windowTransform, true);
		}

		public static void ShowTransparent(WindowBase window)
		{
			if (Instance == null)
			{
				WindowBackground[] componentsInChildren = GUIManager.Instance.gameObject.GetComponentsInChildren<WindowBackground>(true);
				if (componentsInChildren == null || componentsInChildren.Length <= 0)
				{
					return;
				}
				Instance = componentsInChildren[0];
				Instance.backImage = Instance.gameObject.GetComponent<Image>();
			}
			RectTransform windowTransform = window.transform as RectTransform;
			Instance.Show(windowTransform, false);
		}

		public static void Show(bool show, MenuBase menu)
		{
			if (!show)
			{
				Close();
				return;
			}
			if (Instance == null)
			{
				WindowBackground[] componentsInChildren = GUIManager.Instance.gameObject.GetComponentsInChildren<WindowBackground>(true);
				if (componentsInChildren == null || componentsInChildren.Length <= 0)
				{
					return;
				}
				Instance = componentsInChildren[0];
				Instance.backImage = Instance.gameObject.GetComponent<Image>();
			}
			RectTransform windowTransform = menu.transform as RectTransform;
			Instance.Show(windowTransform, false);
		}

		public static void Close()
		{
			if (Instance == null)
			{
				WindowBackground[] componentsInChildren = GUIManager.Instance.gameObject.GetComponentsInChildren<WindowBackground>(true);
				if (componentsInChildren == null || componentsInChildren.Length <= 0)
				{
					return;
				}
				Instance = componentsInChildren[0];
				Instance.backImage = Instance.gameObject.GetComponent<Image>();
			}
			Instance.alphaTweener.onFinished = new List<EventDelegate>
			{
				new EventDelegate(delegate
				{
					Instance.backImage.enabled = false;
					Instance.backImage.color = transparent;
				})
			};
			Instance.alphaTweener.PlayReverse();
		}
	}
}

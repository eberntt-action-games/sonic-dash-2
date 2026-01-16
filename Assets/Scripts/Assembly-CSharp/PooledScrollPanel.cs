using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PooledScrollPanel : MonoBehaviour
{
	private class ItemLink
	{
		public object Data;

		public IPooledScrollPanelItem Visual;
	}

	public GameObject ElementPrefab;

	[SerializeField]
	[HideInInspector]
	private bool IsAsset;

	public ScrollRect Scroller;

	[Tooltip("Паузы между показами элементов в секундах. Отрицательные значения - моментальный показ")]
	public float ShowTimeout = -1f;

	public Vector2 ViewSizeOffsets = Vector2.zero;

	private List<ItemLink> elements = new List<ItemLink>();

	private Stack<IPooledScrollPanelItem> prefabsPool = new Stack<IPooledScrollPanelItem>();

	private RectTransform contentRectTransform;

	private RectTransform viewTransform;

	private float elementHeight;

	private float contentHeight;

	private Vector2 bounds;

	private WaitForSeconds timeoutRoutine;

	private float offset;

	private int top = -1;

	private int bottom = -1;

	private List<int> showElements = new List<int>();

	private Coroutine showingCoroutine;

	private float viewHeight
	{
		get
		{
			return viewTransform.rect.height;
		}
	}

	private float contentHeightKoef
	{
		get
		{
			return contentHeight - viewTransform.rect.height;
		}
	}

	public event Action<IPooledScrollPanelItem> OnItemShow;

	public event Action<IPooledScrollPanelItem> OnItemHide;

	private void Awake()
	{
		contentRectTransform = Scroller.content;
		viewTransform = (RectTransform)((!(Scroller.viewport != null)) ? Scroller.transform : Scroller.viewport.transform);
		RectTransform rectTransform = (RectTransform)ElementPrefab.transform;
		elementHeight = rectTransform.rect.height;
		offset = rectTransform.pivot.y;
		timeoutRoutine = ((!(ShowTimeout > 0f)) ? null : new WaitForSeconds(ShowTimeout));
		bounds = new Vector3(0f, viewHeight);
		if (!IsAsset)
		{
			ElementPrefab.gameObject.SetActive(false);
			prefabsPool.Push(ElementPrefab.GetComponent<IPooledScrollPanelItem>());
		}
	}

	private void OnEnable()
	{
		Scroller.onValueChanged.AddListener(OnViewMove);
	}

	private void OnDisable()
	{
		showingCoroutine = null;
		Scroller.onValueChanged.RemoveListener(OnViewMove);
	}

	private void OnViewMove(Vector2 _newPos)
	{
		float num = (1f - _newPos.y) * contentHeightKoef;
		bounds = new Vector3(num, num + viewHeight);
		CheckVisibility();
	}

	private void AddNoCheck(object _data)
	{
		elements.Add(new ItemLink
		{
			Data = _data
		});
		contentHeight = (float)elements.Count * elementHeight;
		contentRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);
	}

	public void Add(object _data)
	{
		AddNoCheck(_data);
		CheckVisibility();
	}

	public void Remove(object _data)
	{
		for (int num = elements.Count - 1; num >= 0; num--)
		{
			if (elements[num].Data == _data)
			{
				Push(num);
				for (int num2 = showElements.Count - 1; num2 >= 0; num2--)
				{
					if (showElements[num2] > num)
					{
						showElements[num2]--;
					}
				}
				elements.RemoveAt(num);
				top = -1;
				bottom = -1;
				CheckVisibility();
				break;
			}
		}
	}

	public void Set<T>(IList<T> _data, bool _resetScroll = true) where T : class
	{
		Clear();
		for (int i = 0; i < _data.Count; i++)
		{
			AddNoCheck(_data[i]);
		}
		if (_resetScroll)
		{
			ScrollTo(0);
		}
		else
		{
			CheckVisibility();
		}
	}

	public void ScrollTo<T>(Func<T, bool> _match) where T : class
	{
		for (int i = 0; i < elements.Count; i++)
		{
			if (_match(elements[i].Data as T))
			{
				ScrollTo(i);
				break;
			}
		}
	}

	public void ScrollTo<T>(T _element) where T : class
	{
		for (int i = 0; i < elements.Count; i++)
		{
			if (elements[i].Data == _element)
			{
				ScrollTo(i);
				break;
			}
		}
	}

	public void ScrollTo(int _index)
	{
		contentRectTransform.localPosition = contentRectTransform.localPosition.SetY(elementHeight * (float)_index);
		OnViewMove(new Vector2(0f, 1f - contentRectTransform.localPosition.y / contentHeight));
		Scroller.velocity = Vector2.zero;
		CheckVisibility();
	}

	public IPooledScrollPanelItem Find(Func<object, bool> _match, bool _forced = false)
	{
		for (int i = 0; i < elements.Count; i++)
		{
			ItemLink itemLink = elements[i];
			if (!_match(itemLink.Data))
			{
				continue;
			}
			if (itemLink.Visual != null)
			{
				if (_forced)
				{
					ScrollTo(i);
				}
				return itemLink.Visual;
			}
			if (_forced)
			{
				ScrollTo(i);
				Show(i);
				return itemLink.Visual;
			}
		}
		return null;
	}

	public void Clear()
	{
		showElements.Clear();
		for (int num = elements.Count - 1; num >= 0; num--)
		{
			Push(num);
		}
		elements.Clear();
		top = -1;
		bottom = -1;
	}

	private void CheckVisibility()
	{
		int num = Mathf.Clamp(Mathf.FloorToInt(bounds.x / elementHeight + ViewSizeOffsets.x), 0, elements.Count - 1);
		int num2 = Mathf.Clamp(Mathf.FloorToInt(bounds.y / elementHeight + ViewSizeOffsets.y), 0, elements.Count - 1);
		if (num == top && num2 == bottom)
		{
			return;
		}
		for (int i = top; i < num; i++)
		{
			Push(i);
		}
		for (int num3 = bottom; num3 > num2; num3--)
		{
			Push(num3);
		}
		if (elements.Count > 0)
		{
			for (int j = num; j <= num2; j++)
			{
				ItemLink itemLink = elements[j];
				if (itemLink.Visual != null)
				{
					continue;
				}
				if (ShowTimeout >= 0f)
				{
					if (!showElements.Contains(j))
					{
						showElements.Add(j);
						if (showingCoroutine == null)
						{
							showingCoroutine = StartCoroutine(Shower());
						}
					}
				}
				else
				{
					Show(j);
				}
			}
		}
		top = num;
		bottom = num2;
	}

	private IEnumerator Shower()
	{
		while (showElements.Count > 0)
		{
			Show(showElements[0]);
			showElements.RemoveAt(0);
			yield return timeoutRoutine;
		}
		showingCoroutine = null;
	}

	private IPooledScrollPanelItem Show(int _index)
	{
		ItemLink itemLink = elements[_index];
		if (itemLink.Visual != null)
		{
			return itemLink.Visual;
		}
		IPooledScrollPanelItem pooledScrollPanelItem = (itemLink.Visual = Pop());
		pooledScrollPanelItem.Data = itemLink.Data;
		pooledScrollPanelItem.transform.localPosition = new Vector3(0f, ((float)(-_index) + offset - 1f) * elementHeight, 0f);
		pooledScrollPanelItem.OnShow();
		if (this.OnItemShow != null)
		{
			this.OnItemShow(pooledScrollPanelItem);
		}
		itemLink.Data = pooledScrollPanelItem.Data;
		return pooledScrollPanelItem;
	}

	private IPooledScrollPanelItem Pop()
	{
		IPooledScrollPanelItem pooledScrollPanelItem;
		if (prefabsPool.Count == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(ElementPrefab.gameObject);
			gameObject.transform.SetParent(contentRectTransform, false);
			pooledScrollPanelItem = gameObject.GetComponent<IPooledScrollPanelItem>();
		}
		else
		{
			pooledScrollPanelItem = prefabsPool.Pop();
		}
		pooledScrollPanelItem.gameObject.SetActive(true);
		return pooledScrollPanelItem;
	}

	private void Push(int _index)
	{
		if ((uint)_index >= elements.Count)
		{
			return;
		}
		showElements.Remove(_index);
		ItemLink itemLink = elements[_index];
		IPooledScrollPanelItem visual = itemLink.Visual;
		if (visual != null)
		{
			prefabsPool.Push(visual);
			visual.OnHide();
			if (this.OnItemHide != null)
			{
				this.OnItemHide(visual);
			}
			visual.Data = null;
			visual.gameObject.SetActive(false);
			itemLink.Visual = null;
		}
	}
}

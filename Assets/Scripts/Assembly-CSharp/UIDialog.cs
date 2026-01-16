using System;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIDialog : WindowBase
{
	public abstract class Data
	{
	}

	[Serializable]
	public class TypeLink
	{
		[TypeSerialisedFilter(typeof(Data), false)]
		public TypeSerialized DataType;

		public UIDialogPart Prefab;

		public TypeLink(Type _type, UIDialogPart _prefab)
		{
			DataType = _type;
			Prefab = _prefab;
		}
	}

	public class ButtonDefault : UIDialogButton.Data
	{
		public ButtonDefault(string _text, Action _onPressed = null, bool _callOnClose = false, Item _itemDisplay = null)
			: base(_text, _onPressed, _callOnClose, _itemDisplay)
		{
		}
	}

	public class ButtonBlue : UIDialogButton.Data
	{
		public ButtonBlue(string _text, Action _onPressed = null, bool _callOnClose = false, Item _itemDisplay = null)
			: base(_text, _onPressed, _callOnClose, _itemDisplay)
		{
		}
	}

	public class ButtonRed : UIDialogButton.Data
	{
		public ButtonRed(string _text, Action _onPressed = null, bool _callOnClose = false, Item _itemDisplay = null)
			: base(_text, _onPressed, _callOnClose, _itemDisplay)
		{
		}
	}

	public class ButtonConfirm : UIDialogButton.Data
	{
		public ButtonConfirm(Action _onPressed = null, bool _callOnClose = false, Item _itemDisplay = null)
			: base(null, _onPressed, _callOnClose, _itemDisplay)
		{
		}
	}

	public class TextInput : Data
	{
		public string backgroundText;

		public Action<string> onChange;

		public TextInput(string _backgroundText, Action<string> _onChange)
		{
			backgroundText = _backgroundText;
			onChange = _onChange;
		}
	}

	public class ItemList : Data
	{
		public string Message;

		public IList<Item> Items;

		public ItemList(IList<Item> _items, string _message = null)
		{
			Items = _items;
			Message = _message;
		}
	}

	public class ItemListBuy : ItemList
	{
		public ItemListBuy(IList<Item> _items, string _message = null)
			: base(_items, _message)
		{
		}
	}

	public class Progressbar : Data
	{
		public Sprite Icon;

		public int Current;

		public int Max;

		public Progressbar(int _current, int _max, Sprite _icon = null, string _tag = null)
		{
			Current = _current;
			Max = _max;
			Icon = _icon;
		}
	}

	public class StorageProgressbar : Progressbar
	{
		public int Addition;

		public StorageProgressbar(int _current, int _max, int _addition, Sprite _icon = null)
			: base(_current, _max, _icon)
		{
			Addition = _addition;
		}
	}

	public class TimerProgressbar : Progressbar
	{
		public Action OnSpeedup;

		public Action OnTimerReached;

		public long TargetTime;

		public string TimeTag;

		public TimerProgressbar(long _targetTime, int _length, Action _onTimerReached, Action _onSpeedup = null, Sprite _icon = null, string _timeTag = null)
			: base((int)(Clocks.time - _targetTime + _length), _length, _icon, _timeTag)
		{
			TargetTime = _targetTime;
			OnTimerReached = _onTimerReached;
			OnSpeedup = _onSpeedup;
			TimeTag = _timeTag;
		}
	}

	public class Label : Data
	{
		public string Text;

		public Label(string _text)
		{
			Text = _text;
		}
	}

	public class VideoButton : Data
	{
		public Item RecievedItem;

		public Action OnWatched;

		public VideoButton(Item _recievedItem, Action _onWatched = null)
		{
			RecievedItem = _recievedItem;
			OnWatched = _onWatched;
		}
	}

	[SerializeField]
	private Text titleText;

	[SerializeField]
	private Transform elementPanel;

	[SerializeField]
	private Transform buttonPanel;

	[SerializeField]
	private TypeLink[] links = new TypeLink[0];

	[SerializeField]
	private List<TypeLink> existing = new List<TypeLink>();

	private List<TypeLink> pool = new List<TypeLink>();

	[SerializeField]
	private Button closeButton;

	private Action onClose;

	protected override void Awake()
	{
		base.Awake();
		closeButton.onClick.AddListener(base.Close);
	}

	private void PushEverything()
	{
		foreach (TypeLink item in existing)
		{
			item.Prefab.gameObject.SetActive(false);
		}
		pool.AddRange(existing);
		existing.Clear();
	}

	private UIDialogPart Pull(Data _data)
	{
		Type type = _data.GetType();
		int num = 0;
		UIDialogPart uIDialogPart;
		while (true)
		{
			TypeLink typeLink;
			if (num < pool.Count)
			{
				typeLink = pool[num];
				if (typeLink.DataType.Type == type)
				{
					uIDialogPart = typeLink.Prefab;
					uIDialogPart.transform.SetAsLastSibling();
					uIDialogPart.gameObject.SetActive(true);
					existing.Add(typeLink);
					pool.RemoveAt(num);
					break;
				}
				num++;
				continue;
			}
			typeLink = links[links.IndexOf((TypeLink t) => t.DataType.Type == type)];
			uIDialogPart = UnityEngine.Object.Instantiate(typeLink.Prefab.gameObject).GetComponent<UIDialogPart>();
			uIDialogPart.transform.SetParent((!(_data is UIDialogButton.Data)) ? elementPanel : buttonPanel, false);
			uIDialogPart.gameObject.SetActive(true);
			existing.Add(new TypeLink(type, uIDialogPart));
			break;
		}
		uIDialogPart.Init(this, _data, ref onClose);
		return uIDialogPart;
	}

	public void Init(string _title, IList<Data> _elements)
	{
		PushEverything();
		titleText.text = _title;
		foreach (Data _element in _elements)
		{
			Pull(_element);
		}
		Open();
	}

	public UnityAction ExecuteAndClose(Action _event)
	{
		return delegate
		{
			onClose = null;
			Close();
			_event.Execute();
		};
	}

	public override void OnClose()
	{
		onClose.Execute();
		onClose = null;
	}

	public static void Show(string _title, Action _onCancel, params Data[] _data)
	{
		UIDialog window = GUIManager.Instance.GetWindow<UIDialog>();
		window.onClose = _onCancel;
		window.Init(_title, _data);
	}

	public static void Show(string _title, params Data[] _data)
	{
		Show(_title, null, _data);
	}

	public static void Show(string _title, string _dialog, string _topDialog, IList<Item> _items, params UIDialogButton.Data[] _buttons)
	{
		UIDialog window = GUIManager.Instance.GetWindow<UIDialog>();
		List<Data> list = new List<Data>(2 + _buttons.Length);
		if (!string.IsNullOrEmpty(_topDialog))
		{
			list.Add(new Label(_topDialog));
		}
		if (!string.IsNullOrEmpty(_dialog) || (_items != null && _items.Count > 0))
		{
			list.Add(new ItemList(_items, _dialog));
		}
		foreach (UIDialogButton.Data item in _buttons)
		{
			list.Add(item);
		}
		window.Init(_title, list);
	}

	public static void Show(string _title, string _dialog, params UIDialogButton.Data[] _buttons)
	{
		Show(_title, _dialog, null, null, _buttons);
	}

	public static void Show(string _title, string _dialog, IList<Item> _items, params UIDialogButton.Data[] _buttons)
	{
		Show(_title, _dialog, null, _items, _buttons);
	}

	public static void ShowQueued(string _title, params Data[] _data)
	{
		GUIManager.Instance.CallInQueue(delegate
		{
			Show(_title, null, _data);
		});
	}

	public static void ShowQueued(string _title, string _dialog, params UIDialogButton.Data[] _buttons)
	{
		GUIManager.Instance.CallInQueue(delegate
		{
			Show(_title, _dialog, _buttons);
		});
	}

	public static void ShowQueued(string _title, string _dialog, IList<Item> _items, params UIDialogButton.Data[] _buttons)
	{
		GUIManager.Instance.CallInQueue(delegate
		{
			Show(_title, _dialog, _items, _buttons);
		});
	}

	public static void ShowQueued(string _title, string _dialog, string _topDialog, IList<Item> _items, params UIDialogButton.Data[] _buttons)
	{
		GUIManager.Instance.CallInQueue(delegate
		{
			Show(_title, _dialog, _topDialog, _items, _buttons);
		});
	}
}

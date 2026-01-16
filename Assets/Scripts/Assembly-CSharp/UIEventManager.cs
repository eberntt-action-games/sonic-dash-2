using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;

public class UIEventManager
{
	public delegate void MobMenuDragOverAct(byte mobId);

	public delegate void MobMenuDragEndAct();

	public delegate void ReciepeDragOverAct(int itemId);

	public delegate void ReciepeDragEndAct(int _itemID, bool _isCanceled);

	public delegate void DeckOrdersHandler(int orderIndex);

	public delegate void UnitOrdersHandler(int unitIndex);

	public static MobMenuDragOverAct onMobMenuDragStart;

	public static MobMenuDragEndAct onMobMenuDragEnd;

	public static ReciepeDragOverAct onReciepeDragStart;

	public static ReciepeDragEndAct onReciepeDragEnd;

	public static ReciepeDragEndAct onAfterReciepeDragEnd;

	public static Action<EntityBase> OnProducerDragStart;

	private static List<object> uiBlockers;

	public static DeckOrdersHandler onDeckOrderAppear;

	public static DeckOrdersHandler onDeckOrderComplete;

	public static UnitOrdersHandler onUnitOrderAppear;

	public static UnitOrdersHandler onUnitOrderComplete;

	public static UnitOrdersHandler onUnitOrderEnded;

	public static bool IsUIHidden
	{
		get
		{
			return uiBlockers.Count > 0;
		}
	}

	public static event Action<bool> OnUIVisibilityChanged;

	static UIEventManager()
	{
		uiBlockers = new List<object>();
		Player.OnLoaded += delegate
		{
			bool isUIHidden = IsUIHidden;
			uiBlockers.Clear();
			if (isUIHidden != IsUIHidden)
			{
				UIEventManager.OnUIVisibilityChanged.Execute(!IsUIHidden);
			}
		};
	}

	public static void SetUIHidden(bool _isHidden, object _object = null)
	{
		if (_object == null)
		{
			_object = GameCamera.instance;
		}
		bool isUIHidden = IsUIHidden;
		if (_isHidden)
		{
			((IList<object>)uiBlockers).AddOnce(_object);
		}
		else
		{
			uiBlockers.Remove(_object);
		}
		if (isUIHidden != IsUIHidden)
		{
			UIEventManager.OnUIVisibilityChanged.Execute(!IsUIHidden);
		}
	}

	public static void ClearAll()
	{
		onMobMenuDragStart = Clear(onMobMenuDragStart) as MobMenuDragOverAct;
	}

	private static Delegate Clear(Delegate _delegate)
	{
		if ((object)_delegate == null)
		{
			return null;
		}
		Delegate[] invocationList = _delegate.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			if (invocationList[i].Target.Equals("null"))
			{
				_delegate = Delegate.Remove(_delegate, invocationList[i]);
			}
		}
		return _delegate;
	}
}

using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuBase : GUIElement<MenuBase>, IDeselectHandler, IEventSystemHandler
{
	public bool IsOpened
	{
		get
		{
			return base.gameObject.activeSelf;
		}
	}

	protected virtual void Awake()
	{
	}

	public virtual void Open()
	{
		MarkOpened();
		base.gameObject.SetActive(true);
		WindowBackground.Show(true, this);
	}

	public virtual void Close()
	{
		base.gameObject.SetActive(false);
		WindowBackground.Show(false, this);
		MarkClosed();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		Debug.Log("Click!!!");
	}
}

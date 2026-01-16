using System.Collections;
using Foranj.SDK.Entities;
using UnityEngine;
using UnityEngine.EventSystems;

public class InStorageButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler, IEventSystemHandler
{
	private EnhancedButton button;

	private Transform draggedObj;

	public static bool imWork;

	private Canvas myCanvas;

	private void Awake()
	{
		button = GetComponent<EnhancedButton>();
		myCanvas = UIMainInterface.MainInterface.myCanvas;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		draggedObj = UIMainInterface.MainInterface.draggedObject;
		if ((bool)button)
		{
			button.OnHover(true, eventData);
		}
		imWork = true;
		StartCoroutine(WaitMouseUP());
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if ((bool)button)
		{
			button.OnHover(false, eventData);
		}
		draggedObj = null;
		imWork = false;
	}

	private IEnumerator WaitMouseUP()
	{
		while (Input.GetMouseButton(0))
		{
			yield return null;
		}
		OnPointerUp();
	}

	public void OnPointerUp(PointerEventData eventData = null)
	{
		imWork = false;
		if (draggedObj == null)
		{
			UIMainInterface.MainInterface.ShowHouseButton(false);
			return;
		}
		EntityView component = draggedObj.GetComponent<EntityView>();
		if (component == null)
		{
			UIMainInterface.MainInterface.ShowHouseButton(false);
			return;
		}
		EntityBase entity = component.Entity;
		PointerUp(entity);
	}

	public virtual void PointerUp(EntityBase entity)
	{
		UIMoveBuildingsInStorage.Show(entity);
	}
}

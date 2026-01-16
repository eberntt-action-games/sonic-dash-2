using System;
using UnityEngine.EventSystems;

public class DropPanelItem : ItemPrefab, IPointerClickHandler, IEventSystemHandler
{
	private Action onClick;

	private void OnEnable()
	{
		PlayAnimation(true);
	}

	private void OnDisable()
	{
		onClick = null;
	}

	public void Init(int id, int count, Action click)
	{
		onClick = click;
		Init(id, (count <= 0) ? string.Empty : ("x" + count));
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		onClick.Execute();
		PlayAnimation(false);
	}

	private void PlayAnimation(bool active)
	{
		base.gameObject.SetActive(active);
	}
}

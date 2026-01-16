using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QuitButton : Button
{
	public GameObject window;

	public override void OnPointerClick(PointerEventData eventData)
	{
		window.GetComponent<WindowBase>().Open();
	}
}

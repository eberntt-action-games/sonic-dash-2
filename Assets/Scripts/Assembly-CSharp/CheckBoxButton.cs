using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CheckBoxButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private Image checkImage;

	public Action<bool> OnActiveChanged;

	public bool Active
	{
		get
		{
			return checkImage.enabled;
		}
		set
		{
			checkImage.enabled = value;
			OnActiveChanged.Execute(value);
		}
	}

	public void OnPointerClick(PointerEventData data)
	{
		Active = !Active;
	}
}

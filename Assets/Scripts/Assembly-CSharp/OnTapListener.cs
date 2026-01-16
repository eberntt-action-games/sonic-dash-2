using UnityEngine;
using UnityEngine.EventSystems;

public class OnTapListener : MonoBehaviour, IClickable, IEventSystemHandler
{
	public delegate void EventHandler();

	public EventHandler onTap;

	public void OnTap()
	{
		if (onTap != null)
		{
			onTap();
		}
	}
}

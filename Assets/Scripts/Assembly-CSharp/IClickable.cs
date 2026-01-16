using UnityEngine.EventSystems;

public interface IClickable : IEventSystemHandler
{
	void OnTap();
}

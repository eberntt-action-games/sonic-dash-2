using UnityEngine;
using UnityEngine.EventSystems;

public class TapPasser : MonoBehaviour, IClickable, IEventSystemHandler
{
	public MonoBehaviour Target;

	private void OnValidate()
	{
		if (!(Target is IClickable))
		{
			IClickable component = Target.gameObject.GetComponent<IClickable>();
			if (component != null)
			{
				Target = component as MonoBehaviour;
			}
		}
	}

	public void OnTap()
	{
		if (Target != null)
		{
			((IClickable)Target).OnTap();
		}
	}
}

using UnityEngine;

public class EntityModeSwitcherArea : MonoBehaviour
{
	public EntityModeSwitcher Switcher;

	public Area Area;

	private void OnEnable()
	{
		if (Area != null)
		{
			Area.OnUnlocked += OnUnlock;
		}
	}

	private void OnDisable()
	{
		if (Area != null)
		{
			Area.OnUnlocked -= OnUnlock;
		}
	}

	private void OnUnlock(bool _b)
	{
		Switcher.Mode = (_b ? 1 : 0);
	}
}

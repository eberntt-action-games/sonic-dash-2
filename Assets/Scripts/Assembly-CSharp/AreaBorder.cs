using UnityEngine;

[SelectionBase]
public class AreaBorder : MonoBehaviour
{
	public enum ShowMode
	{
		ShowWhenClosed = 0,
		ShowWhenOpenable = 1
	}

	public Area[] Dependencies = new Area[0];

	public ShowMode Mode;

	private void Awake()
	{
		if (Dependencies == null)
		{
			return;
		}
		for (int num = Dependencies.Length - 1; num >= 0; num--)
		{
			if (Dependencies[num] != null)
			{
				Dependencies[num].OnUnlocked += Check;
			}
		}
	}

	private void OnDestroy()
	{
		if (Dependencies == null)
		{
			return;
		}
		for (int num = Dependencies.Length - 1; num >= 0; num--)
		{
			if (Dependencies[num] != null)
			{
				Dependencies[num].OnUnlocked -= Check;
			}
		}
	}

	private void Check(bool _b)
	{
		Check();
	}

	private void Check()
	{
		bool active;
		switch (Mode)
		{
		case ShowMode.ShowWhenClosed:
		{
			active = false;
			for (int num2 = Dependencies.Length - 1; num2 >= 0; num2--)
			{
				if (!Dependencies[num2].Unlocked)
				{
					active = true;
					break;
				}
			}
			break;
		}
		case ShowMode.ShowWhenOpenable:
		{
			active = false;
			for (int num = Dependencies.Length - 1; num >= 0; num--)
			{
				if (Dependencies[num].EnabledForOpen)
				{
					active = true;
					break;
				}
			}
			break;
		}
		default:
			active = true;
			break;
		}
		base.gameObject.SetActive(active);
	}
}

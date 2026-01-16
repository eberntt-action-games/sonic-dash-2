using UnityEngine;

public abstract class IAPWrapper : MonoBehaviour
{
	protected static IAPWrapper Instance;

	public static void Purchase(string pBundle)
	{
		if (Instance != null)
		{
			Instance.Buy(pBundle);
		}
		else
		{
			Debug.LogError("Store not initialized ");
		}
	}

	public abstract void Buy(string pBundle);
}

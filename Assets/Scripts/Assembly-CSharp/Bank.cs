using Foranj.SDK.IAP;
using UnityEngine;

public class Bank : MonoBehaviour
{
	public static void Buy(VirtualGood bundle)
	{
		if (bundle == null)
		{
			Debug.LogError("Bundle do not exists");
		}
		else
		{
			IAPWrapper.Purchase(bundle.tag);
		}
	}
}

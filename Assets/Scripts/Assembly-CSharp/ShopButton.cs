using UnityEngine;
using UnityEngine.UI;

public class ShopButton : MonoBehaviour
{
	public static ShopButton Instance;

	public Button Button;

	private void Awake()
	{
		Instance = this;
	}

	private void Reset()
	{
		Button = GetComponent<Button>();
	}
}

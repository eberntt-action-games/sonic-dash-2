using UnityEngine;
using UnityEngine.UI;

public class TextToUpper : MonoBehaviour
{
	private Text text;

	private void Update()
	{
		if (text == null)
		{
			text = GetComponentInChildren<Text>();
		}
		if (text != null)
		{
			text.text = text.text.ToUpper();
		}
	}
}

using UnityEngine;
using UnityEngine.UI;

public class TextBubble : Bubble
{
	[SerializeField]
	private Text textMesh;

	public void Set(float bonus)
	{
		int num = Mathf.RoundToInt(bonus * 100f);
		textMesh.text = "+" + num + "%";
	}

	public void Set(string text)
	{
		textMesh.text = text;
	}
}

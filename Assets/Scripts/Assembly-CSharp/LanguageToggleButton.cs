using System;
using UnityEngine;
using UnityEngine.UI;

public class LanguageToggleButton : MonoBehaviour
{
	[SerializeField]
	private Text activeText;

	[SerializeField]
	private Text passiveText;

	[SerializeField]
	private Image decorImageLeft;

	[SerializeField]
	private Image decorImageRight;

	public LanguageCode myLanguage;

	public Action<LanguageCode> OnPress;

	private void Awake()
	{
		activeText.text = myLanguage.ToString();
		passiveText.text = myLanguage.ToString();
		GetComponent<Button>().onClick.AddListener(delegate
		{
			OnPress.Execute(myLanguage);
		});
	}

	public void SetActive(bool active)
	{
		if (active)
		{
			decorImageLeft.enabled = true;
			decorImageRight.enabled = true;
			passiveText.enabled = false;
			activeText.enabled = true;
		}
		else
		{
			decorImageLeft.enabled = false;
			decorImageRight.enabled = false;
			activeText.enabled = false;
			passiveText.enabled = true;
		}
	}
}

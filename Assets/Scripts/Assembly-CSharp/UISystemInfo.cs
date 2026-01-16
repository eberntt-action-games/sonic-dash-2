using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UISystemInfo : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Text infoText;

	private new void Awake()
	{
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
	}

	public void Show(string pInfo)
	{
		Open();
		infoText.text = pInfo;
	}
}

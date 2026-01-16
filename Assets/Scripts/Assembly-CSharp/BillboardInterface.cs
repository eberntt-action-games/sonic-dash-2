using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class BillboardInterface : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button okButton;

	[SerializeField]
	private InputField inputField;

	private void RenameCity()
	{
		string text = inputField.text;
		Close();
	}

	public override void OnOpen()
	{
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		okButton.onClick.AddListener(RenameCity);
		base.OnOpen();
	}

	public override void OnClose()
	{
		closeButton.onClick.RemoveAllListeners();
		okButton.onClick.RemoveAllListeners();
		base.OnClose();
	}

	internal static void Show()
	{
		GUIManager.Instance.GetWindow<BillboardInterface>().Open();
	}
}

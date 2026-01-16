using Foranj.SDK.GUI;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIConfirmAction : WindowBase
{
	public Button CancelButton;

	public Button ConfirmButton;

	public Text Question;

	public void Init(UnityAction onConfirm, UnityAction onCancel = null, string questionTag = "")
	{
		Question.text = Language.Get(questionTag);
		ConfirmButton.onClick.RemoveAllListeners();
		ConfirmButton.onClick.AddListener(delegate
		{
			Close();
		});
		ConfirmButton.onClick.AddListener(onConfirm);
		CancelButton.onClick.RemoveAllListeners();
		CancelButton.onClick.AddListener(delegate
		{
			Close();
		});
		CancelButton.onClick.AddListener(onCancel);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		Question.gameObject.SetActive(true);
	}

	public override void OnClose()
	{
		Question.gameObject.SetActive(false);
		base.OnClose();
	}
}

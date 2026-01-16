using System;
using UnityEngine;
using UnityEngine.UI;

public class UIDialogInput : UIDialogPart
{
	[SerializeField]
	private InputField inputField;

	[SerializeField]
	private Text backgroundText;

	public string InputData
	{
		get
		{
			return inputField.text;
		}
	}

	public override void Init(UIDialog _owner, UIDialog.Data _data, ref Action _onClosed)
	{
		UIDialog.TextInput textInput = (UIDialog.TextInput)_data;
		backgroundText.text = textInput.backgroundText;
		inputField.text = string.Empty;
		inputField.onValueChanged.AddListener(textInput.onChange.Execute<string>);
	}

	public override void OnDisable()
	{
		base.OnDisable();
		inputField.onValueChanged.RemoveAllListeners();
	}
}

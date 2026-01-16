using System;
using UnityEngine.UI;

public class UIDialogText : UIDialogPart
{
	public Text Text;

	public override void Init(UIDialog _owmer, UIDialog.Data _data, ref Action _onClosed)
	{
		UIDialog.Label label = (UIDialog.Label)_data;
		Text.text = label.Text;
	}
}

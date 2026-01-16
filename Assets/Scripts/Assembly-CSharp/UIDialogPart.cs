using System;
using UnityEngine;

public abstract class UIDialogPart : MonoBehaviour
{
	public abstract void Init(UIDialog _owner, UIDialog.Data _data, ref Action _onClosed);

	public virtual void OnDisable()
	{
	}
}

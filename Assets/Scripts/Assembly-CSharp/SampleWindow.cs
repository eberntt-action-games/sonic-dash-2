using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class SampleWindow : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button someButton;

	protected override void Awake()
	{
		base.Awake();
		closeButton.onClick.AddListener(base.Close);
		someButton.onClick.AddListener(ButtonClick);
	}

	private void ButtonClick()
	{
		Debug.Log("Button click!");
	}

	public override void OnOpen()
	{
	}

	public override void OnClose()
	{
	}
}

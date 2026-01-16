using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UISpeedUp : WindowBase
{
	[SerializeField]
	private Button speedUpButton;

	protected override void Awake()
	{
		speedUpButton.onClick.AddListener(SpeedUp);
		base.Awake();
	}

	private void SpeedUp()
	{
	}
}

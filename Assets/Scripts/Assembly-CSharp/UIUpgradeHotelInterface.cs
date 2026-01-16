using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UIUpgradeHotelInterface : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button upgradeButton;

	protected override void Awake()
	{
		closeButton.onClick.AddListener(CloseWindow);
		upgradeButton.onClick.AddListener(UpgradeHotel);
		base.Awake();
	}

	private void CloseWindow()
	{
		Close();
	}

	private void UpgradeHotel()
	{
	}
}

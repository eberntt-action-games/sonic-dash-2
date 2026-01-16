using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UIUpgradeTouristShopInterface : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button touristButton;

	[SerializeField]
	private Button coinsButton;

	[SerializeField]
	private Button expirienceButton;

	[SerializeField]
	private Button serviceTimeButton;

	protected override void Awake()
	{
		closeButton.onClick.AddListener(CloseWindow);
		touristButton.onClick.AddListener(AddTourist);
		coinsButton.onClick.AddListener(AddCoins);
		expirienceButton.onClick.AddListener(AddExpirience);
		serviceTimeButton.onClick.AddListener(ReduceServiceTime);
		base.Awake();
	}

	private void CloseWindow()
	{
		Close();
	}

	private void AddTourist()
	{
	}

	private void AddCoins()
	{
	}

	private void AddExpirience()
	{
	}

	private void ReduceServiceTime()
	{
	}
}

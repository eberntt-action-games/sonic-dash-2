using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIRoadEditInterface : WindowBase
{
	public static UIRoadEditInterface Instance;

	public Button CancelButton;

	public Button ConfirmButton;

	public Text PaymentText;

	[SerializeField]
	private Image priceImage;

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
	}

	public void Init(UnityAction onConfirm, UnityAction onCancel)
	{
		ConfirmButton.onClick.RemoveAllListeners();
		ConfirmButton.onClick.AddListener(onConfirm);
		CancelButton.onClick.RemoveAllListeners();
		CancelButton.onClick.AddListener(onCancel);
	}

	public override void OnOpen()
	{
		PaymentText.gameObject.SetActive(true);
		Instance.gameObject.SetActive(true);
	}

	public override void OnClose()
	{
		PaymentText.gameObject.SetActive(false);
		base.OnClose();
	}

	public void UpdateText(Item price)
	{
		priceImage.sprite = price.Data.icon;
		PaymentText.text = price.Count.ToString();
	}
}

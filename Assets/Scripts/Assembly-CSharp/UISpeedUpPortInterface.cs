using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UISpeedUpPortInterface : WindowBase
{
	[SerializeField]
	protected Button closeButton;

	[SerializeField]
	protected Button extendButton;

	[SerializeField]
	protected GroupLayoutPool nextOrders;

	private EntityPort port;

	private string localeKey = "boat_comes";

	protected override void Awake()
	{
		base.Awake();
		port = Player.Current.Entities.GetEntity<EntityPort>();
	}

	private void CloseWindow()
	{
		Close();
	}

	private void SpeedUp()
	{
		Close();
	}

	public override void OnOpen()
	{
		closeButton.onClick.AddListener(CloseWindow);
		extendButton.onClick.AddListener(SpeedUp);
	}

	public override void OnClose()
	{
		closeButton.onClick.RemoveAllListeners();
		extendButton.onClick.RemoveAllListeners();
	}

	private void SetNextOrder()
	{
		EntityPort.Request[] requests = port.GetRequests();
		List<int> list = new List<int>();
		EntityPort.Request[] array = requests;
		foreach (EntityPort.Request request in array)
		{
			if (request != null)
			{
				list.AddOnce(request.Item.id);
			}
		}
		int num = 0;
		foreach (int item in list)
		{
			ItemPrefab component = nextOrders.getElement(num, true).GetComponent<ItemPrefab>();
			component.Init(item);
			num++;
		}
	}

	private void Init()
	{
		if (port.NextArriveTime > 0 && !port.IsAvailible)
		{
			SoaringText.instance.Init(Language.Get(localeKey));
			return;
		}
		Open();
		SetNextOrder();
	}

	public static void Show(FlyingShip ship)
	{
		GUIManager.Instance.GetWindow<UISpeedUpPortInterface>().Init();
	}
}

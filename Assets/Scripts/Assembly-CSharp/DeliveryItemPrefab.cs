using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryItemPrefab : ItemPrefab
{
	public GameObject Mark;

	[SerializeField]
	protected Button ImageButton;

	private Item Item;

	private void Awake()
	{
		if (ImageButton == null)
		{
			Debug.LogWarning("нет кнопки " + base.gameObject.name);
			return;
		}
		ImageButton.onClick.AddListener(delegate
		{
			GUIManager.Instance.GetWindow<UIItemHInt>().Init(Item);
		});
	}

	public override void Init(Item component)
	{
		Item = component;
		int num = component.Count;
		int num2 = Player.Current.Items.ItemCount(component.id);
		Mark.SetActive(num2 >= num);
		base.Init(component);
	}
}

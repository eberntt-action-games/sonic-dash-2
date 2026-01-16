using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialConditionsOnItemCollected : TutorialCondition
{
	public new const string Name = "Conditions/ItemCollected";

	public ItemData ItemData;

	[Tooltip("Необходимое минимальное количество айтмов данного вида для продолжения")]
	public int Count = 1;

	protected override void Begin()
	{
		PlayerItems.ItemUpdatedEventEndGlobal += PlayerItems_ItemUpdatedEventEndGlobal;
		if (Player.Current.Items.CanRemoveItem(new Item(ItemData, Count)))
		{
			Complete();
		}
	}

	private void PlayerItems_ItemUpdatedEventEndGlobal(Player _player, int pId, int pCount, GameObject _object, DisplayType _type, bool _isFirstTime)
	{
		if (Player.Active.IsCurrent() && Player.Current.Items.CanRemoveItem(new Item(ItemData, Count)))
		{
			Complete();
		}
	}

	protected override void End()
	{
		PlayerItems.ItemUpdatedEventEndGlobal -= PlayerItems_ItemUpdatedEventEndGlobal;
	}
}

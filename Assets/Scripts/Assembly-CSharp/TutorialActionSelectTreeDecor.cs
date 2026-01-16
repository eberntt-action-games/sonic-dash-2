using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionSelectTreeDecor : TutorialAction
{
	public new const string Name = "NY/SelectTreeDecor";

	protected override void Begin()
	{
		ItemCraftData itemCraftData = null;
		EntityChristmasTree entity = Player.Current.Entities.GetEntity<EntityChristmasTree>();
		ComponentJobQueueSettings settings = entity.GetSettings<ComponentJobQueueSettings>();
		foreach (ItemCraftData recipe in settings.RecipeList)
		{
			int num = Player.Current.Items.ItemCount(recipe.Item.id);
			if (num > 0)
			{
				itemCraftData = recipe;
				break;
			}
		}
		if (itemCraftData != null)
		{
			UIChristmasTree window = GUIManager.Instance.GetWindow<UIChristmasTree>();
			if (!(UIFeedBase.CurrentFeedWindow != window))
			{
				GameObject itemObject = UIFeedBase.GetItemObject(itemCraftData.Item.Data);
				Owner.UITargets.Add(itemObject);
				GameCamera.UpdateRestrictions();
			}
		}
		Complete();
	}
}

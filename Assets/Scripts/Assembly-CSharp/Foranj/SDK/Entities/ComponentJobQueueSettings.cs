using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	public class ComponentJobQueueSettings : ComponentSettingsBase
	{
		[SettingCategoryGlobal]
		public EntityJobCategory CraftType;

		public List<ItemCraftData> RecipeList = new List<ItemCraftData>();

		[SettingCategoryGlobal]
		[ExpressionArgument("i", 1.0, "Номер открываемого слота. 1ый открываемый - 1, 2ой - 2, и т.д.")]
		public Expression SlotPrice = new Expression("i * 10");

		public bool UseBonusTime;

		public int BonusTime;

		public Item Bonus = new Item();

		[SettingCategoryGlobal]
		public Sprite CustomCollector;

		public byte queueSlotsBasic;

		public byte queueSlotsMax;

		private static bool receipe_open = true;

		public Sprite CollectorImage
		{
			get
			{
				return (!(CustomCollector != null)) ? Icons.basket_start.GetSprite() : CustomCollector;
			}
		}

		public ItemCraftData GetRecipe(int _itemId)
		{
			return RecipeList.Find((ItemCraftData t) => t.Item.id == _itemId);
		}

		public ItemCraftData GetRecipe(ItemData _item)
		{
			return GetRecipe(_item.id);
		}

		public ItemCraftData GetRecipeByComponent(int _itemId)
		{
			return RecipeList.Find((ItemCraftData t) => t.Components.Count > 0 && t.Components[0].id == _itemId);
		}

		public bool GotRecipe(int _itemId)
		{
			return RecipeList.Find((ItemCraftData t) => t.Item.id == _itemId) != null;
		}

		public bool GotRecipe(ItemData _item)
		{
			return GotRecipe(_item.id);
		}
	}
}

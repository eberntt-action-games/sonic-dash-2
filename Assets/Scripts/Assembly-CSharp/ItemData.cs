using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using UnityEngine;

[Serializable]
public class ItemData : DatabaseEntry
{
	public ItemCategory Category;

	public int BasicPrice;

	public float ExpOnUse;

	public int TagMask;

	public QuestData QuestRequired;

	public bool Weightless;

	public int Level;

	[SerializeField]
	private ItemCraftData recipe;

	public ItemCraftData Recipe
	{
		get
		{
			if (recipe == null)
			{
				recipe = new ItemCraftData
				{
					Item = new Item(this, 1)
				};
			}
			recipe.Item.Data = this;
			return recipe;
		}
		set
		{
			recipe = value;
		}
	}

	public int hardPrice
	{
		get
		{
			return Mathf.CeilToInt(ItemDatabase.instance.SoftToHard * (float)BasicPrice);
		}
	}

	public bool craftable
	{
		get
		{
			ItemDatabase.CategorySettings categorySettings = ItemDatabase.instance.categorySettings.Find((ItemDatabase.CategorySettings e) => e.category == Category);
			return categorySettings != null && categorySettings.craftProduct;
		}
	}

	public bool craftUsable
	{
		get
		{
			ItemDatabase.CategorySettings categorySettings = ItemDatabase.instance.categorySettings.Find((ItemDatabase.CategorySettings e) => e.category == Category);
			return categorySettings != null && categorySettings.craftComponent;
		}
	}

	public bool GotTag(string _tag)
	{
		int num = ItemDatabase.instance.Tags.IndexOf(_tag);
		if (num < 0)
		{
			return false;
		}
		return (TagMask & (1 << num)) > 0;
	}

	public ItemCraftData GetRecipe()
	{
		return Recipe;
	}

	public ItemCraftData GetRecipe(EntityData _entity)
	{
		ComponentJobQueueSettings settings = _entity.GetSettings<ComponentJobQueueSettings>();
		if (settings == null)
		{
			return recipe;
		}
		ItemCraftData itemCraftData = settings.RecipeList.Find((ItemCraftData t) => t.Item.Data == this);
		return (itemCraftData == null) ? recipe : itemCraftData;
	}

	public ItemCraftData GetRecipe(EntityBase _data)
	{
		return GetRecipe(_data.EntityData);
	}

	public ItemCraftData GetRecipe(iComponentData _data)
	{
		return GetRecipe(_data.Entity.EntityData);
	}

	public bool CanBeProduced(Player pPlayer)
	{
		if (QuestRequired != null)
		{
			bool flag = false;
			CBQuestManager.QuestList[] allQuests = pPlayer.Quests.AllQuests;
			foreach (CBQuestManager.QuestList questList in allQuests)
			{
				if (questList.IsComplete(QuestRequired) || (bool)questList.GetActive(QuestRequired))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		if (recipe != null && recipe.Level > pPlayer.level)
		{
			return false;
		}
		return true;
	}

	public override List<ScriptableObject> ComponentList()
	{
		return EntityConnections.CategoryComponentList(Category);
	}

	public override string GetCategoryKey()
	{
		return Category.ToString();
	}

	public override byte GetCategoryID()
	{
		return (byte)Category;
	}

	public override void SetCategory(byte _categoryID)
	{
		Category = (ItemCategory)_categoryID;
	}
}

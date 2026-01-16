using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	public static class EntityConnections
	{
		public static List<ScriptableObject> CategoryComponentList(EntityCategory category)
		{
			if (EntityDatabase.instance == null)
			{
				Debug.LogError("EntityDatabase not found!");
				return new List<ScriptableObject>();
			}
			EntityDatabase.CategorySettings categorySettings = EntityDatabase.instance.categorySettings.Find((EntityDatabase.CategorySettings e) => e.category == category);
			if (categorySettings == null)
			{
				return new List<ScriptableObject>();
			}
			return categorySettings.Components;
		}

		public static List<ScriptableObject> CategoryComponentList(ItemCategory category)
		{
			if (ItemDatabase.instance == null)
			{
				Debug.LogError("EntityDatabase not found!");
				return new List<ScriptableObject>();
			}
			ItemDatabase.CategorySettings categorySettings = ItemDatabase.instance.categorySettings.Find((ItemDatabase.CategorySettings e) => e.category == category);
			if (categorySettings == null)
			{
				return new List<ScriptableObject>();
			}
			return categorySettings.Components;
		}
	}
}

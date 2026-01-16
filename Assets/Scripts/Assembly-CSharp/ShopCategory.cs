using System;
using Foranj.SDK.Entities;
using UnityEngine;

[Serializable]
public class ShopCategory
{
	[HideInInspector]
	public string name;

	public Sprite icon;

	public EntityCategory[] Category;

	public ShopSubCategory[] SubCategories;
}

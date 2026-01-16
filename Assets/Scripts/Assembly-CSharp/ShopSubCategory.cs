using System;
using UnityEngine;

[Serializable]
public class ShopSubCategory
{
	public string name;

	public Sprite icon;

	[Id(typeof(EntityDatabase))]
	public int[] entetys;
}

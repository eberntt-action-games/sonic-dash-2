using System;
using Foranj.SDK.Items;
using UnityEngine;

[Serializable]
public class ItemWeight
{
	[Tooltip("Продукт")]
	public Item Item;

	[Tooltip("Вес")]
	public float Weight;
}

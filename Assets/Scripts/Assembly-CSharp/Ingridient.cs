using System;
using Foranj.SDK.Items;
using UnityEngine;

[Serializable]
public class Ingridient
{
	[Tooltip("Список ингридиентов")]
	public Item IngridientItem;

	[Tooltip("Величина, на которую увеличится весовой коэффициент результата")]
	public ItemWeight[] ResultWeights;
}

using System;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class UIRouletteSector : MonoBehaviour
{
	public Image icon;

	public Text text;

	[NonSerialized]
	public Item myItem;

	private static UIRouletteSector currentlySelected;

	public static UIRouletteSector CurrentlySelected
	{
		get
		{
			return currentlySelected;
		}
		set
		{
			if (currentlySelected != null)
			{
				currentlySelected.Colorize(Color.white);
			}
			currentlySelected = value;
			if (currentlySelected != null)
			{
				currentlySelected.Colorize(Color.green);
			}
		}
	}

	private void Colorize(Color pColor)
	{
	}

	public void Init(Item newItem)
	{
		myItem = newItem;
		icon.sprite = myItem.Data.icon;
		text.text = myItem.Count.ToString();
	}
}

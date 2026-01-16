using System;
using UnityEngine;

public class GUIItem : MonoBehaviour
{
	[NonSerialized]
	public int index = -1;

	public static readonly Color GoodColor = new Color(0.4392157f, 74f / 85f, 0.22745098f);

	public static readonly Color BadColor = new Color(1f, 14f / 85f, 0f);

	public static readonly Color WarningColor = new Color(1f, 1f, 13f / 85f);

	public static readonly Color DarkOutlineColor = new Color(0.29803923f, 19f / 85f, 0.17254902f);

	public static readonly Color LightOutlineColor = new Color(0.29803923f, 19f / 85f, 0.17254902f);
}

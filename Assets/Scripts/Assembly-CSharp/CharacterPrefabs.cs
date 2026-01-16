using System;
using UnityEngine;

[ExecuteInEditMode]
public class CharacterPrefabs : MonoBehaviour
{
	[Serializable]
	public class Character
	{
		public string Name;

		public GameObject Prefab;
	}

	public Character[] Prefabs = new Character[0];

	public static CharacterPrefabs Instance;

	public string[] GetNames()
	{
		string[] array = new string[Prefabs.Length];
		for (int num = Prefabs.Length - 1; num >= 0; num--)
		{
			array[num] = Prefabs[num].Name;
		}
		return array;
	}

	public string[] GetNamesWithNull()
	{
		string[] array = new string[Prefabs.Length + 1];
		array[0] = "Default";
		for (int num = Prefabs.Length - 1; num >= 0; num--)
		{
			array[num + 1] = Prefabs[num].Name;
		}
		return array;
	}

	private void OnEnable()
	{
		Instance = this;
	}
}

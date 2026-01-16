using System;
using System.Collections.Generic;
using Candlelight;
using UnityEngine;

public class EntityModeSwitcher : MonoBehaviour
{
	[Serializable]
	public class ObjectArray
	{
		public string Name = string.Empty;

		public GameObject[] Objects = new GameObject[0];

		public GameObject this[int _i]
		{
			get
			{
				return Objects[_i];
			}
			set
			{
				Objects[_i] = value;
			}
		}
	}

	[SerializeField]
	[PropertyBackingField("Mode")]
	private int mode;

	[SerializeField]
	public ObjectArray[] ModeObjects = new ObjectArray[0];

	[SerializeField]
	[HideInInspector]
	private GameObject[] allTracked;

	public int Mode
	{
		get
		{
			return mode;
		}
		set
		{
			int num = mode;
			mode = value;
			if (num != value)
			{
				Refresh();
			}
		}
	}

	private void OnValidate()
	{
		List<GameObject> list = new List<GameObject>();
		for (int num = ModeObjects.Length - 1; num >= 0; num--)
		{
			for (int num2 = ModeObjects[num].Objects.Length - 1; num2 >= 0; num2--)
			{
				GameObject gameObject = ModeObjects[num][num2];
				if (gameObject != null && !list.Contains(gameObject))
				{
					list.Add(gameObject);
				}
			}
		}
		allTracked = list.ToArray();
	}

	public void Refresh()
	{
		if (Mode >= ModeObjects.Length || Mode < 0)
		{
			Debug.LogWarning("Mode " + Mode + " is not specified.");
			return;
		}
		for (int num = allTracked.Length - 1; num >= 0; num--)
		{
			allTracked[num].SetActive(false);
		}
		for (int num2 = ModeObjects[Mode].Objects.Length - 1; num2 >= 0; num2--)
		{
			GameObject gameObject = ModeObjects[Mode][num2];
			if (gameObject != null)
			{
				gameObject.SetActive(true);
			}
		}
	}
}

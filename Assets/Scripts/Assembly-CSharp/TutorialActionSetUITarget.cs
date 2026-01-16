using System.Collections.Generic;
using Foranj.SDK.Tutorial;
using UnityEngine;
using UnityEngine.SceneManagement;

[ExecuteInEditMode]
public class TutorialActionSetUITarget : TutorialAction
{
	public new const string Name = "Targets/UISelect";

	public new const string Description = "Указывает элемент интерфейса в качетсве цели.";

	[SerializeField]
	private string[] objectPath = new string[1];

	private bool isInitialized;

	private List<GameObject> data = new List<GameObject>();

	public List<GameObject> Data
	{
		get
		{
			if (!isInitialized)
			{
				data.Clear();
				string[] array = objectPath;
				foreach (string path in array)
				{
					data.Add(FindObjectAtPath(path));
				}
				isInitialized = true;
			}
			return data;
		}
		set
		{
			data = value;
			objectPath = new string[data.Count];
			for (int num = data.Count - 1; num >= 0; num--)
			{
				objectPath[num] = ((!(data[num] != null)) ? string.Empty : GetPath(data[num].transform));
			}
		}
	}

	public void UpdateSerialization()
	{
		Data = data;
	}

	private static string GetPath(Transform _current)
	{
		if (_current.parent == null)
		{
			return _current.name;
		}
		return GetPath(_current.parent) + "/" + _current.name;
	}

	private static GameObject FindObjectAtPath(string _path)
	{
		if (_path == null)
		{
			return null;
		}
		string[] array = _path.Split('/');
		if (array.Length == 0)
		{
			return null;
		}
		return GetObjectAtPath(SceneManager.GetActiveScene().GetRootGameObjects(), array, 0);
	}

	private static GameObject GetObjectAtPath(GameObject[] _objectList, string[] _pathParts, int _depth)
	{
		string text = _pathParts[_depth];
		bool flag = _depth >= _pathParts.Length - 1;
		foreach (GameObject gameObject in _objectList)
		{
			if (gameObject.name == text)
			{
				if (flag)
				{
					return gameObject;
				}
				Transform transform = gameObject.transform;
				GameObject[] array = new GameObject[transform.childCount];
				for (int num = transform.childCount - 1; num >= 0; num--)
				{
					array[num] = transform.GetChild(num).gameObject;
				}
				return GetObjectAtPath(array, _pathParts, _depth + 1);
			}
		}
		return null;
	}

	protected override void Begin()
	{
		Owner.UITargets.Clear();
		Owner.UITargets.AddRange(Data);
		GameCamera.UpdateRestrictions();
		Complete();
	}

	private void OnEnable()
	{
		SceneManager.activeSceneChanged += ClearData;
	}

	private void ClearData(Scene _arg0, Scene _scene)
	{
		data.Clear();
		isInitialized = false;
	}

	private void OnDisable()
	{
		SceneManager.activeSceneChanged -= ClearData;
		data.Clear();
		isInitialized = false;
	}
}

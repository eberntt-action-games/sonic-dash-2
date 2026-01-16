using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using UnityEngine;

public class FloatingGUI : MonoBehaviour
{
	private class Anchor : IEnumerable<FloatingElement>, IEnumerable
	{
		private List<FloatingElement> Items = new List<FloatingElement>();

		public int Count
		{
			get
			{
				return Items.Count;
			}
		}

		public void Add(FloatingElement _element)
		{
			Items.Add(_element);
			Refresh();
		}

		public void Remove(FloatingElement _element)
		{
			Items.Remove(_element);
			Refresh();
		}

		public void Refresh()
		{
			if (Items.Count == 0)
			{
				return;
			}
			bool active = true;
			for (int i = 0; i < Items.Count; i++)
			{
				if (Items[i].IsActive && Items[i].IsVisible)
				{
					Items[i].gameObject.SetActive(active);
					active = false;
				}
				else
				{
					Items[i].gameObject.SetActive(false);
				}
			}
		}

		public IEnumerator<FloatingElement> GetEnumerator()
		{
			if (Items.Count == 0)
			{
				yield return null;
			}
			foreach (FloatingElement item in Items)
			{
				yield return item;
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	public static FloatingGUI instance;

	private static readonly Dictionary<object, FloatingElement> Spawns = new Dictionary<object, FloatingElement>();

	private static readonly Dictionary<object, bool> Visibility = new Dictionary<object, bool>();

	private static readonly Dictionary<Transform, Anchor> Shown = new Dictionary<Transform, Anchor>();

	private static FloatingElement active = null;

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
	}

	public static void SetActive(object _owner)
	{
		FloatingElement orDefault = Spawns.GetOrDefault(_owner);
		if (orDefault != null)
		{
			SetActive(orDefault);
		}
	}

	private static void SetActive(FloatingElement _elem)
	{
		if (active == _elem)
		{
			return;
		}
		if (active is TutorialHand && !(_elem is TutorialHand))
		{
			_elem.IsActive = false;
			{
				foreach (Anchor value in Shown.Values)
				{
					value.Refresh();
				}
				return;
			}
		}
		foreach (FloatingElement value2 in Spawns.Values)
		{
			value2.IsActive = false;
		}
		_elem.IsActive = true;
		foreach (Anchor value3 in Shown.Values)
		{
			value3.Refresh();
		}
		active = _elem;
	}

	public static void SetActive()
	{
		active = null;
		foreach (FloatingElement value in Spawns.Values)
		{
			value.IsActive = true;
		}
		foreach (Anchor value2 in Shown.Values)
		{
			value2.Refresh();
		}
	}

	public static void HandBegin(object _owner, Transform _target, Easing.EaseFunction _easer = null, Vector3 _offset = default(Vector3))
	{
		if (_owner == null)
		{
			_owner = GameCamera.instance;
		}
		Hide(_owner);
		if (!(_target == null))
		{
			TutorialHand component = PoolManager.Pools["gui"].Spawn("FT2Arrow").GetComponent<TutorialHand>();
			component.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			component.Show();
			component.Set(_target, _offset, _easer);
			Show(_owner, _target, component);
			HandAppend(_owner, _target, _easer, _offset);
		}
	}

	public static void HandAppend(object _owner, Transform _target, Easing.EaseFunction _easer = null, Vector3 _offset = default(Vector3))
	{
		if (_owner == null)
		{
			_owner = GameCamera.instance;
		}
		FloatingElement floatingElement = Get(_owner);
		if (floatingElement != null)
		{
			if (_target != null)
			{
				floatingElement.Add(_target, _offset, _easer);
			}
		}
		else
		{
			HandBegin(_owner, _target, _easer, _offset);
		}
	}

	public static void ArrowShow(object _owner, Transform _target, Vector3 _offset = default(Vector3), float _rotation = 0f)
	{
		if (_owner == null)
		{
			_owner = GameCamera.instance;
		}
		Hide(_owner);
		if (!(_target == null))
		{
			TutorialArrow component = PoolManager.Pools["gui"].Spawn("TutorialArrow").GetComponent<TutorialArrow>();
			component.Show();
			component.Set(_target, _offset);
			component.transform.Rotate(0f, 0f, _rotation);
			Show(_owner, _target, component);
		}
	}

	public static void ArrowShow(object _owner, EntityBase _entity, Vector3 _offset = default(Vector3), float _rotation = 0f)
	{
		if (_entity == null)
		{
			ArrowShow(_owner, (Transform)null, default(Vector3), 0f);
			return;
		}
		ComponentMapObjectData data = _entity.GetData<ComponentMapObjectData>();
		ArrowShow(_owner, _entity.ViewObjectTransform, (data != null) ? Vector3.Max(_offset, Vector3.Scale(_offset, Vector3.Max(data.MapSize, data.Settings.WorldSize))) : _offset, _rotation);
	}

	private static FloatingElement Get(object _owner)
	{
		return Spawns.GetOrDefault(_owner);
	}

	private static void Show(object _owner, Transform _parent, FloatingElement _arrow)
	{
		Spawns.Add(_owner, _arrow);
		_arrow.IsVisible = IsVisible(_owner);
		if (_parent != null)
		{
			Anchor value;
			if (!Shown.TryGetValue(_parent, out value))
			{
				value = new Anchor();
				Shown.Add(_parent, value);
			}
			value.Add(_arrow);
		}
		SetActive(_arrow);
	}

	public static void Hide(object _owner)
	{
		FloatingElement floatingElement = Get(_owner);
		if (!object.ReferenceEquals(floatingElement, null))
		{
			Hide(_owner, floatingElement.Target, floatingElement);
		}
	}

	private static void Hide(object _owner, Transform _parent, FloatingElement _arrow)
	{
		Spawns.Remove(_owner);
		Anchor value;
		if (_parent != null && Shown.TryGetValue(_parent, out value))
		{
			value.Remove(_arrow);
			if (value.Count == 0)
			{
				Shown.Remove(_parent);
			}
		}
		_arrow.Hide();
		if (active == _arrow)
		{
			SetActive();
		}
	}

	public static void CheckUnused()
	{
		KeyValuePair<object, FloatingElement>[] array = Spawns.ToArray();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			if (array[num].Key == null)
			{
				Spawns.Remove(array[num]);
			}
		}
		KeyValuePair<Transform, Anchor>[] array2 = Shown.ToArray();
		for (int num2 = array2.Length - 1; num2 >= 0; num2--)
		{
			KeyValuePair<Transform, Anchor> keyValuePair = array2[num2];
			if (keyValuePair.Key == null && !object.ReferenceEquals(keyValuePair.Key, null))
			{
				foreach (FloatingElement item in keyValuePair.Value)
				{
					item.Hide();
				}
				Shown.Remove(keyValuePair.Key);
			}
		}
	}

	public static void SetVisible(object _owner, bool _isVisible)
	{
		Visibility.Replace(_owner, _isVisible);
		FloatingElement orDefault = Spawns.GetOrDefault(_owner);
		if (!object.ReferenceEquals(orDefault, null))
		{
			orDefault.IsVisible = _isVisible;
		}
		foreach (Anchor value in Shown.Values)
		{
			value.Refresh();
		}
	}

	public static void ClearVisible(object _owner)
	{
		Visibility.Remove(_owner);
	}

	public static bool DoesExists(object _owner)
	{
		return Spawns.ContainsKey(_owner);
	}

	public static Transform GetTarget(object _owner)
	{
		FloatingElement orDefault = Spawns.GetOrDefault(_owner);
		return object.ReferenceEquals(orDefault, null) ? null : orDefault.Target;
	}

	public static bool IsVisible(object _owner)
	{
		return Visibility.GetOrDefault(_owner, true);
	}
}

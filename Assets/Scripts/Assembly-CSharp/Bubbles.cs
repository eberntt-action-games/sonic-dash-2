using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class Bubbles : MonoBehaviour
{
	private const float bubbleRadius = 3f;

	private const float bubbleSpacing = (float)Math.PI / 9f;

	private static Bubbles instance;

	[Header("Prefabs")]
	[Tooltip("Префаб типа IconBubble, содержащий иконку внутри кнопки")]
	public Transform BubbleIconPrefab;

	[Tooltip("Префаб типа ProgressBubble, содержащий прогрессбар")]
	public Transform BubbleProgressPrefab;

	[Tooltip("Префаб типа IconBubble, содержащий иконку в качестве кнопки")]
	public Transform BubbleCustomButtonPrefab;

	[Tooltip("Префаб типа IconBubble, содержащий иконку на кнопке")]
	public Transform BubbleButtonIconPrefab;

	[Tooltip("Префаб типа CoinsBubble, содержащий анимацию вращающейся монетки")]
	public Transform CoinBubblePrefab;

	[Tooltip("Префаб типа CoinsBubble, содержащий анимацию вращающейся коробки")]
	public Transform GoodsBubblePrefab;

	[Tooltip("Префаб типа CoinsBubble, содержащий анимацию Zzz")]
	public Transform ZzzBubblePrefab;

	[Tooltip("Префаб со смайлом моба")]
	public Transform BubbleSmile;

	[Tooltip("Префаб со свечением")]
	public Transform BubbleShinePrefab;

	[Tooltip("Префаб с текстом")]
	public Transform BubbleText;

	[Tooltip("Префаб с дропом производства")]
	public Transform BubbleDropPrefab;

	[Tooltip("Префаб часов")]
	public Transform BubbleClock;

	[HideInInspector]
	public Sprite[] Icons = new Sprite[0];

	public Bubbles()
	{
		instance = this;
	}

	public static Bubble BClock()
	{
		return MakeBubble<Bubble>(instance.BubbleClock);
	}

	public static TextBubble BText(float bonus)
	{
		TextBubble textBubble = MakeBubble<TextBubble>(instance.BubbleText);
		textBubble.Set(bonus);
		return textBubble;
	}

	public static CoinsBubble BCoin()
	{
		return MakeBubble<CoinsBubble>(instance.CoinBubblePrefab);
	}

	public static CoinsBubble BGood()
	{
		return MakeBubble<CoinsBubble>(instance.GoodsBubblePrefab);
	}

	public static BubbleButton BZzz()
	{
		return MakeBubble<BubbleButton>(instance.ZzzBubblePrefab);
	}

	public static IconBubble BIcon(Sprite _icon = null, Action _onClick = null)
	{
		IconBubble iconBubble = MakeBubble<IconBubble>(instance.BubbleIconPrefab);
		iconBubble.Set(_icon, _onClick);
		return iconBubble;
	}

	public static IconBubble BIcon(Icons _icon = global::Icons.noone, Action _onClick = null)
	{
		return BIcon(GetSprite(_icon), _onClick);
	}

	public static IconBubble BDrop(Sprite _icon = null, Action _onClick = null)
	{
		IconBubble iconBubble = MakeBubble<IconBubble>(instance.BubbleDropPrefab);
		iconBubble.Set(_icon, _onClick);
		Animator component = iconBubble.GetComponent<Animator>();
		if (component != null)
		{
			component.CrossFade("start", 0f);
			iconBubble.StartCoroutine(StartAnimation(component, "on"));
		}
		return iconBubble;
	}

	private static IEnumerator StartAnimation(Animator animator, string animationName)
	{
		yield return new WaitForSeconds(UnityEngine.Random.Range(0f, 1f));
		animator.CrossFade(animationName, 0f);
	}

	public static ProgressBubble BProgress(Sprite _icon, float _progress = 0f)
	{
		ProgressBubble progressBubble = MakeBubble<ProgressBubble>(instance.BubbleProgressPrefab);
		progressBubble.Set(_progress, _icon);
		return progressBubble;
	}

	public static ProgressBubble BProgress(Icons _icon = global::Icons.noone, float _progress = 0f)
	{
		return BProgress(GetSprite(_icon), _progress);
	}

	public static ProgressBubble BProgress(Sprite _icon, ref Action<float> _onProgressUpdate)
	{
		ProgressBubble b = BProgress(_icon);
		_onProgressUpdate = (Action<float>)Delegate.Combine(_onProgressUpdate, (Action<float>)delegate(float _f)
		{
			b.curPorgress = _f;
		});
		return b;
	}

	public static ProgressBubble BProgress(Icons _icon, ref Action<float> _onProgressUpdate)
	{
		return BProgress(GetSprite(_icon), ref _onProgressUpdate);
	}

	public static IconBubble BButton(Sprite _icon, Action _onClick = null)
	{
		IconBubble iconBubble = MakeBubble<IconBubble>(instance.BubbleButtonIconPrefab);
		iconBubble.Set(_icon, _onClick);
		return iconBubble;
	}

	public static IconBubble BCustom(Sprite _icon, Action _onClick = null)
	{
		IconBubble iconBubble = MakeBubble<IconBubble>(instance.BubbleCustomButtonPrefab);
		iconBubble.Set(_icon, _onClick);
		return iconBubble;
	}

	public static IconBubble BCustom(Icons _icon, Action _onClick = null)
	{
		return BCustom(GetSprite(_icon), _onClick);
	}

	public static Bubble BSmile()
	{
		return BPrefab(instance.BubbleSmile.gameObject);
	}

	public static Bubble BPrefab(GameObject _prefab)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(_prefab);
		return gameObject.GetComponent<Bubble>() ?? gameObject.AddComponent<Bubble>();
	}

	public static BubbleGroup ShowConfirm([NotNull] Transform _root, Action _onConfirm, Action _onCancel, Action _doFlip)
	{
		BubbleGroup bubbleGroup = Get(_root, "Confirm");
		if (bubbleGroup != null)
		{
			return bubbleGroup;
		}
		BubbleGroup bubbleGroup2 = ShowCustom(_root, "Confirm", 5f, BButton(global::Icons.flip.GetSprite(), _doFlip), null);
		bubbleGroup2.transform.Translate(0f, 1.15f, 0f, Space.Self);
		return bubbleGroup2;
	}

	public static void HideConfirm([NotNull] Transform _root)
	{
		Hide(_root, "Confirm");
	}

	public static BubbleGroup ShowIcon([NotNull] Transform _root, Sprite _icon, Action _onConfirm = null)
	{
		return ShowCustom(_root, "_icon", BIcon(_icon, _onConfirm));
	}

	public static BubbleGroup ShowIcon([NotNull] Transform _root, Icons _icon, Action _onConfirm = null)
	{
		return ShowCustom(_root, "_icon", BIcon(_icon, _onConfirm));
	}

	public static BubbleGroup ShowIcon([NotNull] Transform _root, Sprite _icon, float _destroyIn = 2f, Action _onConfirm = null)
	{
		BubbleGroup bubbleGroup = ShowIcon(_root, _icon, _onConfirm);
		bubbleGroup.Hide(_destroyIn);
		return bubbleGroup;
	}

	public static BubbleGroup ShowIcon([NotNull] Transform _root, Icons _icon, float _destroyIn = 2f, Action _onConfirm = null)
	{
		BubbleGroup bubbleGroup = ShowIcon(_root, _icon, _onConfirm);
		bubbleGroup.Hide(_destroyIn);
		return bubbleGroup;
	}

	public static void HideIcon([NotNull] Transform _root)
	{
		Hide(_root, "_icon");
	}

	public static void ShowShine([NotNull] Transform _root)
	{
		Transform transform = UnityEngine.Object.Instantiate(GetShine());
		transform.SetParent(_root);
		transform.localPosition = Vector3.zero + Vector3.forward * 0.1f;
		transform.localScale = Vector3.one;
		transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
	}

	public static BubbleGroup ShowCustom(Transform _root, string _name, float _spacing, params Bubble[] _bubbles)
	{
		if (_root == null)
		{
			return null;
		}
		BubbleGroup bubbleGroup = ShowCustom(_root, _spacing, _bubbles);
		if (bubbleGroup == null)
		{
			return null;
		}
		bubbleGroup.gameObject.name = _name;
		return bubbleGroup;
	}

	public static BubbleGroup ShowCustom([NotNull] Transform _root, float _spacing, params Bubble[] _bubbles)
	{
		if (_bubbles == null)
		{
			return null;
		}
		Transform bubbleNode = GetBubbleNode(_root);
		if (bubbleNode == null)
		{
			return null;
		}
		BubbleGroup componentInChildren = bubbleNode.GetComponentInChildren<BubbleGroup>();
		if (componentInChildren != null && componentInChildren.isActiveAndEnabled)
		{
			componentInChildren.StopAllCoroutines();
		}
		DisableGroup(bubbleNode);
		Transform transform = new GameObject("__unnamed").transform;
		BubbleSetParent(transform, _root);
		transform.SetAsFirstSibling();
		BubbleGroup bubbleGroup = transform.gameObject.AddComponent<BubbleGroup>();
		float num = (float)(-(_bubbles.Length - 1)) * 0.5f * ((float)Math.PI / 9f);
		for (int i = 0; i < _bubbles.Length; i++)
		{
			if (_bubbles[i] != null)
			{
				Transform transform2 = _bubbles[i].transform;
				BubbleSetParent(transform2, transform);
				transform2.localPosition = new Vector2(Mathf.Sin(num), Mathf.Cos(num) - 1f) * _spacing;
				_bubbles[i].Owner = bubbleGroup;
				_bubbles[i].SetRotation(57.29578f * num);
			}
			num += (float)Math.PI / 9f;
		}
		bubbleGroup.bubbles = _bubbles;
		return bubbleGroup;
	}

	public static BubbleGroup ShowCustom([NotNull] Transform _root, string _name, params Bubble[] _bubbles)
	{
		return ShowCustom(_root, _name, 3f, _bubbles);
	}

	public static BubbleGroup ShowCustom([NotNull] Transform _root, params Bubble[] _bubbles)
	{
		return ShowCustom(_root, 3f, _bubbles);
	}

	public static void Hide([NotNull] Transform _root)
	{
		Transform bubbleNode = GetBubbleNode(_root);
		if (bubbleNode.childCount > 0)
		{
			UnityEngine.Object.DestroyImmediate(bubbleNode.GetChild(0).gameObject);
			EnableGroup(bubbleNode);
		}
	}

	public static void Hide(BubbleGroup _group, float _time = 0f)
	{
		if (_group != null)
		{
			HideGroup(_group.transform, _time);
		}
	}

	public static void Hide([NotNull] Transform _root, string _name, float _time = 0f)
	{
		BubbleGroup bubbleGroup = Get(_root, _name);
		if (bubbleGroup != null)
		{
			Hide(bubbleGroup, _time);
		}
	}

	public static BubbleNode GetBubbleNodeMono([NotNull] Transform _root)
	{
		Transform bubbleNode = GetBubbleNode(_root);
		return (!(bubbleNode != null)) ? null : bubbleNode.GetComponent<BubbleNode>();
	}

	public static void StopNodeRoutines([NotNull] Transform _root)
	{
		Transform bubbleNode = GetBubbleNode(_root);
		if (bubbleNode != null)
		{
			BubbleNode component = bubbleNode.GetComponent<BubbleNode>();
			component.StopAllCoroutines();
		}
	}

	public static void HideAll([NotNull] Transform _root, bool _useDelay = false)
	{
		Transform bubbleNode = GetBubbleNode(_root);
		if (!(bubbleNode != null))
		{
			return;
		}
		BubbleNode component = bubbleNode.GetComponent<BubbleNode>();
		if (_useDelay && component.isActiveAndEnabled)
		{
			component.StopAllCoroutines();
			component.StartCoroutine(HideBubble(bubbleNode));
		}
		else
		{
			while (bubbleNode.childCount > 0)
			{
				UnityEngine.Object.DestroyImmediate(bubbleNode.GetChild(0).gameObject);
			}
		}
	}

	private static IEnumerator HideBubble(Transform node)
	{
		Animator[] animators = node.GetComponentsInChildren<Animator>();
		if (animators != null && animators.Length > 0)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				animator.CrossFade("off", 0f);
			}
			yield return new WaitForSeconds(1f);
		}
		else
		{
			yield return null;
		}
		while (node.childCount > 0)
		{
			UnityEngine.Object.DestroyImmediate(node.GetChild(0).gameObject);
		}
	}

	public static BubbleGroup Get([NotNull] Transform _root, string _name)
	{
		Transform bubbleNode = GetBubbleNode(_root);
		if (bubbleNode == null)
		{
			return null;
		}
		Transform transform = bubbleNode.Find(_name);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<BubbleGroup>();
	}

	[NotNull]
	public static List<T> GetBubbles<T>([NotNull] Transform _root, bool _onlyVisible = true) where T : Bubble
	{
		Transform bubbleNode = GetBubbleNode(_root);
		BubbleGroup component;
		if (!_onlyVisible)
		{
			List<T> list = new List<T>();
			{
				foreach (Transform item in bubbleNode.transform)
				{
					component = item.GetComponent<BubbleGroup>();
					if (!(component == null))
					{
						list.AddRange(component.GetBubbles<T>());
					}
				}
				return list;
			}
		}
		component = bubbleNode.GetComponentInChildren<BubbleGroup>();
		if (component == null)
		{
			return new List<T>();
		}
		return component.GetBubbles<T>();
	}

	public static Button GetConfirmBubble([NotNull] Transform _root)
	{
		List<IconBubble> bubbles = GetBubbles<IconBubble>(_root);
		if (bubbles.Count == 2)
		{
			return bubbles[1].GetComponent<Button>();
		}
		return null;
	}

	public static Button GetCancelBubble([NotNull] Transform _root)
	{
		List<IconBubble> bubbles = GetBubbles<IconBubble>(_root);
		if (bubbles.Count == 2)
		{
			return bubbles[0].GetComponent<Button>();
		}
		return null;
	}

	private static void HideGroup(Transform _groupTransform, float _time = 0f)
	{
		if (!(_groupTransform == null) && _groupTransform.childCount != 0)
		{
			int groupIndex = GetGroupIndex(_groupTransform);
			if (_time <= 0f)
			{
				EnableGroup(_groupTransform.parent, groupIndex + 1);
				UnityEngine.Object.DestroyImmediate(_groupTransform.gameObject);
			}
			else
			{
				instance.StartCoroutine(DestroyGroupIn(_groupTransform, _time));
			}
		}
	}

	private static IEnumerator DestroyGroupIn(Transform _groupTransform, float _time)
	{
		yield return new WaitForSeconds(_time);
		HideGroup(_groupTransform);
	}

	private static int GetGroupIndex(Transform _group)
	{
		for (int num = _group.parent.childCount - 1; num >= 0; num--)
		{
			if (_group.parent.GetChild(num) == _group)
			{
				return num;
			}
		}
		return -1;
	}

	public static Transform GetBubbleNode(Transform _root, Vector3 _position)
	{
		if (_root == null || _root.name == "bubble node")
		{
			return _root;
		}
		Transform transform = _root.Find("bubble node");
		if (transform == null)
		{
			transform = new GameObject("bubble node").transform;
			transform.gameObject.AddComponent<BubbleNode>();
			Billboard.ApplyBillboardRotation(transform, Camera.main);
			if (_root.lossyScale.sqrMagnitude > 0.001f)
			{
				transform.position = _root.position + _position;
				transform.SetParent(_root, true);
			}
			else
			{
				transform.localPosition = _position;
				transform.localScale = Vector3.one;
				transform.SetParent(_root, false);
			}
			transform.gameObject.AddComponent<Billboard>();
		}
		return transform;
	}

	public static Transform GetBubbleNode(Transform _root)
	{
		return GetBubbleNode(_root, new Vector3(0f, 2.65f, 0f));
	}

	private static void DisableGroup(Transform _nodeRoot, int _index = 0)
	{
		if (_nodeRoot.childCount > _index)
		{
			_nodeRoot.GetChild(_index).gameObject.SetActive(false);
		}
	}

	private static void EnableGroup(Transform _nodeRoot, int _index = 0)
	{
		if (_nodeRoot.childCount > _index)
		{
			_nodeRoot.GetChild(_index).gameObject.SetActive(true);
		}
	}

	private static void BubbleSetParent(Transform _bubbleTransform, Transform _targetNode)
	{
		_bubbleTransform.SetParent(_targetNode);
		_bubbleTransform.localPosition = Vector3.zero;
		_bubbleTransform.localRotation = Quaternion.identity;
		_bubbleTransform.localScale = Vector3.one;
	}

	private static T MakeBubble<T>(Transform _prefab) where T : Bubble
	{
		Transform transform = UnityEngine.Object.Instantiate(_prefab);
		return transform.GetComponent<T>();
	}

	public static Sprite GetSprite(Icons _icon)
	{
		return instance.Icons[(uint)_icon];
	}

	public static Transform GetShine()
	{
		return instance.BubbleShinePrefab;
	}
}

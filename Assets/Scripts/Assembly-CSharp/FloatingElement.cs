using System;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using UnityEngine;

public class FloatingElement : SpawnableUI
{
	protected class TargetElement
	{
		public Transform Target;

		public Vector3 Offset;

		public UISpace Space;

		public Easing.EaseFunction Tweener;

		public TargetElement(Transform _target, Vector3 _offset, Easing.EaseFunction _tweener = null)
		{
			Target = _target;
			Offset = _offset;
			Space = ((_target as RectTransform == null) ? UISpace.WorldSpace : UISpace.ScreenSpace);
			Tweener = _tweener ?? new Easing.EaseFunction(Easing.linear);
			if (Space == UISpace.ScreenSpace)
			{
				RectTransform rectTransform = (RectTransform)Target;
				Vector3 vector = rectTransform.sizeDelta;
				Offset = Vector3.Scale(vector, -rectTransform.pivot + Vector2.one * 0.5f) + Vector3.Scale(Offset, vector) * 0.5f;
			}
		}

		public float Ease(float _left, float _right, float _value)
		{
			return Tweener(_left, _right, _value);
		}

		public Vector2 Ease(Vector2 _left, Vector2 _right, float _value)
		{
			return new Vector2(Tweener(_left.x, _right.x, _value), Tweener(_left.y, _right.y, _value));
		}

		public Vector3 Ease(Vector3 _left, Vector3 _right, float _value)
		{
			return new Vector3(Tweener(_left.x, _right.x, _value), Tweener(_left.y, _right.y, _value), Tweener(_left.z, _right.z, _value));
		}

		public Vector2 GetPosition(RectTransform _uiTarget)
		{
			if (Target == null)
			{
				return Vector2.zero;
			}
			return FloatingElement.GetPosition(Target.position, Offset, _uiTarget, Space);
		}
	}

	protected TweenAlpha alphaTweener;

	protected RectTransform rectTransform;

	protected RectTransform canvasRectT;

	protected List<TargetElement> Targets = new List<TargetElement>();

	private float currentTarget;

	[NonSerialized]
	public bool IsActive = true;

	[NonSerialized]
	public bool IsVisible = true;

	private static TargetElement nullTarget = new TargetElement(null, Vector3.zero);

	public UISpace Space
	{
		get
		{
			return GetTarget(0).Space;
		}
	}

	public Transform Target
	{
		get
		{
			return GetTarget(0).Target;
		}
	}

	public Vector3 Offset
	{
		get
		{
			return GetTarget(0).Offset;
		}
	}

	protected float CurrentTarget
	{
		get
		{
			return currentTarget;
		}
		set
		{
			currentTarget = Mathf.Clamp(value, 0f, Targets.Count - 1);
		}
	}

	public static Vector2 GetPosition(Vector3 _position, Vector3 _offset, RectTransform _uiTarget, UISpace _space = UISpace.WorldSpace)
	{
		if (_space == UISpace.ScreenSpace)
		{
			Vector2 localPoint = RectTransformUtility.WorldToScreenPoint(HUD.Camera, _position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_uiTarget, localPoint, HUD.Camera, out localPoint);
			return localPoint + (Vector2)_offset;
		}
		Vector2 localPoint2 = RectTransformUtility.WorldToScreenPoint(Camera.main, _position + _offset);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_uiTarget, localPoint2, HUD.Camera, out localPoint2);
		return localPoint2;
	}

	protected virtual void Awake()
	{
		alphaTweener = GetComponent<TweenAlpha>();
		alphaTweener.duration = 0.2f;
		rectTransform = base.transform as RectTransform;
	}

	private void OnTransformParentChanged()
	{
		if ((bool)base.transform.parent)
		{
			canvasRectT = base.transform.parent.GetComponent<RectTransform>();
		}
	}

	protected virtual void OnEnable()
	{
		alphaTweener.ResetToBeginning();
		alphaTweener.PlayForward();
	}

	protected virtual void OnDisable()
	{
	}

	protected virtual void OnShow()
	{
	}

	protected virtual void OnHide()
	{
	}

	public void Show()
	{
		OnShow();
		alphaTweener.PlayForward();
		alphaTweener.onFinished = null;
	}

	public void Hide()
	{
		OnHide();
		Despawn();
	}

	protected TargetElement GetTarget(int _index)
	{
		if (Targets.Count == 0)
		{
			return nullTarget;
		}
		_index = Mathf.Clamp(_index, 0, Targets.Count - 1);
		return Targets[_index];
	}

	public virtual void Set(Transform _target, Vector3 _offset, Easing.EaseFunction _tweener = null)
	{
		RectTransform rectTransform = _target as RectTransform;
		if (rectTransform != null)
		{
			WindowBase windowBase = rectTransform.GetComponentsInParent<WindowBase>(true).First();
			if (windowBase != null)
			{
				int siblingIndex = windowBase.transform.GetSiblingIndex();
				base.transform.SetParent(windowBase.transform.parent, false);
				base.transform.SetSiblingIndex(siblingIndex + 1);
			}
		}
		canvasRectT = base.transform.parent.GetComponent<RectTransform>();
		Targets.Clear();
		Add(_target, _offset, _tweener);
	}

	public virtual void Add(Transform _target, Vector3 _offset, Easing.EaseFunction _tweener = null)
	{
		Targets.Add(new TargetElement(_target, _offset, _tweener));
	}

	protected virtual void OnUpdate(TargetElement _left, TargetElement _right, float _mix)
	{
	}

	private void LateUpdate()
	{
		for (int num = Targets.Count - 1; num >= 0; num--)
		{
			if (Targets[num].Target == null)
			{
				Targets.RemoveAt(num);
			}
		}
		if (Targets.Count == 0)
		{
			FloatingGUI.CheckUnused();
			return;
		}
		Vector2 vector;
		if (Targets.Count > 1)
		{
			int num2 = Mathf.FloorToInt(CurrentTarget);
			TargetElement target = GetTarget(num2);
			TargetElement target2 = GetTarget(num2 + 1);
			float num3 = CurrentTarget - (float)num2;
			vector = target.Ease(target.GetPosition(canvasRectT), target2.GetPosition(canvasRectT), num3);
			OnUpdate(target, target2, num3);
		}
		else
		{
			TargetElement target3 = GetTarget(0);
			vector = target3.GetPosition(canvasRectT);
			OnUpdate(target3, target3, 0f);
		}
		rectTransform.localPosition = vector;
	}
}

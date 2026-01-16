using System.Collections.Generic;
using Candlelight;
using UnityEngine;

[AddComponentMenu("Miscellaneous/Billboard")]
[ExecuteInEditMode]
public class Billboard : MonoBehaviour
{
	[Header("Options")]
	public bool Flip;

	public bool FlipWithScale;

	public bool FlipRandom;

	private Transform trans;

	[SerializeField]
	[PropertyBackingField("UseWarmup")]
	private bool useWarmup;

	[SerializeField]
	[HideInInspector]
	private Sprite UsedSprite;

	[SerializeField]
	[HideInInspector]
	private SpriteRenderer[] NoneRenderers;

	private bool initialized;

	public bool UseWarmup
	{
		get
		{
			return useWarmup;
		}
		set
		{
			useWarmup = value;
			OnEnable();
		}
	}

	private void Rotate(Camera cam = null)
	{
		cam = cam ?? Camera.current;
		if (cam != null)
		{
			ApplyBillboardRotation(base.transform, cam, GetFlipped(), FlipWithScale);
		}
	}

	private bool GetFlipped()
	{
		if (!FlipRandom)
		{
			return Flip;
		}
		if (trans == null)
		{
			trans = base.transform;
		}
		return (Mathf.Pow(trans.position.x * 4172.452f, 1.8f) + Mathf.Pow(trans.position.y * 2409.124f, 4.2f)) % 20f >= 10f;
	}

	public static void ApplyBillboardRotation(Transform _objectTransform, Camera _camera, bool _flip = false, bool _flipWithScale = false, bool _nullifyZ = true)
	{
		if (_camera == null)
		{
			_camera = Camera.main;
			if (_camera == null)
			{
				return;
			}
		}
		_objectTransform.rotation = _camera.transform.rotation;
		Quaternion rotation = _camera.transform.rotation;
		Vector3 eulerAngles = rotation.eulerAngles;
		eulerAngles.z = 0f;
		rotation.eulerAngles = eulerAngles;
		_objectTransform.rotation = rotation;
		if (!_nullifyZ)
		{
			Quaternion localRotation = _objectTransform.localRotation;
			Vector3 eulerAngles2 = localRotation.eulerAngles;
			eulerAngles2.z = 0f;
			localRotation.eulerAngles = eulerAngles2;
			_objectTransform.localRotation = localRotation;
		}
		if (_flip)
		{
			if (!_flipWithScale)
			{
				_objectTransform.Rotate(0f, 180f, 0f);
				_objectTransform.localScale = _objectTransform.localScale.Abs();
			}
			else
			{
				_objectTransform.localScale = Vector3.Scale(_objectTransform.localScale.Abs(), new Vector3(-1f, 1f, 1f));
			}
		}
		else if (_objectTransform.localScale.x < 0f)
		{
			_objectTransform.localScale = _objectTransform.localScale.Abs();
		}
	}

	public static void ApplyBillboardRotation(Transform _objectTransform, Quaternion _rotation, bool _flip = false, bool _flipWithScale = false)
	{
		_objectTransform.rotation = _rotation;
		Quaternion rotation = _rotation;
		Vector3 eulerAngles = rotation.eulerAngles;
		eulerAngles.z = 0f;
		rotation.eulerAngles = eulerAngles;
		_objectTransform.rotation = rotation;
		if (_flip)
		{
			if (!_flipWithScale)
			{
				_objectTransform.Rotate(0f, 180f, 0f);
			}
			else
			{
				_objectTransform.localScale = Vector3.Scale(_objectTransform.localScale.Abs(), new Vector3(-1f, 1f, 1f));
			}
		}
		else if (_objectTransform.localScale.x < 0f)
		{
			_objectTransform.localScale = _objectTransform.localScale.Abs();
		}
	}

	private void OnEnable()
	{
		initialized = true;
		trans = base.transform;
		Rotate(Camera.main);
		if (initialized)
		{
			return;
		}
		SpriteRenderer[] array = null;
		if (!UseWarmup)
		{
			return;
		}
		if (NoneRenderers == null)
		{
			array = GetComponentsInChildren<SpriteRenderer>(true);
			List<SpriteRenderer> list = new List<SpriteRenderer>(array.Length);
			UsedSprite = null;
			SpriteRenderer[] array2 = array;
			foreach (SpriteRenderer spriteRenderer in array2)
			{
				if (spriteRenderer.sprite != null)
				{
					if (UsedSprite == null)
					{
						UsedSprite = spriteRenderer.sprite;
					}
				}
				else
				{
					list.Add(spriteRenderer);
				}
			}
			NoneRenderers = list.ToArray();
		}
		SpriteRenderer[] noneRenderers = NoneRenderers;
		foreach (SpriteRenderer spriteRenderer2 in noneRenderers)
		{
			if (!(spriteRenderer2 == null))
			{
				spriteRenderer2.sprite = UsedSprite;
				spriteRenderer2.sprite = null;
			}
		}
	}

	private void OnDisable()
	{
		if (trans.localScale.x < 0f)
		{
			Flip = true;
			FlipWithScale = true;
		}
	}

	private void OnTransformParentChanged()
	{
		if (base.enabled)
		{
			Rotate(Camera.main);
		}
	}
}

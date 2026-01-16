using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
[ExecuteInEditMode]
public class TableItem : MonoBehaviour, IClickable, IEventSystemHandler
{
	public ItemTableController Owner;

	[SerializeField]
	private bool altered;

	public Sprite[] CustomGrowthSprites = new Sprite[0];

	public Sprite CustomDropSprite;

	private const float targetScale = 0.4f;

	private const float targetSize = 128f;

	[SerializeField]
	[HideInInspector]
	private bool isClickable;

	[SerializeField]
	[HideInInspector]
	private bool autoScale = true;

	public EntityProduction Drop;

	[SerializeField]
	[HideInInspector]
	private SpriteRenderer sprite;

	private BoxCollider collider;

	public bool CustomGrowth
	{
		get
		{
			return altered && CustomGrowthSprites.Length > 0;
		}
	}

	public bool CustomDrop
	{
		get
		{
			return altered && CustomDropSprite != null;
		}
	}

	public bool IsClickable
	{
		get
		{
			return isClickable;
		}
		set
		{
			isClickable = value;
			collider = GetComponent<BoxCollider>();
			if (isClickable)
			{
				if (collider == null)
				{
					collider = base.gameObject.AddComponent<BoxCollider>();
				}
				collider.isTrigger = true;
				if (sprite != null)
				{
					Set(sprite.sprite);
				}
			}
			else if (collider != null)
			{
				UnityEngine.Object.DestroyImmediate(collider);
				collider = null;
			}
		}
	}

	public bool AutoScale
	{
		get
		{
			return autoScale;
		}
		set
		{
			autoScale = value;
			if (sprite != null)
			{
				Set(sprite.sprite, false);
			}
		}
	}

	public static event Action<TableItem> OnClick;

	private void Awake()
	{
		collider = GetComponent<BoxCollider>();
	}

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			GameCamera.OnClickEntity += Entity;
		}
	}

	private void OnDisable()
	{
		if (Application.isPlaying && GameCamera.instance != null)
		{
			GameCamera.OnClickEntity -= Entity;
		}
	}

	private Transform Entity(Transform _target, bool _isLongPress)
	{
		if (!_isLongPress)
		{
			return _target;
		}
		return (!(_target == base.transform)) ? _target : Owner.transform;
	}

	public void Reset()
	{
		Drop = null;
		sprite = GetComponent<SpriteRenderer>();
		base.gameObject.SetActive(false);
	}

	public void Set(EntityDrop _drop)
	{
		Set(_drop, (!(_drop.AsItem != null)) ? null : _drop.AsItem.icon);
	}

	public void Set(EntityDrop _drop, Sprite _sprite)
	{
		Set(_sprite);
		Drop = _drop;
	}

	public void Set(Sprite _sprite, bool _resetDrop = true)
	{
		if (_resetDrop)
		{
			Drop = null;
		}
		base.gameObject.SetActive(_sprite != null);
		if (!(_sprite == null) && !(sprite.sprite == _sprite))
		{
			sprite.sprite = _sprite;
			float num2;
			if (autoScale)
			{
				Vector2 vector = sprite.sprite.Size();
				float num = Mathf.Max(vector.x, vector.y);
				num2 = 0.4f * (128f / num);
				base.transform.localScale = new Vector3(num2, num2, num2);
			}
			else
			{
				num2 = base.transform.localScale.x;
			}
			if (isClickable && autoScale)
			{
				float num3 = 0.5f / num2;
				collider.size = new Vector3(num3, num3, 2f * num3);
				collider.center = new Vector3(0f, 0f, 0f - num3);
			}
		}
	}

	public void OnTap()
	{
		TableItem.OnClick.Execute(this);
	}

	public bool TryClaim()
	{
		EntityDrop entityDrop = Drop as EntityDrop;
		if (entityDrop == null)
		{
			return false;
		}
		Player player = Owner.View.Entity.Player;
		if (!player.IsCurrent())
		{
			return false;
		}
		Drop = null;
		if (Owner.Data.ClaimDrop(entityDrop, Owner.SplitDrop))
		{
			return true;
		}
		Drop = entityDrop;
		return false;
	}
}

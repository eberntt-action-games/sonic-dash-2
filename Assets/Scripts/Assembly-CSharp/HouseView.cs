using Foranj.SDK.Entities;
using UnityEngine;

public class HouseView : MonoBehaviour, IEntityView
{
	[SerializeField]
	private SpriteRenderer TargetImage;

	public void SetImage(Sprite _sprite)
	{
		if (TargetImage != null)
		{
			TargetImage.sprite = _sprite;
		}
	}

	public void SetFlip(bool _isFlipped)
	{
		if (TargetImage != null)
		{
			TargetImage.transform.localScale = ((!_isFlipped) ? Vector3.one : new Vector3(-1f, 1f, 1f));
		}
	}

	public void Init(EntityBase _base, EntityData _data)
	{
		if (!(_base is EntityBuilder))
		{
			SetImage(_data.icon);
		}
		else
		{
			SetImage(((EntityBuilder)_base).Entity.icon);
		}
	}
}

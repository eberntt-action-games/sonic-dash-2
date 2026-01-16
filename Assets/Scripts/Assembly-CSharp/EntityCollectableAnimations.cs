using System;
using System.Collections;
using Foranj.SDK.Entities;
using UnityEngine;

public class EntityCollectableAnimations : MonoBehaviour
{
	[Serializable]
	public class ItemAnimation
	{
		public ItemData Data;

		public GameObject Prefab;
	}

	public ItemAnimation[] Animations;

	private void Awake()
	{
		EntityCollectable.OnCollectAnimation += OnCollect;
	}

	private void Destroy()
	{
		EntityCollectable.OnCollectAnimation -= OnCollect;
	}

	private IEnumerator OnCollect(EntityCollectable _entityCollectable)
	{
		if (_entityCollectable == null)
		{
			return null;
		}
		ItemAnimation[] animations = Animations;
		foreach (ItemAnimation itemAnimation in animations)
		{
			if (itemAnimation.Data == _entityCollectable.ItemRequired && itemAnimation.Prefab != null)
			{
				return Animation(_entityCollectable, itemAnimation.Prefab);
			}
		}
		return null;
	}

	private IEnumerator Animation(EntityBase _owner, GameObject _prefab)
	{
		Transform trans = UnityEngine.Object.Instantiate(_prefab).transform;
		trans.position = _owner.ViewObjectWorldPosition - GameCamera.instance.transform.forward * 0.25f;
		trans.gameObject.SetActive(true);
		ComponentMapObjectData map = _owner.GetData<ComponentMapObjectData>();
		if (map != null)
		{
			map.IsClickableSet(this, false, byte.MaxValue);
		}
		Vector3 scl = Vector3.one * 0.95f;
		TweenScaleMulti.Begin(_owner.ViewGameObject, 2f, _owner.ViewObjectTransform.localScale, Vector3.one, scl, Vector3.one, scl, Vector3.one, scl, Vector3.one, scl, Vector3.one);
		Animator anim = trans.GetComponentInChildren<Animator>();
		if (anim == null)
		{
			yield return new WaitForSeconds(5f);
		}
		else
		{
			yield return null;
			AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
			yield return new WaitForSeconds(Mathf.Max(3f, state.length * (1f - state.normalizedTime)));
		}
		if (map != null)
		{
			map.IsClickableReset(this);
		}
		TweenScaleMulti.Begin(trans.gameObject, 0.4f, trans.localScale, Vector3.one, Vector3.zero);
		UnityEngine.Object.Destroy(trans.gameObject, 0.45f);
	}
}

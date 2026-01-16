using System;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using UnityEngine;

public class EntitySnowmanView : MonoBehaviour, IEntityView
{
	[Serializable]
	private class ItemModifier
	{
		[Serializable]
		public class SpriteLink
		{
			public SpriteRenderer Renderer;

			public Sprite Sprite;
		}

		[Id(typeof(ItemDatabase))]
		public int ItemID;

		public SpriteLink[] Links = new SpriteLink[0];
	}

	[NonSerialized]
	public EntitySnowman Owner;

	public Animator Anim;

	public StringHashed Idle = "stay";

	public StringHashed Build = "birth_1";

	[SerializeField]
	private ItemModifier[] mods = new ItemModifier[0];

	private bool renderersDisabled;

	private void Reset()
	{
		Anim = GetComponentInChildren<Animator>(true);
	}

	public void Init(EntityBase _base, EntityData _data)
	{
		Owner = _base as EntitySnowman;
		OnEnable();
	}

	private void OnEnable()
	{
		if (!(Owner == null))
		{
			OnDisable();
			Owner.OnStateChangedEvent += StateChanged;
			Owner.OnItemAcquired += Sold;
			StateChanged(Owner, Owner.CurrentEntityState);
		}
	}

	private void OnDisable()
	{
		if (!(Owner == null))
		{
			Owner.OnStateChangedEvent -= StateChanged;
			Owner.OnItemAcquired -= Sold;
		}
	}

	private void Sold(Item[] _items)
	{
		for (int i = 0; i < mods.Length; i++)
		{
			ItemModifier itemModifier = mods[i];
			if (Owner.ItemsAcquired.Contains(itemModifier.ItemID))
			{
				ItemModifier.SpriteLink[] links = itemModifier.Links;
				foreach (ItemModifier.SpriteLink spriteLink in links)
				{
					ClickerObjectBase.PlayPuff(spriteLink.Renderer.transform.position);
				}
			}
		}
		UpdateView();
	}

	public void UpdateView()
	{
		renderersDisabled = true;
		for (int i = 0; i < mods.Length; i++)
		{
			ItemModifier.SpriteLink[] links = mods[i].Links;
			foreach (ItemModifier.SpriteLink spriteLink in links)
			{
				spriteLink.Renderer.enabled = false;
			}
		}
		for (int k = 0; k < mods.Length; k++)
		{
			ItemModifier itemModifier = mods[k];
			if (Owner.ItemsAcquired.Contains(itemModifier.ItemID))
			{
				ItemModifier.SpriteLink[] links2 = itemModifier.Links;
				foreach (ItemModifier.SpriteLink spriteLink2 in links2)
				{
					spriteLink2.Renderer.enabled = true;
					spriteLink2.Renderer.sprite = spriteLink2.Sprite;
				}
			}
		}
	}

	private void StateChanged(EntityBase _entityBase, EntityState _entityState)
	{
		if (_entityState == EntityState.UPGRADE)
		{
			Anim.Play(Build.Hash);
			UpdateView();
			return;
		}
		if (renderersDisabled)
		{
			for (int i = 0; i < mods.Length; i++)
			{
				ItemModifier.SpriteLink[] links = mods[i].Links;
				foreach (ItemModifier.SpriteLink spriteLink in links)
				{
					spriteLink.Renderer.enabled = true;
				}
			}
			renderersDisabled = false;
		}
		Anim.Play(Idle.Hash);
	}
}

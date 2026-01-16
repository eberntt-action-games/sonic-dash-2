using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using UnityEngine;

public class EntityDailyView : MonoBehaviour, IEntityView
{
	public Animator Character;

	public Animator Chest;

	private EntityDaily owner;

	private bool isHiding;

	public void Init(EntityBase _base, EntityData _data)
	{
		owner = _base as EntityDaily;
		if (!(owner == null))
		{
			owner.OnReady += OnReady;
			owner.OnBeforeCollected += OnBeforeCollected;
			owner.OnCollected += OnCollected;
			if (Chest != null)
			{
				Chest.gameObject.SetActive(false);
			}
		}
	}

	private void OnDestroy()
	{
		if (!(owner == null))
		{
			owner.OnReady -= OnReady;
			owner.OnBeforeCollected -= OnBeforeCollected;
			owner.OnCollected -= OnCollected;
			owner = null;
		}
	}

	private void OnReady()
	{
		if (isHiding)
		{
			StopAllCoroutines();
			if (Chest != null)
			{
				Chest.gameObject.SetActive(false);
			}
		}
		Item item = owner.BonusList[owner.BonusPosition];
		Bubbles.ShowCustom(owner.BubbleNode, "coin", Bubbles.BDrop(item.Data.icon));
		if (Chest != null)
		{
			Chest.gameObject.SetActive(true);
		}
	}

	private void OnBeforeCollected()
	{
		Bubbles.Hide(owner.BubbleNode, "coin");
		if (Chest != null)
		{
			owner.Player.Items.EffectDelayBegin();
		}
	}

	private void OnCollected()
	{
		if (Character != null)
		{
			Character.Play("happy");
		}
		PlayerItems.EffectStack effects = owner.Player.Items.EffectDelayEnd();
		if (!(Chest != null))
		{
			return;
		}
		Chest.SetTrigger("Open");
		foreach (PlayerItems.OnItemUpdateStack item in effects.Stack)
		{
			item.Object = Chest.gameObject;
		}
		this.CallTimeout(delegate
		{
			HideChest(effects);
		}, 3f);
	}

	private void HideChest(PlayerItems.EffectStack _effects)
	{
		owner.Player.Items.EffectDelayExecute(_effects);
		Chest.SetTrigger("Hide");
		isHiding = true;
		this.CallTimeout(HideChest, 5f);
	}

	public void HideChest()
	{
		if (Chest != null)
		{
			Chest.gameObject.SetActive(false);
		}
		isHiding = false;
	}
}

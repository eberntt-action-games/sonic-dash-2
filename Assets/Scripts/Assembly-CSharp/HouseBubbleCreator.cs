using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

public static class HouseBubbleCreator
{
	[RuntimeInitializeOnLoadMethod]
	private static void Init()
	{
		EntityProducer.OnReady += ShowBubble;
		EntityProducer.OnIdle += OnIdle;
		EntityProducer.OnCollect += OnStart;
		EntityProducer.OnStart += OnStart;
		EntityProducer.OnBonusEnd += OnBonusEnd;
		EntityPlant.OnCollect += EntityPlant_OnCollect;
		EntityPlant.OnReady += ShowBubble;
	}

	private static void EntityPlant_OnCollect(EntityPlant plant)
	{
		if (plant.Player.IsCurrent() && !(plant.ViewObject == null))
		{
			Bubbles.StopNodeRoutines(plant.BubbleNode);
			Bubbles.HideAll(plant.BubbleNode, true);
			plant.ViewObject.StopAllCoroutines();
			if (plant.GotDrop())
			{
				plant.ViewObject.StartCoroutine(WaitAndShowBubble(1f, plant));
			}
		}
	}

	private static IEnumerator WaitAndShowBubble(float sec, EntityPlant plant)
	{
		yield return new WaitForSeconds(sec);
		ShowBubble(plant);
	}

	private static void OnBonusEnd(EntityProducer _entityProducer)
	{
		if (_entityProducer.IsIdle())
		{
			OnIdle(_entityProducer);
			return;
		}
		Bubbles.HideAll(_entityProducer.BubbleNode);
		ShowBubble(_entityProducer);
	}

	private static void OnStart(EntityProducer _entityProducer)
	{
		if (_entityProducer.Player.IsCurrent() && !_entityProducer.jobs.GotDrop() && !(_entityProducer.ViewObject == null))
		{
			Bubbles.StopNodeRoutines(_entityProducer.BubbleNode);
			EntityMovingProducer entityMovingProducer = _entityProducer as EntityMovingProducer;
			Bubbles.HideAll(_entityProducer.BubbleNode, entityMovingProducer == null);
			if (entityMovingProducer != null && entityMovingProducer.Charges == entityMovingProducer.ChargesMax)
			{
				BubbleGroup bubbleGroup = Bubbles.ShowCustom(_entityProducer.BubbleNode, Bubbles.BSmile());
				Bubbles.Hide(bubbleGroup, 3f);
			}
		}
	}

	private static void OnIdle(EntityProducer _entityProducer)
	{
		if (!(_entityProducer.ViewObject == null) && _entityProducer.Player.IsCurrent() && !_entityProducer.jobs.GotJob() && !_entityProducer.jobs.GotDrop() && (!(_entityProducer is EntityDatabase.IUnlockable) || ((EntityDatabase.IUnlockable)_entityProducer).IsRepaired))
		{
			BubbleNode bubbleNodeMono = Bubbles.GetBubbleNodeMono(_entityProducer.BubbleNode);
			bubbleNodeMono.StopAllCoroutines();
			if (_entityProducer is EntityMovingProducer)
			{
				ChangeBubble(_entityProducer);
			}
			else
			{
				bubbleNodeMono.StartCoroutine(Timeout(ChangeBubble, _entityProducer));
			}
		}
	}

	private static IEnumerator Timeout<T>(Action<T> _action, T _argument)
	{
		yield return new WaitForSeconds(1f);
		_action.Execute(_argument);
	}

	private static void ChangeBubble(EntityProducer _entityProducer)
	{
		Bubbles.Hide(_entityProducer.BubbleNode, "ind");
		switch (_entityProducer.EntityData.Category)
		{
		case EntityCategory.House:
		case EntityCategory.Farm:
			break;
		case EntityCategory.Clicker:
		{
			EntityMovingProducer entityMovingProducer = (EntityMovingProducer)_entityProducer;
			Bubbles.ShowCustom(_entityProducer.BubbleNode, "ind", Bubbles.BIcon(entityMovingProducer.Request.Data.icon));
			break;
		}
		default:
			Bubbles.ShowCustom(_entityProducer.BubbleNode, "ind", Bubbles.BZzz());
			break;
		}
	}

	private static void ShowBubble(EntityPlant plant)
	{
		if (!plant.Player.IsCurrent())
		{
			return;
		}
		Transform bubbleNode = plant.BubbleNode;
		if (!(bubbleNode == null))
		{
			if (plant.ViewObject != null)
			{
				Bubbles.StopNodeRoutines(bubbleNode);
			}
			ItemData fruit = plant.Fruit;
			Bubbles.ShowCustom(plant.BubbleNode, "ind", Bubbles.BDrop(fruit.icon));
		}
	}

	private static void ShowBubble(EntityProducer _house)
	{
		if (!_house.Player.IsCurrent() || _house is EntityFarm || (_house is EntityDatabase.IUnlockable && !((EntityDatabase.IUnlockable)_house).IsRepaired))
		{
			return;
		}
		Transform bubbleNode = _house.BubbleNode;
		if (bubbleNode == null)
		{
			return;
		}
		if (_house.ViewObject != null)
		{
			Bubbles.StopNodeRoutines(bubbleNode);
		}
		EntityDrop[] drop = _house.GetDrop();
		if (drop.Length == 0 || (_house is EntityRepairableProducer && _house.GetDrop()[0].AsItem.id == Player.Current.Items.Experience.id))
		{
			return;
		}
		List<Bubble> list = new List<Bubble>(drop.Length);
		List<int> list2 = new List<int>(drop.Length);
		foreach (EntityDrop dr in drop)
		{
			if (list2.Contains(dr.ID))
			{
				continue;
			}
			list2.Add(dr.ID);
			IconBubble bbl = Bubbles.BDrop(dr.AsItem.icon);
			bbl.onClick = delegate
			{
				if (_house.TryCollect(dr))
				{
					bbl.StartCoroutine(HideBubble(bbl.transform));
				}
			};
			list.Add(bbl);
		}
		Bubbles.ShowCustom(_house.BubbleNode, "ind", 2f, list.ToArray());
		if (_house.jobs.Settings.UseBonusTime && _house.jobs.BonusActive)
		{
			ShowShine(_house);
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
		UnityEngine.Object.DestroyImmediate(node.gameObject);
	}

	private static void ShowShine(EntityProducer _house)
	{
		if (_house.Player.IsCurrent())
		{
			Transform bubbleNode = _house.BubbleNode;
			if (!(bubbleNode == null))
			{
				Bubbles.ShowShine(bubbleNode);
			}
		}
	}
}

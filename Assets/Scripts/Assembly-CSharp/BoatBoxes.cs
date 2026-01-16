using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.EventSystems;

public class BoatBoxes : MonoBehaviour, IClickable, IEventSystemHandler
{
	public BoatBubble bubble;

	public SpriteRenderer rewardImage;

	public Animator MyAnimator;

	[NonSerialized]
	public EntityPort.Request TargetRequest;

	public Action<EntityPort.Request> OnComplete;

	public EntityPort Owner { get; set; }

	private EntityPort port
	{
		get
		{
			return Player.Current.Entities.GetEntity<EntityPort>();
		}
	}

	public void OnTap()
	{
		if (!(Player.Current != Player.Active) && TargetRequest != null)
		{
			if (!TargetRequest.IsComplete)
			{
				Pay();
			}
			else
			{
				port.GetData<ComponentMapObjectData>().OnObjectSelect();
			}
		}
	}

	private void Pay()
	{
		Payment.Pay(TargetRequest.Item, StatisticTag.RECIPE, delegate
		{
			TargetRequest.IsComplete = true;
			AudioController.Play("BoxPut");
			Init(TargetRequest);
			if (OnComplete != null)
			{
				OnComplete(TargetRequest);
			}
		}, null, port.ViewGameObject);
	}

	public void Init(EntityPort.Request _request)
	{
		if (_request == null || !FlyingShip.instance.available)
		{
			Hide();
			return;
		}
		TargetRequest = _request;
		MyAnimator.SetBool("IsLoaded", TargetRequest.IsComplete);
		MyAnimator.SetBool("GotReward", !Owner.IsCollected && Owner.IsAllCompleted());
		if (!TargetRequest.IsComplete)
		{
			bubble.Init(_request.Item, OnTap);
			if (rewardImage != null)
			{
				rewardImage.enabled = false;
			}
			return;
		}
		bubble.Active = false;
		if (rewardImage != null)
		{
			rewardImage.enabled = true;
			Item item = TargetRequest.Rewards.ToList().Find((Item x) => x.Category == ItemCategory.Tool);
			rewardImage.sprite = ((!(item != null)) ? TargetRequest.Rewards[0].Data.icon : item.Data.icon);
		}
	}

	public void OnLoad()
	{
		if (TargetRequest != null)
		{
			Init(TargetRequest);
		}
	}

	public void Load()
	{
		if (TargetRequest == null || !Owner.IsAvailible)
		{
			MyAnimator.SetBool("IsVisible", false);
			return;
		}
		MyAnimator.SetBool("IsVisible", true);
		Init(TargetRequest);
	}

	public void Hide()
	{
		MyAnimator.SetBool("IsVisible", false);
	}

	public void OnShown()
	{
	}

	public void OnHidden()
	{
		bubble.gameObject.SetActive(false);
	}
}

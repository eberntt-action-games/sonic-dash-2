using System;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.EventSystems;

public class Carriage : MonoBehaviour, IClickable, IEventSystemHandler
{
	[SerializeField]
	private Animator animator;

	[SerializeField]
	private GameObject readyEffect;

	[SerializeField]
	private BoatBubble bubble;

	private const string CloseAnimName = "stay_takes";

	private const string OpenAnimName = "stay_give";

	private const string GoAnimName = "go";

	private const string SpeedUpGoAnimName = "run";

	private const string StopAnimName = "stay_wait";

	private const string GotovAnimName = "stay_money";

	private bool closed = true;

	private Camelcade camelcade;

	public Action<EntityPort.Request> OnComplete;

	public Collider MyCollider { get; set; }

	public EntityPort.Request TargetRequest { get; set; }

	public void Go(bool _isSpeedUp)
	{
		if (!MyCollider.enabled)
		{
			Clear();
			animator.CrossFade((!_isSpeedUp) ? "go" : "run", 0f);
		}
	}

	private void ItemUpdate(Player _p, int _pid, int _pcount, StatisticTag _pStatisticTag)
	{
		if (TargetRequest == null)
		{
			PlayerItems.ItemsUpdatedEventGlobal -= ItemUpdate;
		}
		else
		{
			RefreshBubbleView();
		}
	}

	public void Clear()
	{
		PlayerItems.ItemsUpdatedEventGlobal -= ItemUpdate;
		bubble.Active = false;
	}

	private void Awake()
	{
		MyCollider = GetComponent<Collider>();
		camelcade = GetComponentInParent<Camelcade>();
	}

	private void OnDestroy()
	{
		PlayerItems.ItemsUpdatedEventGlobal -= ItemUpdate;
	}

	public void OnTap()
	{
		if (!Player.Active.IsCurrent())
		{
			return;
		}
		if (TargetRequest != null && TargetRequest.Item != null)
		{
			if (!TargetRequest.IsComplete)
			{
				CompleteRequest();
			}
		}
		else
		{
			camelcade.Owner.TakeRewards();
		}
	}

	private void CompleteRequest()
	{
		if (TargetRequest != null)
		{
			Payment.Pay(TargetRequest.Item, StatisticTag.QUEST, delegate
			{
				TargetRequest.IsComplete = true;
				OnComplete(TargetRequest);
				Init(TargetRequest);
				TargetRequest = null;
			}, null, (!(camelcade == null)) ? camelcade.gameObject : null);
		}
	}

	public void SetScale(Vector3 _scale)
	{
		base.transform.localScale = _scale;
	}

	public void Init(EntityPort.Request _request)
	{
		if (camelcade.Owner.IsAllCompleted())
		{
			if (camelcade.available)
			{
				animator.CrossFade("stay_money", 0f);
				readyEffect.SetActive(true);
			}
		}
		else
		{
			if (readyEffect != null)
			{
				readyEffect.SetActive(false);
			}
			if (camelcade.available && _request != null && !_request.IsComplete)
			{
				animator.CrossFade("stay_wait", 0f);
			}
		}
		if (!closed)
		{
			ClickerObjectBase.PlayPuff(base.transform.position);
			Clear();
		}
		if (!camelcade.Owner.IsAvailable || _request == null || camelcade.Owner.IsAllCompleted())
		{
			return;
		}
		TargetRequest = _request;
		if (!TargetRequest.IsComplete)
		{
			if (camelcade.available && TargetRequest.Item != null)
			{
				RefreshBubbleView();
				PlayerItems.ItemsUpdatedEventGlobal += ItemUpdate;
				closed = false;
				animator.CrossFade("stay_wait", 0f);
			}
		}
		else
		{
			animator.CrossFade("stay_takes", 0f);
			closed = true;
		}
	}

	private void RefreshBubbleView()
	{
		Clear();
		Item item = TargetRequest.Item;
		bubble.Init(item, OnTap);
	}

	public void Load()
	{
		if (TargetRequest != null && TargetRequest.IsComplete)
		{
			Init(TargetRequest);
		}
		else
		{
			base.gameObject.SetActive(true);
		}
	}

	public void PlayCollect()
	{
		animator.CrossFade("stay_give", 0f);
	}
}

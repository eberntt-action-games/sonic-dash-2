using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using UnityEngine;

public class EntityAdministration : EntityRepairable
{
	[SerializeField]
	[Id(typeof(ItemDatabase))]
	private int notifyItemId;

	protected ComponentMapObjectData map;

	protected ComponentAnimatorData anim;

	protected override void Init()
	{
		base.Init();
		map = GetData<ComponentMapObjectData>();
		anim = GetData<ComponentAnimatorData>();
		map.IsDraggable = false;
		base.OnConfirm += EntityHouse_OnConfirm;
		Player.OnLevelUp += Player_OnLevelUp;
	}

	protected override void CompleteRepairing()
	{
		base.CompleteRepairing();
		base.ViewObject.StartCoroutine(TryShowBubble(2f));
	}

	private IEnumerator TryShowBubble(float cooldown)
	{
		yield return new WaitForSeconds(cooldown);
		if (GUIManager.Instance.GetWindow<UIRoulette>().isFree)
		{
			IconBubble iconBubble = Bubbles.BIcon(ItemDatabase.instance[notifyItemId].icon);
			Bubbles.ShowCustom(base.BubbleNode, "casino", iconBubble);
			UIRoulette.OnRolled += UIRoulette_OnRolled;
		}
	}

	private void UIRoulette_OnRolled()
	{
		Bubbles.Hide(base.BubbleNode);
		UIRoulette.OnRolled -= UIRoulette_OnRolled;
	}

	private void Player_OnLevelUp(Player player)
	{
		RefreshView();
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		RefreshView();
		if (base.IsRepaired)
		{
			base.ViewObject.StartCoroutine(TryShowBubble(1f));
		}
	}

	private void RefreshView()
	{
		if (!isRepaired)
		{
			SetVisibility(0.6f);
			anim.SwitchToState((base.RepairInfo == null || base.RepairInfo.Level > base.Player.level) ? "off" : "ready");
		}
	}

	private void EntityHouse_OnConfirm(bool obj)
	{
		SetVisibility(1f);
		anim.SwitchToState("on");
		base.OnConfirm -= EntityHouse_OnConfirm;
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		base.Destroy(_isClearing, _removeViewObject);
		base.OnConfirm -= EntityHouse_OnConfirm;
		UIRoulette.OnRolled -= UIRoulette_OnRolled;
	}

	private void SetVisibility(float opacity)
	{
		if (!(base.ViewObject == null))
		{
			SpriteRenderer[] componentsInChildren = base.ViewObject.GetComponentsInChildren<SpriteRenderer>();
			foreach (SpriteRenderer spriteRenderer in componentsInChildren)
			{
				spriteRenderer.color = new Color(1f, 1f, 1f, opacity);
			}
		}
	}
}

using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;
using UnityEngine.UI;

public class HouseHintBubble : Bubble
{
	[SerializeField]
	private Image icon;

	[SerializeField]
	private Text textProfit;

	[SerializeField]
	private Text textBonus;

	private EntityView entityView;

	public void Set(EntityView entityView)
	{
		GameCamera.instance.onDragEnd -= OnDragEnd;
		GameCamera.instance.onDragCellProgress -= instance_onDragCellProgress;
		this.entityView = entityView;
		ComponentJobQueueData data = entityView.Entity.GetData<ComponentJobQueueData>();
		if (data != null)
		{
			EntityProducer entityProducer = data.Entity as EntityProducer;
			if (entityProducer == null || data.Settings.RecipeList.Count < 1)
			{
				base.gameObject.SetActive(false);
				return;
			}
			GameCamera.instance.onDragEnd += OnDragEnd;
			GameCamera.instance.onDragCellProgress += instance_onDragCellProgress;
			ItemCraftData drop = data.Settings.RecipeList[0];
			SetHouseInfo(new EntityDrop(drop), new Dictionary<ItemData, float>());
		}
	}

	private bool instance_onDragCellProgress()
	{
		if (entityView == null)
		{
			Hide();
			return false;
		}
		ComponentJobQueueData data = entityView.Entity.GetData<ComponentJobQueueData>();
		if (data == null)
		{
			Hide();
			return false;
		}
		EntityProducer entityProducer = data.Entity as EntityProducer;
		if (entityProducer == null || data.Settings.RecipeList.Count < 1)
		{
			Hide();
			return false;
		}
		ItemCraftData drop = data.Settings.RecipeList[0];
		SetHouseInfo(new EntityDrop(drop), new Dictionary<ItemData, float>());
		return true;
	}

	public void SetHouseInfo(EntityDrop item, Dictionary<ItemData, float> dropCountKoefs)
	{
		int count = item.Count;
		icon.sprite = item.AsItem.icon;
		if (dropCountKoefs != null)
		{
			float orDefault = dropCountKoefs.GetOrDefault(item.AsItem, 1f);
			count = Mathf.RoundToInt((float)count * orDefault);
			textProfit.text = count.ToString();
			textBonus.text = BonusText(orDefault - 1f);
			icon.sprite = item.AsItem.icon;
		}
		else
		{
			textProfit.text = count.ToString();
			textBonus.text = BonusText(0f);
		}
	}

	private void Hide()
	{
		GameCamera.instance.onDragEnd -= OnDragEnd;
		GameCamera.instance.onDragCellProgress -= instance_onDragCellProgress;
		base.gameObject.SetActive(false);
	}

	private void OnDragEnd()
	{
		GameCamera.instance.onDragEnd -= OnDragEnd;
		GameCamera.instance.onDragCellProgress -= instance_onDragCellProgress;
		Transform transform = ((!(base.transform.parent != null)) ? null : base.transform.parent.parent);
		if (transform != null)
		{
			Bubbles.Hide(transform, base.transform.parent.name);
		}
	}

	public string BonusText(float bonus)
	{
		return "+" + Mathf.RoundToInt(bonus * 100f) + "%";
	}
}

using Foranj.SDK.Entities;
using UnityEngine;

public class UIClearableObject : UIFeedBase
{
	protected override void SetTargets(EntityBase _entity)
	{
		EntityClearable entityClearable = _entity as EntityClearable;
		if (entityClearable != null)
		{
			targets = new EntityBase[1] { entityClearable };
			entityClearable.OnClearEnd += OnCleared;
		}
		else
		{
			targets = null;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		EntityClearable entityClearable = base.target as EntityClearable;
		if (entityClearable != null)
		{
			entityClearable.OnClearEnd -= OnCleared;
		}
	}

	private void OnCleared(bool _b)
	{
		if (_b)
		{
			base.target = null;
			Close();
		}
	}

	protected override void ReciepeDragStart(int _reciepeId)
	{
		base.ReciepeDragStart(_reciepeId);
		EntityClearable entityClearable = (EntityClearable)base.target;
		entityClearable.ClearingBegin();
		HidePanelAndItems();
	}

	protected override void ReciepeDragEnd(int _receipeId, bool _isCanceled)
	{
		base.ReciepeDragEnd(_receipeId, _isCanceled);
		ShowPanel();
		EntityClearable entityClearable = (EntityClearable)base.target;
		if (entityClearable != null)
		{
			entityClearable.ClearingEnd();
		}
	}

	protected override bool DragHandle(GameObject _mouseObject, int _reciepeId)
	{
		ClearableObjectItem component = _mouseObject.GetComponent<ClearableObjectItem>();
		if (component != null && (int)component.State < 2)
		{
			if (base.target != component.Owner.Owner)
			{
				return false;
			}
			component.Life -= component.DamagePerSecond * Time.deltaTime;
			component.State = ((!(component.Life <= 0f)) ? ClearableObjectItem.ClearState.Clearing : ClearableObjectItem.ClearState.ClearingEnd);
			return true;
		}
		return false;
	}

	protected override void SetUIInfo(ref FeedUIResult _info)
	{
		_info.HarvestSprite = base.targetJob.Settings.CollectorImage;
		ShowPanel();
	}
}

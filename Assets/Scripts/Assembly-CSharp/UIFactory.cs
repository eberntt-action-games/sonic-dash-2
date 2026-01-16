using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;
using UnityEngine.UI;

public class UIFactory : UIFarm
{
	public TaskPanel TaskPanel;

	public Text attentionText;

	private EntityBusiness _factory;

	private Vector3 startPosition;

	protected override void ReciepeDragStart(int _reciepeId)
	{
		startPosition = Input.mousePosition;
		producing = ItemDatabase.instance[_reciepeId];
	}

	protected override void ReciepeDragEnd(int _receipeId, bool _isCanceled)
	{
		if (!(Vector2.Distance(startPosition, Input.mousePosition) < 50f) && _factory != null && _factory.IsIdle() && !_factory.DropIsFull())
		{
			if (_factory.StartJob(producing))
			{
				AudioController.Play("pop");
			}
			TaskPanel.Refresh();
		}
	}

	protected override void SetUIInfo(ref FeedUIResult _info)
	{
		List<ItemCraftData> recipeList = base.targetJob.Settings.RecipeList;
		if (recipeList.Count > 0)
		{
			_info.Receipes = recipeList;
		}
		ShowPanel();
	}

	protected override void SetTargets(EntityBase _entity)
	{
		base.target = _entity;
		ComponentJobQueueData data = base.target.GetData<ComponentJobQueueData>();
		data.OnDropUpdate += JobOnOnDropUpdate;
		data.OnProduceBegin += JobOnOnProduceBegin;
		data.OnProduceFinish += JobOnOnProduceBegin;
		_factory = base.target as EntityBusiness;
		attentionText.enabled = _factory.DropIsFull();
	}

	private void JobOnOnDropUpdate(ComponentJobQueueData componentJobQueueData)
	{
		if (_factory == null)
		{
			_factory = componentJobQueueData.Entity as EntityBusiness;
		}
		if (!(_factory == null))
		{
			attentionText.enabled = _factory.DropIsFull();
		}
	}

	private void JobOnOnProduceBegin(ComponentJobQueueData componentJobQueueData, EntityJob entityJob)
	{
		if (_factory == null || componentJobQueueData.Entity == _factory)
		{
			TaskPanel.Init(componentJobQueueData);
		}
	}

	public override void OnOpen()
	{
		lastZoom = GameCamera.instance.zoom;
		GameCamera.instance.Zoom(GameCamera.ZoomLevel.Close);
		TaskPanel.Open();
		base.OnOpen();
	}

	protected override void AfterInit()
	{
		base.AfterInit();
		TaskPanel.Init(base.targetJob);
	}

	public override bool Open(EntityBase _entity)
	{
		EntityProducer entityProducer = _entity as EntityProducer;
		if (entityProducer != null && entityProducer.jobs.GotDrop())
		{
			entityProducer.TryCollect();
			return false;
		}
		base.Open(_entity);
		return true;
	}

	public override void OnClose()
	{
		if (lastZoom >= 0f)
		{
			GameCamera.instance.Zoom(lastZoom);
			lastZoom = -1f;
		}
		TaskPanel.Close();
		_factory = null;
		base.OnClose();
	}
}

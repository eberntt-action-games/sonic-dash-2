using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Fences;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Road;
using Foranj.SDK.Tools;
using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(ComponentJobQueue), typeof(ComponentMapObject))]
public class EntityBuilder : EntityBase, TentGenerator.ITent, PushNotifications.ISender
{
	private bool isComplete;

	public int EntityID;

	private ComponentJobQueueData jobs;

	private static EntityData databaseEntry;

	private bool isTentOpenening;

	public MapObject MapObject
	{
		get
		{
			return GetData<ComponentMapObjectData>().mapObject;
		}
	}

	public override EntityData EntityData
	{
		get
		{
			return (!IsSet) ? base.EntityData : Entity;
		}
	}

	public bool IsComplete
	{
		get
		{
			return isComplete;
		}
		private set
		{
			isComplete = value;
			if (!(base.ViewObject == null))
			{
				ShowBubbles();
				TentGenerator component = base.ViewObject.GetComponent<TentGenerator>();
				if (!(component == null))
				{
					component.RibbonVisible = value;
				}
			}
		}
	}

	public bool IsSet { get; private set; }

	public EntityData Entity
	{
		get
		{
			return EntityDatabase.instance[EntityID];
		}
		set
		{
			EntityID = value.id;
		}
	}

	public EntityBuildData Pack { get; private set; }

	public static EntityData DatabaseEntry
	{
		get
		{
			if (databaseEntry != null)
			{
				return databaseEntry;
			}
			List<DatabaseEntry> byBehaviour = EntityDatabase.instance.GetByBehaviour<EntityBuilder>();
			if (byBehaviour == null || byBehaviour.Count == 0)
			{
				Debug.LogError("Can't find object with EntityBuilder behaviour in the database!");
				return null;
			}
			databaseEntry = (EntityData)byBehaviour[0];
			return databaseEntry;
		}
	}

	public static event Action<EntityBuilder> OnGlobalPlaced;

	public static event Action<EntityBuilder, bool> OnGlobalConfirm;

	public static event Action<EntityBase, bool> OnGlobalBuilt;

	public event Action OnPlaced;

	public event Action<bool> OnConfirm;

	public new event Action<bool> OnBuilt;

	public event Action OnFinalClick;

	static EntityBuilder()
	{
		OnGlobalConfirm += delegate
		{
			Map.BeforeDragCancel -= TryCancel;
			Map.BeforeDragEnd -= NoConfirm;
		};
	}

	protected override void Init()
	{
		jobs = GetData<ComponentJobQueueData>();
		IsComplete = false;
		OnFinalClick += SendCompleteEvent;
	}

	public void SendCompleteEvent()
	{
		OnFinalClick -= SendCompleteEvent;
	}

	private static void NoConfirm(ref bool _showConfirm)
	{
		_showConfirm = false;
	}

	private static void TryCancel(ref bool _isAllowed, bool _failedToAccept)
	{
		if (GUIManager.Instance.AnyWindowsOpened())
		{
			_isAllowed = true;
		}
		if ((GameCamera.GetRestrictions() & GameCamera.Restrictions.Clicks) > GameCamera.Restrictions.None || _failedToAccept)
		{
			_isAllowed &= !_failedToAccept;
		}
	}

	public static EntityBuilder CreateDraggable(EntityData _entity, bool takeMoney)
	{
		Map.BeforeDragCancel += TryCancel;
		Map.BeforeDragEnd += NoConfirm;
		Vector3 p = GameCamera.instance.ScreenPointToNavCoord();
		p = Map.SnapToNavGrid(p, _entity.GetSettings<ComponentMapObjectSettings>().Size.Ceil());
		EntityBuilder obj = (EntityBuilder)EntityBase.Create(DatabaseEntry, p);
		obj.ApplyEntity(_entity);
		if (obj.Pack == null)
		{
			Debug.LogError("Object " + obj.EntityData.name + " does not have a shop pack, yet was created!");
		}
		EntityView entityView = obj.ViewObjectCreate(_entity);
		entityView.GetComponentInChildren<MapObject>().StartDrag(delegate
		{
			EntityBuilder entityBuilder = obj;
			int time = ((obj.Pack != null) ? obj.Pack.time : 0);
			bool takeMoney2 = takeMoney;
			entityBuilder.BuildTimerStart(time, false, takeMoney2);
		}, delegate
		{
			obj.PayDecline();
		});
		obj.OnPlaced.Execute();
		EntityBuilder.OnGlobalPlaced.Execute(obj);
		return obj;
	}

	public static EntityBuilder CreateStatic(EntityData _entity, Vector3 _position, bool _doSnap = true)
	{
		if (_doSnap)
		{
			_position = Map.SnapToNavGrid(_position, _entity.GetSettings<ComponentMapObjectSettings>().Size.Ceil());
		}
		EntityBuilder entityBuilder = (EntityBuilder)EntityBase.Create(DatabaseEntry, _position);
		entityBuilder.ApplyEntity(_entity);
		entityBuilder.IsSet = true;
		if (entityBuilder.Pack == null)
		{
			Debug.LogWarning("Building entity that does not have a Shop Pack!");
			entityBuilder.Pack = new EntityBuildData
			{
				time = 1,
				itemType = ItemDatabase.instance.basicCurrency,
				price = 1
			};
		}
		entityBuilder.ViewObjectCreate(_entity);
		entityBuilder.jobs.AddJob(0);
		entityBuilder.jobs.DoCurrentJob();
		return entityBuilder;
	}

	protected override GameObject ViewObjectInstantiate(EntityData _entity)
	{
		GameObject gameObject;
		if (!IsSet)
		{
			gameObject = new GameObject("root");
			gameObject.SetActive(false);
			GameObject gameObject2 = base.ViewObjectInstantiate(_entity);
			gameObject2.transform.SetParent(gameObject.transform, false);
			gameObject2.transform.position = Vector3.zero;
			gameObject2.SetActive(true);
			return gameObject;
		}
		gameObject = base.ViewObjectInstantiate(base.EntityData);
		TentGenerator component = gameObject.GetComponent<TentGenerator>();
		if (component != null && Entity.Category != EntityCategory.Fence)
		{
			ComponentMapObjectSettings settings = Entity.GetSettings<ComponentMapObjectSettings>();
			component.Size = settings.WorldSize;
			ComponentMapObjectData data = GetData<ComponentMapObjectData>();
			data.OnSelectFirst += OnSelect;
			component.RibbonVisible = IsComplete;
		}
		return gameObject;
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		if (IsSet)
		{
			ShowBubbles();
		}
	}

	public void ApplyEntity(EntityData _entity)
	{
		Entity = _entity;
		Pack = _entity.GetPack(base.Player);
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		ComponentMapObjectSettings settings = _entity.GetSettings<ComponentMapObjectSettings>();
		data.CustomMapSize = new Vector3(settings.Size.x, settings.TentHeight, settings.Size.z);
		ApplyLogic();
	}

	private void ApplyLogic()
	{
		ComponentMapObjectSettings settings = Entity.GetSettings<ComponentMapObjectSettings>();
		if (!(settings != null))
		{
			return;
		}
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		Func<MapObject, EntityData, GraphNode, bool> logic = settings.GetDragLogic();
		if (logic != null)
		{
			data.IsNodeAvailable = (MapObject _o, EntityData _data, GraphNode _arg3) => logic(_o, Entity, _arg3);
		}
		data.ObjectType = settings.ObjectType;
		data.AreaMethod = settings.AreaMethod;
	}

	private void ShowBubbles()
	{
		if (Pack == null || Pack.FinalizePrice.CountSafe() != 0)
		{
			if (IsComplete)
			{
				Bubbles.ShowCustom(base.BubbleNode, "wip", Bubbles.BIcon(Bubbles.GetSprite(Icons.wip)));
			}
			else
			{
				Bubbles.Hide(base.BubbleNode, "wip");
			}
		}
	}

	private bool OnSelect(bool _isSelf)
	{
		if (!_isSelf || !IsComplete)
		{
			return false;
		}
		Item item = Pack.FinalizePrice.Find((Item it) => it.Category != ItemCategory.Currency && (int)it.Count > Player.Current.Items.ItemCount(it.id));
		if (Pack != null && Pack.FinalizePrice.CountSafe() > 0 && !isTentOpenening)
		{
			if (item != null && (int)item.Count > 0)
			{
				UIDialog.Show("build_title".Localize(), new UIDialog.Label("build_text".Localize()), new UIDialog.ItemListBuy(Pack.FinalizePrice), new UIDialog.VideoButton(new Item(item.id, 1)), new UIDialog.ButtonConfirm(delegate
				{
					Payment.Pay(Pack.FinalizePrice, StatisticTag.COMPLETE, DoOnSelect, null, base.ViewGameObject);
				}));
			}
			else
			{
				UIDialog.Show("build_title".Localize(), new UIDialog.Label("build_text".Localize()), new UIDialog.ItemListBuy(Pack.FinalizePrice), new UIDialog.ButtonConfirm(delegate
				{
					Payment.Pay(Pack.FinalizePrice, StatisticTag.COMPLETE, DoOnSelect, null, base.ViewGameObject);
				}));
			}
		}
		else
		{
			DoOnSelect();
		}
		return true;
	}

	private void DoOnSelect()
	{
		isTentOpenening = true;
		Bubbles.Hide(base.BubbleNode, "wip");
		if (this.OnFinalClick != null)
		{
			this.OnFinalClick();
		}
		else
		{
			BuiltEntity();
		}
	}

	public void BuildTimerStart(int _time, bool _forced = false, bool takeMoney = true)
	{
		if (IsSet)
		{
			Debug.LogError("Trying to build object for the second time");
		}
		else if (EntityID < 0)
		{
			Debug.LogError("Can't start constuction. Entity is not assigned!");
			Destroy();
		}
		else if (jobs.GetCurrentJob() != null)
		{
			Debug.LogWarning("Trying to set build timer even though it's already set.");
		}
		else if (Entity.Category == EntityCategory.Fence)
		{
			GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
			GraphNode graphNode = gridGraph.GetNodesInArea(new Bounds(base.ViewObjectPosition, Vector3.one)).First();
			MapObject mapObject = graphNode.mapObject;
			if (mapObject == null || mapObject.data.Entity.EntityData.Category != EntityCategory.House)
			{
				mapObject = graphNode.GetMapObjectBySafetyNode();
			}
			ViewObjectDestroy();
			if (mapObject != null && !HouseFenceBuilder.Instance.FenceExists(mapObject.data.Entity.ID, Entity.id) && (_forced || TakeMoney()))
			{
				HouseFenceBuilder.Instance.AddFence(Entity, mapObject.data.Entity.ID);
			}
			Destroy();
			EntityBuilder.OnGlobalConfirm.Execute(this, true);
		}
		else if (_forced || !takeMoney || TakeMoney())
		{
			if (!takeMoney)
			{
				base.Player.Entities.RemoveEntityFromStorage(Entity);
				_time = 0;
			}
			if (_time <= 0)
			{
				IsSet = true;
				this.OnConfirm.Execute(true);
				EntityBuilder.OnGlobalConfirm.Execute(this, true);
				BuiltEntity();
			}
			else
			{
				IsSet = true;
				ViewObjectDestroy();
				ViewObjectCreate(base.ViewObjectPosition);
				jobs.AddJob(_time);
				jobs.OnProduceFinish += OnBuildFinished;
				this.OnConfirm.Execute(true);
				EntityBuilder.OnGlobalConfirm.Execute(this, true);
			}
		}
	}

	private void OnBuildFinished(ComponentJobQueueData data, EntityJob job)
	{
		AudioController.Play("build");
		jobs.OnProduceFinish -= OnBuildFinished;
	}

	private void BuildPath()
	{
		if ((Entity.Category == EntityCategory.Factory || Entity.Category == EntityCategory.Farm || Entity.Category == EntityCategory.House || Entity.Category == EntityCategory.Administration) && base.ViewObject != null)
		{
			MapObject mapObject = base.ViewObject.Entity.GetData<ComponentMapObjectData>().mapObject;
			Map.ApplyNavArea(mapObject.BoundingBoxCeiled, mapObject);
			ComponentMapObjectSettings settings = mapObject.data.Settings;
			Vector3 vector = base.ViewObjectPosition;
			if (settings.EntrancePosition == Vector3.zero)
			{
				settings = Entity.GetSettings<ComponentMapObjectSettings>();
			}
			if (settings.SpecifyEntrance)
			{
				vector = ComponentMapObjectData.EntrancePosition(vector, settings.PreEntrancePosition, mapObject.IsFlipped);
			}
			GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
			Map.instance.StartCoroutine(Foranj.SDK.Road.Path.Instance.BuildPathForHouse(gridGraph.GetNodesInArea(mapObject.BoundingBox), vector));
		}
	}

	private bool TakeMoney()
	{
		int id = ((Pack == null) ? ItemDatabase.instance.basicCurrencyId : Pack.itemType.id);
		int num = ((Pack != null) ? Pack.price : 0);
		if (!base.Player.Items.RemoveItem(id, num, base.ViewGameObject, StatisticTag.BUILD))
		{
			Payment.Pay(new Item(id, num), StatisticTag.BUILD, delegate
			{
				BuildTimerStart((Pack != null) ? Pack.time : 0, true);
			}, PayDecline, base.ViewGameObject);
			return false;
		}
		return true;
	}

	private void PayDecline()
	{
		this.OnConfirm.Execute(false);
		EntityBuilder.OnGlobalConfirm.Execute(this, false);
		if (Pack == null || Pack.time == 0)
		{
			this.OnBuilt.Execute(false);
			EntityBuilder.OnGlobalBuilt.Execute(this, false);
		}
		ViewObjectDestroy();
		Destroy();
	}

	public void BuildTimerComplete()
	{
		jobs.DoCurrentJob();
	}

	public void BuiltEntity(bool _leaveObject = false, bool addExp = true)
	{
		BuildTimerComplete();
		EntityData entity = Entity;
		if (entity == null)
		{
			Debug.LogError("Entity with ID " + EntityID + " does not exists. Can't build it");
			Destroy();
			return;
		}
		EntityBase entityBase = EntityBase.Create(entity, base.ViewObjectPosition, null, Controller);
		if (base.JSONData != null)
		{
			entityBase.Deserialize(base.JSONData);
		}
		entityBase.OnBuilt();
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		ComponentMapObjectData data2 = entityBase.GetData<ComponentMapObjectData>();
		data2.IsFlipped = data.IsFlipped;
		entityBase.ViewObjectCreate();
		if (Pack == null)
		{
			EntityBuildData entityBuildData = (Pack = Entity.GetPack(base.Player));
			EntityBuildData entityBuildData2 = entityBuildData;
			if (entityBuildData2 == null)
			{
				Debug.LogError("ShopPack for " + entity.name + " is Null. No other pack found");
			}
			else
			{
				Pack = entityBuildData2;
				Debug.LogError("ShopPack for " + entity.name + " is Null. Fixed.");
			}
		}
		if (Pack == null || Pack.time <= 0 || !addExp)
		{
			ComponentMapObjectData data3 = entityBase.GetData<ComponentMapObjectData>();
			if (data3 != null)
			{
				data3.mapObject.Select();
				data3.mapObject.SelectSkipToEnd();
				data3.mapObject.Deselect();
			}
		}
		if (Pack != null && Pack.expOnBuild > 0 && addExp)
		{
			Player.Current.Items.AddItem(ItemDatabase.instance.expId, Pack.expOnBuild, base.ViewGameObject, StatisticTag.COMPLETE, ProcessMethod.NoCheck);
		}
		Destroy(false, !_leaveObject);
		this.OnBuilt.Execute(true);
		EntityBuilder.OnGlobalBuilt.Execute(entityBase, true);
	}

	public void Build()
	{
		base.ViewObject.GetComponent<MapObject>().IsClickable = false;
		BuiltEntity(true);
	}

	protected override EntityState OnStateChanged(EntityState _newState)
	{
		EntityState currentEntityState = base.CurrentEntityState;
		if (currentEntityState == EntityState.PRODUCE && _newState != EntityState.PRODUCE)
		{
			_newState = EntityState.IDLE;
			IsComplete = true;
		}
		return _newState;
	}

	public override JsonObject Serialize()
	{
		if (!IsSet || Entity == null)
		{
			return null;
		}
		JsonObject jsonObject = base.Serialize();
		base.JSONData = null;
		jsonObject["sId"] = base.EntityData.id;
		jsonObject["bld"] = EntityID;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		EntityID = _data.Get("bld", 0);
		IsComplete = jobs.GetCurrentJob() == null;
		if (Entity == null)
		{
			Entity = (EntityData)EntityDatabase.instance.GetByCategory(EntityCategory.House).First();
		}
		Pack = Entity.GetPack(base.Player);
		IsSet = true;
		ApplyLogic();
	}

	public override void AfterDeserialize(JsonObject _data)
	{
		base.JSONData = null;
	}

	public PushNotifications.Message PushMessage()
	{
		if (!jobs.GotJob())
		{
			return null;
		}
		long num = jobs.GetCurrentJob().endingTime - Clocks.time;
		if (num > 0)
		{
			return new PushNotifications.Message("build", num, "NOTIF_BUILD", Entity.name.CapitalLocalize());
		}
		return null;
	}
}

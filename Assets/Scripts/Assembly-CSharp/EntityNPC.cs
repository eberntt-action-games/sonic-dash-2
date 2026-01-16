using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;

[RequireComponent(typeof(ComponentMapObject))]
public abstract class EntityNPC : EntityBase
{
	protected static Action<EntityNPC, QuestInfo> onGlobalSold;

	protected static Action<EntityNPC, QuestInfo> onGlobalRejected;

	protected static Action<EntityNPC> onGlobalArrived;

	protected Action<EntityNPC, QuestInfo> onSold;

	protected Action<EntityNPC, QuestInfo> onRejected;

	protected Action<EntityNPC> onArrived;

	protected static Action<EntityNPC, QuestInfo, bool> onQuestRemind;

	protected TownUnit unit;

	protected bool isMoving;

	public virtual bool IsWaitingForQuest
	{
		get
		{
			return Quest != null && !isMoving;
		}
	}

	public QuestInfo Quest { get; protected set; }

	protected ComponentMapObjectData map { get; private set; }

	public static event Action<EntityNPC> OnNPCCreate;

	public static event Action<EntityNPC> OnNPCDestroy;

	public static event Action<EntityNPC, QuestInfo> OnGlobalSold
	{
		add
		{
			onGlobalSold = (Action<EntityNPC, QuestInfo>)Delegate.Combine(onGlobalSold, value);
		}
		remove
		{
			if (onGlobalSold != null)
			{
				onGlobalSold = (Action<EntityNPC, QuestInfo>)Delegate.Remove(onGlobalSold, value);
			}
		}
	}

	public static event Action<EntityNPC, QuestInfo> OnGlobalRejected
	{
		add
		{
			onGlobalRejected = (Action<EntityNPC, QuestInfo>)Delegate.Combine(onGlobalRejected, value);
		}
		remove
		{
			if (onGlobalRejected != null)
			{
				onGlobalRejected = (Action<EntityNPC, QuestInfo>)Delegate.Remove(onGlobalRejected, value);
			}
		}
	}

	public static event Action<EntityNPC> OnGlobalArrived
	{
		add
		{
			onGlobalArrived = (Action<EntityNPC>)Delegate.Combine(onGlobalArrived, value);
		}
		remove
		{
			if (onGlobalArrived != null)
			{
				onGlobalArrived = (Action<EntityNPC>)Delegate.Remove(onGlobalArrived, value);
			}
		}
	}

	public event Action<EntityNPC, QuestInfo> OnSold
	{
		add
		{
			onSold = (Action<EntityNPC, QuestInfo>)Delegate.Combine(onSold, value);
		}
		remove
		{
			if (onSold != null)
			{
				onSold = (Action<EntityNPC, QuestInfo>)Delegate.Remove(onSold, value);
			}
		}
	}

	public event Action<EntityNPC, QuestInfo> OnRejected
	{
		add
		{
			onRejected = (Action<EntityNPC, QuestInfo>)Delegate.Combine(onRejected, value);
		}
		remove
		{
			if (onRejected != null)
			{
				onRejected = (Action<EntityNPC, QuestInfo>)Delegate.Remove(onRejected, value);
			}
		}
	}

	public event Action<EntityNPC> OnArrived
	{
		add
		{
			onArrived = (Action<EntityNPC>)Delegate.Combine(onArrived, value);
		}
		remove
		{
			if (onArrived != null)
			{
				onArrived = (Action<EntityNPC>)Delegate.Remove(onArrived, value);
			}
		}
	}

	public static event Action<EntityNPC, QuestInfo, bool> OnQuestRemind
	{
		add
		{
			onQuestRemind = (Action<EntityNPC, QuestInfo, bool>)Delegate.Combine(onQuestRemind, value);
		}
		remove
		{
			if (onQuestRemind != null)
			{
				onQuestRemind = (Action<EntityNPC, QuestInfo, bool>)Delegate.Remove(onQuestRemind, value);
			}
		}
	}

	protected override void Init()
	{
		base.Init();
		map = GetData<ComponentMapObjectData>();
		map.IsDynamic = true;
		map.IsDraggable = false;
		EntityNPC.OnNPCCreate.Execute(this);
	}

	protected virtual bool CheckComplete()
	{
		if (Quest == null)
		{
			return false;
		}
		return Controller.Player.Tasks.QuestComplete(Quest);
	}

	public virtual bool TryCompleteQuest()
	{
		if (!CheckComplete())
		{
			return false;
		}
		QuestInfo quest = Quest;
		TakeReward();
		CompleteQuest();
		onGlobalSold.Execute(this, quest);
		onSold.Execute(this, quest);
		return true;
	}

	protected virtual void TakeReward()
	{
		foreach (QuestReward reward in Quest.rewards)
		{
			Player.Current.Items.AddItem(reward.itemID, reward.itemCount, base.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.NoCheck, GetRewardVisibility(reward));
		}
	}

	protected virtual DisplayType GetRewardVisibility(QuestReward _reward)
	{
		ItemDatabase.CategorySettings categorySettings = ItemDatabase.instance.categorySettings.Find((ItemDatabase.CategorySettings t) => t.category == _reward.Item.Category);
		return (_reward.visibility != QuestRewardVisibility.Hidden && _reward.itemID != ItemDatabase.instance.expId) ? categorySettings.DropEffect : DisplayType.DoNotShow;
	}

	public virtual bool TryRejectQuest()
	{
		if (Quest == null)
		{
			return false;
		}
		QuestInfo quest = Quest;
		if (!Controller.Player.Tasks.QuestReject(Quest))
		{
			return false;
		}
		CompleteQuest();
		onGlobalRejected.Execute(this, quest);
		onRejected.Execute(this, quest);
		return true;
	}

	public virtual bool CancelQuest()
	{
		if (Quest == null)
		{
			return false;
		}
		Controller.Player.Tasks.QuestCancel(Quest);
		CompleteQuest();
		return true;
	}

	protected virtual void CompleteQuest()
	{
		Quest = null;
		isMoving = false;
	}

	protected virtual void OnStop(Unit _unit)
	{
		if (isMoving)
		{
			isMoving = false;
			map.IsClickableReset(this);
			onGlobalArrived.Execute(this);
			onArrived.Execute(this);
		}
		if (Quest != null && onQuestRemind != null && _unit != null)
		{
			onQuestRemind(this, Quest, true);
		}
	}

	public virtual bool TrySendToQuest(bool _instant)
	{
		return false;
	}

	protected override GameObject ViewObjectInstantiate(EntityData _entity)
	{
		SpawnPool spawnPool;
		if (!PoolManager.Pools.TryGetValue("Mobs", out spawnPool))
		{
			spawnPool = PoolManager.Pools.Create("Mobs");
			spawnPool.dontReparent = false;
		}
		PrefabPool value;
		if (!spawnPool.prefabPools.TryGetValue(_entity.prefab.name, out value))
		{
			PrefabPool prefabPool = new PrefabPool(_entity.prefab.transform);
			prefabPool.preloadAmount = 1;
			value = prefabPool;
			spawnPool.CreatePrefabPool(value);
		}
		Transform transform = spawnPool.Spawn(_entity.prefab.transform, Vector3.zero, Quaternion.identity);
		unit = transform.GetComponent<TownUnit>();
		if (unit != null)
		{
			unit.InitManual();
		}
		return transform.gameObject;
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		CancelQuest();
		EntityNPC.OnNPCDestroy.Execute(this);
		base.Destroy(_isClearing, _removeViewObject);
	}

	protected override void ViewObjectDestructor()
	{
		base.ViewObject.Entity = null;
		Bubbles.HideAll(base.ViewObjectTransform);
		SpawnPool spawnPool;
		if (PoolManager.Pools.TryGetValue("Mobs", out spawnPool))
		{
			spawnPool.Despawn(base.ViewObjectTransform, spawnPool.transform);
		}
		else
		{
			base.ViewObjectDestructor();
		}
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		if (unit != null)
		{
			unit.OnStop += OnStop;
		}
	}

	protected override void OnViewDisable()
	{
		base.OnViewDisable();
		if (unit != null)
		{
			unit.OnStop -= OnStop;
		}
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		JsonObject jsonObject = _data.Get<JsonObject>("qst");
		if (jsonObject != null)
		{
			Quest = base.Player.Tasks.AddQuest(jsonObject);
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		if (Quest != null)
		{
			jsonObject["qst"] = Quest.Serialize();
		}
		return jsonObject;
	}

	public void Pause()
	{
		if (!(unit == null))
		{
			unit.IsPaused = true;
			MoveStop();
			unit.appearance.OnPause();
		}
	}

	public void Unpause(bool _startMoving = true)
	{
		if (!(unit == null))
		{
			unit.IsPaused = false;
			if (_startMoving)
			{
				MoveStart();
			}
		}
	}

	public void MoveStart()
	{
		StartMoving();
	}

	protected virtual void StartMoving()
	{
		if (!(unit == null) && !unit.IsMoving && Quest != null && base.ViewObject != null)
		{
			onQuestRemind.Execute(this, Quest, true);
		}
	}

	public void MoveStop()
	{
		StopMoving();
	}

	protected virtual void StopMoving()
	{
		if (!(unit == null) && unit.IsMoving)
		{
			unit.StopWalking();
		}
	}
}

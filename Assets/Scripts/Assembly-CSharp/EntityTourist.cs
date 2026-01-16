using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Quests;
using Foranj.SDK.Tools;
using UnityEngine;

public class EntityTourist : EntityNPC
{
	private static List<ITouristTarget> freeTargets;

	private static List<ITouristTarget> allTargets;

	private static Dictionary<ITouristTarget, EntityTourist> TargetConnections;

	private ITouristTarget currentTarget;

	private Coroutine timer;

	private long nextTimer;

	private Coroutine onStopResume;

	private Coroutine animRoutine;

	private SpriteSetter setter;

	public int WaitTime
	{
		get
		{
			return (QuestsComplete >= QuestsMax) ? TouristSpawner.Instance.TimeBeforeReturn : TouristSpawner.Instance.TimeBetweenTasks;
		}
	}

	public int QuestsMax
	{
		get
		{
			return TouristSpawner.Instance.MaxTaskAsked;
		}
	}

	public int QuestsComplete { get; private set; }

	static EntityTourist()
	{
		freeTargets = new List<ITouristTarget>();
		allTargets = new List<ITouristTarget>();
		TargetConnections = new Dictionary<ITouristTarget, EntityTourist>();
		freeTargets.AddRange(Player.Current.Entities.GetEntities<ITouristTarget>());
		allTargets.AddRange(freeTargets);
		Player.OnBeforeLoad += delegate
		{
			freeTargets.Clear();
			allTargets.Clear();
			TargetConnections.Clear();
		};
		EntityBase.OnEntityCreate += OnCreated;
		EntityBase.OnEntityDestroy += OnDestroyed;
	}

	public static EntityTourist GetTourist(ITouristTarget _target)
	{
		return TargetConnections.GetOrDefault(_target);
	}

	protected override void Init()
	{
		base.Init();
		base.IsTemporary = false;
		Player.OnLoaded += OnLoaded;
	}

	private static void OnCreated(EntityBase _entityBase)
	{
		ITouristTarget touristTarget = _entityBase as ITouristTarget;
		if (!object.ReferenceEquals(touristTarget, null))
		{
			freeTargets.Add(touristTarget);
			allTargets.Add(touristTarget);
		}
	}

	private static void OnDestroyed(EntityBase _entityBase, bool _b)
	{
		if (!_b)
		{
			ITouristTarget touristTarget = _entityBase as ITouristTarget;
			if (!object.ReferenceEquals(touristTarget, null))
			{
				TargetConnections.Remove(touristTarget);
				freeTargets.Remove(touristTarget);
				allTargets.Remove(touristTarget);
			}
		}
	}

	private void FreeCurrentTarget()
	{
		if (base.Player.Loaded && currentTarget != null)
		{
			currentTarget.OnTaskChanged -= OnTaskChanged;
			TargetConnections.Remove(currentTarget);
			freeTargets.Add(currentTarget);
			currentTarget = null;
		}
	}

	public void SendTo(ITouristTarget _target, bool _sendTo = true)
	{
		ITouristTarget touristTarget = currentTarget;
		if (touristTarget != null)
		{
			touristTarget.OnTaskChanged -= OnTaskChanged;
		}
		currentTarget = _target;
		if (touristTarget != null)
		{
			freeTargets.Add(touristTarget);
			TargetConnections.Remove(touristTarget);
		}
		if (currentTarget == null || TargetConnections.ContainsKey(_target))
		{
			StartTimer();
			return;
		}
		TargetConnections.Replace(currentTarget, this);
		currentTarget.OnTaskChanged += OnTaskChanged;
		freeTargets.Remove(currentTarget);
		if (base.Quest != null)
		{
			base.Player.Tasks.QuestCancel(base.Quest);
		}
		base.Quest = currentTarget.GetTask();
		if (base.Quest != null)
		{
			base.Player.Tasks.AddQuest(base.Quest);
			if (base.Quest.tasks.Count > 0)
			{
				SetFeedingImage(base.Quest.tasks.First().Data.icon);
			}
		}
		if (_sendTo)
		{
			TrySendToQuest(false);
		}
	}

	private void TakeQuest(bool _sendTo = true)
	{
		if (base.Quest == null && Clocks.time >= nextTimer && animRoutine == null && QuestsComplete < QuestsMax)
		{
			SendTo(freeTargets.FindAll((ITouristTarget t) => t.CanGetTask(this)).GetRandom(), _sendTo);
		}
	}

	private void OnTaskChanged()
	{
		if (currentTarget != null)
		{
			ItemData preferedItem = null;
			if (base.Quest != null && base.Quest.tasks.Count > 0)
			{
				preferedItem = base.Quest.tasks.First().Data;
			}
			if (base.Quest != null)
			{
				base.Player.Tasks.QuestCancel(base.Quest);
			}
			base.Quest = currentTarget.GetTask(preferedItem);
			base.Player.Tasks.AddQuest(base.Quest);
			EntityNPC.onQuestRemind.Execute(this, base.Quest, true);
		}
	}

	private void StartTimer()
	{
		if (nextTimer <= 0)
		{
			nextTimer = Clocks.time + WaitTime;
		}
		if (timer == null && Controller.isActiveAndEnabled)
		{
			timer = Controller.StartCoroutine(doTimer());
		}
	}

	private IEnumerator doTimer()
	{
		yield return null;
		WaitForSeconds waiter = new WaitForSeconds(1f);
		while (Clocks.time < nextTimer || animRoutine != null)
		{
			yield return waiter;
		}
		nextTimer = 0L;
		timer = null;
		if (QuestsComplete >= QuestsMax)
		{
			QuestsComplete = 0;
		}
		if (base.ViewObject == null)
		{
			base.ViewObjectPosition = TouristSpawner.Instance.EnterPoint;
		}
		ViewObjectCreate();
		TakeQuest();
	}

	public override bool TrySendToQuest(bool _instant)
	{
		if (currentTarget == null || base.Quest == null)
		{
			return false;
		}
		base.CurrentEntityState = EntityState.NONE;
		if (onStopResume != null)
		{
			unit.StopCoroutine(onStopResume);
			onStopResume = null;
		}
		if (!_instant)
		{
			isMoving = unit.Move(currentTarget.GetTargetPosition());
			if (!isMoving)
			{
				OnStop(unit);
			}
		}
		else
		{
			base.ViewObjectPosition = currentTarget.GetTargetPosition();
			unit.Move(currentTarget.GetTargetPosition());
			isMoving = false;
			OnStop(unit);
			EntityNPC.onGlobalArrived.Execute(this);
			onArrived.Execute(this);
		}
		return true;
	}

	protected override void OnStop(Unit _unit)
	{
		base.OnStop(unit);
		switch (base.CurrentEntityState)
		{
		case EntityState.MOVE:
			StartTimer();
			ClickerObjectBase.PlayPuff(base.ViewObjectPosition);
			ViewObjectDestroy();
			return;
		case EntityState.ATTACK:
			Destroy();
			return;
		}
		if (unit.IsPaused || onStopResume != null)
		{
			return;
		}
		onStopResume = unit.CallTimeout(delegate
		{
			onStopResume = null;
			if (currentTarget != null)
			{
				if (!unit.Move(currentTarget.GetTargetPosition()))
				{
					isMoving = false;
					OnStop(unit);
				}
			}
			else
			{
				ITouristTarget random = allTargets.GetRandom();
				if (random == null || !unit.Move(random.GetTargetNearPosition()))
				{
					isMoving = false;
					OnStop(unit);
				}
			}
		}, Random.Range(8f, 15f));
	}

	public void Leave()
	{
		CancelQuest();
		if (base.ViewObject == null)
		{
			Destroy();
			return;
		}
		base.IsTemporary = true;
		base.CurrentEntityState = EntityState.ATTACK;
		unit.Move(TouristSpawner.Instance.ExitPoint);
	}

	protected override void CompleteQuest()
	{
		base.CompleteQuest();
		FreeCurrentTarget();
		if (onStopResume != null)
		{
			unit.StopCoroutine(onStopResume);
			onStopResume = null;
		}
		StartTimer();
	}

	public override bool TryCompleteQuest()
	{
		ITouristTarget touristTarget = currentTarget;
		if (!base.TryCompleteQuest())
		{
			return false;
		}
		QuestsComplete++;
		nextTimer = Clocks.time + WaitTime;
		base.CurrentEntityState = EntityState.IDLE;
		if (unit != null)
		{
			unit.Stop();
			if (touristTarget != null)
			{
				unit.appearance.TurnToward(((EntityBase)touristTarget).ViewObjectWorldPosition);
				animRoutine = base.ViewObject.StartCoroutineSafe(WalkAround(touristTarget.TaskComplete(this)));
			}
		}
		else if (touristTarget != null)
		{
			touristTarget.TaskComplete(this);
		}
		return true;
	}

	public override bool TryRejectQuest()
	{
		if (!base.TryRejectQuest())
		{
			return false;
		}
		QuestsComplete++;
		nextTimer = Clocks.time + WaitTime;
		if (unit != null)
		{
			unit.Stop();
			animRoutine = base.ViewObject.StartCoroutineSafe(WalkAround());
		}
		return true;
	}

	public override bool CancelQuest()
	{
		if (!base.CancelQuest())
		{
			return false;
		}
		if (unit != null)
		{
			unit.Stop();
			animRoutine = base.ViewObject.StartCoroutineSafe(WalkAround());
		}
		return true;
	}

	private IEnumerator WalkAround(IEnumerator _previousActions = null)
	{
		if (_previousActions != null)
		{
			yield return base.ViewObject.StartCoroutineSafe(_previousActions);
		}
		yield return null;
		CancelQuest();
		animRoutine = null;
		if (QuestsComplete >= QuestsMax)
		{
			base.CurrentEntityState = EntityState.MOVE;
			unit.Move(TouristSpawner.Instance.ExitPoint);
		}
		else
		{
			base.CurrentEntityState = EntityState.IDLE;
			OnStop(unit);
		}
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		Player.OnLoaded -= OnLoaded;
		FreeCurrentTarget();
		base.Destroy(_isClearing, _removeViewObject);
		if (timer != null)
		{
			Controller.StopCoroutine(timer);
		}
	}

	public void SetFeedingImage(Sprite _sprite)
	{
		if (setter != null)
		{
			setter.Set(_sprite);
		}
	}

	protected override void OnViewEnable()
	{
		setter = base.ViewObject.GetComponent<SpriteSetter>();
		if (setter != null && base.Quest != null && base.Quest.tasks.Count > 0)
		{
			SetFeedingImage(base.Quest.tasks.First().Data.icon);
		}
		base.OnViewEnable();
		unit.MoveAroundWithNavigator = true;
		if (!TrySendToQuest(false))
		{
			base.CurrentEntityState = EntityState.IDLE;
			animRoutine = unit.StartCoroutine(WalkAround());
		}
		else
		{
			base.CurrentEntityState = EntityState.NONE;
		}
		Map.BeforeDragEnd += MapOnBeforeDragEnd;
	}

	private void MapOnBeforeDragEnd(ref bool _showConfirm)
	{
		if (currentTarget != null && Map.instance.CurrenltyDragged != null && object.ReferenceEquals(Map.instance.CurrenltyDragged.View.Entity, currentTarget))
		{
			unit.Move(currentTarget.GetTargetPosition());
		}
	}

	protected override GameObject ViewObjectInstantiate(EntityData _entity)
	{
		TakeQuest(false);
		if (base.Quest == null && QuestsComplete >= QuestsMax)
		{
			StartTimer();
			return null;
		}
		return base.ViewObjectInstantiate(_entity);
	}

	protected override void OnViewDisable()
	{
		base.OnViewDisable();
		FreeCurrentTarget();
		CancelQuest();
		if (animRoutine != null)
		{
			base.ViewObject.StopCoroutine(animRoutine);
		}
		animRoutine = null;
		Map.BeforeDragEnd -= MapOnBeforeDragEnd;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		base.Quest = null;
		QuestsComplete = _data.Get("r", QuestsComplete);
		nextTimer = _data.Get("nxt", 0L);
		if (nextTimer <= Clocks.time)
		{
			nextTimer = 0L;
			QuestsComplete = 0;
		}
	}

	private void OnLoaded(Player _player, bool _b)
	{
		if (_player != base.Player)
		{
			return;
		}
		if (base.JSONData != null && base.JSONData.ContainsKey("trg"))
		{
			FreeCurrentTarget();
			currentTarget = base.Player.Entities.GetEntityByID(base.JSONData.Get("trg", (ushort)0)) as ITouristTarget;
		}
		if (currentTarget == null)
		{
			return;
		}
		EntityTourist entityTourist = TargetConnections.GetOrDefault(currentTarget);
		if (entityTourist == this)
		{
			entityTourist = null;
		}
		if (entityTourist != null)
		{
			entityTourist.MoveStop();
			base.Player.Tasks.QuestCancel(entityTourist.Quest);
			entityTourist.Quest = null;
			entityTourist.isMoving = false;
			entityTourist.FreeCurrentTarget();
			if (entityTourist.onStopResume != null)
			{
				entityTourist.unit.StopCoroutine(entityTourist.onStopResume);
				entityTourist.onStopResume = null;
			}
		}
		ItemData preferedItem = ItemDatabase.instance[base.JSONData.Get("itm", -1)];
		if (base.Quest != null)
		{
			base.Player.Tasks.QuestCancel(base.Quest);
		}
		base.Quest = currentTarget.GetTask(preferedItem);
		if (base.Quest == null)
		{
			currentTarget = null;
			return;
		}
		base.Player.Tasks.AddQuest(base.Quest);
		freeTargets.Remove(currentTarget);
		TargetConnections.Replace(currentTarget, this);
		if (entityTourist != null)
		{
			entityTourist.TakeQuest();
		}
	}

	public override JsonObject Serialize()
	{
		QuestInfo quest = base.Quest;
		base.Quest = null;
		JsonObject jsonObject = base.Serialize();
		base.Quest = quest;
		if (base.Quest != null && base.Quest.tasks.Count > 0)
		{
			jsonObject["itm"] = base.Quest.tasks.First().Data.id;
		}
		if (nextTimer >= Clocks.time)
		{
			jsonObject["nxt"] = nextTimer;
		}
		if (QuestsComplete > 0)
		{
			jsonObject["r"] = QuestsComplete;
		}
		EntityBase entityBase = currentTarget as EntityBase;
		if (entityBase != null)
		{
			jsonObject["trg"] = entityBase.ID;
		}
		return jsonObject;
	}

	protected override EntityState OnStateChanged(EntityState _newState)
	{
		if (base.ViewObject == null || base.IsInitializing)
		{
			return _newState;
		}
		switch (_newState)
		{
		case EntityState.IDLE:
			unit.Stop();
			CancelQuest();
			break;
		default:
			if (base.CurrentEntityState == EntityState.IDLE)
			{
				if (QuestsComplete >= QuestsMax)
				{
					return _newState;
				}
				nextTimer = 0L;
				if (base.Player.Loaded)
				{
					TakeQuest();
				}
			}
			break;
		case EntityState.MOVE:
			break;
		}
		return _newState;
	}

	protected override void StartMoving()
	{
		TrySendToQuest(false);
		base.StartMoving();
	}
}

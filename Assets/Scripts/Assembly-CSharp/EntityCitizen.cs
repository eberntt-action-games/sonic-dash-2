using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Quests;
using Foranj.SDK.Tools;
using UnityEngine;

[RequireComponent(typeof(ComponentMapObject), typeof(ComponentFilter))]
public class EntityCitizen : EntityNPC, TutorialActionMoveReactor
{
	protected EntityBase target;

	protected EntityBase targetPrevious;

	protected static List<EntityBase> freeTargets;

	private const byte MaxCustomers = 6;

	private TaskData[] generators;

	private static long nextTimer;

	private static List<EntityCitizen> CurrentCustomers;

	private static Coroutine timer;

	private Coroutine pauseRoutine;

	private StringHashed[] joyAnims = new StringHashed[2] { "Joy1", "Joy2" };

	private bool onStopApplied;

	private static readonly EntityCategory[] possibleCategories;

	private Coroutine moveOutTimer;

	public EntityBase Target
	{
		get
		{
			return target;
		}
		set
		{
			if (!(value == target))
			{
				targetPrevious = target;
				target = value;
			}
		}
	}

	protected static int QuestWaitTime
	{
		get
		{
			return (int)Player.Current.Tasks.QuestWaitTime.Evaluate(new Expression.Arg("L", Player.Current.level));
		}
	}

	public TaskData[] Generators
	{
		get
		{
			return generators;
		}
	}

	public virtual TaskData MainGenerator
	{
		get
		{
			return generators.First();
		}
	}

	static EntityCitizen()
	{
		CurrentCustomers = new List<EntityCitizen>();
		possibleCategories = new EntityCategory[4]
		{
			EntityCategory.None,
			EntityCategory.Factory,
			EntityCategory.House,
			EntityCategory.Administration
		};
		freeTargets = new List<EntityBase>();
		Player.OnBeforeLoad += delegate
		{
			nextTimer = 0L;
			if (timer != null)
			{
				Player.Current.StopCoroutine(timer);
			}
			freeTargets.Clear();
		};
		Player.OnAfterLoaded += delegate(Player _player, bool _b)
		{
			if (!_player.IsCurrent())
			{
				return;
			}
			List<EntityCitizen> entities = _player.Entities.GetEntities<EntityCitizen>();
			foreach (EntityCitizen item in entities.Shuffle())
			{
				item.TakeQuest();
			}
		};
		EntityBase.OnEntityCreate += OnCreated;
		EntityBase.OnEntityDestroy += OnDestroyed;
	}

	protected override void Init()
	{
		base.Init();
		base.IsTemporary = true;
		base.map.IsClickableSet(this, true, 5);
		GameCamera.instance.onDragCellProgress += CancelMoving;
		ComponentFilterSettings settings = GetSettings<ComponentFilterSettings>();
		FilterDatabaseLocalData value = settings.GetValue<FilterDatabaseLocalData>();
		if (value == null)
		{
			Debug.LogError("EntityCustomer must have filter of type FilterDatabase");
			generators = null;
			return;
		}
		generators = new TaskData[value.entries.Count];
		for (int i = 0; i < generators.Length; i++)
		{
			generators[i] = value.entries[i] as TaskData;
		}
	}

	private bool CancelMoving()
	{
		if (Map.instance.CurrenltyDragged == null)
		{
			return true;
		}
		if (Target == Map.instance.CurrenltyDragged.data.Entity)
		{
			StartMoving();
		}
		return true;
	}

	public override void Start()
	{
		base.Start();
		TakeQuest();
	}

	protected virtual bool CanTakeQuest()
	{
		if (base.CurrentEntityState == EntityState.IDLE)
		{
			return false;
		}
		if (base.Quest != null || CurrentCustomers.Count >= 6 || CurrentCustomers.Contains(this) || !base.Player.IsCurrent())
		{
			return false;
		}
		return true;
	}

	protected virtual void TakeQuest()
	{
		if (CanTakeQuest())
		{
			base.Quest = MakeQuest();
			if (base.Quest != null)
			{
				CurrentCustomers.Add(this);
				EntityNPC.onQuestRemind.Execute(this, base.Quest, true);
			}
		}
	}

	protected virtual QuestInfo MakeQuest()
	{
		return Player.Current.Tasks.AddQuest(MainGenerator);
	}

	public void GiveQuest(QuestInfo _quest = null)
	{
		if (base.Quest != null)
		{
			Controller.Player.Tasks.QuestCancel(base.Quest);
			base.Quest = null;
		}
		CurrentCustomers.Remove(this);
		if (_quest != null || CanTakeQuest())
		{
			base.Quest = _quest ?? Player.Current.Tasks.AddQuest(MainGenerator);
			CurrentCustomers.Add(this);
		}
		EntityNPC.onQuestRemind.Execute(this, base.Quest, true);
	}

	protected override void CompleteQuest()
	{
		base.CompleteQuest();
		CurrentCustomers.Remove(this);
		StartTimer();
	}

	protected override void TakeReward()
	{
		base.TakeReward();
		if (base.ViewObject != null)
		{
			base.ViewObject.StopAllCoroutines();
		}
		PlayJoy();
	}

	public virtual void PlayHello(string _animName = "Hello")
	{
		if (base.ViewObject != null && base.ViewObject.gameObject.activeInHierarchy)
		{
			if (pauseRoutine != null)
			{
				base.ViewObject.StopCoroutine(pauseRoutine);
			}
			pauseRoutine = base.ViewObject.StartCoroutine(Hello(_animName));
		}
	}

	protected virtual IEnumerator Hello(string _animName)
	{
		if (!(unit == null))
		{
			MoveStop();
			unit.appearance.TriggerState(_animName);
			yield return unit.appearance.WaitForAnim();
			pauseRoutine = null;
			if (!unit.IsPaused)
			{
				MoveStart();
			}
		}
	}

	public void PlayJoy()
	{
		if (base.ViewObject != null)
		{
			if (pauseRoutine != null)
			{
				base.ViewObject.StopCoroutine(pauseRoutine);
			}
			pauseRoutine = base.ViewObject.StartCoroutine(Joy());
		}
	}

	private IEnumerator Joy()
	{
		MoveStop();
		if (unit != null)
		{
			unit.appearance.TriggerState(joyAnims.GetRandom().Hash);
		}
		yield return new WaitForSeconds(5f);
		MoveStart();
	}

	public new void MoveStart()
	{
		if (!(unit == null) && !unit.IsMoving)
		{
			StartMoving(Target);
		}
	}

	public new void MoveStop()
	{
		if (pauseRoutine != null && base.ViewObject != null)
		{
			base.ViewObject.StopCoroutine(pauseRoutine);
			pauseRoutine = null;
		}
		if (!(unit == null))
		{
			DisapplyOnStop();
			unit.Stop();
		}
	}

	public virtual void TutorialMoveBegin()
	{
		MoveStop();
	}

	public virtual void TutorialMoveEnd()
	{
		if (base.CurrentEntityState != EntityState.IDLE)
		{
			MoveStart();
		}
	}

	protected void DisapplyOnStop()
	{
		if (onStopApplied && !(unit == null))
		{
			unit.OnStop -= OnStop;
			onStopApplied = false;
		}
	}

	protected void ApplyOnStop()
	{
		if (!onStopApplied && !(unit == null))
		{
			unit.OnStop += OnStop;
			onStopApplied = true;
		}
	}

	protected static bool TargetMatch(EntityBase _entityBase)
	{
		if (!possibleCategories.Contains(_entityBase.EntityDataActual.Category))
		{
			return false;
		}
		EntityDatabase.IUnlockable unlockable = _entityBase as EntityDatabase.IUnlockable;
		if (unlockable != null && !(_entityBase is EntityHouse) && !unlockable.IsRepaired)
		{
			return false;
		}
		ComponentMapObjectData data = _entityBase.GetData<ComponentMapObjectData>();
		if (data != null && !data.Settings.SpecifyEntrance)
		{
			return false;
		}
		return true;
	}

	protected override void StartMoving()
	{
		StartMoving(null);
	}

	protected virtual void StartMoving(EntityBase _target)
	{
		if (unit == null || base.CurrentEntityState == EntityState.IDLE)
		{
			return;
		}
		if (_target == null)
		{
			EntityBase prevTarget = ((!(targetPrevious == null)) ? null : Target);
			GetTarget(prevTarget);
		}
		else
		{
			Target = _target;
		}
		ApplyOnStop();
		if (Target != null)
		{
			bool flag = false;
			ComponentMapObjectData data = Target.GetData<ComponentMapObjectData>();
			ComponentMapObjectSettings settings = data.Settings;
			if (base.Quest == null)
			{
				flag = ((!(settings != null) || !settings.SpecifyEntrance) ? unit.Move(Target.ViewObjectPosition) : unit.Move(Target.ViewObjectPosition + settings.PreEntrancePosition, Target.ViewObjectPosition + settings.EntrancePosition));
			}
			else if (settings != null && settings.SpecifyEntrance)
			{
				flag = unit.Move(Target.ViewObjectPosition + settings.PreEntrancePosition);
			}
			else if (settings != null)
			{
				Vector3 vector = ((!(Random.value >= 0.5f)) ? new Vector3(((!(Random.value >= 0.5f)) ? 0.5f : (-0.5f)) * (data.MapSize.x + 1f), 0f, Random.Range(-0.5f, 0.5f) * (data.MapSize.z + 1f)) : new Vector3(Random.Range(-0.5f, 0.5f) * (data.MapSize.x + 1f), 0f, ((!(Random.value >= 0.5f)) ? 0.5f : (-0.5f)) * (data.MapSize.z + 1f)));
				flag = unit.Move(Target.ViewObjectPosition + vector);
			}
			else
			{
				flag = unit.Move(Target.ViewObjectPosition);
			}
			if (!flag)
			{
				PlayHello(unit.appearance.IdleAnimationStates.GetRandom());
			}
		}
		else
		{
			unit.MoveAround(base.ViewObjectPosition, Vector2.one * 2f);
		}
		if (base.Quest != null && base.ViewObject != null)
		{
			EntityNPC.onQuestRemind.Execute(this, base.Quest, true);
		}
	}

	protected virtual void GetTarget(EntityBase prevTarget)
	{
		Target = freeTargets.GetRandom();
		if (targetPrevious != null)
		{
			freeTargets.Add(targetPrevious);
		}
		if (Target == null || Target == prevTarget)
		{
			Target = Player.Current.Entities.GetEntities(TargetMatch).GetRandom();
		}
		freeTargets.Remove(Target);
		if (prevTarget != null)
		{
			freeTargets.Add(prevTarget);
		}
	}

	protected override void OnStop(Unit _unit)
	{
		if (!_unit.IsMoving)
		{
			base.OnStop(_unit);
			if (base.Quest == null)
			{
				ViewObjectDestroy();
				moveOutTimer = ((!base.Player.gameObject.activeInHierarchy) ? null : base.Player.StartCoroutine(exitBuildingTimer()));
			}
			else
			{
				Target = null;
				PlayHello(_unit.appearance.IdleAnimationStates.GetRandom());
			}
		}
	}

	private IEnumerator exitBuildingTimer()
	{
		yield return new WaitForSeconds(Random.Range(9f, 20f));
		if (Target != null && (Map.instance.CurrenltyDragged == null || Map.instance.CurrenltyDragged.data.Entity != Target))
		{
			ComponentMapObjectSettings settings = Target.GetSettings<ComponentMapObjectSettings>();
			if (settings != null && settings.SpecifyEntrance)
			{
				ViewObjectCreate(Target.ViewObjectWorldPosition + settings.PreEntrancePosition);
			}
			else
			{
				ViewObjectCreate(Target.ViewObjectWorldPosition);
			}
		}
		else
		{
			ViewObjectCreate();
		}
		moveOutTimer = null;
	}

	private static void OnCreated(EntityBase _entityBase)
	{
		if (!object.ReferenceEquals(_entityBase, null) && TargetMatch(_entityBase))
		{
			freeTargets.Add(_entityBase);
		}
	}

	private static void OnDestroyed(EntityBase _entityBase, bool _b)
	{
		if (!_b && !object.ReferenceEquals(_entityBase, null))
		{
			freeTargets.Remove(_entityBase);
		}
	}

	private static void StartTimer()
	{
		if (nextTimer <= 0)
		{
			nextTimer = Clocks.time + QuestWaitTime;
		}
		if (timer == null)
		{
			timer = Player.Current.StartCoroutineSafe(doTimer());
		}
	}

	private static IEnumerator doTimer()
	{
		WaitForSeconds wfs = new WaitForSeconds(1f);
		yield return null;
		while (true)
		{
			if (nextTimer > Clocks.time)
			{
				yield return wfs;
				continue;
			}
			List<EntityCitizen> ctz = Player.Current.Entities.GetEntities<EntityCitizen>();
			ctz.RemoveAll((EntityCitizen t) => !t.CanTakeQuest());
			EntityCitizen next = ctz.GetRandom();
			if (next != null)
			{
				next.TakeQuest();
			}
			if (CurrentCustomers.Count >= 6 || !(next != null))
			{
				break;
			}
			nextTimer += QuestWaitTime;
			yield return null;
		}
		nextTimer = 0L;
		timer = null;
	}

	protected override GameObject ViewObjectInstantiate(EntityData _entity)
	{
		GameObject result = base.ViewObjectInstantiate(_entity);
		ApplyOnStop();
		return result;
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		if (moveOutTimer != null)
		{
			base.Player.StopCoroutine(moveOutTimer);
		}
		CurrentCustomers.Remove(this);
		if (Target != null)
		{
			freeTargets.Add(Target);
		}
		GameCamera.instance.onDragCellProgress -= CancelMoving;
		base.Destroy(_isClearing, _removeViewObject);
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		StartMoving();
		base.map.mapObject.gameObject.layer = LayersManager.clickerLayer;
	}

	protected override void OnViewDisable()
	{
		if (Target != null)
		{
			freeTargets.Add(Target);
		}
		DisapplyOnStop();
		base.OnViewDisable();
	}

	protected override void OnAfterStateChanged(EntityState _newState)
	{
		if (base.ViewObject == null || base.IsInitializing)
		{
			return;
		}
		if (_newState == EntityState.IDLE)
		{
			DisapplyOnStop();
			MoveStop();
			CancelQuest();
			return;
		}
		StartMoving();
		if (base.Player.Loaded)
		{
			TakeQuest();
		}
	}
}

using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using JetBrains.Annotations;
using UnityEngine;

public abstract class QuestLogic : TutorialPrefab, ISerializable<JsonObject>
{
	[Tooltip("Иконка по умолчанию")]
	[SerializeField]
	protected Sprite DefaultIcon;

	protected Action onProgressUpdate;

	protected QuestActions OwnerActions
	{
		get
		{
			return base.Root as QuestActions;
		}
	}

	protected bool IsLoaded { get; private set; }

	public bool IsSkipped { get; protected set; }

	public event Action OnProgressUpdate
	{
		add
		{
			onProgressUpdate = (Action)Delegate.Combine(onProgressUpdate, value);
		}
		remove
		{
			if (onProgressUpdate != null)
			{
				onProgressUpdate = (Action)Delegate.Remove(onProgressUpdate, value);
			}
		}
	}

	public static event Action<QuestLogic> OnGlobalProgressUpdate;

	public QuestLogic()
	{
		IsLoaded = false;
		IsSkipped = false;
		onProgressUpdate = (Action)Delegate.Combine(onProgressUpdate, (Action)delegate
		{
			QuestLogic.OnGlobalProgressUpdate.Execute(this);
		});
	}

	protected virtual void OnOwnerEnd()
	{
	}

	protected virtual void OnQuestEnd()
	{
	}

	protected virtual void OnQuestBegin()
	{
		InitObjectives();
	}

	protected override void OnBegin()
	{
		base.OnBegin();
		InitObjectives();
		if (ShouldAbandon())
		{
			Abandon();
		}
		else
		{
			OnStart();
		}
	}

	protected abstract void OnStart();

	public virtual JsonObject Serialize()
	{
		JsonObject result;
		if (IsSkipped)
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("skp", true);
			result = jsonObject;
		}
		else
		{
			result = new JsonObject();
		}
		return result;
	}

	public virtual void Deserialize(JsonObject _data)
	{
		IsLoaded = _data != null;
		IsSkipped = _data.Get("skp", false);
	}

	public abstract QuestActions.Objective GetObjectivesInfo();

	public abstract void Show();

	public void Skip()
	{
		if (!IsSkipped)
		{
			IsSkipped = true;
			Complete();
		}
	}

	public virtual void InitObjectives(bool _forced = false)
	{
	}

	public virtual bool ShouldAbandon()
	{
		return false;
	}

	public void Abandon()
	{
		if (OwnerActions != null)
		{
			if (OwnerActions.Orders != null)
			{
				OwnerActions.Orders.IsComplete = true;
				OwnerActions.Orders.Stop();
			}
			OwnerActions.Stop();
		}
		Complete();
	}

	[CanBeNull]
	public virtual string GetObjectivesCorrect()
	{
		return null;
	}

	[CanBeNull]
	public virtual Item[] GetBonusReward()
	{
		return null;
	}

	protected string GetItemHint(ItemData _item)
	{
		if (_item == null)
		{
			return null;
		}
		EntityData producer = EntityDatabase.instance.GetProducer(_item.id);
		return (!(producer != null)) ? Language.Get(_item.name + "_info") : (Language.Get("made_by") + " " + producer.name.CapitalLocalize());
	}

	protected void ShowObject(IList<EntityData> _kinds, bool _showShop = true)
	{
		if (_kinds == null || _kinds.Count == 0)
		{
			return;
		}
		List<EntityBase> list = new List<EntityBase>();
		foreach (EntityData _kind in _kinds)
		{
			list.AddRange(Player.Current.Entities.GetEntities(_kind));
		}
		if (list.Count == 0)
		{
			if (_showShop)
			{
				ShopWindow.Show(_kinds[0]);
			}
		}
		else
		{
			ShowObject(list);
		}
	}

	protected void ShowObject(EntityData _kind, bool _showShop = true)
	{
		if (_kind == null)
		{
			return;
		}
		List<EntityBase> entities = Player.Current.Entities.GetEntities(_kind);
		if (entities.Count == 0)
		{
			if (_showShop)
			{
				ShopWindow.Show(_kind);
			}
		}
		else
		{
			ShowObject(entities);
		}
	}

	private static Vector3 ScaledSize(EntityBase _ent)
	{
		ComponentMapObjectSettings settings = _ent.GetSettings<ComponentMapObjectSettings>();
		if (settings == null)
		{
			return Vector3.up;
		}
		return Vector3.Scale(Vector3.up, settings.WorldSize);
	}

	protected void ShowObject(IList<EntityBase> _entity, bool _showShop = false)
	{
		if (_entity.Count == 0)
		{
			if (_showShop)
			{
				ShopWindow.Show();
			}
			return;
		}
		EntityBase entityBase;
		if (!FloatingGUI.DoesExists(OwnerActions))
		{
			entityBase = GameCamera.instance.FindNearest(_entity);
			FloatingGUI.ArrowShow(OwnerActions, entityBase.ViewObjectTransform, ScaledSize(entityBase));
		}
		else
		{
			entityBase = _entity[0];
		}
		OwnerActions.ShowObject(entityBase.ViewObjectTransform);
	}

	protected void ShowObject(EntityBase _entity, bool _showShop = false)
	{
		if (_entity == null)
		{
			if (_showShop)
			{
				ShopWindow.Show();
			}
		}
		else
		{
			OwnerActions.ShowObject(_entity.ViewObjectTransform);
		}
	}

	protected void ShowObject(IList<GameObject> _objects)
	{
		if (_objects != null)
		{
			ShowObject(GameCamera.instance.FindNearest(_objects));
		}
	}

	protected void ShowObject(GameObject _object)
	{
		OwnerActions.ShowObject((!(_object != null)) ? null : _object.transform);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (base.Root != null)
		{
			base.Root.OnStopEvent += OnStop;
		}
		if (OwnerActions != null)
		{
			CBQuestManager.OnQuestBegin += CheckQuestBegin;
			CBQuestManager.OnQuestComplete += CheckQuestComplete;
			if (Player.Current.Quests.IsPlaying(OwnerActions.OwnerQuest))
			{
				OnQuestBegin();
			}
		}
		else
		{
			OnQuestBegin();
		}
	}

	protected virtual void OnDisable()
	{
		if (base.Root != null)
		{
			base.Root.OnStopEvent -= OnStop;
		}
		if (OwnerActions != null)
		{
			CBQuestManager.OnQuestBegin -= CheckQuestBegin;
			CBQuestManager.OnQuestComplete -= CheckQuestComplete;
		}
		else
		{
			OnQuestEnd();
		}
	}

	private void CheckQuestComplete(QuestActionsOrder _questActionsOrder)
	{
		if (_questActionsOrder == OwnerActions.Orders)
		{
			OnQuestEnd();
		}
	}

	private void CheckQuestBegin(QuestActionsOrder _questActionsOrder)
	{
		if (_questActionsOrder == OwnerActions.Orders)
		{
			OnQuestBegin();
		}
	}

	private void OnStop(ITutorialStageController _tutorialStageController)
	{
		OnOwnerEnd();
	}

	protected override bool ContinueOnEmpty()
	{
		return false;
	}

	public virtual void Refresh()
	{
	}
}
public abstract class QuestLogic<TObj> : QuestLogic where TObj : Objective, new()
{
	private TObj obj;

	[SerializeField]
	private bool singleObjective;

	[SerializeField]
	protected List<TObj> Objectives = new List<TObj>();

	protected TObj Obj
	{
		get
		{
			return obj;
		}
	}

	private TObj GenerateQuest(int _level)
	{
		if (Objectives == null || Objectives.Count == 0)
		{
			Debug.LogError("Quests Branch/Linear does not have any objectives!");
			return (TObj)null;
		}
		for (int num = Objectives.Count - 1; num >= 0; num--)
		{
			if (Objectives[num].Level <= _level)
			{
				return Objectives[num];
			}
		}
		return (TObj)null;
	}

	public override void InitObjectives(bool _forced = false)
	{
		if (obj == null || _forced)
		{
			GenerateQuest();
			if (obj != null)
			{
				obj.OnGenerate();
			}
			OnGenerate();
		}
	}

	private void GenerateQuest()
	{
		QuestActions questActions = base.Root as QuestActions;
		obj = GenerateQuest((!(questActions != null) || questActions.LevelFixed <= 0) ? Player.Current.level : questActions.LevelFixed);
	}

	protected virtual void OnGenerate()
	{
	}

	protected sealed override void OnBegin()
	{
		InitObjectives();
		AddPause();
		if (obj != null)
		{
			if (ShouldAbandon())
			{
				Abandon();
			}
			else
			{
				OnStart();
			}
		}
		else
		{
			Player.OnLevelUp += OnLvlUP;
		}
	}

	protected override void OnQuestBegin()
	{
		InitObjectives();
	}

	private void OnLvlUP(Player _player)
	{
		Player.OnLevelUp -= OnLvlUP;
		obj = (TObj)null;
		OnBegin();
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		JsonObject jsonObject2 = ((obj == null) ? null : obj.Serialize());
		if (jsonObject2 != null)
		{
			jsonObject["obj"] = jsonObject2;
		}
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		GenerateQuest();
		base.Deserialize(_data);
		JsonObject jsonObject = _data.Get<JsonObject>("obj");
		if (jsonObject != null && obj == null)
		{
			obj = new TObj();
		}
		if (obj != null)
		{
			obj.Deserialize(jsonObject);
		}
	}
}

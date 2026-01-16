using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

public class QuestLogicBuild : QuestLogic
{
	public enum Kind
	{
		ByKind = 0,
		ByCategory = 1
	}

	public new const string Name = "Quests/Build";

	public new const string Description = "Построить указанное количество зданий.";

	[Tooltip("Тип выбора")]
	public Kind SelectionType;

	public EntityData Data;

	public EntityCategory Category;

	[Tooltip("Требуемое количество сущностей. Если ввести отрицательное число, то заданием будет построить ЕЩЁ указанное число сущностей. Т.е. -1 - это построить 1 новое здание.")]
	public int Count = 1;

	[Tooltip("Автоматически ускорять при постройке")]
	public bool AutomaticSpeedUp;

	[Tooltip("Вкючать ли незавершенные строения в расчет")]
	public bool IncludeIncomplete;

	protected override string Autoname()
	{
		return "Build: " + GetObjectiveName();
	}

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		if (Count < 0)
		{
			Count = GetProgress() - Count;
		}
		EntityBuilder.OnGlobalConfirm += CheckComplete;
		EntityBuilder.OnGlobalConfirm += TrySpeedUp;
		EntityBuilder.OnGlobalBuilt += CheckComplete;
		EntityClearable.OnGlobalClearEnd += ClearedEntity;
	}

	private void TrySpeedUp(EntityBuilder _entityBuilder, bool _b)
	{
		EntityData entity = _entityBuilder.Entity;
		if (((SelectionType == Kind.ByCategory && entity.Category == Category) || (SelectionType == Kind.ByKind && !(entity != Data))) && AutomaticSpeedUp)
		{
			ComponentJobQueueData data = _entityBuilder.GetData<ComponentJobQueueData>();
			if (data.GotJob())
			{
				data.DoCurrentJob();
			}
		}
	}

	protected override void OnStart()
	{
		if (GetProgress() >= Count)
		{
			Complete();
		}
	}

	protected override void OnOwnerEnd()
	{
		EntityBuilder.OnGlobalConfirm -= CheckComplete;
		EntityBuilder.OnGlobalBuilt -= CheckComplete;
		EntityBuilder.OnGlobalConfirm -= TrySpeedUp;
		EntityClearable.OnGlobalClearEnd -= ClearedEntity;
	}

	private void CheckComplete(EntityBase _entityBase, bool _b)
	{
		CheckComplete(_entityBase.EntityData);
	}

	private void CheckComplete(EntityBuilder _entityBuilder, bool _b)
	{
		CheckComplete(_entityBuilder.Entity);
	}

	private void ClearedEntity(EntityClearable _entityClearable, bool _b)
	{
		if (_b)
		{
			CheckComplete(_entityClearable.EntityData);
		}
	}

	private void CheckComplete(EntityData _data)
	{
		if ((SelectionType == Kind.ByCategory && _data.Category == Category) || (SelectionType == Kind.ByKind && !(_data != Data)))
		{
			if (GetProgress() >= Count)
			{
				Complete();
			}
			onProgressUpdate.Execute();
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestBuild") + ": " + GetObjectiveName().CapitalLocalize(), Language.Get(GetObjectiveName() + "_info"), (SelectionType != Kind.ByKind) ? EntityDatabase.instance.GetSettings(Category).Icon : ((!(Data != null)) ? null : Data.icon), GetProgress(), Count);
	}

	public override void Show()
	{
		if (SelectionType == Kind.ByKind)
		{
			List<EntityBase> entities = Player.Current.Entities.GetEntities((EntityBase _e) => _e.EntityData == Data && (_e is EntityBuilder || _e is EntityClearable));
			if (entities.Count == 0)
			{
				ShopWindow.Show(Data);
			}
			else
			{
				ShowObject(GameCamera.instance.FindNearest(entities));
			}
		}
		else
		{
			List<EntityBase> entities2 = Player.Current.Entities.GetEntities((EntityBase _e) => _e.EntityData.Category == Category && (_e is EntityBuilder || _e is EntityClearable));
			if (entities2.Count == 0)
			{
				ShopWindow.Show(Category);
			}
			else
			{
				ShowObject(GameCamera.instance.FindNearest(entities2));
			}
		}
	}

	public virtual int GetProgress()
	{
		List<EntityBase> list = ((SelectionType != Kind.ByKind) ? Player.Current.Entities.GetEntities(Category) : Player.Current.Entities.GetEntities(Data));
		list.RemoveAll((EntityBase t) => t is EntityClearable);
		if (!IncludeIncomplete)
		{
			list.RemoveAll((EntityBase t) => t is EntityBuilder);
		}
		return list.Count;
	}

	private string GetObjectiveName()
	{
		return (SelectionType == Kind.ByCategory) ? Category.ToString() : ((!(Data != null)) ? "null" : Data.name);
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["c"] = Count;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		_data.Get("c", ref Count);
	}
}

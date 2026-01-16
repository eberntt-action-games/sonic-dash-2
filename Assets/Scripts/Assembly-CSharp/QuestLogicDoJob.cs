using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using UnityEngine;

public class QuestLogicDoJob : QuestLogic<QuestLogicDoJob_Objective>
{
	public enum SelectionKind
	{
		ByCategory = 0,
		ByType = 1
	}

	[Serializable]
	public class EntityDataList
	{
		public List<EntityData> List = new List<EntityData>();

		public int Count
		{
			get
			{
				return List.Count;
			}
		}

		public EntityData this[int _i]
		{
			get
			{
				return List[_i];
			}
			set
			{
				List[_i] = value;
			}
		}
	}

	public enum JobKind
	{
		[Tooltip("Запустить таймер: загрузить бизнес, посадить пшеницу и т.д.")]
		BeginJob = 0,
		[Tooltip("Собрать произведенные предметы")]
		CollectDrop = 1
	}

	public new const string Name = "Quests/DoJob";

	public new const string Description = "Запустить производство/ Собрать урожай для категории в целом.";

	public SelectionKind QuestKind = SelectionKind.ByType;

	[Tooltip("Категория, здания которого типа будут учитываться.")]
	[ConditionVisible("QuestKind", "ByCategory")]
	public EntityCategory Category = EntityCategory.House;

	[Tooltip("Сущность, выбираемая из списка случайных образом.")]
	[ConditionVisible("QuestKind", "ByType")]
	public EntityDataList Entities = new EntityDataList();

	[Tooltip("BeginJob - Запустить таймер: загрузить бизнес, посадить пшеницу и т.д.CollectDrop - Собрать произведенные предметы.")]
	public JobKind Job = JobKind.CollectDrop;

	[ConditionVisible("Job", "CollectDrop")]
	public bool RequireBonusActive;

	[Tooltip("Награда за каждое дейсвие, увеличивающее счетчик.")]
	public ItemFloat[] RewardPerAction = new ItemFloat[0];

	public override Item[] GetBonusReward()
	{
		return RewardPerAction.Convert(base.Obj.Count);
	}

	protected override void OnGenerate()
	{
		if (base.Obj == null)
		{
			Debug.LogError("Objective in DoJob is Null for " + base.name);
			return;
		}
		switch (QuestKind)
		{
		case SelectionKind.ByCategory:
			base.Obj.Generate(Category);
			break;
		case SelectionKind.ByType:
		{
			List<EntityData> list = new List<EntityData>(Entities.Count);
			for (int num = Entities.Count - 1; num >= 0; num--)
			{
				EntityData entityData = Entities[num];
				if (entityData == null)
				{
					Debug.LogError("Entity for DoJob Quest is not specified! " + base.name);
				}
				else if (Player.Current.level >= entityData.GetMinLevel() || Player.Current.Entities.GetEntity(entityData) != null)
				{
					list.Add(entityData);
				}
			}
			base.Obj.Generate(list.GetRandom());
			break;
		}
		}
	}

	public override string GetObjectivesCorrect()
	{
		if (base.OwnerActions == null)
		{
			return null;
		}
		string text = null;
		SelectionKind questKind = QuestKind;
		if (questKind == SelectionKind.ByType)
		{
			if (Entities.Count == 0)
			{
				return "Entities are not specified!";
			}
			text = string.Empty;
			for (int num = Entities.Count - 1; num >= 0; num--)
			{
				if (Entities[num] == null)
				{
					string text2 = text;
					text = text2 + "Entity at position " + num + " is not specified!\n";
				}
				else if (base.OwnerActions.OwnerQuest.Level < Entities[num].GetMinLevel())
				{
					string text2 = text;
					text = text2 + "Entity " + Entities[num].name + " got level " + Entities[num].GetMinLevel() + " while quest got level " + base.OwnerActions.OwnerQuest.Level + "\n";
				}
			}
		}
		return text;
	}

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		switch (Job)
		{
		case JobKind.BeginJob:
			ComponentJobQueueData.OnGlobalProduceEnqueue += OnBeginJob;
			break;
		case JobKind.CollectDrop:
			ComponentJobQueueData.OnGlobalDropsClaimed += OnCollectDrop;
			break;
		}
	}

	public override bool ShouldAbandon()
	{
		return base.Obj.Count <= 0;
	}

	protected override void OnStart()
	{
		if (base.Obj.Progress >= base.Obj.Count)
		{
			Complete();
		}
	}

	protected override void OnEnd()
	{
		switch (Job)
		{
		case JobKind.BeginJob:
			ComponentJobQueueData.OnGlobalProduceEnqueue -= OnBeginJob;
			break;
		case JobKind.CollectDrop:
			ComponentJobQueueData.OnGlobalDropsClaimed -= OnCollectDrop;
			break;
		}
	}

	private void OnCollectDrop(ComponentJobQueueData _componentJobQueueData)
	{
		if (!RequireBonusActive || _componentJobQueueData.BonusActive)
		{
			AddProgress(_componentJobQueueData.Entity.EntityData);
		}
	}

	private void OnBeginJob(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		AddProgress(_componentJobQueueData.Entity.EntityData);
	}

	private void AddProgress(EntityData _data)
	{
		if (_data == null)
		{
			return;
		}
		switch (QuestKind)
		{
		case SelectionKind.ByType:
			if (_data != base.Obj.EntityType)
			{
				return;
			}
			break;
		case SelectionKind.ByCategory:
			if (_data.Category != Category)
			{
				return;
			}
			break;
		}
		base.Obj.Progress++;
		onProgressUpdate.Execute();
		if (base.Obj.Progress >= base.Obj.Count)
		{
			Complete();
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		switch (QuestKind)
		{
		case SelectionKind.ByType:
			return new QuestActions.Objective(this, string.Format(Language.Get("QuestDoJob_" + Job), (!(base.Obj.EntityType != null)) ? "null" : base.Obj.EntityType.name.CapitalLocalize()), Language.Get((!(base.Obj.EntityType != null)) ? "null" : (base.Obj.EntityType.name + "_hint")), (!(base.Obj.EntityType != null)) ? null : base.Obj.EntityType.icon, base.Obj.Progress, base.Obj.Count);
		case SelectionKind.ByCategory:
		{
			EntityData entityData = (EntityData)EntityDatabase.instance.GetByCategory(Category).First();
			return new QuestActions.Objective(this, string.Format(Language.Get("QuestDoJob_" + Job), Category.ToString().CapitalLocalize()), Language.Get(string.Concat(Category, "_hint")), (!(entityData != null)) ? null : entityData.icon, base.Obj.Progress, base.Obj.Count);
		}
		default:
			return null;
		}
	}

	public override void Show()
	{
		switch (QuestKind)
		{
		case SelectionKind.ByType:
		{
			List<EntityBase> entities = Player.Current.Entities.GetEntities(base.Obj.EntityType);
			if (entities.Count > 0)
			{
				ShowObject(entities, true);
			}
			else
			{
				ShopWindow.Show(base.Obj.EntityType);
			}
			break;
		}
		case SelectionKind.ByCategory:
		{
			List<EntityBase> entities = Player.Current.Entities.GetEntities(Category);
			if (entities.Count > 0)
			{
				ShowObject(entities, true);
			}
			else
			{
				ShopWindow.Show(Category);
			}
			break;
		}
		}
	}
}

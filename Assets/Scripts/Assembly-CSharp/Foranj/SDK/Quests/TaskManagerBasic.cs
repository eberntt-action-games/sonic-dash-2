using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using UnityEngine;

namespace Foranj.SDK.Quests
{
	public abstract class TaskManagerBasic : PlayerStoredOptional
	{
		protected Action<QuestInfo> onQuestNew;

		protected Action<QuestInfo> onQuestComplete;

		protected Action<QuestInfo> onQuestReject;

		protected Action onReady;

		protected Action onUpdate;

		protected Action onGotReward;

		protected Action onCollect;

		[NonSerialized]
		public List<QuestInfo> ActiveQuests = new List<QuestInfo>();

		public int AppearLevel;

		protected List<int> CompletePremades = new List<int>();

		protected JsonObject serialized;

		protected bool changed;

		public virtual bool IsReady
		{
			get
			{
				return IsAvailable;
			}
		}

		public virtual bool IsAvailable
		{
			get
			{
				return Player.level >= AppearLevel;
			}
		}

		public static event Action<TaskManagerBasic, QuestInfo> OnGlobalQuestNew;

		public static event Action<TaskManagerBasic, QuestInfo> OnGlobalQuestComplete;

		public static event Action<TaskManagerBasic, QuestInfo> OnGlobalQuestReject;

		public static event Action<TaskManagerBasic> OnGlobalUpdate;

		public event Action OnReady
		{
			add
			{
				onReady = (Action)Delegate.Combine(onReady, value);
			}
			remove
			{
				if (onReady != null)
				{
					onReady = (Action)Delegate.Remove(onReady, value);
				}
			}
		}

		public event Action OnUpdate
		{
			add
			{
				onUpdate = (Action)Delegate.Combine(onUpdate, value);
			}
			remove
			{
				if (onUpdate != null)
				{
					onUpdate = (Action)Delegate.Remove(onUpdate, value);
				}
			}
		}

		public event Action OnGotReward
		{
			add
			{
				onGotReward = (Action)Delegate.Combine(onGotReward, value);
			}
			remove
			{
				if (onGotReward != null)
				{
					onGotReward = (Action)Delegate.Remove(onGotReward, value);
				}
			}
		}

		public event Action OnCollect
		{
			add
			{
				onCollect = (Action)Delegate.Combine(onCollect, value);
			}
			remove
			{
				if (onCollect != null)
				{
					onCollect = (Action)Delegate.Remove(onCollect, value);
				}
			}
		}

		public event Action<QuestInfo> OnQuestNew
		{
			add
			{
				onQuestNew = (Action<QuestInfo>)Delegate.Combine(onQuestNew, value);
			}
			remove
			{
				if (onQuestNew != null)
				{
					onQuestNew = (Action<QuestInfo>)Delegate.Remove(onQuestNew, value);
				}
			}
		}

		public event Action<QuestInfo> OnQuestComplete
		{
			add
			{
				onQuestComplete = (Action<QuestInfo>)Delegate.Combine(onQuestComplete, value);
			}
			remove
			{
				if (onQuestComplete != null)
				{
					onQuestComplete = (Action<QuestInfo>)Delegate.Remove(onQuestComplete, value);
				}
			}
		}

		public event Action<QuestInfo> OnQuestReject
		{
			add
			{
				onQuestReject = (Action<QuestInfo>)Delegate.Combine(onQuestReject, value);
			}
			remove
			{
				if (onQuestReject != null)
				{
					onQuestReject = (Action<QuestInfo>)Delegate.Remove(onQuestReject, value);
				}
			}
		}

		public abstract QuestType GetQuestType();

		protected virtual void Awake()
		{
			onQuestNew = (Action<QuestInfo>)Delegate.Combine(onQuestNew, (Action<QuestInfo>)delegate(QuestInfo _info)
			{
				TaskManagerBasic.OnGlobalQuestNew.Execute(this, _info);
				onUpdate.Execute();
			});
			onQuestComplete = (Action<QuestInfo>)Delegate.Combine(onQuestComplete, (Action<QuestInfo>)delegate(QuestInfo _info)
			{
				TaskManagerBasic.OnGlobalQuestComplete.Execute(this, _info);
				onUpdate.Execute();
			});
			onQuestReject = (Action<QuestInfo>)Delegate.Combine(onQuestReject, (Action<QuestInfo>)delegate(QuestInfo _info)
			{
				TaskManagerBasic.OnGlobalQuestReject.Execute(this, _info);
				onUpdate.Execute();
			});
			onUpdate = (Action)Delegate.Combine(onUpdate, (Action)delegate
			{
				TaskManagerBasic.OnGlobalUpdate.Execute(this);
			});
		}

		public virtual bool QuestComplete(QuestInfo _quest)
		{
			if (_quest == null)
			{
				return false;
			}
			PremadeQuest premadeQuest = _quest as PremadeQuest;
			if (premadeQuest != null)
			{
				CompletePremades.Add(premadeQuest.ComplexID);
			}
			_quest.state = QuestState.Complete;
			ActiveQuests.Remove(_quest);
			onQuestComplete.Execute(_quest);
			changed = true;
			return true;
		}

		public bool QuestIsComplete(QuestInfo _quest)
		{
			if (_quest == null)
			{
				return false;
			}
			PremadeQuest premadeQuest = _quest as PremadeQuest;
			if (premadeQuest != null)
			{
				return CompletePremades.Contains(_quest.ComplexID);
			}
			return _quest.state == QuestState.Complete;
		}

		public virtual bool QuestReject(QuestInfo _quest)
		{
			if (_quest == null)
			{
				return false;
			}
			if (!_quest.IsSkipable)
			{
				return false;
			}
			PremadeQuest premadeQuest = _quest as PremadeQuest;
			if (premadeQuest != null)
			{
				CompletePremades.Add(premadeQuest.ComplexID);
			}
			_quest.state = QuestState.Complete;
			ActiveQuests.Remove(_quest);
			onQuestReject.Execute(_quest);
			return true;
		}

		public bool QuestCancel(QuestInfo _quest)
		{
			if (_quest == null)
			{
				return false;
			}
			_quest.state = QuestState.None;
			ActiveQuests.Remove(_quest);
			onQuestReject.Execute(_quest);
			return true;
		}

		public PremadeQuest GetPremadeById(int _complexID)
		{
			int ownerID = QuestInfo.GetOwnerID(_complexID);
			if (ownerID >= 0)
			{
				TaskData taskData = TaskDatabase.instance[ownerID];
				if (taskData != null)
				{
					int id = QuestInfo.GetQuestID(_complexID);
					return taskData.PremadeQuests.Find((PremadeQuest t) => t.ID == id);
				}
			}
			return null;
		}

		public void ResetCompletionFlag(int _id)
		{
			CompletePremades.Remove(_id);
		}

		public bool QuestIsAvaliable(PremadeQuest _quest)
		{
			if (Player.Current.level < _quest.levelNeeded || CompletePremades.Contains(_quest.ComplexID) || ActiveQuests.Contains(_quest))
			{
				return false;
			}
			for (int num = _quest.previousQuests.Count - 1; num >= 0; num--)
			{
				if (!CompletePremades.Contains(QuestInfo.MakeComplexID(_quest.previousQuests[num], _quest.OwnerID)))
				{
					return false;
				}
			}
			for (int num2 = _quest.RequiredQuests.Count - 1; num2 >= 0; num2--)
			{
				if (!Player.Quests.IsPlayingOrComplete(_quest.RequiredQuests[num2]))
				{
					return false;
				}
			}
			return true;
		}

		public int GetAvailiblePremadeCount(TaskData genData)
		{
			int num = 0;
			foreach (PremadeQuest premadeQuest in genData.PremadeQuests)
			{
				if (QuestIsAvaliable(premadeQuest))
				{
					num++;
				}
			}
			return num;
		}

		protected QuestInfo GetPremade(IList<PremadeQuest> _quests)
		{
			foreach (PremadeQuest _quest in _quests)
			{
				if (QuestIsAvaliable(_quest))
				{
					return _quest;
				}
			}
			return null;
		}

		public virtual QuestInfo GetPremade(TaskData genData)
		{
			if (genData == null)
			{
				return null;
			}
			QuestInfo premade = GetPremade(genData.PremadeQuests);
			if (premade != null)
			{
				premade.Owner = genData;
			}
			return premade;
		}

		public bool GotPremade(TaskData _genData)
		{
			return GetPremade(_genData.PremadeQuests) != null;
		}

		public virtual QuestInfo AddQuest(TaskData _genData)
		{
			QuestInfo questInfo = GetPremade(_genData);
			if (questInfo != null)
			{
				questInfo.complex = QuestComplexity.Premade;
			}
			else
			{
				if (_genData == null)
				{
					Debug.LogError("TaskData is null! Can't genereate a quest.");
					return null;
				}
				questInfo = _genData.Generate(null);
			}
			questInfo.type = _genData.Category;
			AddQuest(questInfo);
			return questInfo;
		}

		public virtual QuestInfo AddQuest(JsonObject _questData)
		{
			int num = _questData.Get("id", -1);
			QuestInfo questInfo;
			if (num >= 0)
			{
				questInfo = GetPremadeById(QuestInfo.MakeComplexID(num, _questData.Get("ow", -1)));
				if (questInfo == null)
				{
					Debug.LogError("Premade quest not found");
					return null;
				}
			}
			else
			{
				questInfo = new QuestInfo();
			}
			questInfo.Deserialize(_questData);
			AddQuest(questInfo);
			return questInfo;
		}

		public void AddQuest(QuestInfo _info)
		{
			if (!ActiveQuests.Contains(_info))
			{
				_info.state = QuestState.Active;
				ActiveQuests.Add(_info);
				onQuestNew.Execute(_info);
			}
		}

		public QuestInfo FindQuest(short id)
		{
			return ActiveQuests.Find((QuestInfo x) => x.ID == id);
		}

		public QuestInfo FindQuest(ItemData _item)
		{
			foreach (QuestInfo activeQuest in ActiveQuests)
			{
				foreach (QuestTask task in activeQuest.tasks)
				{
					if (task.itemID == _item.id)
					{
						return activeQuest;
					}
				}
			}
			return null;
		}

		public abstract EntityBase GetTarget(QuestInfo _quest = null);

		public override void BeforeDeserialize()
		{
			ActiveQuests.Clear();
			CompletePremades.Clear();
		}

		public override void Deserialize(JsonObject _data)
		{
			changed = false;
			serialized = _data;
			JsonArray jsonArray = _data.Get<JsonArray>("cmp");
			if (jsonArray == null)
			{
				return;
			}
			foreach (object item in jsonArray)
			{
				CompletePremades.Add(item.Cast(0));
			}
		}

		public override JsonObject Serialize()
		{
			if (serialized == null || changed)
			{
				serialized = new JsonObject();
				JsonArray jsonArray = new JsonArray();
				foreach (int completePremade in CompletePremades)
				{
					jsonArray.Add(completePremade);
				}
				serialized["cmp"] = jsonArray;
			}
			return serialized;
		}
	}
}

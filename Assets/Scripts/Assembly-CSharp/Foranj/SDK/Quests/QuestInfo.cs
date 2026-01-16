using System;
using System.Collections.Generic;
using System.Text;
using Foranj.SDK.Tools;
using UnityEngine;

namespace Foranj.SDK.Quests
{
	[Serializable]
	public class QuestInfo : ISerializable<JsonObject>
	{
		public QuestType type;

		public byte questGiver;

		public List<QuestTask> tasks = new List<QuestTask>();

		public List<QuestReward> rewards = new List<QuestReward>();

		public bool IsSkipable = true;

		public bool IsBuyable = true;

		[HideInInspector]
		public int OwnerID = -1;

		public short ID = -1;

		[NonSerialized]
		private long _time = -1L;

		public QuestState state;

		private QuestComplexity _complex;

		protected JsonObject serialized;

		protected bool changed;

		public DatabaseEntry Owner
		{
			set
			{
				OwnerID = ((!(value != null)) ? (-1) : value.id);
			}
		}

		public int ComplexID
		{
			get
			{
				return MakeComplexID(ID, OwnerID);
			}
		}

		public long time
		{
			get
			{
				return _time;
			}
			set
			{
				_time = value;
				changed = true;
			}
		}

		public bool ready
		{
			get
			{
				if (state != QuestState.Active)
				{
					return false;
				}
				foreach (QuestTask task in tasks)
				{
					if (task.progress < task.itemCount)
					{
						return false;
					}
				}
				return true;
			}
		}

		public virtual QuestComplexity complex
		{
			get
			{
				return _complex;
			}
			set
			{
				_complex = value;
			}
		}

		public static int MakeComplexID(int _id, int _owner)
		{
			return (_owner + 1 << 16) | _id;
		}

		public static int GetOwnerID(int _id)
		{
			return (_id >> 16) - 1;
		}

		public static TEntry GetOwner<TEntry>(Database _db, int _id) where TEntry : DatabaseEntry
		{
			return _db[GetOwnerID(_id)] as TEntry;
		}

		public static int GetQuestID(int _id)
		{
			return _id & 0xFFFF;
		}

		public void SetComplete()
		{
			state = QuestState.Complete;
			changed = true;
		}

		public void OnSetActive()
		{
			QuestConnections.SetActive(this);
		}

		public void OnSetDone()
		{
			QuestConnections.SetDone(this);
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Concat("Quest of type ", type, " from ", questGiver));
			stringBuilder.AppendLine("Tasks: ");
			foreach (QuestTask task in tasks)
			{
				stringBuilder.AppendLine(task.ToString());
			}
			stringBuilder.AppendLine("Reward: ");
			foreach (QuestReward reward in rewards)
			{
				stringBuilder.AppendLine(reward.ToString());
			}
			return stringBuilder.ToString();
		}

		public virtual void Deserialize(JsonObject data)
		{
			serialized = data;
			ID = data.Get("id", (short)(-1));
			OwnerID = data.Get("ow", -1);
			questGiver = data.Get("g", (byte)0);
			type = data.Get("t", QuestType.None);
			_time = data.Get("tm", -1L);
			JsonArray jsonArray = data.Get<JsonArray>("task");
			if (jsonArray != null)
			{
				tasks = new List<QuestTask>(jsonArray.Count);
				for (int i = 0; i < jsonArray.Count; i++)
				{
					JsonObject obj = jsonArray[i] as JsonObject;
					QuestTask questTask = new QuestTask();
					questTask.type = obj.Get("t", QuestTaskType.None);
					questTask.itemID = obj.Get("i", 0);
					questTask.itemCount = obj.Get("c", 0);
					questTask.progress = obj.Get("p", 0);
					QuestTask questTask2 = questTask;
					if (questTask2.Data != null)
					{
						tasks.Add(questTask2);
					}
				}
			}
			JsonArray jsonArray2 = data.Get<JsonArray>("rew");
			if (jsonArray2 != null)
			{
				rewards = new List<QuestReward>(jsonArray2.Count);
				for (int j = 0; j < jsonArray2.Count; j++)
				{
					JsonObject obj2 = jsonArray2[j] as JsonObject;
					QuestReward questReward = new QuestReward();
					questReward.type = obj2.Get("t", QuestRewardType.None);
					questReward.itemID = obj2.Get("i", 0);
					questReward.itemCount = obj2.Get("c", 0);
					questReward.visibility = obj2.Get("v", QuestRewardVisibility.None);
					QuestReward questReward2 = questReward;
					if (questReward2.Data != null)
					{
						rewards.Add(questReward2);
					}
				}
			}
			state = ((!data.ContainsKey("done")) ? QuestState.Active : QuestState.Complete);
		}

		public virtual JsonObject Serialize()
		{
			if (serialized == null || changed)
			{
				changed = false;
				JsonObject jsonObject = new JsonObject();
				JsonArray jsonArray = new JsonArray();
				if (ID >= 0)
				{
					jsonObject["id"] = ID;
				}
				if (OwnerID >= 0)
				{
					jsonObject["ow"] = OwnerID;
				}
				if (questGiver > 0)
				{
					jsonObject["g"] = questGiver;
				}
				jsonObject["t"] = (byte)type;
				if (time > Clocks.time)
				{
					jsonObject["tm"] = time;
				}
				foreach (QuestTask task in tasks)
				{
					JsonObject jsonObject2 = new JsonObject();
					jsonObject2.Add("t", (byte)task.type);
					jsonObject2.Add("i", task.itemID);
					jsonObject2.Add("c", task.itemCount);
					if (QuestConnections.NeedSaveProgress(task.type))
					{
						jsonObject2.Add("p", task.progress);
					}
					jsonArray.Add(jsonObject2);
				}
				jsonObject.Add("task", jsonArray);
				if (state == QuestState.Complete)
				{
					jsonObject.Add("done", string.Empty);
				}
				JsonArray jsonArray2 = new JsonArray();
				foreach (QuestReward reward in rewards)
				{
					JsonObject jsonObject3 = new JsonObject();
					jsonObject3.Add("t", (byte)reward.type);
					jsonObject3.Add("i", reward.itemID);
					jsonObject3.Add("c", reward.itemCount);
					jsonObject3.Add("v", (byte)reward.visibility);
					jsonArray2.Add(jsonObject3);
				}
				jsonObject.Add("rew", jsonArray2);
				serialized = jsonObject;
			}
			return serialized;
		}

		public QuestInfo Clone()
		{
			return MemberwiseClone() as QuestInfo;
		}
	}
}

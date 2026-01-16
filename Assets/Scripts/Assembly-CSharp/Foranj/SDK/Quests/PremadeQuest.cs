using System;
using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.Quests
{
	[Serializable]
	public class PremadeQuest : QuestInfo
	{
		public byte levelNeeded = 1;

		public List<int> previousQuests = new List<int>();

		public List<QuestData> RequiredQuests = new List<QuestData>();

		public override QuestComplexity complex
		{
			get
			{
				return QuestComplexity.Premade;
			}
			set
			{
			}
		}

		public override void Deserialize(JsonObject data)
		{
			serialized = data;
			ID = data.Get("id", (short)(-1));
			OwnerID = data.Get("ow", (short)(-1));
			JsonArray jsonArray = data.Get<JsonArray>("task");
			if (jsonArray != null)
			{
				for (int i = 0; i < jsonArray.Count; i++)
				{
					if (!tasks.IsInRange(i))
					{
						Debug.LogError("Error loading progress of quest with ID " + ID + ": Task #" + i + " does not exists.");
					}
					else
					{
						JsonObject obj = jsonArray[i] as JsonObject;
						tasks[i].progress = obj.Get("p", 0);
					}
				}
			}
			state = QuestState.Active;
		}

		public override JsonObject Serialize()
		{
			if (serialized == null || changed)
			{
				JsonObject jsonObject = new JsonObject();
				JsonArray jsonArray = new JsonArray();
				jsonObject.Add("id", ID);
				if (OwnerID >= 0)
				{
					jsonObject.Add("ow", OwnerID);
				}
				foreach (QuestTask task in tasks)
				{
					JsonObject jsonObject2 = new JsonObject();
					jsonObject2.Add("p", task.progress);
					jsonArray.Add(jsonObject2);
				}
				jsonObject.Add("task", jsonArray);
				serialized = jsonObject;
			}
			Debug.Log(serialized);
			return serialized;
		}
	}
}

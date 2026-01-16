using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

[Serializable]
public class OtherQuestInfo
{
	public OtherQuestState state;

	public OtherQuestTask[] tasks = new OtherQuestTask[0];

	public List<Item[]> rewards = new List<Item[]>();

	protected JsonObject serialized;

	public OtherQuestInfo(OtherQuestTask[] tasks)
	{
		this.tasks = tasks;
		state = OtherQuestState.active;
	}

	public OtherQuestInfo()
	{
	}

	public List<Item[]> SetDone()
	{
		OtherQuestTask[] array = tasks;
		foreach (OtherQuestTask otherQuestTask in array)
		{
			if (otherQuestTask.State != OtherQuestState.done)
			{
				rewards.Add(otherQuestTask.SetQuestTaskDone());
			}
		}
		state = OtherQuestState.done;
		return rewards;
	}

	public bool CheckTasksDone()
	{
		OtherQuestTask[] array = tasks;
		foreach (OtherQuestTask otherQuestTask in array)
		{
			if (otherQuestTask.State != OtherQuestState.done)
			{
				return false;
			}
		}
		state = OtherQuestState.done;
		return true;
	}

	public void SetTaskDone(OtherQuestTask pTask)
	{
		rewards.Add(pTask.SetQuestTaskDone());
	}

	public void SetTaskLoad(OtherQuestTask pTask)
	{
		if (pTask.State == OtherQuestState.active)
		{
			pTask.SetQuestTaskSBLoad();
		}
	}

	public List<Item> NeededItemQuest()
	{
		List<Item> list = new List<Item>();
		OtherQuestTask[] array = tasks;
		foreach (OtherQuestTask otherQuestTask in array)
		{
			if (otherQuestTask.State != OtherQuestState.done)
			{
				list.Add(otherQuestTask.Item);
			}
		}
		return list;
	}

	public virtual void Deserialize(JsonObject data)
	{
		if (data == null)
		{
			return;
		}
		serialized = data;
		JsonArray jsonArray = data.Get<JsonArray>("tasks");
		if (jsonArray != null)
		{
			tasks = new OtherQuestTask[jsonArray.Count];
			for (int num = jsonArray.Count - 1; num >= 0; num--)
			{
				JsonObject data2 = (JsonObject)jsonArray[num];
				tasks[num] = new OtherQuestTask(this);
				tasks[num].Deserialize(data2);
			}
		}
		JsonArray jsonArray2 = data.Get<JsonArray>("rew");
		if (jsonArray2 != null)
		{
			rewards = new List<Item[]>();
			for (int num2 = jsonArray2.Count - 1; num2 >= 0; num2--)
			{
				Item[] array;
				if (!(jsonArray2[num2] is JsonArray))
				{
					array = new Item[1];
					JsonObject obj = (JsonObject)jsonArray2[num2];
					int id = obj.Get("iR", 0);
					int pCount = obj.Get("cR", 0);
					array[0] = new Item(id, pCount);
				}
				else
				{
					JsonArray jsonArray3 = (JsonArray)jsonArray2[num2];
					array = new Item[jsonArray3.Count];
					for (int num3 = jsonArray3.Count - 1; num3 >= 0; num3--)
					{
						JsonObject obj2 = (JsonObject)jsonArray3[num3];
						int id2 = obj2.Get("iR", 0);
						int pCount2 = obj2.Get("cR", 0);
						array[num3] = new Item(id2, pCount2);
					}
				}
				rewards.Add(array);
			}
		}
		state = ((!data.ContainsKey("done")) ? OtherQuestState.active : OtherQuestState.done);
	}

	public virtual JsonObject Serialize()
	{
		JsonObject jsonObject = new JsonObject();
		if (tasks != null)
		{
			JsonArray jsonArray = new JsonArray();
			OtherQuestTask[] array = tasks;
			foreach (OtherQuestTask otherQuestTask in array)
			{
				if (otherQuestTask != null)
				{
					jsonArray.Add(otherQuestTask.Serialize());
				}
			}
			jsonObject.Add("tasks", jsonArray);
			jsonObject.Add((state != OtherQuestState.done) ? "active" : "done", "active");
		}
		else
		{
			Debug.LogError("tasks is null in quest");
		}
		if (rewards != null)
		{
			JsonArray jsonArray = new JsonArray();
			foreach (Item[] reward in rewards)
			{
				if (reward == null)
				{
					continue;
				}
				JsonArray jsonArray2 = new JsonArray();
				Item[] array2 = reward;
				foreach (Item item in array2)
				{
					if (!(item == null))
					{
						JsonObject jsonObject2 = new JsonObject();
						jsonObject2.Add("iR", item.id);
						jsonObject2.Add("cR", (int)item.Count);
						jsonArray2.Add(jsonObject2);
					}
				}
				jsonArray.Add(jsonArray2);
			}
			jsonObject.Add("rew", jsonArray);
		}
		else
		{
			Debug.LogError("reward is null in quest");
		}
		serialized = jsonObject;
		return serialized;
	}

	public OtherQuestInfo Clone()
	{
		return MemberwiseClone() as OtherQuestInfo;
	}
}

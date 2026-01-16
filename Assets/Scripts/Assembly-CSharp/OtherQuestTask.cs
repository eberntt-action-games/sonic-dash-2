using System;
using Foranj.SDK.Items;
using UnityEngine;

[Serializable]
public class OtherQuestTask
{
	[NonSerialized]
	public OtherQuestInfo Quest;

	private OtherQuestState _state;

	public Item Item { get; private set; }

	public Item[] RewardItems { get; private set; }

	public OtherQuestState State
	{
		get
		{
			return _state;
		}
	}

	public OtherQuestTask(OtherQuestInfo quest)
	{
		Quest = quest;
	}

	public OtherQuestTask(OtherQuestInfo quest, Item item, Item[] rewards)
	{
		Quest = quest;
		Item = item;
		RewardItems = rewards;
		_state = OtherQuestState.active;
	}

	protected internal Item[] SetQuestTaskDone()
	{
		if (_state == OtherQuestState.done)
		{
			return null;
		}
		_state = OtherQuestState.done;
		return RewardItems;
	}

	internal void SetQuestTaskSBLoad()
	{
		_state = OtherQuestState.sbLoad;
	}

	public virtual void Deserialize(JsonObject data)
	{
		if (data != null)
		{
			int id = data.Get("i", 0);
			int pCount = data.Get("c", 0);
			Item = new Item(id, pCount);
			RewardItems = new Item[data.Get("rewCount", 0)];
			for (int i = 0; i < RewardItems.Length; i++)
			{
				id = data.Get("iR" + i, 0);
				pCount = data.Get("cR" + i, 0);
				RewardItems[i] = new Item(id, pCount);
			}
			_state = ((!data.ContainsKey("done")) ? ((!data.ContainsKey("sbLoad")) ? OtherQuestState.active : OtherQuestState.sbLoad) : OtherQuestState.done);
		}
	}

	public virtual JsonObject Serialize()
	{
		JsonObject jsonObject = new JsonObject();
		if (Item != null)
		{
			jsonObject.Add("i", Item.id);
			jsonObject.Add("c", (int)Item.Count);
		}
		else
		{
			Debug.LogError("item is null in OtherQuestTask");
		}
		if (RewardItems != null)
		{
			jsonObject.Add("rewCount", RewardItems.Length);
			int num = 0;
			Item[] rewardItems = RewardItems;
			foreach (Item item in rewardItems)
			{
				if (item == null)
				{
					jsonObject.Add("iR" + num, 0);
					jsonObject.Add("cR" + num, 0);
					Debug.LogError("Reward item is null in OtherQuestTask");
				}
				else
				{
					jsonObject.Add("iR" + num, item.id);
					jsonObject.Add("cR" + num, (int)item.Count);
				}
				num++;
			}
		}
		else
		{
			jsonObject.Add("iR", 0);
			jsonObject.Add("cR", 0);
			Debug.LogError("Reward is null in OtherQuestTask");
		}
		jsonObject.Add((_state == OtherQuestState.done) ? "done" : ((_state != OtherQuestState.sbLoad) ? "active" : "sbLoad"), "active");
		return jsonObject;
	}
}

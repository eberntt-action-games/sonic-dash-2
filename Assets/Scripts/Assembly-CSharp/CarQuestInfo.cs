using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;

public class CarQuestInfo : OtherQuestInfo
{
	public string Name { get; set; }

	public bool IsPremade { get; set; }

	public bool IsSpecialQuest { get; set; }

	public int Number { get; set; }

	public CarQuestInfo()
	{
	}

	public CarQuestInfo(OtherQuestInfo quest)
	{
		tasks = quest.tasks;
		state = quest.state;
	}

	public int GetExpReward()
	{
		if (tasks == null)
		{
			return 0;
		}
		int num = 0;
		int id = Player.Current.Items.Experience.id;
		OtherQuestTask[] array = tasks;
		foreach (OtherQuestTask otherQuestTask in array)
		{
			Item[] rewardItems = otherQuestTask.RewardItems;
			foreach (Item item in rewardItems)
			{
				if (item.id == id)
				{
					num += (int)item.Count;
				}
			}
		}
		return num;
	}

	public int GetCoinReward()
	{
		int num = 0;
		int id = Player.Current.Items.Coins.id;
		OtherQuestTask[] array = tasks;
		foreach (OtherQuestTask otherQuestTask in array)
		{
			Item[] rewardItems = otherQuestTask.RewardItems;
			foreach (Item item in rewardItems)
			{
				if (item.id == id)
				{
					num += (int)item.Count;
				}
			}
		}
		return num;
	}

	public bool IsReady()
	{
		List<Item> list = new List<Item>();
		OtherQuestTask[] array = tasks;
		foreach (OtherQuestTask otherQuestTask in array)
		{
			if (otherQuestTask != null)
			{
				list.Add((otherQuestTask.State != OtherQuestState.done) ? otherQuestTask.Item : new Item(otherQuestTask.Item.id, 0));
			}
		}
		return Player.Current.Items.CanRemoveItems(list);
	}

	public override void Deserialize(JsonObject data)
	{
		base.Deserialize(data);
		if (data != null)
		{
			Name = data.Get<string>("qname");
			IsSpecialQuest = data.ContainsKey("spec");
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject.Add("qname", Name);
		if (IsSpecialQuest)
		{
			jsonObject.Add("spec", IsSpecialQuest);
		}
		serialized = jsonObject;
		return serialized;
	}
}

using System;
using Foranj.SDK.Items;

namespace Foranj.SDK.Quests
{
	[Serializable]
	public class QuestReward
	{
		public QuestRewardType type;

		public QuestRewardVisibility visibility;

		[TypeSwitch(new Type[] { typeof(ItemDatabase) })]
		public int itemID;

		public int itemCount = 1;

		public ItemData Data
		{
			get
			{
				return ItemDatabase.instance[itemID];
			}
		}

		public Item Item
		{
			get
			{
				return new Item(itemID, itemCount);
			}
		}

		public QuestReward()
		{
		}

		public QuestReward(int _itemId, int _count)
		{
			itemID = _itemId;
			itemCount = _count;
			type = QuestRewardType.Items;
		}

		public QuestReward(Item _item)
			: this(_item.id, _item.Count)
		{
		}

		public QuestReward(ItemData _item, int _count)
			: this(_item.id, _count)
		{
		}

		public override string ToString()
		{
			return string.Concat(type, ", recieve ", ItemDatabase.instance[itemID].name, " x ", itemCount);
		}

		public virtual void Deserialize(JsonObject data)
		{
			if (data != null)
			{
				type = (QuestRewardType)data.Get("t", (byte)0);
				itemID = data.Get("i", 0);
				itemCount = data.Get("c", 0);
				visibility = (QuestRewardVisibility)data.Get("v", (byte)0);
			}
		}

		public virtual JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("t", type);
			jsonObject.Add("i", itemID);
			jsonObject.Add("c", itemCount);
			jsonObject.Add("v", visibility);
			return jsonObject;
		}
	}
}

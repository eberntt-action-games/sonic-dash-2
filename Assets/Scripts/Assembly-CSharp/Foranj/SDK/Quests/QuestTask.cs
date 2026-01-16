using System;
using Foranj.SDK.Items;

namespace Foranj.SDK.Quests
{
	[Serializable]
	public class QuestTask
	{
		public QuestTaskType type;

		[TypeSwitch(new Type[] { typeof(ItemDatabase) })]
		public int itemID;

		public int itemCount = 1;

		[NonSerialized]
		protected int _progress;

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
				return new Item(Data, itemCount);
			}
		}

		public int progress
		{
			get
			{
				if (QuestConnections.NeedSaveProgress(type))
				{
					return _progress;
				}
				return QuestConnections.GetTaskProgress(this);
			}
			set
			{
				if (QuestConnections.NeedSaveProgress(type))
				{
					_progress = value;
				}
			}
		}

		public QuestTask()
		{
		}

		public QuestTask(int _itemId, int _count)
		{
			itemID = _itemId;
			itemCount = _count;
			type = QuestTaskType.Items_Get;
		}

		public QuestTask(Item _item)
			: this(_item.id, _item.Count)
		{
		}

		public QuestTask(ItemData _item, int _count)
			: this(_item.id, _count)
		{
		}

		public override string ToString()
		{
			return string.Concat(type, ", need ", ItemDatabase.instance[itemID].name, " x ", itemCount, ". Progress: ", progress);
		}

		public static explicit operator Item(QuestTask _info)
		{
			return new Item(_info.itemID, _info.itemCount);
		}
	}
}

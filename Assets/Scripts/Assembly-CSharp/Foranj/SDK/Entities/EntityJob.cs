using Foranj.SDK.Tools;

namespace Foranj.SDK.Entities
{
	public sealed class EntityJob : EntityProduction
	{
		public long endingTime;

		public int Length { get; private set; }

		public int Timer
		{
			get
			{
				return (int)(endingTime - Clocks.time);
			}
		}

		public EntityJob(long _endingTime)
		{
			endingTime = _endingTime;
			Length = (int)(_endingTime - Clocks.time);
		}

		public EntityJob(ItemCraftData _item, long _endingTime)
			: this(_endingTime)
		{
			AsItem = _item.Item.Data;
			ID = AsItem.id;
			Count = _item.Item.Count;
		}

		public EntityJob(int _id, int _count, long _endingTime)
			: this(_endingTime)
		{
			ID = _id;
			Count = _count;
			AsItem = ItemDatabase.instance[_id];
		}

		public EntityJob(JsonObject _data)
		{
			Deserialize(_data);
		}

		public bool CheckJobDone()
		{
			if (IsDone())
			{
				OnJobDone();
				return true;
			}
			return false;
		}

		private bool IsDone()
		{
			return Clocks.time >= endingTime;
		}

		private void OnJobDone()
		{
		}

		public override JsonObject Serialize()
		{
			JsonObject jsonObject = base.Serialize();
			jsonObject.Add("t", endingTime);
			jsonObject.Add("l", Length);
			return jsonObject;
		}

		public override void Deserialize(JsonObject _data)
		{
			base.Deserialize(_data);
			endingTime = _data.Get("t", Clocks.time);
			Length = _data.Get("l", -1);
		}
	}
}

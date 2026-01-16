using Foranj.SDK.Items;

namespace Foranj.SDK.Entities
{
	public class EntityProduction : ISerializable<JsonObject>
	{
		public int ID = -1;

		public ItemData AsItem;

		public int Count;

		public EntityProduction()
		{
		}

		public EntityProduction(EntityProduction _drop)
		{
			ID = _drop.ID;
			AsItem = _drop.AsItem;
			Count = _drop.Count;
		}

		public EntityProduction(ItemCraftData _data)
		{
			AsItem = _data.Item.Data;
			ID = AsItem.id;
			Count = _data.Item.Count;
		}

		public static implicit operator Item(EntityProduction _prod)
		{
			return new Item(_prod.AsItem, _prod.Count);
		}

		public virtual JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("i", ID);
			if (Count > 0)
			{
				jsonObject.Add("c", Count);
			}
			return jsonObject;
		}

		public virtual void Deserialize(JsonObject _data)
		{
			ID = _data.Get("i", -1);
			Count = _data.Get("c", 0);
			AsItem = ItemDatabase.instance[ID];
		}
	}
}

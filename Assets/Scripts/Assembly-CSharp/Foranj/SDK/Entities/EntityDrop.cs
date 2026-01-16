namespace Foranj.SDK.Entities
{
	public sealed class EntityDrop : EntityProduction
	{
		public EntityDrop(ItemCraftData _drop)
			: base(_drop)
		{
		}

		public EntityDrop(EntityProduction _drop)
			: base(_drop)
		{
		}

		public EntityDrop(EntityDrop _drop, int _count)
			: base(_drop)
		{
			Count = _count;
		}

		public EntityDrop(JsonObject _data)
		{
			Deserialize(_data);
		}
	}
}

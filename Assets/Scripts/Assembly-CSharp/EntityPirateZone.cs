public class EntityPirateZone : EntityTradeZone
{
	public override bool CanGetTask(EntityNPC entityNpc)
	{
		return entityNpc is EntityPirate;
	}
}

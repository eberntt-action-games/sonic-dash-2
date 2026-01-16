namespace Foranj.SDK.Entities
{
	public enum EntityState : byte
	{
		NONE = 0,
		BUILD = 1,
		UPGRADE = 2,
		IDLE = 3,
		PRODUCE = 4,
		MOVE = 5,
		ATTACK = 6,
		BROKEN = 7,
		STATIC = 8
	}
}

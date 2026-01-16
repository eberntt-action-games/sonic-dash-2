using System;

namespace Foranj.SDK.Entities
{
	[Flags]
	public enum UpdateEvent
	{
		Noone = 0,
		PerFrame = 1,
		PerSecond = 2
	}
}

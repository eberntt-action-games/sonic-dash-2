using System;

namespace Foranj.SDK.Entities
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	internal class ComponentUpdate : Attribute
	{
		public UpdateEvent events;

		public ComponentUpdate(UpdateEvent _events)
		{
			events = _events;
		}
	}
}

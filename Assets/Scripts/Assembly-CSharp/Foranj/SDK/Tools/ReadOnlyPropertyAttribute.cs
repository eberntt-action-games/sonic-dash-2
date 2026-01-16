using UnityEngine;

namespace Foranj.SDK.Tools
{
	public abstract class ReadOnlyPropertyAttribute : PropertyAttribute
	{
		public string Displayname { get; private set; }

		public ReadOnlyPropertyAttribute(string displayName)
		{
			Displayname = displayName;
		}
	}
}

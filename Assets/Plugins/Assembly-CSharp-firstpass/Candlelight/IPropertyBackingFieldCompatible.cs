using System;

namespace Candlelight
{
	public interface IPropertyBackingFieldCompatible : ICloneable
	{
		int GetSerializedPropertiesHash();
	}
	public interface IPropertyBackingFieldCompatible<T> : IPropertyBackingFieldCompatible, IEquatable<T>, ICloneable where T : struct
	{
	}
}

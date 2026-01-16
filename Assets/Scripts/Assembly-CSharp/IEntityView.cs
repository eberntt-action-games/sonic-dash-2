using Foranj.SDK.Entities;
using JetBrains.Annotations;

public interface IEntityView
{
	void Init([CanBeNull] EntityBase _base, EntityData _data);
}

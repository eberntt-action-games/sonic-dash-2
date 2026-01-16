using UnityEngine;

public class FilterData : ScriptableObject
{
	public bool IsNew = true;

	public FilterBase Owner;

	public virtual void Init(FilterBase _owner)
	{
		Owner = _owner;
	}

	public virtual void Destroy()
	{
		Owner.Destroy(this);
	}
}

using UnityEngine;

public abstract class FilterBase : ScriptableObject
{
	public abstract string GetFilterName();

	public abstract string GetFilterDescription();

	public abstract void Destroy(ScriptableObject _object);
}

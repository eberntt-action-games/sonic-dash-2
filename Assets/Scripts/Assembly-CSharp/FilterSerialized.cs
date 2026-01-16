using UnityEngine;

public abstract class FilterSerialized<TClass, TLocal> : Filter<FilterSerializedGlobalData, TLocal> where TClass : Object where TLocal : FilterSerializedLocalData<TClass>
{
}

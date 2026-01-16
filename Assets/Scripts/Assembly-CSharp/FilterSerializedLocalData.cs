using UnityEngine;

public class FilterSerializedLocalData<TClass> : FilterLocalData where TClass : Object
{
	[SerializeField]
	public TClass Target;

	[SerializeField]
	private object value;

	public object Value
	{
		get
		{
			if (value == null)
			{
				if (Globals == null)
				{
					return null;
				}
				string fieldName = ((FilterSerializedGlobalData)Globals).FieldName;
				value = Target.GetFieldValue<object>(fieldName);
			}
			return value;
		}
	}
}

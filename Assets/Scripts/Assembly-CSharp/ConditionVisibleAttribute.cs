using UnityEngine;

public class ConditionVisibleAttribute : PropertyAttribute
{
	public string fieldName;

	public string fieldValue;

	public ConditionVisibleAttribute(string _fieldName, string _fieldValue)
	{
		fieldName = _fieldName;
		fieldValue = _fieldValue;
	}
}

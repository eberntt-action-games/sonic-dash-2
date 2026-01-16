using System;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
public class ExpressionArgumentAttribute : Attribute
{
	public string Key;

	public string Tooltip;

	public double DefaultValue;

	public ExpressionArgumentAttribute(string _key, double _value = 0.0, string _tooltip = "")
	{
		Key = _key;
		DefaultValue = _value;
		Tooltip = _tooltip;
	}
}

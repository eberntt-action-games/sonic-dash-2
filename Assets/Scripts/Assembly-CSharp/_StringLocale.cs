public static class _StringLocale
{
	public static bool IsAssigned(this StringLocale _str)
	{
		return _str != null && !string.IsNullOrEmpty(_str.Tag);
	}
}

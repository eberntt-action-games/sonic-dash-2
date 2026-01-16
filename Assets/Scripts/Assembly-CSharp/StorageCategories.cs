using System;
using UnityEngine;

[Serializable]
public class StorageCategories
{
	[Serializable]
	public class Filter
	{
		public int EntityFilter;

		public int ItemFilter;

		public int ItemTagInclude = int.MaxValue;

		public int ItemTagExclude;

		public bool IncludeUntagged;
	}

	public string Name;

	public Sprite Icon;

	public Filter[] Filters = new Filter[1];
}

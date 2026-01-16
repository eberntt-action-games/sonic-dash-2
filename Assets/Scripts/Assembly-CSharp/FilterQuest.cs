using UnityEngine;

public class FilterQuest : FilterSerialized<TaskData, FilterQuestLocalData>
{
	public override string GetFilterName()
	{
		return "By MainGenerator Field";
	}

	public override string GetFilterDescription()
	{
		return "Allows to filter by any field of MainGenerator database entry";
	}

	protected TaskData[] GetInstances()
	{
		TaskData[] array = new TaskData[TaskDatabase.instance.entries.Count];
		for (int num = TaskDatabase.instance.entries.Count - 1; num >= 0; num--)
		{
			array[num] = (TaskData)TaskDatabase.instance.entries[num];
		}
		return array;
	}

	protected GUIContent[] GetContent()
	{
		GUIContent[] array = new GUIContent[TaskDatabase.instance.entries.Count];
		for (int num = TaskDatabase.instance.entries.Count - 1; num >= 0; num--)
		{
			DatabaseEntry databaseEntry = TaskDatabase.instance.entries[num];
			array[num] = new GUIContent(databaseEntry.name, databaseEntry.icon.texture);
		}
		return array;
	}
}

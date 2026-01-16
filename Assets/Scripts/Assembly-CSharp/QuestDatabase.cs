using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class QuestDatabase : Database
{
	private static QuestDatabase instance;

	public new QuestData this[int id]
	{
		get
		{
			return (QuestData)base[id];
		}
	}

	public static QuestDatabase Instance
	{
		get
		{
			if (instance == null)
			{
				instance = DataManager.quests;
			}
			return instance;
		}
	}

	public QuestDatabase()
	{
		if (instance == null)
		{
			instance = this;
		}
	}

	public List<QuestData> GetByCategory(QuestCategory _cat)
	{
		List<QuestData> list = new List<QuestData>(10);
		foreach (QuestData entry in entries)
		{
			if (entry.Category == _cat)
			{
				list.Add(entry);
			}
		}
		return list;
	}

	public override string GetCategory(byte _index)
	{
		QuestCategory questCategory = (QuestCategory)_index;
		return questCategory.ToString();
	}
}

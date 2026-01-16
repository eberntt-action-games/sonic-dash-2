using Foranj.SDK.Quests;
using UnityEngine;

public class QuestGiverAttribute : PropertyAttribute
{
	public QuestType type;

	public QuestGiverAttribute(QuestType type)
	{
		this.type = type;
	}
}

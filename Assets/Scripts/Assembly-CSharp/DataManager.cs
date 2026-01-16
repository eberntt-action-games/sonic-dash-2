using Foranj.SDK;
using UnityEngine;

[ExecuteInEditMode]
public class DataManager : MonoBehaviour
{
	[SerializeField]
	private UnitDatabase _units;

	[SerializeField]
	private ItemDatabase _items;

	[SerializeField]
	private EntityDatabase _entities;

	[SerializeField]
	private TaskDatabase _tasks;

	[SerializeField]
	private QuestDatabase _quests;

	[SerializeField]
	private PlayerExperience _levelData;

	public static UnitDatabase units { get; private set; }

	public static ItemDatabase items { get; private set; }

	public static EntityDatabase entities { get; private set; }

	public static TaskDatabase tasks { get; private set; }

	public static QuestDatabase quests { get; private set; }

	public static PlayerExperience levelData { get; private set; }

	private void Awake()
	{
		units = _units;
		items = _items;
		entities = _entities;
		quests = _quests;
		levelData = _levelData;
		tasks = _tasks;
	}
}

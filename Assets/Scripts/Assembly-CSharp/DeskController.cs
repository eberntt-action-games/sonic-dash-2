using Foranj.SDK;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;

public class DeskController : MonoBehaviour
{
	[TypeSerialisedFilter(typeof(TaskManagerBasic), false)]
	public TypeSerialized ManagerType;

	public Sprite IconActive;

	public Sprite IconReady;

	public Sprite IconComplete;

	public SpriteRenderer[] Icons;

	private TaskManagerBasic QuestManager;

	private void Refresh()
	{
		for (int i = 0; i < Icons.Length; i++)
		{
			QuestInfo questInfo = QuestManager.ActiveQuests.Get(i);
			if (QuestManager.IsAvailable && questInfo != null && (questInfo.state == QuestState.Active || questInfo.state == QuestState.Complete) && questInfo.tasks.Count > 0)
			{
				if (questInfo.state == QuestState.Complete)
				{
					Icons[i].sprite = IconComplete;
				}
				else
				{
					Icons[i].sprite = ((!questInfo.ready) ? IconActive : IconReady);
				}
			}
			else
			{
				Icons[i].sprite = null;
			}
		}
	}

	private void OnEnable()
	{
		QuestManager = (TaskManagerBasic)Player.Current.GetComponent(ManagerType);
		QuestManager.OnUpdate += Refresh;
		QuestManager.Player.Items.ItemsUpdatedEvent += OnItems;
		Refresh();
	}

	private void OnDisable()
	{
		QuestManager.OnUpdate -= Refresh;
		QuestManager.Player.Items.ItemsUpdatedEvent -= OnItems;
	}

	private void OnItems(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		Refresh();
	}
}

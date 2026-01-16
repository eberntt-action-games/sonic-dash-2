using Foranj.SDK.Entities;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;

public class EntityBoardView : MonoBehaviour, IEntityView
{
	public Sprite IconActive;

	public Sprite IconReady;

	public Sprite IconRejected;

	public SpriteRenderer[] Icons;

	private EntityBoard owner;

	public void Init(EntityBase _base, EntityData _data)
	{
		owner = _base as EntityBoard;
		if (!(owner == null))
		{
			owner.Player.Items.ItemsUpdatedEvent += OnItems;
			owner.OnUnlocked += Refresh;
			owner.OnGenerateTasks += Refresh;
			owner.OnQuestComplete += Refresh;
			owner.OnQuestRejected += Refresh;
			Refresh();
		}
	}

	private void OnDestroy()
	{
		if (!(owner == null))
		{
			owner.Player.Items.ItemsUpdatedEvent -= OnItems;
			owner.OnUnlocked -= Refresh;
			owner.OnGenerateTasks -= Refresh;
			owner.OnQuestComplete -= Refresh;
			owner.OnQuestRejected -= Refresh;
		}
	}

	private void Refresh()
	{
		for (int i = 0; i < Icons.Length; i++)
		{
			QuestInfo questInfo = ((owner.Tasks == null) ? null : owner.Tasks.Get(i));
			if (questInfo != null && (questInfo.state == QuestState.Active || questInfo.state == QuestState.Complete) && questInfo.tasks.Count > 0)
			{
				if (questInfo.time > 0)
				{
					Icons[i].sprite = IconRejected;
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

	private void Refresh(EntityBoard _entityBoard, QuestInfo _questInfo)
	{
		Refresh();
	}

	private void Refresh(EntityBoard _entityBoard)
	{
		Refresh();
	}

	private void OnItems(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		Refresh();
	}
}

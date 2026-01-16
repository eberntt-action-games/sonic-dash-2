using System;
using Foranj.SDK;
using Foranj.SDK.Quests;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Mob : TownUnit
{
	[HideInInspector]
	public int index;

	private BoxCollider collider;

	[QuestGiver(QuestType.Citizen)]
	public int giverId;

	public QuestInfo quest
	{
		get
		{
			return Player.Current.Tasks.ActiveQuests.Find((QuestInfo q) => q.questGiver == giverId);
		}
	}

	public new string name
	{
		get
		{
			return string.Empty;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		ColliderSetup();
		OrderFeedingSetup();
	}

	private void ColliderSetup()
	{
		collider = GetComponent<BoxCollider>();
		if (!collider)
		{
			collider = base.gameObject.AddComponent<BoxCollider>();
		}
		collider.size = Vector3.one * 3f;
		base.gameObject.layer = LayersManager.clickableLayer;
	}

	private void OrderFeedingSetup()
	{
		UIEventManager.onMobMenuDragStart = (UIEventManager.MobMenuDragOverAct)Delegate.Combine(UIEventManager.onMobMenuDragStart, (UIEventManager.MobMenuDragOverAct)delegate(byte id)
		{
			if (id == index)
			{
				GameCamera.StartDragOverObserving(this, base.gameObject, delegate
				{
					if (UIEventManager.onUnitOrderComplete != null)
					{
						UIEventManager.onUnitOrderComplete(index);
					}
					UIEventManager.onMobMenuDragEnd();
				});
			}
		});
	}
}

using System;
using System.Collections;
using Foranj.SDK.Quests;
using UnityEngine;

public interface ITouristTarget
{
	event Action OnTaskChanged;

	bool CanGetTask(EntityNPC entityNpc);

	QuestInfo GetTask(ItemData _preferedItem = null);

	Vector3 GetTargetPosition();

	Vector3 GetTargetNearPosition();

	IEnumerator TaskComplete(EntityTourist _target);
}

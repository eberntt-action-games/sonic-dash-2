using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

public class Castle : MonoBehaviour
{
	private Animator animator;

	[SerializeField]
	private EntityData sleepingPrincess;

	[SerializeField]
	private EntityData princeData;

	[SerializeField]
	public int AreaIndex = 1;

	[SerializeField]
	public int Level = 7;

	private void Awake()
	{
		QuestData[] quests = Player.Current.Quests.QuestsCharacter.Quests;
		animator = GetComponent<Animator>();
		if (!Player.Current.Quests.IsComplete(quests[quests.Length - 1]))
		{
			EntityBase entityBase = EntityBase.Create(_position: new Vector3(1.8f, 0f, 4.1f), _data: sleepingPrincess);
			entityBase.ViewObjectCreate();
			entityBase.StateChange(EntityState.IDLE);
			if (Player.Current.level >= Level && !Player.Current.Quests.IsComplete(quests[0]))
			{
				EntityBase entityBase2 = EntityBase.Create(_position: new Vector3(0.7f, 0f, 8.5f), _data: princeData);
				entityBase2.ViewObjectCreate();
				entityBase2.StateChange(EntityState.MOVE);
			}
		}
		for (int num = quests.Length - 2; num >= 0; num--)
		{
			if (Player.Current.Quests.IsComplete(quests[num]))
			{
				animator.CrossFade("broken_" + (num + 1), 0f);
				break;
			}
		}
	}
}

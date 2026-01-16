using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

public class QuestLogicRepairEntity : QuestLogic
{
	public new const string Name = "Quests/RepairEntity";

	public new const string Description = "Восстановить сущность, имеющую интерфейс EntityDatabase.IUnlockable";

	public EntityData Target;

	[SerializeField]
	private bool waitForBoxOpen;

	private EntityDatabase.IUnlockable ExistingTarget;

	protected override string Autoname()
	{
		return base.Autoname() + ((!(Target != null)) ? string.Empty : (": " + Target.name));
	}

	public override void InitObjectives(bool _forced = false)
	{
		base.InitObjectives(_forced);
		EntityBase entity = Player.Current.Entities.GetEntity(Target);
		ExistingTarget = entity as EntityDatabase.IUnlockable;
		if (ExistingTarget == null)
		{
			if (entity == null)
			{
				Debug.LogWarning("Entity " + Target.name + " not found in scene!");
			}
			else
			{
				Debug.LogWarning("Entity " + Target.name + " does not implement interface EntityDatabase.IUnlockable");
			}
			Abandon();
		}
	}

	public override string GetObjectivesCorrect()
	{
		if (Target == null)
		{
			return "Target is not specified";
		}
		if (!typeof(EntityDatabase.IUnlockable).IsAssignableFrom(Target.GetBehaviour()))
		{
			return "Target does not implement interface EntityDatabase.IUnlockable";
		}
		return null;
	}

	protected override void OnStart()
	{
		if (ExistingTarget.IsRepaired && (!waitForBoxOpen || ((ExistingTarget as EntityBase).ViewObject != null && !(ExistingTarget as EntityBase).ViewObject.GetComponent<TentGenerator>())))
		{
			Complete();
		}
		else if (waitForBoxOpen && ExistingTarget is EntityRepairable)
		{
			(ExistingTarget as EntityRepairable).OnBoxOpen += delegate
			{
				CheckRepaired(ExistingTarget);
			};
		}
		else
		{
			ExistingTarget.OnRepaired += CheckRepaired;
		}
	}

	protected override void OnEnd()
	{
		ExistingTarget.OnRepaired -= CheckRepaired;
		if (ExistingTarget is EntityRepairable)
		{
			(ExistingTarget as EntityRepairable).OnBoxOpen -= delegate
			{
				CheckRepaired(ExistingTarget);
			};
		}
	}

	private void CheckRepaired(EntityDatabase.IUnlockable _item)
	{
		Complete();
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestRepairEntity", Target.name.CapitalLocalize()), null, Target.icon, ExistingTarget != null && ExistingTarget.IsRepaired && (!waitForBoxOpen || ((ExistingTarget as EntityBase).ViewObject != null && !(ExistingTarget as EntityBase).ViewObject.GetComponent<TentGenerator>())));
	}

	public override void Show()
	{
		ShowObject((EntityBase)ExistingTarget);
	}
}

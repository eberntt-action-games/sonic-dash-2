using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionJobComplete : TutorialAction
{
	public new const string Name = "Entities/JobComplete";

	[Tooltip("Собрать ли полученные предметы сразу после завершения")]
	public bool CollectDrop;

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			ComponentJobQueueData data = target.GetData<ComponentJobQueueData>();
			if (data != null)
			{
				while (data.GotJob())
				{
					data.DoCurrentJob();
				}
				if (CollectDrop)
				{
					data.ClaimDropAll(false);
				}
			}
		}
		Complete();
	}
}

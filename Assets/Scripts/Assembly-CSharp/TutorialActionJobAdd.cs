using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionJobAdd : TutorialAction
{
	public new const string Name = "Entities/JobAdd";

	[Tooltip("Работа, добавляемая на выполнение. Для прикола можно поставить выращивать морковь на лимонном дереве. Можно не указывать.")]
	public ItemData Job;

	[Tooltip("Если true, то работа будет добавлена только производствам без работы и дропа.")]
	public bool FreeOnly = true;

	[Tooltip("Если true, то завершит все выполнеямые работы у сущностей. Совсем все.")]
	public bool InstantFinished = true;

	protected override void Begin()
	{
		if (Job != null)
		{
			foreach (EntityBase target in Owner.Targets)
			{
				ComponentJobQueueData data = target.GetData<ComponentJobQueueData>();
				if (data == null)
				{
					continue;
				}
				if (!(target is EntityBuilder) && Job != null && (!FreeOnly || (!data.GotJob() && !data.GotDrop())))
				{
					EntityJob entityJob = data.AddJob(Job);
					if (entityJob == null)
					{
						string text = string.Concat("Error adding job for object ", target.name, " at ", Owner, ", ", base.Root, ". Full list: ");
						for (int i = 0; i < Owner.Targets.Count; i++)
						{
							if (i > 0)
							{
								text += ", ";
							}
							text += Owner.Targets[i].name;
						}
						Debug.LogError(text);
					}
				}
				if (InstantFinished)
				{
					while (data.GetCurrentJob() != null)
					{
						data.DoCurrentJob();
					}
				}
			}
		}
		Complete();
	}
}

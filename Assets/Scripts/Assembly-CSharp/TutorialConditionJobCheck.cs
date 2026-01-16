using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;

public class TutorialConditionJobCheck : TutorialCondition
{
	public enum CheckType : byte
	{
		No = 0,
		Yes = 1,
		Any = 2
	}

	public new const string Name = "Conditions/JobCheck";

	public CheckType GotJob = CheckType.Yes;

	public CheckType GotDrop = CheckType.Any;

	public bool OneIsEnough = true;

	private List<ComponentJobQueueData> targetedJobs;

	protected override void Begin()
	{
		targetedJobs = new List<ComponentJobQueueData>(Owner.Targets.Count);
		foreach (EntityBase target in Owner.Targets)
		{
			ComponentJobQueueData data = target.GetData<ComponentJobQueueData>();
			if (data != null)
			{
				targetedJobs.Add(data);
			}
		}
		foreach (ComponentJobQueueData targetedJob in targetedJobs)
		{
			if (GotJob != CheckType.Any)
			{
				targetedJob.OnProduceBegin += CheckConditions;
				targetedJob.OnProduceFinish += CheckConditions;
			}
			if (GotDrop != CheckType.Any)
			{
				targetedJob.OnDropUpdate += CheckConditions;
			}
		}
		CheckConditions();
	}

	private void CheckConditions()
	{
		int num = 0;
		foreach (ComponentJobQueueData targetedJob in targetedJobs)
		{
			if ((GotJob == CheckType.Any || targetedJob.GotJob() == ToBool(GotJob)) && (GotDrop == CheckType.Any || targetedJob.GotDrop() == ToBool(GotDrop)))
			{
				num++;
			}
		}
		if (OneIsEnough)
		{
			if (num > 0)
			{
				Complete();
			}
		}
		else if (num == targetedJobs.Count)
		{
			Complete();
		}
	}

	private bool ToBool(CheckType _check)
	{
		return _check == CheckType.Yes;
	}

	protected override void End()
	{
		if (targetedJobs == null)
		{
			return;
		}
		foreach (ComponentJobQueueData targetedJob in targetedJobs)
		{
			targetedJob.OnProduceBegin -= CheckConditions;
			targetedJob.OnProduceFinish -= CheckConditions;
			targetedJob.OnDropUpdate -= CheckConditions;
		}
		targetedJobs = null;
	}

	private void CheckConditions(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		CheckConditions();
	}

	private void CheckConditions(ComponentJobQueueData _componentJobQueueData)
	{
		CheckConditions();
	}
}

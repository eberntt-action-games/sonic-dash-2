namespace Foranj.SDK.Entities
{
	[ComponentUpdate(UpdateEvent.PerSecond)]
	public class ComponentJobQueue : ComponentBase<ComponentJobQueueSettings, ComponentJobQueueData>
	{
		public override string NameShort()
		{
			return "JOB";
		}

		public override string NameFull()
		{
			return "Job Queue";
		}
	}
}

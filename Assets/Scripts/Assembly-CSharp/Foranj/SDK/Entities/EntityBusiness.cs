namespace Foranj.SDK.Entities
{
	public class EntityBusiness : EntityProducer
	{
		private int maxDropLenght = 6;

		public override bool IsIdle()
		{
			return !base.jobs.GotJob() || base.jobs.GetJobs().Count < base.jobs.GetQueueSlots();
		}

		public bool DropIsFull()
		{
			if (!base.jobs.GotDrop())
			{
				return false;
			}
			return base.jobs.GetDrop().Length >= maxDropLenght;
		}

		protected override void Init()
		{
			base.Init();
			maxDropLenght = base.jobs.GetQueueSlots();
			ComponentAnimatorData anim = GetData<ComponentAnimatorData>();
			if (anim != null)
			{
				base.jobs.OnProduceEnqueue += delegate
				{
					anim.SwitchToState("start");
				};
				base.jobs.OnProduceFinish += delegate
				{
					anim.SwitchToState("end");
				};
			}
		}

		public override void Deserialize(JsonObject _data)
		{
			base.Deserialize(_data);
			MapObject.OnAllCollidersActivated += TurnOnAnimations;
		}

		private void TurnOnAnimations()
		{
			if (base.jobs.GotJob())
			{
				ComponentAnimatorData data = GetData<ComponentAnimatorData>();
				if (data != null)
				{
					data.SwitchToState("start");
				}
			}
			MapObject.OnAllCollidersActivated -= TurnOnAnimations;
		}
	}
}

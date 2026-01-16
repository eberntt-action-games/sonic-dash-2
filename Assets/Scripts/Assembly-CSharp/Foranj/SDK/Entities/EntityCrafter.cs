using UnityEngine;

namespace Foranj.SDK.Entities
{
	[RequireComponent(typeof(ComponentJobQueue), typeof(ComponentAnimator))]
	public class EntityCrafter : EntityBase
	{
		protected override void Init()
		{
			base.Init();
			ComponentJobQueueData data = GetData<ComponentJobQueueData>();
			if (data == null)
			{
				return;
			}
			ComponentMapObjectData data2 = GetData<ComponentMapObjectData>();
			if (data2 != null)
			{
				data2.OnSelectFirst += (bool _b) => OnClick(data, _b);
			}
			ComponentAnimatorData anim = GetData<ComponentAnimatorData>();
			if (anim == null)
			{
				return;
			}
			data.OnProduceBegin += delegate
			{
				anim.SwitchToState("start");
			};
			data.OnProduceFinish += delegate(ComponentJobQueueData _data, EntityJob _job)
			{
				if (!_data.GotJob())
				{
					anim.SwitchToState("end");
				}
			};
		}

		private bool OnClick(ComponentJobQueueData _data, bool _isSelf)
		{
			return _isSelf && _data.ClaimDrop();
		}
	}
}

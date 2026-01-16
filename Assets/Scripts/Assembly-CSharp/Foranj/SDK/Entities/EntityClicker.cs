namespace Foranj.SDK.Entities
{
	public class EntityClicker : EntityGarbage
	{
		public bool IsAvailable;

		private bool isActive;

		private ComponentMapObjectData map;

		public bool IsActive
		{
			get
			{
				return isActive;
			}
			set
			{
				isActive = value;
				StateChange((!value) ? EntityState.IDLE : EntityState.PRODUCE);
			}
		}

		protected override void Init()
		{
			base.Init();
			map = GetData<ComponentMapObjectData>();
			map.OnSelectFirst += OnTap;
			IsAvailable = true;
		}

		private bool OnTap(bool _b)
		{
			if (IsActive)
			{
				if (ClickerManager.Instance.DoClick(this))
				{
					IsActive = false;
				}
				return true;
			}
			return false;
		}

		protected override EntityState OnStateChanged(EntityState _newState)
		{
			if (_newState == EntityState.NONE || _newState == EntityState.IDLE)
			{
				anims.SwitchToState((base.CurrentEntityState == _newState) ? "harvest" : "idle");
				map.IsClickableSet(this, false, 0);
			}
			else
			{
				anims.SwitchToState((base.CurrentEntityState == _newState) ? "ready" : "grow");
				map.IsClickableSet(this, true, 15);
			}
			return _newState;
		}

		protected override void OnViewEnable()
		{
		}

		public override JsonObject Serialize()
		{
			return null;
		}
	}
}

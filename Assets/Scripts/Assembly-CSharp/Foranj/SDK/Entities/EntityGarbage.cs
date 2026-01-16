using System;

namespace Foranj.SDK.Entities
{
	public class EntityGarbage : EntityCollectable
	{
		public static event Action<EntityGarbage> OnRemoved;

		protected override void Init()
		{
			base.Init();
			GetData<ComponentMapObjectData>().IsDraggable = false;
		}

		protected override void OnViewEnable()
		{
			anims.SwitchToState("Idle_" + base.Lives);
		}

		public override JsonObject Serialize()
		{
			if (!base.IsDefault)
			{
				return base.Serialize();
			}
			if (base.Lives == base.LivesMax)
			{
				return null;
			}
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("eID", base.ID);
			jsonObject.Add("lv", base.Lives);
			return jsonObject;
		}

		public override bool CanCollect()
		{
			if (CurrentAnimation != null)
			{
				return false;
			}
			return base.ItemRequired != null;
		}

		public override bool Collect(bool _forced = false)
		{
			if (base.Collect(_forced))
			{
				SoundManager.instance.PlayToolSound(base.ItemRequired);
				return true;
			}
			return false;
		}

		protected override void CollectLivesChange()
		{
			anims.SwitchToState("Harvest_" + base.Lives);
			base.CollectLivesChange();
		}

		public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
		{
			if (!_isClearing)
			{
				EntityGarbage.OnRemoved.Execute(this);
			}
			base.Destroy(_isClearing, _removeViewObject);
		}
	}
}

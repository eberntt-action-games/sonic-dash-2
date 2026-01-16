using UnityEngine;

namespace Foranj.SDK.Entities
{
	[RequireComponent(typeof(ComponentMapObject))]
	public class EntityHouse : EntityRepairableProducer
	{
		protected override void Init()
		{
			base.Init();
			if (isRepaired)
			{
				base.jobs.OnDropsClaimed += delegate
				{
					StartJob();
				};
			}
			map.IsDraggable = false;
			anim = GetData<ComponentAnimatorData>();
			base.OnRepaired += EntityHouse_OnRepaired;
			base.OnConfirm += EntityHouse_OnConfirm;
			Player.OnLevelUp += Player_OnLevelUp;
		}

		private void Player_OnLevelUp(Player player)
		{
			RefreshView();
		}

		protected override void OnViewEnable()
		{
			base.OnViewEnable();
			RefreshView();
		}

		private void RefreshView()
		{
			if (!isRepaired && !base.IsRepairing)
			{
				SetVisibility(0.6f);
				anim.SwitchToState((base.RepairInfo == null || base.RepairInfo.Level > base.Player.level) ? "off" : "ready");
			}
		}

		private void EntityHouse_OnConfirm(bool obj)
		{
			SetVisibility(1f);
			anim.SwitchToState("on");
			base.OnConfirm -= EntityHouse_OnConfirm;
		}

		private void EntityHouse_OnRepaired(EntityDatabase.IUnlockable _unlockable)
		{
			if (isRepaired)
			{
				base.jobs.OnDropsClaimed += delegate
				{
					StartJob();
				};
				if (!base.jobs.GotDrop())
				{
					StartJob();
				}
				base.OnRepaired -= EntityHouse_OnRepaired;
			}
		}

		public override void Start()
		{
			base.Start();
			if (isRepaired && !Job.GotDrop())
			{
				StartJob();
			}
		}

		public override bool StartJob()
		{
			ItemCraftData recipe = null;
			if (base.jobs.Settings.RecipeList.Count > 1)
			{
				recipe = base.jobs.Settings.RecipeList[1];
			}
			return StartJob(recipe);
		}

		public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
		{
			base.Destroy(_isClearing, _removeViewObject);
			base.OnRepaired -= EntityHouse_OnRepaired;
			base.OnConfirm -= EntityHouse_OnConfirm;
			Player.OnLevelUp -= Player_OnLevelUp;
		}

		private void SetVisibility(float opacity)
		{
			if (!(base.ViewObject == null))
			{
				SpriteRenderer[] componentsInChildren = base.ViewObject.GetComponentsInChildren<SpriteRenderer>();
				foreach (SpriteRenderer spriteRenderer in componentsInChildren)
				{
					spriteRenderer.color = new Color(1f, 1f, 1f, opacity);
				}
			}
		}
	}
}

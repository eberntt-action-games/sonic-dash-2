using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	[RequireComponent(typeof(ComponentMapObject))]
	public class EntityMovingProducer : EntityProducer
	{
		protected Unit Unit;

		private int charges;

		public Item Request;

		public int Charges
		{
			get
			{
				return charges;
			}
			set
			{
				charges = value;
				UpdateFocus();
			}
		}

		private bool IsHungry
		{
			get
			{
				return Charges <= 0 && !base.jobs.GotDrop() && !base.jobs.GotJob();
			}
		}

		public int ChargesMax { get; protected set; }

		private void UpdateFocus()
		{
			map.FocusOnTap = IsHungry;
			if (anim != null)
			{
				anim.SetBool("IsHungry", IsHungry);
				anim.SetTrigger("Idle");
				StartMove();
			}
		}

		protected override void Init()
		{
			UseAnimator = false;
			base.Init();
			map.OnSelectFirst += (bool _b) => _b && TryCollect();
			map.IsDynamic = true;
			map.FocusOnTap = false;
			map.IsDraggable = false;
			base.jobs.OnDropsClaimed += delegate
			{
				if (Charges > 0)
				{
					StartJob();
				}
			};
			EntityProducer.OnReady += EntityProducer_OnReady;
			EntityProducer.OnCollect += EntityMovingProducer_OnCollect;
			ChargesMax = FilterValues.GetValue(EntityData, "collect_count", 20);
			ItemCraftData itemCraftData = base.jobs.Settings.RecipeList.First();
			Request = ((itemCraftData == null) ? null : itemCraftData.Components.First());
		}

		public override void Start()
		{
			base.Start();
			if (Charges != 0)
			{
				StartJob();
			}
			map.FocusOnTap = IsHungry;
		}

		private void EntityMovingProducer_OnCollect(EntityProducer obj)
		{
			if (Unit != null)
			{
				Unit.StopWalking();
				if (anim != null)
				{
					anim.SetTrigger("Collect");
					anim.SwitchToState("Collect");
				}
				UpdateFocus();
			}
			if (map != null && map.mapObject != null)
			{
				map.MapSize = new Vector3(1f, 1f, 1f);
				map.mapObject.ResetCollider();
			}
		}

		private void EntityProducer_OnReady(EntityProducer obj)
		{
			UpdateFocus();
			if (map != null && map.mapObject != null)
			{
				map.MapSize = new Vector3(2f, 2f, 2f);
				map.mapObject.ResetCollider();
			}
		}

		public override void OnBuilt()
		{
			ViewObjectCreate();
			GameCamera.instance.Follow(base.ViewObjectTransform);
		}

		protected override void OnViewEnable()
		{
			Unit = map.mapObject.GetComponentInChildren<Unit>();
			Unit.appearance = Unit.appearanceNode.GetComponent<UnitAppearance>();
			if (anim != null)
			{
				anim.SetBool("IsHungry", IsHungry);
				anim.SetBool("IsReady", false);
				anim.SetTrigger("Idle");
			}
			if (base.Player.Loaded)
			{
				StartMove();
			}
			else
			{
				Player.OnAfterLoaded += Player_OnAfterLoaded;
			}
			base.OnViewEnable();
		}

		protected override void OnViewDisable()
		{
			Player.OnAfterLoaded -= Player_OnAfterLoaded;
			base.OnViewDisable();
		}

		private void Player_OnAfterLoaded(Player _player, bool _firstLoad)
		{
			if (!(_player != base.Player))
			{
				StartMove();
				Player.OnAfterLoaded -= Player_OnAfterLoaded;
			}
		}

		private void StartMove()
		{
			if (Unit == null)
			{
				return;
			}
			Bounds nearestArea = BuyableClickersManager.Instance.GetNearestArea(this);
			if (!nearestArea.Contains(base.ViewObjectPosition))
			{
				base.ViewObjectPosition = nearestArea.GetRandomPoint();
			}
			if (!IsHungry)
			{
				if (!Unit.IsMoving)
				{
					Unit.MoveAroundGlobal(nearestArea.center, nearestArea.size.xz());
				}
			}
			else if (Unit.IsMoving)
			{
				Unit.StopWalking();
			}
			else
			{
				Unit.appearance.OnStop();
			}
		}

		private void DoStartJob(ItemCraftData _recipe)
		{
			Charges = ChargesMax;
			StartJob(_recipe);
			base.jobs.GetCurrentJob().endingTime = Clocks.time + 3;
			if (Unit != null)
			{
				Unit.StopWalking();
				if (anim != null)
				{
					anim.ResetTrigger("Idle");
					anim.ResetTrigger("Move");
					anim.SwitchToState("Feed");
				}
				Unit.CallTimeout(UpdateFocus, 3f);
			}
		}

		public override bool StartJob(ItemCraftData _recipe)
		{
			if (base.jobs.GotJob())
			{
				return false;
			}
			if (_recipe == null)
			{
				Debug.LogError("Recipe not found for " + EntityData.name);
				return false;
			}
			if (Charges == 0)
			{
				if (!base.Player.Items.RemoveItems(_recipe.Components, base.ViewGameObject, StatisticTag.RECIPE))
				{
					Payment.Pay(_recipe.Components, StatisticTag.RECIPE, delegate
					{
						DoStartJob(_recipe);
						AudioController.Play("exp");
					}, null, base.ViewGameObject);
					return false;
				}
				AudioController.Play("exp");
				DoStartJob(_recipe);
				return true;
			}
			base.jobs.AddJob(_recipe);
			Charges--;
			return true;
		}

		public override bool StartJob(ItemData _item)
		{
			ItemCraftData itemCraftData = base.jobs.Settings.RecipeList.First();
			if (itemCraftData == null || itemCraftData.Components.Find((Item _t) => _t.Data == _item) == null)
			{
				return false;
			}
			return StartJob();
		}

		public override JsonObject Serialize()
		{
			JsonObject jsonObject = base.Serialize();
			jsonObject["c"] = Charges;
			return jsonObject;
		}

		public override void Deserialize(JsonObject _data)
		{
			base.Deserialize(_data);
			Charges = _data.Get("c", ChargesMax - 1);
		}
	}
}

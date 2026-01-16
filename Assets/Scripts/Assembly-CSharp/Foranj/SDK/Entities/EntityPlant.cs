using System;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	[RequireComponent(typeof(ComponentJobQueue))]
	public class EntityPlant : EntityCollectable
	{
		protected ComponentJobQueueData jobs;

		public bool IsDead
		{
			get
			{
				return base.Lives == 0 && jobs.GetCurrentJob() == null && !jobs.GotDrop();
			}
		}

		public ItemData Fruit { get; private set; }

		public static event Action<EntityPlant> OnReady;

		public new static event Action<EntityPlant> OnCollect;

		protected override void Init()
		{
			base.Init();
			jobs = GetData<ComponentJobQueueData>();
			ComponentMapObjectData data = GetData<ComponentMapObjectData>();
			data.OnSelectFirst += delegate(bool _b)
			{
				if (_b && jobs.GotDrop() && jobs.IsClaimAllowed())
				{
					jobs.ClaimDrop(true);
					EntityPlant.OnCollect.Execute(this);
					return true;
				}
				return false;
			};
			jobs.OnProduceFinish += delegate
			{
				OnStateChanged(EntityState.IDLE);
			};
			jobs.OnDropClaimed += OnHarvest;
			if (jobs.Settings.RecipeList.Count == 0)
			{
				Debug.LogError("Fruit for " + EntityData.name + " is not specified!");
			}
			else
			{
				Fruit = jobs.Settings.RecipeList[0].Item.Data;
			}
		}

		public override void Start()
		{
			base.Start();
			StartGrow();
		}

		private void StartGrow()
		{
			if ((!jobs.GotDrop() & !jobs.GotJob()) && base.Lives > 0)
			{
				base.Lives--;
				jobs.AddJob(Fruit);
			}
		}

		protected void OnHarvest(ComponentJobQueueData _componentJobQueueData, EntityDrop _drop)
		{
			StartGrow();
			if (IsDead)
			{
				anims.SwitchToState("dead");
				base.CurrentEntityState = EntityState.NONE;
			}
			else if (!jobs.GotDrop())
			{
				anims.SwitchToState("grow");
				base.CurrentEntityState = EntityState.NONE;
			}
		}

		public bool GotDrop()
		{
			return jobs.GotDrop();
		}

		protected override EntityState OnStateChanged(EntityState _newState)
		{
			if (base.ViewObject == null)
			{
				return _newState;
			}
			if (_newState == EntityState.NONE || _newState == EntityState.IDLE)
			{
				if (IsDead)
				{
					anims.SwitchToState("dead");
				}
				else if (jobs.GotDrop())
				{
					EntityPlant.OnReady(this);
					anims.SwitchToState("ready");
				}
			}
			return _newState;
		}

		public override bool CanCollect()
		{
			return IsDead && base.CanCollect();
		}

		public override bool Collect(bool _forced = false)
		{
			if (!IsDead)
			{
				return false;
			}
			return base.Collect(_forced);
		}
	}
}

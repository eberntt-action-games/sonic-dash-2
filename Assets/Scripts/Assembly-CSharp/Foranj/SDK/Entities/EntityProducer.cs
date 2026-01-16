using System;
using System.Collections;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using JetBrains.Annotations;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	[RequireComponent(typeof(ComponentJobQueue))]
	public class EntityProducer : EntityBase
	{
		public struct BonusValue
		{
			public float CoinKoef;

			public float GoodsKoef;

			public BonusValue(float _coin, float _goods)
			{
				CoinKoef = _coin;
				GoodsKoef = _goods;
			}
		}

		protected ComponentMapObjectData map;

		protected ComponentAnimatorData anim;

		protected bool UseAnimator = true;

		public ComponentJobQueueData jobs { get; protected set; }

		public static event Func<EntityProducer, bool> OnTryCollect;

		public static event Action<EntityProducer> OnReady;

		public static event Action<EntityProducer> OnCollect;

		public static event Action<EntityProducer> OnIdle;

		public static event Action<EntityProducer> OnStart;

		public static event Action<EntityProducer> OnBonusEnd;

		protected override void Init()
		{
			base.Init();
			jobs = GetData<ComponentJobQueueData>();
			map = GetData<ComponentMapObjectData>();
			anim = GetData<ComponentAnimatorData>();
			if (anim != null && UseAnimator)
			{
				jobs.OnProduceBegin += delegate
				{
					anim.SwitchToState("start");
				};
				jobs.OnProduceFinish += delegate(ComponentJobQueueData _data, EntityJob _job)
				{
					if (!_data.GotJob())
					{
						anim.SwitchToState("end");
					}
				};
			}
			if (jobs.Settings.UseBonusTime)
			{
				ComponentJobQueueData componentJobQueueData = jobs;
				componentJobQueueData.OnBonusEnd = (Action)Delegate.Combine(componentJobQueueData.OnBonusEnd, (Action)delegate
				{
					EntityProducer.OnBonusEnd.Execute(this);
				});
			}
			jobs.OnProduceBegin += delegate
			{
				EntityProducer.OnStart.Execute(this);
			};
			jobs.OnProduceFinish += delegate
			{
				EntityProducer.OnReady.Execute(this);
			};
		}

		protected override void OnViewEnable()
		{
			if (IsReady())
			{
				EntityProducer.OnReady.Execute(this);
			}
			if (IsIdle())
			{
				EntityProducer.OnIdle.Execute(this);
			}
		}

		public virtual bool CanStart(ItemCraftData _recipe)
		{
			return _recipe != null && base.Player.Items.CanRemoveItems(_recipe.Components);
		}

		public virtual bool StartJob(ItemCraftData _recipe)
		{
			if (_recipe == null)
			{
				Debug.LogError("Reciece is null for " + EntityData);
				return false;
			}
			if ((EntityData.Category != EntityCategory.Farm || !EntityFarm.IsAllSpent(_recipe.Components[0])) && !base.Player.Items.RemoveItems(_recipe.Components, base.ViewGameObject, StatisticTag.RECIPE))
			{
				Payment.Pay(_recipe.Components, StatisticTag.RECIPE, delegate
				{
					jobs.AddJob(_recipe);
					AudioController.Play("pop");
				}, null, base.ViewGameObject);
				return false;
			}
			map.Pump();
			jobs.AddJob(_recipe);
			return true;
		}

		public virtual bool StartJob()
		{
			ItemCraftData recipe = null;
			if (jobs.Settings.RecipeList.Count > 0)
			{
				recipe = jobs.Settings.RecipeList[0];
			}
			return StartJob(recipe);
		}

		public virtual bool StartJob(ItemData _item)
		{
			if (_item == null)
			{
				Debug.LogError("Item does not exists");
				return false;
			}
			ItemCraftData recipe = _item.GetRecipe(EntityData);
			return StartJob(recipe);
		}

		public bool IsReady()
		{
			return jobs.GotDrop();
		}

		public virtual bool IsIdle()
		{
			return !jobs.GotJob() && !jobs.GotDrop();
		}

		public bool IsWorking()
		{
			return jobs.GotJob();
		}

		[NotNull]
		public EntityDrop[] GetDrop()
		{
			return jobs.GetDrop();
		}

		public virtual bool TryCollect(EntityDrop _drop = null)
		{
			if (!IsReady())
			{
				return false;
			}
			if (!EntityProducer.OnTryCollect.Execute(this, Extensions.FuncMode.Any, true))
			{
				return false;
			}
			base.Player.Items.EffectDelayBegin();
			if (_drop == null)
			{
				if (!jobs.ClaimDropAll(true, null, DisplayType.Drop))
				{
					base.Player.Items.EffectDelayEnd();
					EntityProducer.OnCollect.Execute(this);
					return false;
				}
			}
			else if (!jobs.ClaimDrop(_drop, false, DisplayType.Drop, true))
			{
				base.Player.Items.EffectDelayEnd();
				EntityProducer.OnReady.Execute(this);
				return false;
			}
			PlayerItems.EffectStack effectStack = base.Player.Items.EffectDelayEnd();
			if (EntityData.Category == EntityCategory.Factory)
			{
				Controller.StartCoroutine(WaitAndDrop(effectStack));
			}
			else
			{
				if (EntityData.Category != EntityCategory.Farm)
				{
					foreach (PlayerItems.OnItemUpdateStack item in effectStack.Stack)
					{
						item.Object = ((!(base.BubbleNode != null)) ? null : base.BubbleNode.gameObject);
					}
				}
				base.Player.Items.EffectDelayExecute(effectStack);
			}
			map.Pump();
			EntityProducer.OnCollect.Execute(this);
			EntityProducer.OnIdle.Execute(this);
			return true;
		}

		protected IEnumerator WaitAndDrop(PlayerItems.EffectStack stack)
		{
			yield return new WaitForSeconds(0.4f);
			foreach (PlayerItems.OnItemUpdateStack item in stack.Stack)
			{
				item.Object = ((!(base.BubbleNode != null)) ? null : base.BubbleNode.gameObject);
			}
			base.Player.Items.EffectDelayExecute(stack);
		}
	}
}

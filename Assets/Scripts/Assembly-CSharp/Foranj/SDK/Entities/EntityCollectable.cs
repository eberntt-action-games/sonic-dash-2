using System;
using System.Collections;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	[RequireComponent(typeof(ComponentMapObject), typeof(ComponentFilter), typeof(ComponentAnimator))]
	public abstract class EntityCollectable : EntityBase
	{
		protected ComponentAnimatorData anims;

		protected Coroutine CurrentAnimation;

		public byte LivesMax { get; protected set; }

		public ItemData ItemRequired { get; protected set; }

		public byte Lives { get; protected set; }

		public static event Func<EntityCollectable, bool, bool> OnCollect;

		public static event Func<EntityCollectable, IEnumerator> OnCollectAnimation;

		public static event Action<EntityCollectable> OnCollected;

		private FilterValuesLocalData GetFilter()
		{
			FilterValuesLocalData locals = Filter<FilterValuesGlobalData, FilterValuesLocalData>.GetLocals(EntityData);
			if (locals == null)
			{
				Debug.LogError("FilterValues not found!");
				return null;
			}
			return locals;
		}

		protected override void Init()
		{
			base.Init();
			FilterValuesLocalData filter = GetFilter();
			if (filter == null)
			{
				return;
			}
			LivesMax = filter.GetValue("Lives", (byte)1);
			ItemRequired = filter.GetValue<ItemData>("Required");
			Lives = LivesMax;
			if (ItemRequired != null && ItemRequired.Level > 1)
			{
				GetData<ComponentMapObjectData>().OnSelectFirst += delegate
				{
					if (base.Player.level < ItemRequired.Level)
					{
						SoaringText.instance.Init(ItemRequired.Level, 1f);
						return true;
					}
					return false;
				};
			}
			anims = GetData<ComponentAnimatorData>();
		}

		public virtual bool CanCollect()
		{
			if (CurrentAnimation != null)
			{
				return false;
			}
			if (ItemRequired == null)
			{
				return true;
			}
			return base.Player.Items.ItemCount(ItemRequired.id) > 0;
		}

		public virtual bool Collect(bool _forced = false)
		{
			if (CurrentAnimation != null)
			{
				return false;
			}
			bool flag = !_forced && ItemRequired != null;
			if (flag && !base.Player.Items.CanRemoveItem(ItemRequired.id, 1))
			{
				return false;
			}
			base.Player.Items.EffectDelayBegin();
			if (!EntityCollectable.OnCollect.Execute(this, _forced, Extensions.FuncMode.All, true))
			{
				base.Player.Items.EffectDelayEnd();
				return false;
			}
			PlayerItems.EffectStack stack = base.Player.Items.EffectDelayEnd();
			if (flag)
			{
				base.Player.Items.RemoveItem(ItemRequired.id, 1, base.ViewGameObject, StatisticTag.DESTROY);
			}
			CollectLivesChange();
			EntityCollectable.OnCollected.Execute(this);
			if (Lives <= 0)
			{
				base.IsTemporary = true;
			}
			IEnumerator enumerator = null;
			Animator viewComponentInChildren = GetViewComponentInChildren<Animator>();
			if (viewComponentInChildren != null)
			{
				enumerator = CollectAnimation(viewComponentInChildren);
				if (EntityCollectable.OnCollectAnimation != null)
				{
					IEnumerator enumerator2 = EntityCollectable.OnCollectAnimation(this);
					if (enumerator2 != null)
					{
						base.Player.StartCoroutine(enumerator2);
					}
				}
			}
			else if (EntityCollectable.OnCollectAnimation != null)
			{
				enumerator = EntityCollectable.OnCollectAnimation(this);
			}
			if (enumerator != null)
			{
				base.Player.StartCoroutine(CompleteCollection(enumerator, delegate
				{
					DoCollect(stack);
				}));
				return true;
			}
			return DoCollect(stack);
		}

		private IEnumerator CollectAnimation(Animator animator)
		{
			animator.Play("on");
			yield return null;
			yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length * 0.9f);
		}

		private bool DoCollect(PlayerItems.EffectStack _stack)
		{
			foreach (PlayerItems.OnItemUpdateStack item in _stack.Stack)
			{
				item.Object = base.ViewGameObject;
			}
			base.Player.Items.EffectDelayExecute(_stack);
			if (Lives <= 0 && base.ViewGameObject != null)
			{
				Destroy(false, false);
				TweenScaleMulti.Begin(base.ViewGameObject, 0.8f, base.ViewObjectTransform.localScale, Vector3.one, Vector3.one * 1.1f, Vector3.zero);
				UnityEngine.Object.Destroy(base.ViewGameObject, 0.8f);
			}
			return true;
		}

		private IEnumerator CompleteCollection(IEnumerator _anim, Action _onComplete)
		{
			CurrentAnimation = base.Player.StartCoroutine(_anim);
			yield return CurrentAnimation;
			CurrentAnimation = null;
			_onComplete();
		}

		protected virtual void CollectLivesChange()
		{
			if (Lives > 0)
			{
				Lives--;
			}
		}

		public override JsonObject Serialize()
		{
			JsonObject jsonObject = base.Serialize();
			jsonObject.Add("lv", Lives);
			return jsonObject;
		}

		public override void Deserialize(JsonObject _data)
		{
			base.Deserialize(_data);
			Lives = _data.Get("lv", LivesMax);
		}
	}
}

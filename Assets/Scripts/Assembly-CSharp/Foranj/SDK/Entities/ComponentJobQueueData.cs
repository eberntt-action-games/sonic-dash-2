using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	public class ComponentJobQueueData : ComponentDataBase<ComponentJobQueue, ComponentJobQueueSettings>
	{
		public delegate void TryClaimDelegate(ComponentJobQueueData _data, ref bool _isAllowed);

		private Queue<EntityJob> jobs;

		private List<EntityDrop> drop;

		private EntityJob lastAddedJob;

		private long lastJobFinishtTime;

		private byte queueSlots;

		private long bonusTime;

		private EntityDrop BonusDrop;

		public Action OnBonusEnd;

		public bool BonusActive { get; set; }

		public static event Action<ComponentJobQueueData, EntityJob> OnGlobalProduceEnqueue;

		public static event Action<ComponentJobQueueData, EntityJob> OnGlobalProduceBegin;

		public static event Action<ComponentJobQueueData, EntityJob> OnGlobalProduceFinish;

		public static event Action<ComponentJobQueueData> OnGlobalDropUpdate;

		public static event Action<ComponentJobQueueData, EntityDrop> OnGlobalDropClaimed;

		public static event Action<ComponentJobQueueData> OnGlobalDropsClaimed;

		public event Action<ComponentJobQueueData, EntityJob> OnProduceEnqueue;

		public event Action<ComponentJobQueueData, EntityJob> OnProduceBegin;

		public event Action<ComponentJobQueueData, EntityJob> OnProduceUpdate;

		public event Action<ComponentJobQueueData, EntityJob> OnProduceFinish;

		public event Action<ComponentJobQueueData> OnDropUpdate;

		public event Action<ComponentJobQueueData, EntityDrop> OnDropClaimed;

		public event Action<ComponentJobQueueData> OnDropsClaimed;

		public event Action OnQueueUpdate;

		public event TryClaimDelegate OnTryClaim;

		protected override void OnInit()
		{
			base.OnInit();
			queueSlots = (byte)Mathf.Clamp(base.Settings.queueSlotsBasic, queueSlots, base.Settings.queueSlotsMax);
			BonusDrop = new EntityDrop(new ItemCraftData(base.Settings.Bonus.Data));
			BonusDrop.Count = base.Settings.Bonus.Count;
		}

		public EntityJob AddJob(int jobDuration, int _itemID, int _count)
		{
			EntityJob entityJob = MakeJob(jobDuration, _itemID, _count);
			if (entityJob == null)
			{
				return null;
			}
			this.OnProduceEnqueue.Execute(this, entityJob);
			ComponentJobQueueData.OnGlobalProduceEnqueue.Execute(this, entityJob);
			if (entityJob == GetCurrentJob())
			{
				this.OnProduceBegin.Execute(this, entityJob);
				ComponentJobQueueData.OnGlobalProduceBegin.Execute(this, entityJob);
			}
			return entityJob;
		}

		public EntityJob AddJob(ItemCraftData _receipe)
		{
			return AddJob(_receipe.Time, _receipe.Item.id, _receipe.Item.Count);
		}

		public EntityJob AddJob(ItemData _item)
		{
			ItemCraftData recipe = base.Settings.GetRecipe(_item);
			if (recipe == null)
			{
				Debug.LogError("Failed to add task: receipe for item \"" + ((!(_item != null)) ? "null" : _item.name) + "\" not found for entity " + base.Entity.EntityData.name);
				return null;
			}
			return AddJob(recipe);
		}

		public EntityJob AddJob(int jobDuration)
		{
			EntityJob entityJob = MakeJob(jobDuration);
			if (entityJob == null)
			{
				return null;
			}
			if (entityJob == GetCurrentJob())
			{
				this.OnProduceBegin.Execute(this, entityJob);
				ComponentJobQueueData.OnGlobalProduceBegin.Execute(this, entityJob);
			}
			return entityJob;
		}

		private EntityJob MakeJob(int jobDuration, int jobID = -1, int _count = 0)
		{
			if (jobs == null)
			{
				jobs = new Queue<EntityJob>();
			}
			if (jobs.Count < queueSlots + 1)
			{
				EntityJob entityJob = new EntityJob(jobID, _count, (jobs.Count != 0) ? (lastAddedJob.endingTime + jobDuration) : (Clocks.time + jobDuration));
				jobs.Enqueue(entityJob);
				lastAddedJob = entityJob;
				base.Entity.StateChange(this, EntityState.PRODUCE);
				return entityJob;
			}
			Debug.LogFormat("Jobs queue for {0} is full!", base.Owner.name);
			return null;
		}

		public bool IsClaimAllowed()
		{
			if (this.OnTryClaim != null)
			{
				bool _isAllowed = true;
				this.OnTryClaim(this, ref _isAllowed);
				return _isAllowed;
			}
			return true;
		}

		public Queue<EntityJob> GetJobs()
		{
			return jobs;
		}

		public byte GetQueueSlots()
		{
			return queueSlots;
		}

		public EntityJob GetCurrentJob()
		{
			if (GotJob())
			{
				return jobs.Peek();
			}
			return null;
		}

		public bool GotJob()
		{
			return jobs != null && jobs.Count > 0;
		}

		public EntityDrop[] GetDrop()
		{
			return (drop != null) ? drop.ToArray() : new EntityDrop[0];
		}

		public bool GotDrop()
		{
			return drop != null && drop.Count > 0;
		}

		public void ClearJobs()
		{
			if (jobs != null)
			{
				jobs.Clear();
			}
		}

		public void ClearDrop()
		{
			if (drop != null)
			{
				int count = drop.Count;
				drop.Clear();
				if (count != 0)
				{
					this.OnDropUpdate.Execute(this);
					ComponentJobQueueData.OnGlobalDropUpdate.Execute(this);
				}
			}
		}

		public bool ClaimDrop(bool _one = false)
		{
			if (drop == null || drop.Count == 0)
			{
				return false;
			}
			return ClaimDrop(drop[0], _one);
		}

		public bool ClaimDrop(EntityDrop _drop, bool _one = false, DisplayType _type = DisplayType.Normal, bool _byType = false)
		{
			if (!drop.Contains(_drop) || !IsClaimAllowed())
			{
				return false;
			}
			bool flag = true;
			int dropId = _drop.AsItem.id;
			while (flag && _drop != null)
			{
				int num = (_one ? 1 : _drop.Count);
				flag = base.Entity.Controller.Player.Items.AddItem(_drop.ID, num, base.Entity.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.Reject, _type);
				if (flag)
				{
					_drop.Count = Math.Max(0, _drop.Count - num);
					if (_drop.Count <= 0)
					{
						drop.Remove(_drop);
					}
					if (_drop.AsItem.ExpOnUse > 0f)
					{
						base.Entity.Controller.Player.Items.AddItem(ItemDatabase.instance.expId, Mathf.Max(Mathf.RoundToInt(_drop.AsItem.ExpOnUse * (float)num), 1), base.Entity.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.NoCheck);
					}
					this.OnDropUpdate.Execute(this);
					ComponentJobQueueData.OnGlobalDropUpdate.Execute(this);
					this.OnDropClaimed.Execute(this, _drop);
					ComponentJobQueueData.OnGlobalDropClaimed.Execute(this, _drop);
					if (drop == null || drop.Count == 0)
					{
						this.OnDropsClaimed.Execute(this);
						ComponentJobQueueData.OnGlobalDropsClaimed.Execute(this);
					}
					_drop = ((!_byType || _one) ? null : drop.Find((EntityDrop d) => d.AsItem.id == dropId));
				}
			}
			return flag;
		}

		public bool ClaimDropAll(bool _onlyAll = true, Dictionary<ItemData, float> _dropCountKoefs = null, DisplayType _type = DisplayType.Normal)
		{
			if (drop == null || drop.Count == 0)
			{
				return false;
			}
			bool flag = true;
			PlayerItems items = base.Entity.Controller.Player.Items;
			foreach (EntityDrop item in drop)
			{
				if (!items.CanAddItem(item.ID, 1))
				{
					flag = false;
				}
			}
			if (!flag && _onlyAll)
			{
				Player.Current.Items.ExtendStorage(drop[0]);
				return false;
			}
			bool flag2 = false;
			for (int i = 0; i < drop.Count; i++)
			{
				EntityDrop entityDrop = drop[i];
				int num = entityDrop.Count;
				if (_dropCountKoefs != null)
				{
					num = Mathf.RoundToInt((float)num * _dropCountKoefs.GetOrDefault(entityDrop.AsItem, 1f));
				}
				if (!items.AddItem(entityDrop.ID, num, base.Entity.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.Reject, _type))
				{
					break;
				}
				if (entityDrop.AsItem.ExpOnUse > 0f)
				{
					base.Entity.Controller.Player.Items.AddItem(ItemDatabase.instance.expId, Mathf.Max(Mathf.RoundToInt(entityDrop.AsItem.ExpOnUse * (float)entityDrop.Count), 1), base.Entity.ViewGameObject, StatisticTag.RECIPE, ProcessMethod.NoCheck);
				}
				this.OnDropClaimed.Execute(this, entityDrop);
				ComponentJobQueueData.OnGlobalDropClaimed.Execute(this, entityDrop);
				flag2 = true;
				drop.RemoveAt(i--);
			}
			if (flag2)
			{
				this.OnDropUpdate.Execute(this);
				ComponentJobQueueData.OnGlobalDropUpdate.Execute(this);
				if (drop.Count == 0)
				{
					this.OnDropsClaimed.Execute(this);
					ComponentJobQueueData.OnGlobalDropsClaimed.Execute(this);
				}
				return true;
			}
			return false;
		}

		public void DoCurrentJob()
		{
			EntityJob currentJob = GetCurrentJob();
			if (currentJob == null)
			{
				return;
			}
			long num = currentJob.endingTime - Clocks.time;
			foreach (EntityJob job in jobs)
			{
				job.endingTime -= num;
			}
			currentJob.endingTime = Clocks.time;
			UpdateSecond(0f);
		}

		public bool SpeedUp()
		{
			EntityJob currentJob = GetCurrentJob();
			if (currentJob == null)
			{
				return false;
			}
			int count = GamePricing.SpeedUpPrice(currentJob, base.Entity.EntityDataActual.Category);
			PlayerItems items = base.Entity.Player.Items;
			if (items.RemoveItem(items.Gems.id, count, base.Entity.ViewGameObject, StatisticTag.RECIPE_SPEEDUP))
			{
				DoCurrentJob();
				return true;
			}
			return false;
		}

		public override void UpdateSecond(float _delta)
		{
			if (base.Settings.UseBonusTime && Clocks.time >= bonusTime && BonusActive)
			{
				BonusActive = false;
				if (drop != null && drop.Count > 1)
				{
					drop.Remove(BonusDrop);
				}
				if (OnBonusEnd != null)
				{
					OnBonusEnd();
				}
			}
			EntityJob currentJob = GetCurrentJob();
			if (currentJob == null)
			{
				return;
			}
			while (currentJob != null && currentJob.CheckJobDone())
			{
				if (currentJob.ID >= 0)
				{
					if (base.Settings.queueSlotsMax > 0)
					{
						if (drop == null)
						{
							drop = new List<EntityDrop>();
						}
						drop.Add(new EntityDrop(currentJob));
					}
					else
					{
						if (drop == null)
						{
							drop = new List<EntityDrop>();
						}
						else
						{
							drop.Clear();
						}
						drop.Add(new EntityDrop(currentJob));
					}
				}
				else
				{
					Debug.Log("Job done.");
				}
				jobs.Dequeue();
				if (base.Settings.UseBonusTime)
				{
					bonusTime = Clocks.time + base.Settings.BonusTime;
					BonusActive = true;
					drop.Add(BonusDrop);
				}
				this.OnProduceFinish.Execute(this, currentJob);
				ComponentJobQueueData.OnGlobalProduceFinish.Execute(this, currentJob);
				currentJob = GetCurrentJob();
				this.OnDropUpdate.Execute(this);
				ComponentJobQueueData.OnGlobalDropUpdate.Execute(this);
				if (currentJob != null)
				{
					this.OnProduceBegin.Execute(this, currentJob);
					ComponentJobQueueData.OnGlobalProduceBegin.Execute(this, currentJob);
				}
			}
			if (jobs.Count == 0)
			{
				lastAddedJob = null;
				base.Entity.StateReset(this);
			}
			else
			{
				this.OnProduceUpdate.Execute(this, currentJob);
			}
		}

		public override void OnViewEnable(EntityView _viewObject)
		{
			if (GotJob())
			{
				this.OnProduceBegin.Execute(this, jobs.Peek());
				ComponentJobQueueData.OnGlobalProduceBegin.Execute(this, jobs.Peek());
			}
		}

		public override JsonObject Serialize()
		{
			JsonObject jsonObject = null;
			if (jobs != null && jobs.Count > 0)
			{
				jsonObject = new JsonObject();
				JsonArray jsonArray = new JsonArray(jobs.Count);
				foreach (EntityJob job in jobs)
				{
					jsonArray.Add(job.Serialize());
				}
				jsonObject.Add("jb", jsonArray);
			}
			if (drop != null && drop.Count > 0)
			{
				if (jsonObject == null)
				{
					jsonObject = new JsonObject();
				}
				JsonArray jsonArray2 = new JsonArray(drop.Count);
				foreach (EntityDrop item in drop)
				{
					jsonArray2.Add(item.Serialize());
				}
				jsonObject.Add("dr", jsonArray2);
			}
			if (queueSlots > base.Settings.queueSlotsBasic)
			{
				if (jsonObject == null)
				{
					jsonObject = new JsonObject();
				}
				jsonObject["s"] = queueSlots;
			}
			return jsonObject;
		}

		public override void Deserialize(JsonObject _data)
		{
			lastAddedJob = null;
			jobs = new Queue<EntityJob>();
			JsonArray jsonArray = _data.Get<JsonArray>("jb");
			if (jsonArray != null)
			{
				foreach (JsonObject item2 in jsonArray)
				{
					EntityJob item = new EntityJob(item2);
					if (lastAddedJob == null)
					{
						lastAddedJob = item;
					}
					jobs.Enqueue(item);
				}
			}
			JsonArray jsonArray2 = _data.Get<JsonArray>("dr");
			if (jsonArray2 != null)
			{
				if (drop == null)
				{
					drop = new List<EntityDrop>();
				}
				else
				{
					drop.Clear();
				}
				foreach (JsonObject item3 in jsonArray2)
				{
					drop.Add(new EntityDrop(item3));
				}
			}
			queueSlots = (byte)Mathf.Clamp(_data.Get("s", base.Settings.queueSlotsBasic), base.Settings.queueSlotsBasic, base.Settings.queueSlotsMax);
		}

		public int SlotPrice(int _slotNumber)
		{
			if (_slotNumber <= base.Settings.queueSlotsMax && _slotNumber == queueSlots + 1)
			{
				return base.Settings.SlotPrice.EvaluateToInt(new Expression.Arg("i", _slotNumber - base.Settings.queueSlotsBasic));
			}
			return -1;
		}

		public bool SlotPurchase()
		{
			int num = SlotPrice(queueSlots + 1);
			if (num <= 0)
			{
				return false;
			}
			PlayerItems items = base.Entity.Player.Items;
			if (items.RemoveItem(items.Gems.id, num, base.Entity.ViewGameObject, StatisticTag.SLOTBUY))
			{
				queueSlots++;
				this.OnQueueUpdate.Execute();
				return true;
			}
			return false;
		}
	}
}

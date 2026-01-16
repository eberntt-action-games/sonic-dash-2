using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

[RequireComponent(typeof(ComponentJobQueueData))]
public class EntityRepairable : EntityBase, TentGenerator.ITent, EntityDatabase.IUnlockable
{
	private bool isTentOpenening;

	public bool UseTent = true;

	protected bool isRepaired;

	protected Area Area;

	protected ComponentJobQueueData Job;

	protected ComponentMapObjectData Map;

	protected ComponentAnimatorData Anim;

	private static int HashIsRepaired = Animator.StringToHash("IsRepaired");

	private bool gotRepairedParam;

	public bool IsRepaired
	{
		get
		{
			return isRepaired;
		}
		protected set
		{
			bool flag = isRepaired;
			isRepaired = value;
			if (flag != value)
			{
				Refresh();
			}
			if (value)
			{
				this.OnRepaired.Execute(this);
				EntityRepairable.OnEntityRepaired.Execute(this);
			}
		}
	}

	public ItemCraftData RepairInfo { get; protected set; }

	public bool IsRepairing
	{
		get
		{
			return Job != null && (Job.GotJob() || Job.GotDrop());
		}
	}

	public event Action<bool> OnConfirm;

	public virtual event Action OnFinalClick;

	public static event Action<EntityBase> OnEntityRepaired;

	public event Action<EntityDatabase.IUnlockable> OnRepaired;

	public event Action OnBoxOpen;

	public virtual bool TryRepair(bool _forced = false)
	{
		if (isRepaired || IsRepairing || RepairInfo == null)
		{
			return false;
		}
		if (!_forced && !base.Player.Items.RemoveItems(RepairInfo.Components, base.ViewGameObject, StatisticTag.REPAIR))
		{
			Payment.Pay(RepairInfo.Components, StatisticTag.REPAIR, delegate
			{
				TryRepair(true);
			}, null, base.ViewGameObject);
			return false;
		}
		if (RepairInfo.Time > 0)
		{
			Job.AddJob(RepairInfo);
			if (base.ViewObject != null)
			{
				if (UseTent)
				{
					ViewObjectDestroy();
					ViewObjectCreate();
				}
				this.OnConfirm.Execute(true);
			}
		}
		else
		{
			base.Player.Items.AddItem(RepairInfo.Item, base.ViewGameObject, StatisticTag.REPAIR);
			IsRepaired = true;
		}
		return true;
	}

	protected override void Init()
	{
		base.Init();
		EntityBuildData pack = EntityData.GetPack(base.Player);
		Anim = GetData<ComponentAnimatorData>();
		Job = GetData<ComponentJobQueueData>();
		if (Job != null)
		{
			Job.OnProduceFinish += delegate
			{
				if (UseTent)
				{
					if (base.ViewObject != null)
					{
						TentGenerator component = base.ViewObject.GetComponent<TentGenerator>();
						if (component != null)
						{
							component.RibbonVisible = true;
						}
					}
				}
				else
				{
					Job.ClaimDropAll();
				}
				IsRepaired = true;
			};
			RepairInfo = Job.Settings.GetRecipe(ItemDatabase.instance.expId) ?? Job.Settings.RecipeList.First();
		}
		Map = GetData<ComponentMapObjectData>();
		if (Map == null)
		{
			return;
		}
		Map.IsDraggable = false;
		if (IsRepaired)
		{
			return;
		}
		Map.OnSelectFirst += delegate(bool _b)
		{
			if (!_b || RepairInfo == null)
			{
				return true;
			}
			if (IsRepairing)
			{
				if (Job.GotDrop())
				{
					if (pack != null && pack.FinalizePrice.CountSafe() > 0 && !isTentOpenening)
					{
						Item item = pack.FinalizePrice.Find((Item it) => it.Category != ItemCategory.Currency && (int)it.Count > Player.Current.Items.ItemCount(it.id));
						if (item != null && (int)item.Count > 0)
						{
							UIDialog.Show("build_title".Localize(), new UIDialog.ItemListBuy(pack.FinalizePrice, "build_text".Localize()), new UIDialog.VideoButton(new Item(item.id, 1)), new UIDialog.ButtonConfirm(delegate
							{
								Payment.Pay(pack.FinalizePrice, StatisticTag.COMPLETE, CompleteRepairing, null, base.ViewGameObject);
							}));
						}
						else
						{
							UIDialog.Show("build_title".Localize(), new UIDialog.ItemListBuy(pack.FinalizePrice, "build_text".Localize()), new UIDialog.ButtonConfirm(delegate
							{
								Payment.Pay(pack.FinalizePrice, StatisticTag.COMPLETE, CompleteRepairing, null, base.ViewGameObject);
							}));
						}
					}
					else
					{
						CompleteRepairing();
					}
				}
				else
				{
					WindowBase.Open<UIProgressInterface>().Open(this);
				}
				return true;
			}
			if (isRepaired)
			{
				return false;
			}
			Area = AreaManager.FindArea(base.ViewObjectPosition);
			int num = RepairInfo.Level;
			if (num > PlayerExperience.instance.levels.Length)
			{
				SoaringText.instance.Init("coming_soon".Localize());
				return true;
			}
			if (Area != null)
			{
				num = Mathf.Max(Area.Level, num);
				if (!Area.Unlocked)
				{
					if (Area.IsClickable)
					{
						AreaManager.instance.Activate(Area.Index);
						AreaManager.instance.OnAreaSelect(Area);
						if (base.Player.level < num)
						{
							SoaringText.instance.Init(num, 1f);
						}
					}
					return true;
				}
			}
			if (base.Player.level < num)
			{
				SoaringText.instance.Init(num, 1f);
			}
			else
			{
				if (RepairInfo.Components == null || RepairInfo.Components.Count == 0)
				{
					return false;
				}
				if (!CheckQuests())
				{
					return false;
				}
				Item item2 = RepairInfo.Components.Find((Item it) => it.Category != ItemCategory.Currency && (int)it.Count > Player.Current.Items.ItemCount(it.id));
				if (item2 != null)
				{
					UIDialog.Show("build_title".Localize(), new UIDialog.Label("build_text".Localize()), new UIDialog.ItemListBuy(RepairInfo.Components), new UIDialog.VideoButton(new Item(item2.id, 1)), new UIDialog.ButtonConfirm(delegate
					{
						TryRepair();
					}));
				}
				else
				{
					UIDialog.Show("build_title".Localize(), new UIDialog.Label("build_text".Localize()), new UIDialog.ItemListBuy(RepairInfo.Components), new UIDialog.ButtonConfirm(delegate
					{
						TryRepair();
					}));
				}
			}
			return true;
		};
	}

	protected virtual bool CheckQuests()
	{
		return true;
	}

	protected virtual void CompleteRepairing()
	{
		if (UseTent)
		{
			Map.IsClickableSet(this, false, 200);
		}
		Job.ClaimDropAll();
		isRepaired = true;
		this.OnFinalClick.Execute();
	}

	private void Refresh()
	{
		if (!(base.ViewObject == null))
		{
			EntityModeSwitcher component = base.ViewObject.GetComponent<EntityModeSwitcher>();
			if (component != null)
			{
				component.Mode = (isRepaired ? 1 : 0);
			}
			if (gotRepairedParam)
			{
				Anim.SetBool(HashIsRepaired, IsRepaired);
			}
		}
	}

	protected override GameObject ViewObjectInstantiate(EntityData _entity)
	{
		return base.ViewObjectInstantiate((!IsRepairing || !UseTent) ? _entity : EntityBuilder.DatabaseEntry);
	}

	protected override void OnViewEnable()
	{
		gotRepairedParam = Anim != null && Anim.HasParameter(HashIsRepaired);
		if (!IsRepairing)
		{
			Refresh();
			return;
		}
		TentGenerator component = base.ViewObject.GetComponent<TentGenerator>();
		if (component != null)
		{
			component.Size = Map.Settings.WorldSize;
			component.RibbonVisible = !Job.GotJob();
		}
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		IsRepaired = _data.Get("r", false);
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		if (isRepaired)
		{
			jsonObject["r"] = true;
		}
		return jsonObject;
	}

	public void Build()
	{
		base.ViewObject = null;
		ViewObjectCreate();
		Map.IsClickableReset(this);
		if (this.OnBoxOpen != null)
		{
			this.OnBoxOpen();
		}
	}

	public int GetUnlockLevel()
	{
		if (Area == null)
		{
			return (RepairInfo == null) ? 1 : RepairInfo.Level;
		}
		if (RepairInfo == null)
		{
			return Area.Level;
		}
		return Mathf.Max(Area.Level, RepairInfo.Level);
	}
}

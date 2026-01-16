using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

public class EntityDwarfProducer : EntityBusiness, TentGenerator.ITent, EntityDatabase.IUnlockable
{
	private bool isTentOpenening;

	protected bool isRepaired;

	protected Area Area;

	protected ComponentJobQueueData Job;

	protected ComponentMapObjectData Map;

	private bool UseTent = true;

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
				EntityDwarfProducer.OnEntityRepaired.Execute(this);
			}
		}
	}

	public ItemCraftData RepairInfo { get; protected set; }

	public bool IsRepairing
	{
		get
		{
			return Job != null && (Job.GotJob() || Job.GotDrop()) && !IsRepaired;
		}
	}

	public event Action<bool> OnConfirm;

	public virtual event Action OnFinalClick;

	public static event Action<EntityBase> OnEntityRepaired;

	public event Action<EntityDatabase.IUnlockable> OnRepaired;

	public event Action OnBoxOpen;

	public bool TryRepair(bool _forced = false)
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
				ViewObjectDestroy();
				ViewObjectCreate();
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
		map = GetData<ComponentMapObjectData>();
		anim = GetData<ComponentAnimatorData>();
		map.IsDraggable = false;
		OnRepaired += EntityHouse_OnRepaired;
		OnConfirm += EntityHouse_OnConfirm;
		Player.OnLevelUp += Player_OnLevelUp;
		Job = GetData<ComponentJobQueueData>();
		if (Job != null)
		{
			Job.OnProduceFinish += delegate
			{
				if (base.ViewObject != null)
				{
					TentGenerator component = base.ViewObject.GetComponent<TentGenerator>();
					if (component != null)
					{
						component.RibbonVisible = true;
					}
				}
			};
			RepairInfo = Job.Settings.GetRecipe(ItemDatabase.instance.expId) ?? Job.Settings.RecipeList.First();
		}
		Map = GetData<ComponentMapObjectData>();
		if (Map == null)
		{
			return;
		}
		UseTent = Map.Settings.TentHeight > 0.01f;
		Map.IsClickableSet(this, true, 2);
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
					WindowBase.Open<UIProgressInterface>(this);
				}
				return true;
			}
			if (isRepaired)
			{
				return false;
			}
			int num = RepairInfo.Level;
			Area = AreaManager.FindArea(base.ViewObjectPosition);
			if (Area != null)
			{
				num = Mathf.Max(Area.Level, num);
				if (!Area.Unlocked && Area.IsClickable)
				{
					AreaManager.instance.Activate(Area.Index);
					AreaManager.instance.OnAreaSelect(Area);
					if (base.Player.level < num)
					{
						SoaringText.instance.Init(num, 1f);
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

	private void CompleteRepairing()
	{
		if (UseTent)
		{
			Map.IsClickableSet(this, false, 200);
		}
		Job.ClaimDropAll();
		IsRepaired = true;
		this.OnFinalClick.Execute();
	}

	private void Refresh()
	{
		if (!(base.ViewObject == null))
		{
			EntityModeSwitcher component = base.ViewObject.GetComponent<EntityModeSwitcher>();
			if (component != null)
			{
				component.Mode = (IsRepairing ? 2 : (isRepaired ? 1 : 0));
			}
		}
	}

	protected override GameObject ViewObjectInstantiate(EntityData _entity)
	{
		return base.ViewObjectInstantiate((!IsRepairing || !UseTent) ? _entity : EntityBuilder.DatabaseEntry);
	}

	protected override void OnViewEnable()
	{
		if (!IsRepairing || !UseTent)
		{
			Refresh();
		}
		else
		{
			TentGenerator component = base.ViewObject.GetComponent<TentGenerator>();
			if (component != null)
			{
				component.Size = Map.Settings.WorldSize;
				component.RibbonVisible = !Job.GotJob();
			}
		}
		RefreshView();
		base.OnViewEnable();
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		IsRepaired = _data.Get("r", false);
	}

	public override JsonObject Serialize()
	{
		if (!isRepaired && !IsRepairing)
		{
			Vector3? defaultPosition = EntitiesController.GetDefaultPosition(base.ID);
			if (defaultPosition.HasValue && (defaultPosition.Value - base.ViewObjectPosition).sqrMagnitude < 0.05f)
			{
				return null;
			}
		}
		JsonObject jsonObject = base.Serialize();
		if (isRepaired)
		{
			jsonObject["r"] = true;
		}
		return jsonObject;
	}

	public void Build()
	{
		if (!UseTent)
		{
			Refresh();
		}
		else
		{
			base.ViewObject = null;
			ViewObjectCreate();
		}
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

	private void Player_OnLevelUp(Player player)
	{
		RefreshView();
	}

	private void RefreshView()
	{
		if (!isRepaired && !IsRepairing)
		{
			SetVisibility(0.6f);
			anim.SwitchToState((RepairInfo == null || RepairInfo.Level > base.Player.level) ? "off" : "ready");
		}
	}

	private void EntityHouse_OnConfirm(bool obj)
	{
		SetVisibility(1f);
		anim.SwitchToState("on");
		OnConfirm -= EntityHouse_OnConfirm;
	}

	private void EntityHouse_OnRepaired(EntityDatabase.IUnlockable _unlockable)
	{
		if (isRepaired)
		{
			OnRepaired -= EntityHouse_OnRepaired;
		}
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		base.Destroy(_isClearing, _removeViewObject);
		OnRepaired -= EntityHouse_OnRepaired;
		OnConfirm -= EntityHouse_OnConfirm;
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

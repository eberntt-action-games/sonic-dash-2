using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPrefabBuyItem : TutorialPrefab
{
	public enum OpenType
	{
		Off = 0,
		CategorySelect = 1,
		OpenShop = 2
	}

	private enum State
	{
		WaitForAvailable = 0,
		Shopping = 1,
		Placing = 2,
		End = 3
	}

	public new const string Name = "Entities/BuyEntity";

	public new const string Description = "Последовательность действий для покупки предмета в магазине";

	[Header("Base")]
	public EntityData Entity;

	public bool AutoTarget = true;

	[Tooltip("Требуемое количество сущностей на карте. Если ввести отрицательное число, то будет (Текущее количество - Число). Т.е. -1 - это купить ещё одно здание.")]
	public int DesiredCount = -1;

	public bool QuitIsUnbuyable;

	public bool UsePreferedPosition;

	[VectorPositioner]
	public Vector3 PreferedPosition;

	private Transform preferedPositionTrans;

	[Header("Text")]
	public StringLocale TextClickShop;

	public StringLocale TextSelectCategory;

	public StringLocale TextSelectSubcategory;

	public StringLocale TextBuyObject;

	public StringLocale TextConfirmBought;

	[HideInInspector]
	public GameObject SpeakerObject;

	[Header("Misc")]
	public bool UnblockOpenPart;

	public bool AutoCloseShop = true;

	public OpenType AutoOpen;

	private State state;

	private ShopWindow.ShopItemPath path;

	private EntityBuilder builder;

	private int desiredCountTemp;

	private bool ElementVisible = true;

	public static event Action<string> TutorialPurchaseActionFail;

	protected override string Autoname()
	{
		if (Entity == null)
		{
			return base.Autoname();
		}
		return base.Autoname() + ": " + Entity.name;
	}

	protected override void OnBegin()
	{
		Owner.Targets.Clear();
		Owner.UITargets.Clear();
		desiredCountTemp = ((DesiredCount <= 0) ? (Player.Current.Entities.GetEntities(Entity).Count - DesiredCount) : DesiredCount);
		if (!CanBuy())
		{
			Complete();
			return;
		}
		if (UsePreferedPosition && preferedPositionTrans == null)
		{
			preferedPositionTrans = new GameObject("temp").transform;
			UpdatePreferedPosition();
		}
		builder = null;
		Map.BeforeDragCancel += NotAllowed;
		EntityBuilder.OnGlobalPlaced += OnPlaced;
		if (Entity.GetBuildTime(Player.Current) > 0)
		{
			EntityBuilder.OnGlobalConfirm += OnBought;
		}
		else
		{
			EntityBuilder.OnGlobalBuilt += OnBuilt;
		}
		ShopWindow.instance.OnThisOpened += OnShopOpen;
		ShopWindow.instance.OnThisClosed += UpdateStageIfNotBuying;
		ShopWindow.OnCategoryChanged += OnCategoryChanged;
		ShopWindow.OnSubcategoryChanged += OnCategoryChanged;
		Player.Current.Items.ItemsUpdatedEvent += CheckAvailable;
		Map.BeforeDragCancel += OnMissplaced;
		state = (((EntityData.CanBuyResult)Entity.CanBuy(Player.Current) == EntityData.CanBuyResult.Success) ? State.Shopping : State.WaitForAvailable);
		path = ShopWindow.instance.GetItemPath(Entity);
		AddStage<TutorialActionPause>();
		if (AutoOpen == OpenType.OpenShop)
		{
			ShopWindow.Show(Entity);
		}
		UpdateStage();
	}

	private void UpdateStageIfNotBuying()
	{
		if (Map.instance.CurrenltyDragged == null)
		{
			UpdateStage();
		}
	}

	private void OnCategoryChanged()
	{
		ElementVisible = ShopWindow.instance.items.Find(Match) != null;
		UpdateStage();
	}

	private bool Match(object _o)
	{
		ShopItem.InfoBase infoBase = (ShopItem.InfoBase)_o;
		return infoBase.Data == Entity;
	}

	private void OnShopOpen()
	{
		if (AutoOpen == OpenType.CategorySelect)
		{
			ShopWindow.instance.changeCategory(Entity);
		}
	}

	protected override void OnEnd()
	{
		if (preferedPositionTrans != null)
		{
			UnityEngine.Object.Destroy(preferedPositionTrans.gameObject);
		}
		if (AutoCloseShop)
		{
			ShopWindow.instance.Close();
		}
		UITutorialInterface.Hide(true);
		FloatingGUI.Hide(base.Root);
		EntityBuilder.OnGlobalPlaced -= OnPlaced;
		EntityBuilder.OnGlobalConfirm -= OnBought;
		EntityBuilder.OnGlobalBuilt -= OnBuilt;
		Map.BeforeDragCancel -= NotAllowed;
		ShopWindow.instance.OnThisOpened -= OnShopOpen;
		ShopWindow.instance.OnThisClosed -= UpdateStageIfNotBuying;
		ShopWindow.OnCategoryChanged -= OnCategoryChanged;
		ShopWindow.OnSubcategoryChanged -= OnCategoryChanged;
		Player.Current.Items.ItemsUpdatedEvent -= CheckAvailable;
		Map.BeforeDragCancel -= OnMissplaced;
		ShopWindow.instance.items.OnItemHide -= OnTargetHidden;
		ShopWindow.instance.items.OnItemShow += OnTargetShown;
		GameCamera.instance.Zoom(GameCamera.ZoomLevel.Normal);
	}

	private bool CanBuy()
	{
		if (Player.Current.Entities.GetEntities(Entity).Count >= desiredCountTemp)
		{
			return false;
		}
		if (QuitIsUnbuyable && (EntityData.CanBuyResult)Entity.CanBuy(Player.Current) != EntityData.CanBuyResult.Success)
		{
			return false;
		}
		return true;
	}

	private void CheckAvailable(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		if (state == State.WaitForAvailable && (EntityData.CanBuyResult)Entity.CanBuy(Player.Current) == EntityData.CanBuyResult.Success)
		{
			state = State.Shopping;
			UpdateStage();
		}
	}

	protected override StateRes OnStageChangedLast()
	{
		UITutorialInterface.Hide();
		return StateRes.Continue;
	}

	private void ShowMessage(StringLocale _str, UITutorialInterface.TutorialPosition _position = UITutorialInterface.TutorialPosition.Top)
	{
		if (_str.IsAssigned())
		{
			if (_position == UITutorialInterface.TutorialPosition.OverHead && GUIManager.Instance.AnyWindowsOpened(true, true))
			{
				_position = UITutorialInterface.TutorialPosition.TopLeft;
			}
			EntityBase target = BubbleDialog.GetTarget(base.Targets.First(), SpeakerObject);
			if (_position != UITutorialInterface.TutorialPosition.OverHead || target == null)
			{
				string text = _str;
				Action onNext = null;
				UITutorialInterface.TutorialPosition position = _position;
				UnityEngine.Object mob = (UnityEngine.Object)(((object)target) ?? ((object)SpeakerObject));
				UITutorialInterface.Show(text, onNext, position, false, mob);
			}
			else
			{
				BubbleDialog.Show(target, base.Root, _str, false, false, null);
			}
		}
	}

	private void UpdateStage()
	{
		if (base.IsComplete)
		{
			return;
		}
		UITutorialInterface.Hide(true);
		BubbleDialog.Hide(base.Root);
		FloatingGUI.Hide(base.Root);
		GameCamera.Disallow(this);
		ShopWindow.instance.items.OnItemHide -= OnTargetHidden;
		ShopWindow.instance.items.OnItemShow -= OnTargetShown;
		switch (state)
		{
		case State.WaitForAvailable:
		case State.Shopping:
			if (!ShopWindow.instance.IsOpened || ShopWindow.instance.isLoading)
			{
				ShowPosition(false);
				ShowMessage(TextClickShop, UITutorialInterface.TutorialPosition.OverHead);
				FloatingGUI.ArrowShow(base.Root, ShopButton.Instance.transform, Vector3.right, -90f);
				GameCamera.Allow(this, UnblockOpenPart ? GameCamera.Restrictions.Everything : GameCamera.Restrictions.None, null, new GameObject[1] { ShopButton.Instance.gameObject });
				break;
			}
			if (!ShopWindow.instance.IsCategorySelected(path))
			{
				ShowPosition(false);
				ShowMessage(TextSelectCategory, UITutorialInterface.TutorialPosition.TopRight);
				GameObject gameObject = ShopWindow.instance.GetCategoryObject(path).gameObject;
				FloatingGUI.ArrowShow(base.Root, gameObject.transform, Vector3.right, -90f);
				GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[1] { gameObject });
				break;
			}
			if (!ShopWindow.instance.IsSubcatSelected(path))
			{
				ShowPosition(false);
				Button subcategoryObject = ShopWindow.instance.GetSubcategoryObject(path);
				ShowMessage(TextSelectSubcategory, UITutorialInterface.TutorialPosition.TopRight);
				FloatingGUI.ArrowShow(base.Root, subcategoryObject.transform, Vector3.right, -90f);
				GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[1] { subcategoryObject.gameObject });
				break;
			}
			ShopWindow.instance.items.OnItemHide += OnTargetHidden;
			ShopWindow.instance.items.OnItemShow += OnTargetShown;
			if (ElementVisible)
			{
				GUIItem itemObject = ShopWindow.instance.GetItemObject(path);
				if (itemObject == null)
				{
					break;
				}
				Transform transform = itemObject.transform;
				FloatingGUI.HandBegin(base.Root, transform, Easing.easeInOutBack);
				List<EntityBase> entities2 = Player.Current.Entities.GetEntities(Entity.GetParent(Player.Current));
				if (entities2.Count == 0)
				{
					if (preferedPositionTrans == null)
					{
						FloatingGUI.HandAppend(base.Root, transform, null, new Vector3(3f, -1f, 0f));
					}
					else
					{
						ShowPosition(true);
						GameCamera.instance.Show(PreferedPosition);
						GameCamera.instance.Zoom(GameCamera.ZoomLevel.Normal);
						FloatingGUI.HandAppend(base.Root, preferedPositionTrans);
					}
				}
				else
				{
					GameCamera.instance.Show(entities2[0].ViewObjectWorldPosition);
					FloatingGUI.HandAppend(base.Root, entities2[0].ViewObjectTransform);
				}
				GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[2]
				{
					transform.gameObject,
					transform.parent.gameObject
				});
				ShowMessage(TextBuyObject, UITutorialInterface.TutorialPosition.TopRight);
			}
			else
			{
				GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[1] { ShopWindow.instance.items.Scroller.content.gameObject });
			}
			break;
		case State.Placing:
			ShowMessage(TextConfirmBought);
			ShowPosition(true);
			if (Map.instance.CurrenltyDragged != null)
			{
				FloatingGUI.HandBegin(base.Root, Map.instance.CurrenltyDragged.transform, Easing.easeInOutBack);
				List<EntityBase> entities = Player.Current.Entities.GetEntities(Entity.GetParent(Player.Current));
				if (entities.Count == 0)
				{
					if (preferedPositionTrans != null)
					{
						FloatingGUI.HandAppend(base.Root, preferedPositionTrans);
					}
				}
				else
				{
					FloatingGUI.HandAppend(base.Root, entities[0].ViewObjectTransform);
				}
			}
			GameCamera.Allow(this, GameCamera.Restrictions.Zoom | GameCamera.Restrictions.Move, new EntityBuilder[1] { builder }, new GameObject[1] { builder.ViewObject.BubbleNode.gameObject });
			break;
		}
	}

	private void OnTargetShown(IPooledScrollPanelItem _pooledScrollPanelItem)
	{
		ShopItem.InfoBase infoBase = (ShopItem.InfoBase)_pooledScrollPanelItem.Data;
		if (infoBase.Data == Entity)
		{
			ElementVisible = true;
			UpdateStage();
		}
	}

	private void OnTargetHidden(IPooledScrollPanelItem _pooledScrollPanelItem)
	{
		ShopItem.InfoBase infoBase = (ShopItem.InfoBase)_pooledScrollPanelItem.Data;
		if (infoBase.Data == Entity)
		{
			ElementVisible = false;
			UpdateStage();
		}
	}

	private void OnPlaced(EntityBuilder _entityBuilder)
	{
		if (!(_entityBuilder.Entity != Entity))
		{
			builder = _entityBuilder;
			GameCamera.Disallow(this);
			state = State.Placing;
			UpdatePreferedPosition(_entityBuilder);
			UpdateStage();
		}
	}

	private void OnBought(EntityBuilder _entityBuilder, bool _b)
	{
		OnBuilt(_entityBuilder, _b);
	}

	private void OnBuilt(EntityBase _entityBase, bool _b)
	{
		if (_entityBase is EntityBuilder)
		{
			if (((EntityBuilder)_entityBase).Entity != Entity)
			{
				return;
			}
		}
		else if (_entityBase.EntityData != Entity)
		{
			return;
		}
		Finisher(_entityBase, _b);
	}

	private void OnMissplaced(ref bool agr1, bool arg2)
	{
		if (arg2 && !(Map.instance.CurrenltyDragged == null))
		{
			EntityBuilder entityBuilder = Map.instance.CurrenltyDragged.data.Entity as EntityBuilder;
			if (!(entityBuilder == null) && !entityBuilder.IsSet && entityBuilder.Entity.Equals(Entity))
			{
				TutorialPrefabBuyItem.TutorialPurchaseActionFail.Execute(base.instanceName);
			}
		}
	}

	private void Finisher(EntityBase _target, bool _success)
	{
		ShowPosition(false);
		if (!_success)
		{
			Debug.Log("It was cancelled! Damn it!");
			state = State.Shopping;
			UpdateStage();
			return;
		}
		if (AutoTarget)
		{
			Owner.Targets.Clear();
			Owner.Targets.Add(_target);
		}
		if (CanBuy())
		{
			state = State.Shopping;
			UpdateStage();
			return;
		}
		ComponentMapObjectData data = _target.GetData<ComponentMapObjectData>();
		Vector3 _result;
		if ((PreferedPosition - _target.ViewObjectWorldPosition).magnitude <= data.MapSize.SetY(0f).magnitude * 0.75f && Map.FindFreeSpace(data.mapObject, PreferedPosition, out _result))
		{
			_target.ViewObjectWorldPosition = _result;
		}
		state = State.End;
		TryContinue();
	}

	private void ShowPosition(bool _isVisible)
	{
		if (preferedPositionTrans == null)
		{
			return;
		}
		if (_isVisible)
		{
			if (preferedPositionTrans.childCount <= 0)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Entity.prefab);
				IEntityView[] componentsInChildren = gameObject.GetComponentsInChildren<IEntityView>();
				foreach (IEntityView entityView in componentsInChildren)
				{
					entityView.Init(null, Entity);
				}
				Transform transform = gameObject.transform;
				transform.SetParent(preferedPositionTrans, false);
				transform.localPosition = Vector3.zero;
				Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
				if (componentInChildren != null)
				{
					componentInChildren.enabled = false;
				}
				ParticleSystem[] componentsInChildren2 = gameObject.GetComponentsInChildren<ParticleSystem>(true);
				ParticleSystem[] array = componentsInChildren2;
				foreach (ParticleSystem particleSystem in array)
				{
					particleSystem.enableEmission = false;
				}
				SpriteRenderer[] componentsInChildren3 = gameObject.GetComponentsInChildren<SpriteRenderer>(true);
				SpriteRenderer[] array2 = componentsInChildren3;
				foreach (SpriteRenderer spriteRenderer in array2)
				{
					Color color = spriteRenderer.color;
					color.a = 0.2f;
					spriteRenderer.color = color;
				}
			}
		}
		else if (preferedPositionTrans.childCount > 0)
		{
			UnityEngine.Object.Destroy(preferedPositionTrans.GetChild(0).gameObject);
		}
	}

	private void UpdatePreferedPosition(EntityBase _entityBuilder = null)
	{
		if (!(preferedPositionTrans == null))
		{
			Vector3 _result = PreferedPosition;
			if (_entityBuilder != null)
			{
				Map.FindFreeSpace(_entityBuilder.GetData<ComponentMapObjectData>().mapObject, _result, out _result, 8);
			}
			else
			{
				_result = Map.SnapToNavGrid(_result, Entity.GetSettings<ComponentMapObjectSettings>().Size);
			}
			preferedPositionTrans.position = _result;
		}
	}

	private void NotAllowed(ref bool _isAllowed, bool _isFailed)
	{
		if ((GameCamera.GetRestrictions() & GameCamera.Restrictions.UI) > GameCamera.Restrictions.None)
		{
			_isAllowed = false;
		}
	}
}

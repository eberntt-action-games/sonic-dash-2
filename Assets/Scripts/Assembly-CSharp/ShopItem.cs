using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopItem : GUIItem, IDragHandler, IEndDragHandler, IBeginDragHandler, IPointerClickHandler, IPooledScrollPanelItem, IEventSystemHandler
{
	public class InfoBase
	{
		public DatabaseEntry Data;

		public bool Pump;

		public InfoBase()
		{
		}

		public InfoBase(DatabaseEntry _data, bool _pump = false)
		{
			Data = _data;
			Pump = _pump;
		}
	}

	public class Info : InfoBase
	{
		public bool FromStorage;

		public int Count = -1;

		public Info(DatabaseEntry _data, bool Pump = false)
			: base(_data, Pump)
		{
		}
	}

	private class ShopItemInfo : InfoBase
	{
		public string Name;

		public EntityBuildData Pack;

		public EntityBuildData FinalPack;

		public bool InfoButtonActive;

		public EntityData.CanBuyInfo Buyable;

		public new EntityData Data
		{
			get
			{
				return base.Data as EntityData;
			}
			set
			{
				base.Data = value;
			}
		}

		public ShopItemInfo(EntityData _data)
			: base(_data)
		{
			Name = _data.name.CapitalLocalize();
			Pack = _data.GetPack();
			FinalPack = _data.GetPackLast();
			InfoButtonActive = _data.Category != EntityCategory.Decoration;
			Buyable = _data.Buyable();
		}
	}

	[SerializeField]
	private Image image;

	[SerializeField]
	private GameObject newBuildingImage;

	[SerializeField]
	private Text priceText;

	[SerializeField]
	private Image coinImage;

	[SerializeField]
	private Text countText;

	[SerializeField]
	private Text nameText;

	[SerializeField]
	private Text descriptionText;

	[SerializeField]
	private Button infoButton;

	[SerializeField]
	private Text saledText;

	[SerializeField]
	private Image bg;

	[SerializeField]
	private Color passiveColor;

	[SerializeField]
	private Text profitText;

	[SerializeField]
	private Text bonusText;

	[SerializeField]
	private Text timeText;

	[SerializeField]
	private ShopHint shopHint;

	private TweenScaleMulti tweener;

	[SerializeField]
	private Transform dragger;

	private bool takeMoney = true;

	private ScrollRect scroller;

	private bool _active;

	private bool IsDragging;

	private Action _openTabs;

	public static EntityData lastBought;

	private static readonly Vector2 dragDelta;

	private const float popTreshold = 0.25f;

	private static bool openShop;

	private Coroutine DragReturnCoroutine;

	private InfoBase data;

	private bool Active
	{
		get
		{
			return _active;
		}
		set
		{
			_active = value;
			image.material = ((!value) ? Materials.Get(MaterialType.Grayscale) : Materials.Get(MaterialType.UINormal));
		}
	}

	public EntityData entity { get; protected set; }

	public int ItemId { get; protected set; }

	private ScrollRect Scroller
	{
		get
		{
			if (scroller == null)
			{
				scroller = GetComponentInParent<ScrollRect>();
			}
			return scroller;
		}
	}

	public object Data
	{
		get
		{
			return data;
		}
		set
		{
			data = (InfoBase)value;
		}
	}

	GameObject IPooledScrollPanelItem.gameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	Transform IPooledScrollPanelItem.transform
	{
		get
		{
			return base.transform;
		}
	}

	static ShopItem()
	{
		lastBought = null;
		dragDelta = new Vector2(2f, 0.1f);
		openShop = false;
		EntityBuilder.OnGlobalConfirm += EntityBuilder_OnGlobalBuilt;
	}

	private void ShowInfo(Action reload)
	{
		ShopWindow.instance.HideAllHint();
		SetDiscriptionInfoList();
		infoButton.onClick.RemoveAllListeners();
		infoButton.gameObject.SetActive(true);
		infoButton.onClick.AddListener(reload.Execute);
	}

	private void SetDiscriptionInfoList()
	{
		shopHint.Init(entity);
	}

	private void SetItemDescription(ShopItemInfo _info)
	{
		Item item = entity.Price();
		coinImage.enabled = takeMoney;
		priceText.enabled = takeMoney;
		priceText.text = item.Count.ToString();
		coinImage.sprite = ((!(item.Data != null)) ? coinImage.sprite : item.Data.icon);
		newBuildingImage.SetActive(Player.Current.IsNewBuilding(_info.Data.id));
		int count = Player.Current.Entities.GetEntities(entity).Count;
		if (_info.FinalPack != null && _info.FinalPack.maxSelfCount > 0)
		{
			countText.text = count + "/" + _info.FinalPack.maxSelfCount;
			countText.enabled = true;
		}
		else
		{
			countText.enabled = false;
		}
	}

	private void CanNotBuy(ShopItemInfo _info)
	{
		countText.enabled = false;
		EntityBuildData entityBuildData = _info.Data.shopPacks.Last();
		if (entityBuildData == null)
		{
			Debug.LogError(string.Concat("Shop pack for ", _info.Data, " does not exists"));
		}
		if (entityBuildData == null || (_info.Buyable.Type.CheckFlag(EntityData.CanBuyResult.FailInsufficientLevel | EntityData.CanBuyResult.FailLimitReached) && entityBuildData.level <= Player.Current.level))
		{
			infoButton.gameObject.SetActive(false);
			saledText.enabled = true;
			priceText.enabled = false;
			coinImage.enabled = false;
			saledText.text = string.Format(EntityData.CanBuyResult.FailLimitReached.ToString().Localize());
			GetComponent<EnhancedButton>().enabled = false;
			return;
		}
		string text = string.Empty;
		string text2 = string.Empty;
		if (_info.Buyable.Type.CheckFlag(EntityData.CanBuyResult.FailInsufficientLevel | EntityData.CanBuyResult.FailLimitReached))
		{
			text = (_info.FinalPack ?? entityBuildData).level.ToString();
			text2 = EntityData.CanBuyResult.FailInsufficientLevel.ToString().Localize();
		}
		if (text == string.Empty)
		{
			EntityBuildData entityBuildData2 = _info.Data.shopPacks.First();
			if (entityBuildData2 == null)
			{
				Debug.LogError(string.Concat("First pack for ", _info.Data, " is null!"));
				text = "1";
			}
			else
			{
				text = entityBuildData2.level.ToString();
			}
			text2 = _info.Buyable.Message;
			string[] array = text2.Split(',');
			text2 = string.Empty;
			string[] array2 = array;
			foreach (string text3 in array2)
			{
				text2 = text2 + text3.Localize() + " ";
			}
		}
		GetComponent<EnhancedButton>().enabled = false;
		priceText.enabled = false;
		coinImage.enabled = false;
		descriptionText.enabled = true;
		descriptionText.text = string.Format(text2, text);
	}

	private void ClearAll()
	{
		shopHint.Hide();
		descriptionText.enabled = false;
		_openTabs = null;
		priceText.enabled = false;
		coinImage.enabled = false;
		newBuildingImage.SetActive(false);
		image.material = Materials.Get(MaterialType.UIPostDraw);
		priceText.enabled = true;
		coinImage.enabled = true;
		saledText.enabled = false;
	}

	private void Init(ShopItemInfo _info)
	{
		entity = _info.Data;
		takeMoney = true;
		GetComponent<EnhancedButton>().enabled = true;
		List<EntityData> entitiesInStorage = Player.Current.Entities.GetEntitiesInStorage(entity.id);
		if (entitiesInStorage != null && entitiesInStorage.Count > 0)
		{
			takeMoney = false;
		}
		image.sprite = entity.icon;
		nameText.text = _info.Name;
		ClearAll();
		if (!_info.InfoButtonActive || (_info.Data.Category == EntityCategory.Clicker && _info.Buyable.Type != EntityData.CanBuyResult.Success))
		{
			infoButton.gameObject.SetActive(false);
		}
		else
		{
			infoButton.gameObject.SetActive(true);
			infoButton.onClick.RemoveAllListeners();
			infoButton.onClick.AddListener(delegate
			{
				ShowInfo(delegate
				{
					Init(_info);
				});
			});
		}
		profitText.transform.parent.gameObject.SetActive(false);
		EntityData.CanBuyInfo buyable = _info.Buyable;
		Active = (EntityData.CanBuyResult)buyable == EntityData.CanBuyResult.Success;
		SpriteToggle component = priceText.transform.parent.GetComponent<SpriteToggle>();
		if (component != null)
		{
			component.Active = Active;
		}
		bg.color = ((!Active) ? passiveColor : new Color(1f, 1f, 1f));
		if ((EntityData.CanBuyResult)buyable == EntityData.CanBuyResult.Success)
		{
			SetItemDescription(_info);
		}
		else
		{
			CanNotBuy(_info);
		}
	}

	public void Init(EntityData ent)
	{
		Init(new ShopItemInfo(ent));
	}

	private void Awake()
	{
		tweener = dragger.gameObject.AddComponent<TweenScaleMulti>();
		tweener.Stages = new Vector3[3]
		{
			Vector3.one * 0.1f,
			Vector3.one * 1.1f,
			Vector3.one
		};
		tweener.duration = 0.2f;
	}

	private void OnEnable()
	{
		tweener.ResetToBeginning();
		tweener.PlayForward();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		IsDragging = true;
		Scroller.OnBeginDrag(eventData);
	}

	private static void EntityBuilder_OnGlobalBuilt(EntityBase entityBase, bool built)
	{
		if (!(lastBought == null))
		{
			if ((GameCamera.GetRestrictions() & GameCamera.Restrictions.UI) > GameCamera.Restrictions.None)
			{
				lastBought = null;
			}
			else if (built && lastBought == entityBase.EntityData)
			{
				OpenShop(entityBase.EntityData);
			}
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!IsDragging)
		{
			return;
		}
		ShopWindow.instance.HideAllHint();
		if (!Active || ((GameCamera.GetRestrictions() & GameCamera.Restrictions.UI) > GameCamera.Restrictions.None && GameCamera.CheckUINoChild(base.gameObject)))
		{
			Scroller.OnDrag(eventData);
			return;
		}
		if (DragReturnCoroutine != null)
		{
			StopCoroutine(DragReturnCoroutine);
			DragReturnCoroutine = null;
		}
		Scroller.OnDrag(eventData);
		dragger.localPosition = new Vector2(eventData.position.x - eventData.pressPosition.x, eventData.position.y - eventData.pressPosition.y);
		if (eventData.position.x / (float)Screen.width > 0.25f)
		{
			openShop = false;
			OnEndDrag(eventData);
			dragger.localPosition = Vector3.zero;
			if (_openTabs != null)
			{
				_openTabs();
				return;
			}
			lastBought = entity;
			if (entity.Category == EntityCategory.Road)
			{
				EntityRoadBuilder.CreateDraggable(entity);
			}
			else
			{
				UIConfirmBuyEntity.instance.StartBuy(entity, takeMoney);
			}
			GUIManager.Instance.GetWindow<ShopWindow>().Close();
		}
		else
		{
			Transform obj = dragger;
			float num = Mathf.Pow(Mathf.Abs(dragger.localPosition.x), 0.65f) * Mathf.Sign(dragger.localPosition.x);
			Vector2 vector = dragDelta;
			float x = num * vector.x;
			float y = dragger.localPosition.y;
			Vector2 vector2 = dragDelta;
			obj.localPosition = new Vector3(x, y * vector2.y);
		}
	}

	public static void OpenShop(EntityData _entity)
	{
		if (!openShop && (EntityData.CanBuyResult)_entity.Buyable() == EntityData.CanBuyResult.Success)
		{
			openShop = true;
			ShopWindow.Show(_entity);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (IsDragging)
		{
			Scroller.OnEndDrag(eventData);
			IsDragging = false;
			if (Active & (DragReturnCoroutine == null))
			{
				DragReturnCoroutine = StartCoroutine(DragReturn());
			}
		}
	}

	private IEnumerator DragReturn()
	{
		while (dragger.localPosition.magnitude > 0.1f)
		{
			dragger.localPosition *= 0.1f;
			yield return null;
		}
		dragger.localPosition = Vector3.zero;
	}

	public void HideHint()
	{
		shopHint.gameObject.SetActive(false);
		Init(entity);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		newBuildingImage.SetActive(false);
	}

	public void OnShow()
	{
		if (data is ShopItemInfo)
		{
			Init((ShopItemInfo)data);
			return;
		}
		Info info = data as Info;
		if (info != null)
		{
			data = new ShopItemInfo(info.Data as EntityData);
			Init((ShopItemInfo)data);
			if (info.Pump)
			{
				ShowAnimation();
			}
		}
	}

	public void OnHide()
	{
	}

	public void ShowAnimation()
	{
		int num = 0;
		EntityData.CanBuyInfo canBuyInfo = entity.CanBuy(Player.Current);
		if (canBuyInfo.Type.CheckFlag(EntityData.CanBuyResult.FailLimitReached) || canBuyInfo.Type.CheckFlag(EntityData.CanBuyResult.FailInsufficientLevel))
		{
			EntityBuildData[] shopPacks = entity.shopPacks;
			foreach (EntityBuildData entityBuildData in shopPacks)
			{
				if (Player.Current.Entities.GetEntities(num).Count < entityBuildData.maxSelfCount)
				{
					num = entityBuildData.level;
					break;
				}
			}
		}
		if (num > 0)
		{
			SoaringText.instance.Init(num, 0f);
		}
		StartCoroutine(Wait());
	}

	private IEnumerator Wait()
	{
		yield return new WaitForSeconds(0.5f);
		TweenScaleMulti.Begin(base.gameObject, 0.5f, Vector3.one, new Vector3(0.95f, 0.95f, 1f), new Vector3(1.1f, 1.1f, 1f), Vector3.one);
	}
}

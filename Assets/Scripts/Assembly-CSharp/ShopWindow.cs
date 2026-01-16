using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class ShopWindow : WindowBase
{
	public class ShopItemPath
	{
		public byte CategoryIndex;

		public ShopCategory Category;

		public byte SubcategoryIndex;

		public ShopSubCategory Subcategory;

		public EntityData Item;
	}

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private GroupLayoutPool tabs;

	public PooledScrollPanel items;

	[SerializeField]
	private Sprite[] priceImages;

	[SerializeField]
	private Text newInShopCountText;

	[SerializeField]
	private Text titleText;

	[SerializeField]
	private ScrollRect scroller;

	[SerializeField]
	private ShopCategory[] Categories;

	private List<ShopItem> allItems = new List<ShopItem>();

	private ShopCategory currentCat;

	private ShopSubCategory currentSubCat;

	private int currentCatNo;

	private EntityData currentEntityData;

	public static ShopWindow instance;

	private bool allTabsLoad;

	private int countOfNew;

	public static event Action OnCategoryChanged;

	public static event Action OnSubcategoryChanged;

	public static event Action OnAllItemsLoad;

	public static Sprite GetPriceSprite(SpritesEnum name)
	{
		switch (name)
		{
		case SpritesEnum.Timer:
			return instance.priceImages[1];
		case SpritesEnum.MaxPeople:
			return instance.priceImages[2];
		default:
			return instance.priceImages[0];
		}
	}

	[CanBeNull]
	public ShopItemPath GetItemPath(EntityData _entity)
	{
		for (int num = Categories.Length - 1; num >= 0; num--)
		{
			ShopCategory shopCategory = Categories[num];
			for (int num2 = shopCategory.SubCategories.Length - 1; num2 >= 0; num2--)
			{
				ShopSubCategory shopSubCategory = shopCategory.SubCategories[num2];
				for (int num3 = shopSubCategory.entetys.Length - 1; num3 >= 0; num3--)
				{
					if (_entity.id == shopSubCategory.entetys[num3])
					{
						ShopItemPath shopItemPath = new ShopItemPath();
						shopItemPath.Category = shopCategory;
						shopItemPath.CategoryIndex = (byte)num;
						shopItemPath.Subcategory = shopSubCategory;
						shopItemPath.SubcategoryIndex = (byte)num2;
						shopItemPath.Item = _entity;
						return shopItemPath;
					}
				}
			}
		}
		return null;
	}

	public ShopItemPath GetItemPath(EntityCategory _entity)
	{
		for (int num = Categories.Length - 1; num >= 0; num--)
		{
			ShopCategory shopCategory = Categories[num];
			for (int num2 = shopCategory.SubCategories.Length - 1; num2 >= 0; num2--)
			{
				ShopSubCategory shopSubCategory = shopCategory.SubCategories[num2];
				if (EntityDatabase.instance[shopSubCategory.entetys[0]].Category == _entity)
				{
					ShopItemPath shopItemPath = new ShopItemPath();
					shopItemPath.Category = shopCategory;
					shopItemPath.CategoryIndex = (byte)num;
					shopItemPath.Subcategory = shopSubCategory;
					shopItemPath.SubcategoryIndex = (byte)num2;
					return shopItemPath;
				}
			}
		}
		return null;
	}

	public bool IsCategorySelected(ShopItemPath _path)
	{
		return currentCat == _path.Category;
	}

	public bool IsSubcatSelected(ShopItemPath _path)
	{
		return _path.Subcategory == currentSubCat;
	}

	[NotNull]
	public Button GetCategoryObject(ShopItemPath _path)
	{
		LayoutElement element = tabs.getElement(_path.CategoryIndex);
		if (element == null)
		{
			Debug.LogError("GetCategoryObject returned null value!");
			return null;
		}
		return element.GetComponent<Button>();
	}

	[CanBeNull]
	public Button GetSubcategoryObject(ShopItemPath _path)
	{
		if (!IsCategorySelected(_path) || IsSubcatSelected(_path))
		{
			return null;
		}
		ShopSubCategoryItem componentInChildren = GetComponentInChildren<ShopSubCategoryItem>();
		return componentInChildren.Next;
	}

	public GUIItem GetItemObject(ShopItemPath _path)
	{
		if (!IsSubcatSelected(_path))
		{
			return null;
		}
		return (GUIItem)items.Find((object _o) => _o != null && ((ShopItem.InfoBase)_o).Data == _path.Item, true);
	}

	public void changeCategory(EntityData _entity)
	{
		ShopItemPath itemPath = GetItemPath(_entity);
		if (itemPath == null)
		{
			changeCategory();
		}
		else
		{
			changeCategory(itemPath.Category, itemPath.Subcategory);
		}
	}

	public void changeCategory(EntityCategory category)
	{
		ShopItemPath itemPath = GetItemPath(category);
		if (itemPath == null)
		{
			changeCategory();
		}
		else
		{
			changeCategory(itemPath.Category, itemPath.Subcategory);
		}
	}

	private void changeCategory(ShopCategory cat = null, ShopSubCategory subCat = null)
	{
		isLoading = true;
		currentCat = cat ?? Categories[0];
		currentSubCat = subCat ?? currentCat.SubCategories[0];
		currentCatNo = Categories.IndexOf(currentCat);
		titleText.text = currentCat.name.Localize();
		countOfNew = 0;
		StopAllCoroutines();
		LoadItems();
	}

	private void LoadItems()
	{
		FillTabs(currentCatNo);
		List<int> list = FillItems(currentSubCat.entetys);
		allItems.Clear();
		int num = -1;
		ShopItem.Info[] array = new ShopItem.Info[list.Count];
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			EntityData entityData = EntityDatabase.instance[list[num2]];
			if (entityData == currentEntityData)
			{
				num = num2;
			}
			array[num2] = new ShopItem.Info(entityData, entityData == currentEntityData);
		}
		items.Set(array);
		if (num >= 0)
		{
			items.ScrollTo(num);
			currentEntityData = null;
		}
		LoadAllItems();
	}

	private void FillTabs(int pTabNo = 0)
	{
		int num = Categories.Length;
		int num2 = 0;
		if (allTabsLoad)
		{
			ShopCategory[] categories = Categories;
			foreach (ShopCategory shopCategory in categories)
			{
				int num3 = Player.Current.NewsInList(ItemsInShopCategoryList(shopCategory));
				countOfNew += num3;
				TabItem component = tabs.getElement(num2).GetComponent<TabItem>();
				component.Reset(num2 == pTabNo, num3);
				num2++;
			}
			return;
		}
		ShopCategory[] categories2 = Categories;
		foreach (ShopCategory shopCategory2 in categories2)
		{
			TabItem component2 = tabs.getElement(num2, true).GetComponent<TabItem>();
			int num4 = Player.Current.NewsInList(ItemsInShopCategoryList(shopCategory2));
			countOfNew += num4;
			component2.Init(shopCategory2.icon, num4, num2 == pTabNo, num2);
			num2++;
		}
		allTabsLoad = true;
	}

	public static List<int> FillItems(int[] entities)
	{
		SortedList<float, int> sortedList = new SortedList<float, int>();
		foreach (int id in entities)
		{
			EntityData entityData = EntityDatabase.instance[id];
			if (entityData.shopPacks.Length != 0)
			{
				EntityBuildData pack = entityData.GetPack();
				float num = (float)((pack == null) ? entityData.shopPacks.First().level : pack.level) + (((EntityData.CanBuyResult)entityData.Buyable() != EntityData.CanBuyResult.Success) ? 100f : 0f);
				num += (float)entityData.id / 1000f;
				if (!sortedList.ContainsKey(num))
				{
					sortedList.Add(num, entityData.id);
				}
			}
		}
		return new List<int>(sortedList.Values);
	}

	private void LoadAllItems()
	{
		SetNewCountText();
		isLoading = false;
		ShopWindow.OnAllItemsLoad.Execute();
		ShopWindow.OnCategoryChanged.Execute();
	}

	private void OnTabClick(int pCatNo)
	{
		Player.Current.RemoveFromNews(ItemsInShopCategoryList(currentCat));
		changeCategory(Categories[pCatNo]);
	}

	private List<int> ItemsInShopCategoryList(ShopCategory shopCategory)
	{
		List<int> list = new List<int>();
		ShopSubCategory[] subCategories = shopCategory.SubCategories;
		foreach (ShopSubCategory shopSubCategory in subCategories)
		{
			int[] entetys = shopSubCategory.entetys;
			foreach (int item in entetys)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int GetCountOfNew()
	{
		int num = 0;
		ShopCategory[] categories = Categories;
		foreach (ShopCategory shopCategory in categories)
		{
			int num2 = Player.Current.NewsInList(ItemsInShopCategoryList(shopCategory));
			num += num2;
		}
		return num;
	}

	private void SetNewCountText()
	{
		newInShopCountText.transform.parent.gameObject.SetActive(countOfNew > 0);
		if (countOfNew > 0)
		{
			newInShopCountText.text = countOfNew.ToString();
		}
	}

	public static void Show()
	{
		instance.Init();
	}

	public static void Show(EntityData entity)
	{
		instance.Init(entity);
	}

	public static void Show(EntityCategory category)
	{
		EntityData entity = (EntityData)EntityDatabase.instance.entries.Find((DatabaseEntry t) => ((EntityData)t).Category == category);
		Show(entity);
	}

	private void OnEnable()
	{
		TabItem.onClick = (Action<int>)Delegate.Combine(TabItem.onClick, new Action<int>(OnTabClick));
	}

	private new void OnDisable()
	{
		TabItem.onClick = (Action<int>)Delegate.Remove(TabItem.onClick, new Action<int>(OnTabClick));
	}

	public override void OnClose()
	{
		if (currentCat != null)
		{
			Player.Current.RemoveFromNews(ItemsInShopCategoryList(currentCat));
		}
		closeButton.onClick.RemoveAllListeners();
		currentEntityData = null;
		HideAllHint();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ShopItem.lastBought = null;
	}

	public void ShopSettings()
	{
		isLoading = false;
		allTabsLoad = false;
		allItems.Clear();
		items.Clear();
		tabs.Clear();
		countOfNew = GetCountOfNew();
		SetNewCountText();
		closeButton.gameObject.SetActive(true);
		closeButton.onClick.RemoveAllListeners();
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		if (currentEntityData == null)
		{
			changeCategory(instance.currentCat, instance.currentSubCat);
		}
		else
		{
			changeCategory(currentEntityData);
		}
	}

	private void Init(EntityData entity = null)
	{
		Open();
		currentEntityData = entity;
		ShopSettings();
	}

	protected override void Awake()
	{
		base.Awake();
		scroller.onValueChanged.AddListener(CheckShopItemsPos);
		instance = this;
		items.OnItemShow += OnItemShow;
		items.OnItemHide += OnItemHide;
		EntityDatabase entityDatabase = EntityDatabase.instance;
		ShopCategory[] categories = Categories;
		foreach (ShopCategory shopCategory in categories)
		{
			List<DatabaseEntry> list = entityDatabase.GetByCategory(shopCategory.Category).FindAll((DatabaseEntry _e) => ((EntityData)_e).shopPacks.Length > 0);
			if (list.Count != 0)
			{
				EntityData entityData = (EntityData)list[0];
				shopCategory.name = shopCategory.Category[0].ToString();
				ShopSubCategory shopSubCategory = new ShopSubCategory();
				shopSubCategory.icon = entityData.icon;
				ShopSubCategory[] subCategories = new ShopSubCategory[1] { shopSubCategory };
				shopSubCategory.entetys = new int[list.Count];
				for (int num = list.Count - 1; num >= 0; num--)
				{
					shopSubCategory.entetys[num] = list[num].id;
				}
				shopCategory.SubCategories = subCategories;
			}
		}
	}

	private void OnItemHide(IPooledScrollPanelItem _pooledScrollPanelItem)
	{
		allItems.Remove((ShopItem)_pooledScrollPanelItem);
	}

	private void OnItemShow(IPooledScrollPanelItem _pooledScrollPanelItem)
	{
		allItems.Add((ShopItem)_pooledScrollPanelItem);
	}

	public void AnimationOpenFinish()
	{
	}

	public void CheckShopItemsPos(Vector2 v)
	{
		scroller.inertia = true;
	}

	public void HideAllHint()
	{
		foreach (ShopItem allItem in allItems)
		{
			allItem.HideHint();
		}
	}

	private void HideCloseShop()
	{
		closeButton.gameObject.SetActive(false);
	}
}

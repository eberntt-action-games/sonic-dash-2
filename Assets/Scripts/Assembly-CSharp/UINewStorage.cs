using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class UINewStorage : WindowBase
{
	public enum StorageMode : byte
	{
		Browsing = 0,
		Selecting = 1
	}

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button extendButton;

	[SerializeField]
	private GUIList items;

	[SerializeField]
	private GroupLayoutPool tabs;

	[SerializeField]
	private UIValueSlider progressBar;

	[Header("Store switch")]
	[SerializeField]
	private Button leftButton;

	[SerializeField]
	private Button rightButton;

	[SerializeField]
	private Text storeName;

	[SerializeField]
	private Image storeIcon;

	[Header("Tabs")]
	[SerializeField]
	private Sprite[] tabImagesStart = new Sprite[0];

	[SerializeField]
	private Sprite tabImageMid;

	[SerializeField]
	private Sprite[] tabImagesEnd = new Sprite[0];

	[Header("Mode")]
	[SerializeField]
	private EntityModeSwitcher storeModeSwitch;

	[SerializeField]
	private UILoadGoods loadGoodsWindow;

	private StorageMode mode;

	[SerializeField]
	private StorageCategories[] Categories;

	[CanBeNull]
	public static PlayerItems.Storage TargetStorage;

	private StorageCategories currentCategory;

	private Coroutine loadItemRoutine;

	private Coroutine animRoutine;

	private Dictionary<PlayerItems.Storage, int> lastFill = new Dictionary<PlayerItems.Storage, int>();

	public StorageMode Mode
	{
		get
		{
			return mode;
		}
		private set
		{
			mode = value;
			storeModeSwitch.Mode = (int)value;
		}
	}

	protected override void Awake()
	{
		extendButton.onClick.AddListener(ExtendStorage);
		int num = ~(1 << Enum.GetValues(typeof(ItemCategory)).Length);
		int num2 = ~(1 << Enum.GetValues(typeof(EntityCategory)).Length);
		int num3 = ~(-1 << ItemDatabase.instance.Tags.Length);
		StorageCategories[] categories = Categories;
		foreach (StorageCategories storageCategories in categories)
		{
			StorageCategories.Filter[] filters = storageCategories.Filters;
			foreach (StorageCategories.Filter filter in filters)
			{
				filter.ItemFilter &= num;
				filter.EntityFilter &= num2;
				filter.ItemTagInclude &= num3;
				filter.ItemTagExclude &= num3;
			}
		}
		base.Awake();
	}

	private void ExtendStorage()
	{
		PlayerItems.Storage targetStorage = TargetStorage;
		Close();
		Player.Current.Items.ExtendStorage(targetStorage);
	}

	private void SwitchStorage(int pStorNo)
	{
		if (pStorNo >= 0 && pStorNo < Player.Current.Items.Storages.Length)
		{
			TargetStorage = Player.Current.Items.Storages[pStorNo];
			int value;
			if (!lastFill.TryGetValue(TargetStorage, out value))
			{
				value = TargetStorage.CurrentAmount;
				lastFill[TargetStorage] = value;
			}
			int size = TargetStorage.Size;
			storeName.text = TargetStorage.StorageName.Text;
			storeIcon.sprite = TargetStorage.StorageIcon;
			ChangeCategory();
			value = value * TargetStorage.Size / size;
			progressBar.SetWithoutAnimation(value, TargetStorage.Size);
			ShowFillAnimation(value, TargetStorage.CurrentAmount);
			RefreshStorageSwitchButtons();
			storeIcon.transform.parent.localPosition = ((!leftButton.gameObject.activeSelf) ? new Vector3(-140f, 0f) : new Vector3(140f, 0f));
		}
	}

	private void OnTabClick(int pCatNo)
	{
		currentCategory = Categories[pCatNo];
		FillTabs(pCatNo);
		FillItems();
	}

	public void ChangeCategory(StorageCategories _cat = null)
	{
		if (_cat == null)
		{
			StorageCategories[] categories = Categories;
			foreach (StorageCategories storageCategories in categories)
			{
				StorageCategories.Filter[] filters = storageCategories.Filters;
				int num = 0;
				while (num < filters.Length)
				{
					StorageCategories.Filter filter = filters[num];
					if ((TargetStorage.CategoryMask & filter.ItemFilter) <= 0)
					{
						num++;
						continue;
					}
					goto IL_0045;
				}
				continue;
				IL_0045:
				_cat = storageCategories;
				break;
			}
		}
		currentCategory = _cat;
		FillTabs(Categories.IndexOf(currentCategory));
		FillItems();
	}

	private void FillTabs(int pTabNo)
	{
		int num = 0;
		int num2 = 0;
		tabs.gameObject.SetActive(true);
		StorageCategories[] categories = Categories;
		foreach (StorageCategories storageCategories in categories)
		{
			bool flag = false;
			StorageCategories.Filter[] filters = storageCategories.Filters;
			foreach (StorageCategories.Filter filter in filters)
			{
				if (TargetStorage != null && (TargetStorage.CategoryMask & filter.ItemFilter) > 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				TabItem component = tabs.getElement(num2, true, false).GetComponent<TabItem>();
				component.gameObject.SetActive(true);
				component.Init(storageCategories.Icon, storageCategories.Name, num == pTabNo, num);
				num2++;
			}
			num++;
		}
		tabs.gameObject.SetActive(num2 > 1);
		for (int k = num2; k < num; k++)
		{
			LayoutElement element = tabs.getElement(k);
			if (element != null)
			{
				element.gameObject.SetActive(false);
				continue;
			}
			break;
		}
		float f = (float)num2 / 2f;
		int num3 = Mathf.FloorToInt(f);
		int num4 = Mathf.CeilToInt(f);
		for (int l = 0; l < num2; l++)
		{
			TabItem component2 = tabs.getElement(l, false, false).GetComponent<TabItem>();
			Sprite sprite = ((l >= num3) ? ((l < num4) ? tabImageMid : tabImagesEnd.Get(num2 - l - 1, tabImageMid)) : tabImagesStart.Get(l, tabImageMid));
			component2.tabImage.sprite = sprite;
		}
	}

	private void FillItems()
	{
		items.Clear();
		List<EntityData> list = new List<EntityData>();
		list.AddRange(Player.Current.Entities.GetEntitiesInStorage((EntityData _e) => currentCategory.Filters.IndexOf((StorageCategories.Filter _flt) => (_flt.EntityFilter & (1 << (int)_e.Category)) > 0) >= 0));
		if (list.Count > 0)
		{
			StartCoroutine(LoadEntitiesCoroutine(list));
		}
		List<Item> list2 = new List<Item>();
		foreach (Item item in TargetStorage.GetItems())
		{
			bool flag = false;
			StorageCategories.Filter[] filters = currentCategory.Filters;
			foreach (StorageCategories.Filter filter in filters)
			{
				if ((filter.ItemFilter & (1 << (int)item.Data.Category)) != 0)
				{
					int tagMask = item.Data.TagMask;
					if ((tagMask == 0 && filter.IncludeUntagged) || ((tagMask & filter.ItemTagInclude) > 0 && (tagMask & filter.ItemTagExclude) == 0))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				list2.Add(item);
			}
		}
		this.StartCoroutine(LoadItemCoroutine(list2), ref loadItemRoutine);
	}

	private IEnumerator LoadItemCoroutine(IList<Item> itemsArray)
	{
		int i = 0;
		while (i < itemsArray.Count)
		{
			Item item = itemsArray[i];
			int count = item.Count;
			if (count > 0)
			{
				((StorageItem)items.getElement(i)).Init(item);
			}
			i++;
			yield return new WaitForSeconds(0.01f / ((float)itemsArray.Count * 10f));
		}
	}

	private IEnumerator LoadEntitiesCoroutine(IList<EntityData> entitiesArray)
	{
		int i = 0;
		List<EntityData> singleEntities = new List<EntityData>();
		foreach (EntityData item in entitiesArray)
		{
			if (!singleEntities.Contains(item))
			{
				singleEntities.Add(item);
			}
		}
		while (i < singleEntities.Count)
		{
			EntityData entityData = singleEntities[i];
			((StorageItem)items.getElement(i)).Init(entityData);
			i++;
			yield return null;
		}
	}

	public override bool Open(EntityBase _entity)
	{
		return Show(_entity.Player.Items.GetStorage(_entity.name)).IsOpened;
	}

	public static UINewStorage Show(PlayerItems.Storage _storage)
	{
		TargetStorage = _storage ?? Player.Current.Items.Storages[0];
		UINewStorage uINewStorage = GUIManager.Instance.OpenWindow<UINewStorage>();
		uINewStorage.Mode = StorageMode.Browsing;
		return uINewStorage;
	}

	public static UINewStorage GetItem(Item _item, Action _onSelected, Action _onCanceled = null, Func<ItemData, int> _itemLimiter = null, Func<Item, Item> _priceCalculator = null, Func<ItemData, Item, int> _loadedCount = null)
	{
		TargetStorage = Player.Current.Items.GetStorage(_item.id);
		UINewStorage uINewStorage = GUIManager.Instance.OpenWindow<UINewStorage>();
		uINewStorage.Mode = StorageMode.Selecting;
		uINewStorage.loadGoodsWindow.Init(_item, _onSelected, _onCanceled, _itemLimiter, _priceCalculator, _loadedCount);
		return uINewStorage;
	}

	public override void OnOpen()
	{
		storeIcon.sprite = TargetStorage.StorageIcon;
		storeName.text = TargetStorage.StorageName.Text;
		extendButton.gameObject.SetActive(true);
		int value;
		if (!lastFill.TryGetValue(TargetStorage, out value))
		{
			value = TargetStorage.CurrentAmount;
			lastFill[TargetStorage] = value;
		}
		progressBar.SetWithoutAnimation(value, TargetStorage.Size);
		ShowFillAnimation(value, TargetStorage.CurrentAmount);
		ChangeCategory();
		leftButton.onClick.AddListener(delegate
		{
			SwitchStorage(Player.Current.Items.Storages.IndexOf(TargetStorage) - 1);
		});
		rightButton.onClick.AddListener(delegate
		{
			SwitchStorage(Player.Current.Items.Storages.IndexOf(TargetStorage) + 1);
		});
		RefreshStorageSwitchButtons();
		storeIcon.transform.parent.localPosition = ((!leftButton.gameObject.activeSelf) ? new Vector3(-140f, 0f) : new Vector3(140f, 0f));
	}

	private void RefreshStorageSwitchButtons()
	{
		int num = Player.Current.Items.Storages.IndexOf(TargetStorage);
		leftButton.gameObject.SetActive(num > 0);
		rightButton.gameObject.SetActive(num + 1 < Player.Current.Items.Storages.Length);
	}

	public override void OnClose()
	{
		Mode = StorageMode.Browsing;
		items.Clear();
		if (animRoutine != null)
		{
			StopCoroutine(animRoutine);
			animRoutine = null;
		}
		if (TargetStorage != null)
		{
			lastFill[TargetStorage] = TargetStorage.CurrentAmount;
			TargetStorage = null;
		}
		leftButton.onClick.RemoveAllListeners();
		rightButton.onClick.RemoveAllListeners();
	}

	public void ShowFillAnimation(int _from, int _to)
	{
		if (_from != _to)
		{
			this.StartCoroutine(FillAnimationRoutine(_from, _to, Mathf.Min((float)Mathf.Abs(_to - _from) * 0.2f, 2f)), ref animRoutine);
		}
	}

	private IEnumerator FillAnimationRoutine(int _from, int _to, float _length = 2f)
	{
		float time = 0f;
		int size = TargetStorage.Size;
		while (time < _length)
		{
			progressBar.SetWithoutAnimation(Mathf.RoundToInt(Easing.easeInOutCirc(_from, _to, time / _length)), size);
			time += Time.deltaTime;
			yield return null;
		}
		animRoutine = null;
	}

	public void ShowUpdateAnimation(int _from, int _to)
	{
		this.StartCoroutine(UpdateAnimationRoutine(_from, _to), ref animRoutine);
	}

	private IEnumerator UpdateAnimationRoutine(int _from, int _to, float _length = 3f)
	{
		float time = 0f;
		int currentCount = TargetStorage.CurrentAmount;
		while (time < _length)
		{
			progressBar.SetWithoutAnimation(currentCount, Mathf.RoundToInt(Easing.easeInOutCirc(_from, _to, time / _length)));
			time += Time.deltaTime;
			yield return null;
		}
		animRoutine = null;
	}

	private void OnEnable()
	{
		TabItem.onClick = (Action<int>)Delegate.Combine(TabItem.onClick, new Action<int>(OnTabClick));
	}

	private new void OnDisable()
	{
		TabItem.onClick = (Action<int>)Delegate.Remove(TabItem.onClick, new Action<int>(OnTabClick));
	}
}

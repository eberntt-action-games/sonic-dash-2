using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Tools;
using UnityEngine;

[ExecuteInEditMode]
public class AreaManager : AreaInfoController
{
	public static AreaManager instance;

	[SerializeField]
	private int maxID = -1;

	[SerializeField]
	private List<Area> allAreas = new List<Area>();

	[SerializeField]
	private List<Area> areas = new List<Area>();

	[SerializeField]
	private Area[] areasOrdered = new Area[0];

	[SerializeField]
	private List<Area> blockers = new List<Area>();

	[NonSerialized]
	public List<Area> AreasUnlocked;

	[NonSerialized]
	public int UnlockedByDefaultCount;

	private Area selectedArea;

	public string[] Groups = new string[1] { "Default" };

	public AreaInfoController CustomController;

	private static AreaInfoController controller;

	public static Action OnActivate;

	public int MaxID
	{
		get
		{
			return maxID;
		}
	}

	public List<Area> Areas
	{
		get
		{
			return areas;
		}
	}

	public List<Area> Blockers
	{
		get
		{
			return blockers;
		}
	}

	public List<Area> AllAreas
	{
		get
		{
			return allAreas;
		}
	}

	public List<Area> AreasInProgress
	{
		get
		{
			return AllAreas.FindAll((Area x) => x.UnlockFinishTime > 0);
		}
	}

	public Area this[int _index]
	{
		get
		{
			if (areasOrdered.IsInRange(_index))
			{
				return areasOrdered[_index];
			}
			return null;
		}
	}

	public static AreaInfoController Controller
	{
		get
		{
			if (controller == null)
			{
				controller = instance.CustomController ?? instance;
			}
			return controller;
		}
		private set
		{
			controller = value;
		}
	}

	public static event Action OnAreasApplied;

	public int GetFreeID()
	{
		return ++maxID;
	}

	public static Area GetArea(int _index)
	{
		return instance[_index];
	}

	public static bool GetAvailable(int _index)
	{
		Area area = instance[_index];
		return area != null && area.Unlocked && area.Mode == Area.AreaMode.Normal;
	}

	public static bool GetUnlocked(int _index)
	{
		Area area = instance[_index];
		return area == null || area.Unlocked;
	}

	private void Awake()
	{
		instance = this;
		AreasUnlocked = new List<Area>(AllAreas.Count);
		GameCamera.OnEmptyClick += OnEmptyClick;
		UnlockedByDefaultCount = 0;
		foreach (Area area in Areas)
		{
			if (area.UnlockedByDefault)
			{
				UnlockedByDefaultCount++;
			}
		}
		Controller = CustomController ?? this;
	}

	private void OnDestroy()
	{
		GameCamera.OnEmptyClick -= OnEmptyClick;
	}

	public void Apply()
	{
		foreach (Area area in Areas)
		{
			area.Set(area.Unlocked || area.UnlockedByDefault, false);
		}
		foreach (Area blocker in Blockers)
		{
			blocker.Set(blocker.Unlocked || blocker.UnlockedByDefault, false);
		}
		foreach (Area allArea in AllAreas)
		{
			allArea.Apply(false);
		}
		if (AreaManager.OnAreasApplied != null)
		{
			AreaManager.OnAreasApplied();
		}
	}

	public override bool GetAreaUnlockable(Area _area)
	{
		if (Player.Current.level < _area.Level)
		{
			string pText = string.Format(Language.Get("Level_needed"), _area.Level);
			SoaringText.instance.Init(pText);
			return false;
		}
		if (Player.Current.Population.Value < _area.Population)
		{
			NeedPeopleMessages.Instance.Show(false);
			return false;
		}
		return true;
	}

	public override List<Item> GetAreaPrice(Area _area, List<Item> _customPrice)
	{
		return _customPrice;
	}

	public override List<Item> GetAreaReward(Area _area, List<Item> _customReward)
	{
		return _customReward;
	}

	public override int GetAreaUnlockTime(Area _area, int _customTime)
	{
		return _customTime;
	}

	public void Activate(int areaIndex)
	{
		if (selectedArea == this[areaIndex])
		{
			if (OnActivate != null)
			{
				OnActivate();
			}
		}
		else
		{
			Select(areaIndex);
		}
	}

	private void Select(int areaIndex)
	{
		if (selectedArea != null)
		{
			Deselect();
		}
		selectedArea = this[areaIndex];
		selectedArea.ToggleHighlight(true);
	}

	private void Deselect()
	{
		if (selectedArea != null)
		{
			selectedArea.ToggleHighlight(false);
			selectedArea = null;
		}
	}

	private void OnEmptyClick()
	{
		if (Player.Active.IsCurrent())
		{
			Deselect();
			Vector3 position = GameCamera.instance.ScreenPointToNavCoord();
			int num = MapSimple.Instance.AreaGet(position);
			Area area = this[num];
			if (area != null && area.IsClickable)
			{
				Activate(num);
				OnAreaSelect(area);
			}
		}
	}

	internal void OnAreaSelect(Area area)
	{
		if (area.UnlockFinishTime > 0)
		{
			if (!area.DoUnlock())
			{
				GUIManager.Instance.GetWindow<UIProgressInterface>().Open(area.UnlockFinishTime, area.UnlockTime, Language.Get("area"), delegate
				{
					area.SpeedUp();
					WindowBase.Close<UIProduceInterface>();
				}, () => (!IsFirstArea()) ? GamePricing.SpeedUpPrice(area.UnlockFinishTime) : 0);
			}
			return;
		}
		Item item = area.Price.Find((Item it) => it.Category != ItemCategory.Currency && (int)it.Count > Player.Current.Items.ItemCount(it.id));
		if (item != null)
		{
			UIDialog.Show(Language.Get("extend_farm"), new UIDialog.Label("buy_area_question".Localize()), new UIDialog.ItemListBuy(area.Price), new UIDialog.VideoButton(new Item(item.id, 1)), new UIDialog.ButtonConfirm(delegate
			{
				area.DoUnlock();
			}));
		}
		else
		{
			UIDialog.Show(Language.Get("extend_farm"), new UIDialog.Label("buy_area_question".Localize()), new UIDialog.ItemListBuy(area.Price), new UIDialog.ButtonConfirm(delegate
			{
				area.DoUnlock();
			}));
		}
	}

	public bool IsFirstArea()
	{
		return !Areas.Contains((Area x) => x.Unlocked && !x.UnlockedByDefault) && !Areas.Contains((Area x) => x.UnlockFinishTime > 0 && x.UnlockFinishTime < Clocks.time);
	}

	public static Area FindArea(Vector3 _position)
	{
		return instance[MapSimple.Instance.AreaGet(_position)];
	}
}

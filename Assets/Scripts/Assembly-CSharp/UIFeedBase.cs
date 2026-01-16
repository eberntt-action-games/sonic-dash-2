using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using JetBrains.Annotations;
using Pathfinding;
using Pathfinding.Util;
using UnityEngine;
using UnityEngine.UI;

public abstract class UIFeedBase : WindowBase, ITargetedWindow
{
	[Serializable]
	private class CustomEntityIcon
	{
		public EntityData Entity;

		public Sprite Icon;

		public CustomEntityIcon(EntityData _entity, Sprite _icon)
		{
			Entity = _entity;
			Icon = _icon;
		}
	}

	public enum ItemCount
	{
		One = 1,
		Two = 2
	}

	protected class FeedUIResult
	{
		[CanBeNull]
		public Sprite HarvestSprite;

		[CanBeNull]
		public List<ItemCraftData> Receipes;

		[CanBeNull]
		public ComponentJobQueueData[] ProgressbarTargets;

		public bool AutoClose = true;
	}

	[SerializeField]
	protected GroupLayoutPool RecieptItems;

	[SerializeField]
	private GameObject smallBgGameObject;

	[SerializeField]
	private Animator arrowAnimation;

	[SerializeField]
	[Tooltip("Бабл, отображающий над сущностями, добавлеными в очередь на докупку")]
	private IconBubble loadBubble;

	public float animDelay = 8f;

	public bool CollectInTap;

	public bool MoveCamera;

	public bool AutoZoomIn;

	public LineRenderer LineDrawer;

	private const int SwipeCountBeforeZoom = 3;

	private const int SwipeLineMaxEntities = 5;

	[SerializeField]
	private List<CustomEntityIcon> customIcons = new List<CustomEntityIcon>();

	public static UIFeedBase CurrentFeedWindow;

	protected EntityBase[] targets;

	[CanBeNull]
	protected List<EntityBase> startQueue;

	protected List<EntityBase> CollectedItem = new List<EntityBase>();

	protected bool IsDragging;

	private int swiped;

	protected float lastZoom = -1f;

	private EntityBase _openTarget;

	private float originalZoom;

	public bool IsCollected { get; set; }

	public GroupLayoutPool getRecieptItems
	{
		get
		{
			return RecieptItems;
		}
	}

	protected ComponentJobQueueData[] targetJobs { get; private set; }

	protected ComponentJobQueueData targetJob
	{
		get
		{
			if (targetJobs == null || targetJobs.Length == 0)
			{
				return null;
			}
			return targetJobs[0];
		}
	}

	protected EntityBase target
	{
		get
		{
			if (targets == null || targets.Length == 0)
			{
				return null;
			}
			return targets[0];
		}
		set
		{
			targets = new EntityBase[1] { value };
		}
	}

	protected void SetAxis(bool vertical)
	{
		RecieptItems.GetComponent<GridLayoutGroup>().startAxis = (vertical ? GridLayoutGroup.Axis.Vertical : GridLayoutGroup.Axis.Horizontal);
	}

	protected Sprite GetSawingIcon(EntityBase _entity)
	{
		CustomEntityIcon customEntityIcon = customIcons.Find((CustomEntityIcon t) => t.Entity == _entity.EntityData);
		return (customEntityIcon == null) ? null : customEntityIcon.Icon;
	}

	public static GameObject GetItemObject([CanBeNull] ItemData _item, bool _returnFirstIfNotFound = false)
	{
		if (CurrentFeedWindow == null)
		{
			return null;
		}
		GroupLayoutPool recieptItems = CurrentFeedWindow.RecieptItems;
		int num = ((!(_item != null)) ? (-1) : _item.id);
		GameObject gameObject = null;
		int num2 = 0;
		while (true)
		{
			LayoutElement element = recieptItems.getElement(num2++);
			if (element == null)
			{
				break;
			}
			if (gameObject == null)
			{
				gameObject = element.gameObject;
			}
			DragItemPrefab component = element.GetComponent<DragItemPrefab>();
			if (component.ItemId == num)
			{
				return element.gameObject;
			}
		}
		return (!_returnFirstIfNotFound) ? null : gameObject;
	}

	protected virtual void HidePanelAndItems()
	{
		HidePanel();
		arrowAnimation.gameObject.SetActive(false);
		DragItemPrefab[] componentsInChildren = GetComponentsInChildren<DragItemPrefab>();
		DragItemPrefab[] array = componentsInChildren;
		foreach (DragItemPrefab dragItemPrefab in array)
		{
			if (!dragItemPrefab.isDrug)
			{
				dragItemPrefab.gameObject.SetActive(false);
			}
			else
			{
				dragItemPrefab.ActiveBG(false);
			}
		}
	}

	protected void ShowPanel()
	{
		HidePanel();
		arrowAnimation.gameObject.SetActive(true);
		StartAnim();
		smallBgGameObject.SetActive(true);
	}

	protected void HidePanel()
	{
		smallBgGameObject.SetActive(false);
	}

	protected abstract bool DragHandle([NotNull] GameObject _mouseObject, int _reciepeId);

	protected bool IsInCollectedItem(EntityBase entity)
	{
		return CollectedItem.Contains(entity);
	}

	protected void AddInCollectedItem(EntityBase addedEntity)
	{
		CollectedItem.AddOnce(addedEntity);
		IsCollected = true;
	}

	protected virtual void ReciepeDragStart(int _reciepeId)
	{
		IsDragging = true;
		swiped = 0;
		CollectedItem.Clear();
		if (base.gameObject.activeSelf)
		{
			StartCoroutine(DragHandlerRoutine(_reciepeId));
		}
	}

	protected virtual bool UseMultiraycast()
	{
		return false;
	}

	private void Swiped()
	{
		swiped++;
	}

	private IEnumerator DragHandlerRoutine(int _reciepeId)
	{
		while (Input.GetMouseButton(0))
		{
			if (UseMultiraycast())
			{
				GameObject[] screenPointObjects = GameCamera.instance.GetScreenPointObjects();
				for (int num = screenPointObjects.Length - 1; num >= 0; num--)
				{
					if (DragHandle(screenPointObjects[num], _reciepeId))
					{
						Swiped();
					}
				}
			}
			else
			{
				GameObject screenPointObject = GameCamera.instance.GetScreenPointObject();
				if (screenPointObject != null && DragHandle(screenPointObject, _reciepeId))
				{
					Swiped();
				}
			}
			yield return null;
		}
	}

	protected virtual void ReciepeDragEnd(int _receipeId, bool _isCanceled)
	{
		IsDragging = false;
		if (lastZoom >= 0f)
		{
			GameCamera.instance.Zoom(lastZoom);
			lastZoom = -1f;
		}
		if (startQueue != null)
		{
			StartQueueJobStart(_receipeId);
			StartQueueClear();
		}
		if (IsCollected)
		{
			Close();
		}
	}

	protected void StartQueueAdd(EntityBase _prod, Sprite _icon)
	{
		if (startQueue == null)
		{
			startQueue = new List<EntityBase>();
		}
		if (!startQueue.Contains(_prod))
		{
			startQueue.Add(_prod);
			if (!(loadBubble == null))
			{
				IconBubble iconBubble = (IconBubble)Bubbles.BPrefab(loadBubble.gameObject);
				iconBubble.Set(_icon, null);
				Bubbles.ShowCustom(_prod.BubbleNode, "start", 2f, iconBubble);
			}
		}
	}

	protected void StartQueueClear()
	{
		if (startQueue == null)
		{
			return;
		}
		if (loadBubble != null)
		{
			foreach (EntityBase item in startQueue)
			{
				Bubbles.Hide(item.BubbleNode, "start");
			}
		}
		startQueue = null;
	}

	protected void StartQueueJobStart(int _recipeId)
	{
		if (startQueue == null)
		{
			return;
		}
		List<EntityBase> queue = startQueue;
		List<Item> list = new List<Item>(4);
		foreach (EntityBase item in queue)
		{
			ComponentJobQueueData data = item.GetData<ComponentJobQueueData>();
			PlayerItems.AddItemsToListWithoutDuplicates(data.Settings.GetRecipe(_recipeId).Components, list);
		}
		Payment.Pay(list, StatisticTag.RECIPE, delegate
		{
			foreach (EntityBase item2 in queue)
			{
				ComponentJobQueueData data2 = item2.GetData<ComponentJobQueueData>();
				item2.GetData<ComponentJobQueueData>().AddJob(data2.Settings.GetRecipe(_recipeId));
			}
		}, null, queue[0].ViewGameObject);
	}

	public static Vector3[] GetPosition(ItemCount count)
	{
		if (count == ItemCount.One)
		{
			return new Vector3[1]
			{
				new Vector3(45f, 5f, 0f)
			};
		}
		return new Vector3[2]
		{
			new Vector3(40f, 45f, 0f),
			new Vector3(0f, -60f, 0f)
		};
	}

	protected virtual void SetTargets(EntityBase _entity)
	{
		target = _entity;
	}

	public virtual void Init(EntityBase _entity)
	{
		Unsubscribe();
		targets = null;
		targetJobs = null;
		if (_entity == null)
		{
			Close();
			return;
		}
		SetTargets(_entity);
		if (targets == null)
		{
			Close();
			return;
		}
		targetJobs = new ComponentJobQueueData[targets.Length];
		for (int num = targets.Length - 1; num >= 0; num--)
		{
			targetJobs[num] = targets[num].GetData<ComponentJobQueueData>();
		}
		ComponentJobQueueData[] array = targetJobs;
		foreach (ComponentJobQueueData componentJobQueueData in array)
		{
			if (componentJobQueueData != null)
			{
				componentJobQueueData.OnProduceBegin += OnProduceBegin;
				componentJobQueueData.OnProduceFinish += OnProduceEnd;
			}
		}
		UpdateUI();
		AfterInit();
		bool flag = targetJob != null && targetJob.GotDrop();
		if (CollectInTap)
		{
			EntityProducer entityProducer = target as EntityProducer;
			if (entityProducer != null)
			{
				entityProducer.TryCollect();
				Close();
				return;
			}
			if (targetJob != null)
			{
				targetJob.ClaimDropAll();
			}
		}
		GameCamera.OnScrollBegin += OnScrollBegin;
		if (LineDrawer == null || targets.Length < 2)
		{
			return;
		}
		List<EntityBase> list = new List<EntityBase>(targets.Length);
		ComponentJobQueueData[] array2 = targetJobs;
		foreach (ComponentJobQueueData componentJobQueueData2 in array2)
		{
			if (flag && componentJobQueueData2.GotDrop())
			{
				list.Add(componentJobQueueData2.Entity);
			}
			else if (!flag && !componentJobQueueData2.GotJob())
			{
				list.Add(componentJobQueueData2.Entity);
			}
		}
		if (list.Count == 0)
		{
			Close();
		}
		else
		{
			if (list.Count < 2)
			{
				return;
			}
			List<EntityBase> list2 = new List<EntityBase>(list.Count);
			list2.Add(target);
			list.Remove(target);
			EntityBase entityBase = null;
			while (true)
			{
				EntityBase entityBase2 = list2.Last();
				Vector3 viewObjectWorldPosition = entityBase2.ViewObjectWorldPosition;
				float num2 = float.MaxValue;
				Vector3 lhs = ((!(entityBase != null)) ? Vector3.zero : (entityBase.ViewObjectWorldPosition - viewObjectWorldPosition).normalized);
				EntityBase entityBase3 = null;
				foreach (EntityBase item in list)
				{
					Vector3 vector = item.ViewObjectWorldPosition - viewObjectWorldPosition;
					float magnitude = vector.magnitude;
					float num3 = magnitude + ((!(entityBase != null)) ? 0f : (Vector3.Dot(lhs, vector / magnitude) * 25f));
					if (num3 < num2)
					{
						entityBase3 = item;
						num2 = num3;
					}
				}
				if (entityBase3 == null)
				{
					break;
				}
				entityBase = entityBase2;
				list.Remove(entityBase3);
				list2.Add(entityBase3);
			}
			float num4 = 400f * GameCamera.instance.zoom;
			Vector3 viewObjectWorldPosition2 = list2.First().ViewObjectWorldPosition;
			int num5 = 0;
			List<Vector3> list3 = new List<Vector3>(list2.Count);
			foreach (EntityBase item2 in list2)
			{
				Vector3 viewObjectWorldPosition3 = item2.ViewObjectWorldPosition;
				if ((viewObjectWorldPosition3 - viewObjectWorldPosition2).sqrMagnitude < num4 && num5 < 5)
				{
					list3.Add(viewObjectWorldPosition3);
					if (++num5 >= 5)
					{
						break;
					}
				}
			}
			list3 = SmoothBezier(list3);
			Vector3 vector2 = Camera.main.transform.forward * 2f;
			int num6 = 0;
			LineDrawer.SetVertexCount(list3.Count);
			for (int k = 0; k < list3.Count; k++)
			{
				LineDrawer.SetPosition(num6++, list3[k] - vector2);
			}
			LineDrawer.enabled = true;
			base.gameObject.SetActive(true);
			StartCoroutine("DrawerShow");
		}
	}

	public static List<Vector3> SmoothBezier(List<Vector3> _path, float _bezierTangentLength = 0.5f, int _subdivisions = 3)
	{
		if (_path.Count <= 2)
		{
			return _path;
		}
		if (_subdivisions < 0)
		{
			_subdivisions = 0;
		}
		int num = 1 << _subdivisions;
		List<Vector3> list = ListPool<Vector3>.Claim();
		for (int i = 0; i < _path.Count - 1; i++)
		{
			Vector3 vector = ((i != 0) ? (_path[i + 1] - _path[i - 1]) : (_path[i + 1] - _path[i]));
			Vector3 vector2 = ((i < _path.Count - 2) ? (_path[i] - _path[i + 2]) : (_path[i] - _path[i + 1]));
			vector *= _bezierTangentLength;
			vector2 *= _bezierTangentLength;
			Vector3 vector3 = _path[i];
			Vector3 p = vector3 + vector;
			Vector3 vector4 = _path[i + 1];
			Vector3 p2 = vector4 + vector2;
			for (int j = 0; j < num; j++)
			{
				list.Add(AstarMath.CubicBezier(vector3, p, p2, vector4, (float)j / (float)num));
			}
		}
		list.Add(_path[_path.Count - 1]);
		return list;
	}

	private IEnumerator DrawerShow()
	{
		Material mat = LineDrawer.material;
		mat.mainTextureScale = Vector2.zero;
		mat.mainTextureOffset = Vector2.zero;
		yield return new WaitForSeconds(0.2f);
		while (true)
		{
			float time = 0.001f;
			while (time < 1f)
			{
				time = Mathf.Min(1f, time + Time.deltaTime * 0.5f);
				mat.mainTextureScale = new Vector2(1f / time, 1f);
				yield return null;
			}
			time = 1f;
			while (time > 0f)
			{
				time = Mathf.Max(0f, time - Time.deltaTime * 1.5f);
				mat.mainTextureScale = new Vector2(time, 1f);
				yield return null;
			}
		}
	}

	private void OnScrollBegin()
	{
		if (!base.Settings.IsManualCloseOnly())
		{
			Close();
		}
	}

	protected virtual void AfterInit()
	{
	}

	protected virtual void OnProduceBegin(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		CollectedItem.Clear();
	}

	protected virtual void OnProduceEnd(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		CollectedItem.Clear();
	}

	protected virtual void UpdateUI(bool _noclose = false)
	{
		RecieptItems.Clear();
		FeedUIResult _info = new FeedUIResult();
		SetUIInfo(ref _info);
		if (_info.HarvestSprite != null)
		{
			InitBasket(_info.HarvestSprite);
		}
		if (_info.Receipes != null)
		{
			InitReciept(_info.Receipes);
		}
		if (!_noclose && _info.HarvestSprite == null && _info.Receipes == null)
		{
			Close();
		}
		if (_info.ProgressbarTargets != null)
		{
			UIProgressInterface element = GUIElement<WindowBase>.GetElement<UIProgressInterface>();
			if (base.IsOpened)
			{
				WindowSettings windowSettings = element.Settings;
				element.Settings = windowSettings | WindowSettings.Popup | WindowSettings.Secondary;
				element.Open(_info.ProgressbarTargets);
				element.Settings = windowSettings;
			}
			else
			{
				element.Open(_info.ProgressbarTargets);
			}
		}
	}

	protected abstract void SetUIInfo(ref FeedUIResult _info);

	protected virtual void InitReciept(List<ItemCraftData> _reciept)
	{
		getRecieptItems.Clear();
		SetAxis(_reciept.Count > 2);
		int num = -1;
		foreach (ItemCraftData item in _reciept)
		{
			DragItemPrefab component = RecieptItems.getElement(++num, true).GetComponent<DragItemPrefab>();
			Sprite sawingIcon = GetSawingIcon(target);
			if (item.Components.Count > 0 && _reciept.Count == 1)
			{
				Sprite sprite = ((item.Components.Count <= 0) ? item.Item.Data.icon : item.Components[0].Data.icon);
				int num2 = ((item.Components.Count <= 0) ? item.Item.id : item.Components[0].id);
				component.Init(sawingIcon ?? sprite, target.EntityData.Category, Player.Current.Items.ItemCount(num2), num2);
			}
			else
			{
				Sprite icon = item.Item.Data.icon;
				int id = item.Item.id;
				component.Init(sawingIcon ?? icon, target.EntityData.Category, Player.Current.Items.ItemCount(id), id);
			}
		}
		EntityCategory category = target.EntityData.Category;
		if (category == EntityCategory.Factory)
		{
			UIEventManager.OnProducerDragStart.Execute(target);
		}
	}

	protected virtual void InitBasket(Sprite _spr)
	{
		DragItemPrefab component = RecieptItems.getElement(0, true).GetComponent<DragItemPrefab>();
		EntityCategory category = target.EntityData.Category;
		component.Init(_spr, category);
	}

	private void Unsubscribe()
	{
		if (targets == null || targetJobs == null)
		{
			return;
		}
		ComponentJobQueueData[] array = targetJobs;
		foreach (ComponentJobQueueData componentJobQueueData in array)
		{
			if (componentJobQueueData != null)
			{
				componentJobQueueData.OnProduceBegin -= OnProduceBegin;
				componentJobQueueData.OnProduceFinish -= OnProduceEnd;
			}
		}
	}

	public override bool Open(EntityBase _entity)
	{
		_openTarget = _entity;
		if (!GotEnableReceipe(_entity))
		{
			return false;
		}
		return Open();
	}

	private static bool GotEnableReceipe(EntityBase _entity)
	{
		ItemCraftData itemCraftData = null;
		List<ItemCraftData> list = null;
		switch (_entity.EntityData.Category)
		{
		case EntityCategory.Factory:
		case EntityCategory.Animal:
			list = _entity.GetData<ComponentJobQueueData>().Settings.RecipeList;
			itemCraftData = list.First();
			foreach (ItemCraftData item in list)
			{
				if (itemCraftData.Level > item.Level)
				{
					itemCraftData = item;
				}
			}
			break;
		case EntityCategory.Yard:
			list = (_entity as EntityYard).UnitType.GetSettings<ComponentJobQueueSettings>().RecipeList;
			itemCraftData = list.First();
			foreach (ItemCraftData item2 in list)
			{
				if (itemCraftData.Level > item2.Level)
				{
					itemCraftData = item2;
				}
			}
			break;
		}
		if (itemCraftData != null && itemCraftData.Level > Player.Current.level)
		{
			SoaringText.instance.Init(itemCraftData.Level, 0f);
			return false;
		}
		return true;
	}

	public override void OnOpen()
	{
		IsCollected = false;
		CurrentFeedWindow = this;
		Init(_openTarget);
		UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Remove(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
		UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Combine(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Combine(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
		if (AutoZoomIn)
		{
			originalZoom = GameCamera.instance.zoom;
			GameCamera.instance.Zoom(GameCamera.ZoomLevel.Close);
		}
	}

	private void RefreshUI()
	{
		UpdateUI();
	}

	public override void OnClose()
	{
		if (LineDrawer != null)
		{
			LineDrawer.enabled = false;
			StopCoroutine("DrawerShow");
		}
		DragItemPrefab[] componentsInChildren = GetComponentsInChildren<DragItemPrefab>();
		DragItemPrefab[] array = componentsInChildren;
		foreach (DragItemPrefab dragItemPrefab in array)
		{
			if (!dragItemPrefab.isDrug)
			{
				dragItemPrefab.gameObject.SetActive(false);
			}
			else
			{
				dragItemPrefab.OnEndDrag(null);
			}
		}
		GUIElement<WindowBase>.GetElement<UIProgressInterface>().Close();
		CurrentFeedWindow = null;
		GameCamera.OnScrollBegin -= OnScrollBegin;
		UIEventManager.onReciepeDragStart = (UIEventManager.ReciepeDragOverAct)Delegate.Remove(UIEventManager.onReciepeDragStart, new UIEventManager.ReciepeDragOverAct(ReciepeDragStart));
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(ReciepeDragEnd));
		StartQueueClear();
		Unsubscribe();
		if (AutoZoomIn)
		{
			GameCamera.instance.Zoom(originalZoom);
		}
		HidePanel();
	}

	protected void StartAnim()
	{
		if (!(arrowAnimation == null))
		{
			arrowAnimation.CrossFade("Start", 0f);
			StopAllCoroutines();
			base.gameObject.SetActive(true);
			StartCoroutine(UpdateAnimation());
		}
	}

	private IEnumerator UpdateAnimation()
	{
		while (true)
		{
			yield return new WaitForSeconds(animDelay);
			arrowAnimation.CrossFade("Start", 0f);
		}
	}

	public EntityBase[] GetTargets()
	{
		return targets;
	}
}

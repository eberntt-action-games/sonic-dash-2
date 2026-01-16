using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace Foranj.SDK.GUI
{
	[RequireComponent(typeof(Canvas))]
	public class GUIManager : MonoBehaviour
	{
		[Serializable]
		public abstract class GUILink
		{
			[TypeSerialisedFilter(typeof(WindowBase), false)]
			public TypeSerialized Type;

			public abstract bool IsMatched(EntityBase _entity);

			public bool AssignWindow(EntityBase _entity)
			{
				if (!IsMatched(_entity))
				{
					return false;
				}
				ComponentMapObjectData data = _entity.GetData<ComponentMapObjectData>();
				if (data != null)
				{
					data.OnSelectSecond += delegate(bool _b)
					{
						if (_b && !(Instance == null))
						{
							Instance.GetWindow(Type).Open(_entity);
						}
					};
				}
				return true;
			}

			public bool OpenWindow(EntityBase _entity, out bool _isOpened)
			{
				if (!IsMatched(_entity))
				{
					_isOpened = false;
					return false;
				}
				_isOpened = Instance.GetWindow(Type).Open(_entity);
				return true;
			}
		}

		[Serializable]
		public class CategoryLink : GUILink
		{
			public EntityCategory Category;

			public override bool IsMatched(EntityBase _entity)
			{
				return _entity.EntityData.Category == Category;
			}
		}

		[Serializable]
		public class EntityLink : GUILink
		{
			public EntityData Entity;

			public override bool IsMatched(EntityBase _entity)
			{
				return _entity.EntityData == Entity;
			}
		}

		[Serializable]
		private class AdministrationLink : GUILink
		{
			[DatabaseEntryFilter("Administration")]
			public EntityData Entity;

			public override bool IsMatched(EntityBase _entity)
			{
				return _entity.EntityData == Entity;
			}
		}

		[Serializable]
		public class BehaviourLink : GUILink
		{
			[TypeSerialisedFilter(typeof(EntityBase), false)]
			public TypeSerialized Behaviour;

			public override bool IsMatched(EntityBase _entity)
			{
				return Behaviour.Type.IsInstanceOfType(_entity);
			}
		}

		private struct QueueElem
		{
			public Action Act;

			public bool IgnoreDrag;

			public bool IgnorePopup;

			public bool IgnoreRestrictions;

			public QueueElem(Action _act, bool _ignoreDrag = false, bool _ignorePopup = false, bool _ignoreRestrictions = false)
			{
				Act = _act;
				IgnoreDrag = _ignoreDrag;
				IgnorePopup = _ignorePopup;
				IgnoreRestrictions = _ignoreRestrictions;
			}
		}

		public enum SpriteMode
		{
			Normal = 0,
			Additive = 1
		}

		[SerializeField]
		[Tooltip("Связые окна с категориями")]
		private CategoryLink[] CategoryLinks;

		[SerializeField]
		[Tooltip("Связые окна с поведением")]
		private BehaviourLink[] BehaviourLinks;

		[SerializeField]
		[Tooltip("Связые окна с объектами")]
		private EntityLink[] EntityLinks;

		private List<QueueElem> windowOpen = new List<QueueElem>();

		private Coroutine checkerRoutine;

		public static GUIManager Instance { get; private set; }

		public static Canvas Canvas { get; private set; }

		public static event Action<WindowBase> OnWindowOpened
		{
			add
			{
				GUIElement<WindowBase>.OnOpened += value;
			}
			remove
			{
				GUIElement<WindowBase>.OnOpened -= value;
			}
		}

		public static event Action<WindowBase> OnWindowClosed
		{
			add
			{
				GUIElement<WindowBase>.OnClosed += value;
			}
			remove
			{
				GUIElement<WindowBase>.OnClosed -= value;
			}
		}

		public static event Action CloseAllWindowsEvent;

		protected virtual void Awake()
		{
			if (Instance == null)
			{
				Instance = this;
				StartCoroutine(Init());
			}
		}

		protected virtual IEnumerator Init()
		{
			Canvas = GetComponent<Canvas>();
			Canvas.enabled = false;
			GUIElement<WindowBase>.InitElements(this);
			GUIElement<MenuBase>.InitElements(this);
			GUIElement<ScreenBase>.InitElements(this);
			yield return new WaitForSeconds(0.1f);
			Canvas.enabled = true;
		}

		private void OnEnable()
		{
			EntityBase.OnEntityCreate += OnEntityCreate;
			TableItem.OnClick += ItemClick;
			Player.OnBeforeLoad += OnLoad;
			FarmBarnAnimator.OnClick += AnimatorClick;
		}

		private void OnDisable()
		{
			EntityBase.OnEntityCreate -= OnEntityCreate;
			TableItem.OnClick -= ItemClick;
			FarmBarnAnimator.OnClick -= AnimatorClick;
			Player.OnBeforeLoad -= OnLoad;
		}

		private void OnLoad(Player _player, bool _b)
		{
			if (!_b && _player.IsCurrent())
			{
				CloseAllWindows(true);
			}
		}

		private void AssignWindow(ComponentMapObjectData _data, Type _windowType)
		{
			_data.OnSelectSecond += delegate(bool _b)
			{
				if (_b)
				{
					WindowBase window = GetWindow(_windowType);
					if (window != null)
					{
						window.Open(_data.Entity);
					}
				}
			};
		}

		private void OnEntityCreate(EntityBase _entity)
		{
			if (!_entity.Player.IsCurrent())
			{
				return;
			}
			BehaviourLink[] behaviourLinks = BehaviourLinks;
			foreach (BehaviourLink behaviourLink in behaviourLinks)
			{
				if (behaviourLink.AssignWindow(_entity))
				{
					return;
				}
			}
			EntityLink[] entityLinks = EntityLinks;
			foreach (EntityLink entityLink in entityLinks)
			{
				if (entityLink.AssignWindow(_entity))
				{
					return;
				}
			}
			CategoryLink[] categoryLinks = CategoryLinks;
			foreach (CategoryLink categoryLink in categoryLinks)
			{
				if (categoryLink.AssignWindow(_entity))
				{
					break;
				}
			}
		}

		public TWindowBase GetWindow<TWindowBase>() where TWindowBase : WindowBase
		{
			return GUIElement<WindowBase>.GetElement<TWindowBase>();
		}

		public WindowBase GetWindow(Type _windowType)
		{
			return GUIElement<WindowBase>.GetElement(_windowType);
		}

		public List<WindowBase> GetWindows(Type _windowType)
		{
			List<WindowBase> list = new List<WindowBase>();
			foreach (WindowBase value in GUIElement<WindowBase>.Existing.Values)
			{
				if (_windowType.IsInstanceOfType(value))
				{
					list.Add(value);
				}
			}
			return list;
		}

		public static bool IsWindowOpened<T>() where T : WindowBase
		{
			List<WindowBase> opened = GUIElement<WindowBase>.Opened;
			for (int num = opened.Count - 1; num >= 0; num--)
			{
				if (opened[num] is T && opened[num].IsOpened)
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsWindowOpened(bool _any, params Type[] _windowTypes)
		{
			List<WindowBase> opened = GUIElement<WindowBase>.Opened;
			byte b = 0;
			for (int num = _windowTypes.Length - 1; num >= 0; num--)
			{
				Type type = _windowTypes[num];
				for (int num2 = opened.Count - 1; num2 >= 0; num2--)
				{
					if (type.IsInstanceOfType(opened[num2]) && opened[num2].IsOpened)
					{
						if (_any)
						{
							return true;
						}
						b++;
						break;
					}
				}
			}
			return b == _windowTypes.Length;
		}

		public static WindowBase GetOpened(params Type[] _windowTypes)
		{
			List<WindowBase> opened = GUIElement<WindowBase>.Opened;
			foreach (Type type in _windowTypes)
			{
				for (int num = opened.Count - 1; num >= 0; num--)
				{
					if (type.IsInstanceOfType(opened[num]) && opened[num].IsOpened)
					{
						return opened[num];
					}
				}
			}
			return null;
		}

		public static T GetOpened<T>() where T : WindowBase
		{
			T window = Instance.GetWindow<T>();
			return (!(window != null) || !window.IsOpened) ? ((T)null) : window;
		}

		public TWindowBase OpenWindow<TWindowBase>() where TWindowBase : WindowBase
		{
			TWindowBase window = GetWindow<TWindowBase>();
			if (window != null)
			{
				window.Open();
			}
			return window;
		}

		public TWindowBase OpenWindow<TWindowBase>(EntityBase _entity) where TWindowBase : WindowBase
		{
			TWindowBase window = GetWindow<TWindowBase>();
			if (window != null)
			{
				window.Open(_entity);
			}
			return window;
		}

		public void CallInQueue(Action _action, bool _ignoreDrag = false, bool _ignorePopup = false, bool _ignoreRestrictions = false)
		{
			windowOpen.Add(new QueueElem(_action.Execute, _ignoreDrag, _ignorePopup, _ignoreRestrictions));
			OnWindowClosed -= CheckQueue;
			OnWindowClosed += CheckQueue;
			Map.instance.onObjectDeselect -= CheckQueue;
			Map.instance.onObjectDeselect += CheckQueue;
			GameCamera.OnUpdateRestrictions -= CheckQueue;
			GameCamera.OnUpdateRestrictions += CheckQueue;
			CheckQueue();
		}

		public TWindowBase OpenWindowQueued<TWindowBase>(bool _ignoreDrag = false, bool _ignorePopup = false, bool _ignoreRestrictions = false) where TWindowBase : WindowBase
		{
			TWindowBase wnd = GetWindow<TWindowBase>();
			CallInQueue(delegate
			{
				wnd.Open();
			}, _ignoreDrag, _ignorePopup, _ignoreRestrictions);
			return wnd;
		}

		public TWindowBase OpenWindowQueued<TWindowBase>(EntityBase _entity, bool _ignoreDrag = false, bool _ignorePopup = false, bool _ignoreRestrictions = false) where TWindowBase : WindowBase
		{
			TWindowBase wnd = GetWindow<TWindowBase>();
			CallInQueue(delegate
			{
				wnd.Open(_entity);
			}, _ignoreDrag, _ignorePopup, _ignoreRestrictions);
			return wnd;
		}

		private void CheckQueue(MapObject _mapObject)
		{
			CheckQueue();
		}

		private void CheckQueue(WindowBase _windowBase)
		{
			CheckQueue();
		}

		private void CheckQueue()
		{
			if (checkerRoutine == null)
			{
				checkerRoutine = StartCoroutine(CheckerRoutine());
			}
		}

		private IEnumerator CheckerRoutine()
		{
			yield return new WaitForSeconds(0.05f);
			if (windowOpen.Count > 0)
			{
				for (int i = 0; i < windowOpen.Count; i++)
				{
					QueueElem queueElem = windowOpen[i];
					if (!AnyWindowsOpened(queueElem.IgnorePopup, queueElem.IgnoreDrag) && (queueElem.IgnoreRestrictions || (GameCamera.GetRestrictions() & GameCamera.Restrictions.UI) <= GameCamera.Restrictions.None))
					{
						windowOpen.RemoveAt(i--);
						queueElem.Act();
					}
				}
			}
			if (windowOpen.Count == 0)
			{
				OnWindowClosed -= CheckQueue;
				Map.instance.onObjectDeselect -= CheckQueue;
				GameCamera.OnUpdateRestrictions -= CheckQueue;
			}
			checkerRoutine = null;
		}

		public void OpenScreen<TScreenBase>() where TScreenBase : ScreenBase
		{
			TScreenBase screen = GetScreen<TScreenBase>();
			if (screen == null)
			{
				return;
			}
			foreach (ScreenBase item in GUIElement<ScreenBase>.Opened)
			{
				if (item != screen)
				{
					item.Close();
				}
			}
			screen.Open();
		}

		public TScreenBase GetScreen<TScreenBase>() where TScreenBase : ScreenBase
		{
			return GUIElement<ScreenBase>.GetElement<TScreenBase>();
		}

		public void CloseAllWindows(bool _forced = false)
		{
			if (GUIManager.CloseAllWindowsEvent != null)
			{
				GUIManager.CloseAllWindowsEvent();
			}
			List<WindowBase> opened = GUIElement<WindowBase>.Opened;
			for (int num = opened.Count - 1; num >= 0; num--)
			{
				WindowBase windowBase = opened.Get(num);
				if (windowBase != null && windowBase.IsOpened && (_forced || !windowBase.Settings.IsManualCloseOnly()))
				{
					windowBase.CloseAll();
				}
			}
			if (opened.Count == 0)
			{
				WindowBackground.Close();
			}
		}

		public bool AnyWindowsOpened(bool _ignorePopups = true, bool _ignoreDrag = false)
		{
			if (GUIElement<MenuBase>.Opened.Count > 0)
			{
				return true;
			}
			if (!_ignoreDrag && Map.instance.currentMode == Map.MapControlMode.Drag)
			{
				return true;
			}
			List<WindowBase> opened = GUIElement<WindowBase>.Opened;
			for (int num = opened.Count - 1; num >= 0; num--)
			{
				WindowBase.WindowSettings settings = opened[num].Settings;
				if ((settings & WindowBase.WindowSettings.Secondary) <= WindowBase.WindowSettings.Normal && (!_ignorePopups || (settings & WindowBase.WindowSettings.Popup) <= WindowBase.WindowSettings.Normal))
				{
					return true;
				}
			}
			return false;
		}

		private void ItemClick(TableItem _tableItem)
		{
			GameCamera.instance.Show(_tableItem.transform.position);
			EntityBase entity = _tableItem.Owner.GetComponent<EntityView>().Entity;
			ComponentMapObjectData data = entity.GetData<ComponentMapObjectData>();
			if (data != null)
			{
				data.OnObjectSelect();
			}
		}

		private void AnimatorClick(FarmBarnAnimator _tableItem)
		{
			GameCamera.instance.Show(_tableItem.transform.position);
			EntityFarm farm = _tableItem.Owner.Farm;
			ComponentMapObjectData data = farm.GetData<ComponentMapObjectData>();
			if (data != null)
			{
				data.OnObjectSelect();
			}
		}

		public static bool OpenEntityInterface(EntityBase _entity)
		{
			BehaviourLink[] behaviourLinks = Instance.BehaviourLinks;
			bool _isOpened;
			foreach (BehaviourLink behaviourLink in behaviourLinks)
			{
				if (behaviourLink.OpenWindow(_entity, out _isOpened))
				{
					return _isOpened;
				}
			}
			EntityLink[] entityLinks = Instance.EntityLinks;
			foreach (EntityLink entityLink in entityLinks)
			{
				if (entityLink.OpenWindow(_entity, out _isOpened))
				{
					return _isOpened;
				}
			}
			CategoryLink[] categoryLinks = Instance.CategoryLinks;
			foreach (CategoryLink categoryLink in categoryLinks)
			{
				if (categoryLink.OpenWindow(_entity, out _isOpened))
				{
					return _isOpened;
				}
			}
			return false;
		}

		public static void ToggleSpriteMode(Image[] sprites, SpriteMode spriteMode)
		{
			if (sprites == null || sprites.Length == 0)
			{
				return;
			}
			if (spriteMode == SpriteMode.Additive)
			{
				for (int num = sprites.Length - 1; num >= 0; num--)
				{
					Image image = sprites[num];
					if (image.material == Materials.Get(MaterialType.UIPostDraw) || image.material == Materials.Get(MaterialType.UIPostDrawAdditive))
					{
						sprites[num].material = Materials.Get(MaterialType.UIPostDrawAdditive);
					}
					else
					{
						sprites[num].material = Materials.Get(MaterialType.UIAdditive);
					}
				}
				return;
			}
			for (int num2 = sprites.Length - 1; num2 >= 0; num2--)
			{
				Image image2 = sprites[num2];
				if (image2.material == Materials.Get(MaterialType.UIPostDraw) || image2.material == Materials.Get(MaterialType.UIPostDrawAdditive))
				{
					sprites[num2].material = Materials.Get(MaterialType.UIPostDraw);
				}
				else
				{
					sprites[num2].material = Materials.Get(MaterialType.UINormal);
				}
			}
		}

		public static void SetupRewardList(Text[] labels, Image[] icons, IList<QuestReward> rewards)
		{
			IEnumerator<QuestReward> enumerator = rewards.GetEnumerator();
			for (int i = 0; i < labels.Length; i++)
			{
				QuestReward questReward = ((!enumerator.MoveNext()) ? null : enumerator.Current);
				bool flag = i < rewards.Count;
				if (flag && questReward.visibility == QuestRewardVisibility.Hidden)
				{
					flag = false;
				}
				labels[i].gameObject.SetActive(flag);
				icons[i].gameObject.SetActive(flag);
				if (flag)
				{
					labels[i].text = questReward.itemCount.ToString();
					icons[i].sprite = DataManager.items[questReward.itemID].icon;
				}
			}
		}

		private void Update()
		{
			if (!Input.anyKeyDown || !Input.GetKeyDown(KeyCode.Escape))
			{
				return;
			}
			bool flag = AnyWindowsOpened();
			CloseAllWindows(true);
			if (flag)
			{
				return;
			}
			if (Player.Active.IsCurrent())
			{
				CloseAllWindows();
				if (!flag)
				{
					QuitWindow.Show(true);
				}
			}
			else
			{
				Players.ReturnHome();
			}
		}
	}
}

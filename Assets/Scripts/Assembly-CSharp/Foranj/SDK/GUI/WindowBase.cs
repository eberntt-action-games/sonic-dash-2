using System;
using Foranj.SDK.Entities;
using UnityEngine;

namespace Foranj.SDK.GUI
{
	public abstract class WindowBase : GUIElement<WindowBase>
	{
		[Flags]
		public enum WindowSettings
		{
			Normal = 0,
			ManualCloseOnly = 1,
			NoCloseallOnOpen = 2,
			HideDarkBack = 4,
			UseTransparentBack = 8,
			Popup = 0x17,
			AllowZoom = 0x10,
			UseVignetteBack = 0x20,
			HideMainUI = 0x40,
			AllowDrag = 0x80,
			Secondary = 0x100,
			CloseByAnyOpen = 0x200
		}

		protected Animation animator;

		public const string HIDE_TRIGGER = "Hide";

		public const string SHOW_TRIGGER = "Show";

		protected const float AnimationTime = 0.01f;

		protected const float OffScreenTime = 0.5f;

		[SerializeField]
		[EnumFlags]
		private WindowSettings settings;

		[NonSerialized]
		[HideInInspector]
		public bool isClosing;

		[NonSerialized]
		[HideInInspector]
		public bool isLoading;

		public WindowSettings Settings
		{
			get
			{
				return settings;
			}
			set
			{
				settings = value;
			}
		}

		public bool IsOpened
		{
			get
			{
				return GUIElement<WindowBase>.Opened.Contains(this);
			}
		}

		public static event Func<WindowBase, bool> CanOpenGlobal;

		public event Func<WindowBase, bool> CanOpen;

		protected sealed override void Initialize()
		{
			animator = GetComponent<Animation>();
		}

		protected virtual void Awake()
		{
		}

		public void Close(bool _forced)
		{
			if (!IsOpened)
			{
				if (base.gameObject.activeSelf)
				{
					base.gameObject.SetActive(false);
				}
			}
			else
			{
				if (!_forced && !TryClose())
				{
					return;
				}
				isClosing = true;
				if (animator != null)
				{
					animator.Play("Hide");
				}
				else
				{
					AnimatorFinish();
				}
				AddClosed();
				WindowBase windowBase = null;
				bool flag = false;
				foreach (WindowBase item in GUIElement<WindowBase>.Opened)
				{
					if (!(item == null))
					{
						if (!flag && item.Settings.IsVignetteBack())
						{
							flag = true;
						}
						if (!item.Settings.IsHideDarkBack())
						{
							windowBase = item;
						}
					}
				}
				if (!flag)
				{
					GUIVignette.Hide();
				}
				if (windowBase == null)
				{
					WindowBackground.Show(false, this);
				}
				else if (!windowBase.Settings.IsHideDarkBack())
				{
					if (windowBase.Settings.IsTransparentBack())
					{
						WindowBackground.ShowTransparent(windowBase);
					}
					else if (!windowBase.Settings.IsVignetteBack())
					{
						WindowBackground.Show(true, windowBase);
					}
				}
				if (Settings.IsHideMainUI())
				{
					UIEventManager.SetUIHidden(false, this);
				}
				OnClose();
				CallClosed();
			}
		}

		public void Close()
		{
			Close(false);
		}

		public void CloseNow()
		{
			Close();
			AnimatorFinish();
		}

		public void CloseAll()
		{
			Close();
		}

		protected virtual bool TryClose()
		{
			return true;
		}

		public virtual void OnClose()
		{
		}

		public static void Close<T>() where T : WindowBase
		{
			T window = GUIManager.Instance.GetWindow<T>();
			window.Close();
		}

		public void AnimatorFinish()
		{
			if (isClosing)
			{
				isClosing = false;
				OnAnimatorFinish();
				if (base.gameObject.activeSelf)
				{
					base.gameObject.SetActive(false);
				}
			}
		}

		protected virtual void OnAnimatorFinish()
		{
		}

		protected virtual void OnDisable()
		{
		}

		public bool Open()
		{
			if (IsOpened || !TryOpen())
			{
				return false;
			}
			if (!this.CanOpen.Execute(this, Extensions.FuncMode.All, true) || !WindowBase.CanOpenGlobal.Execute(this, Extensions.FuncMode.All, true))
			{
				return false;
			}
			if (!Settings.IsNoCloseallOnOpen())
			{
				GUIManager.Instance.CloseAllWindows();
			}
			isClosing = false;
			base.gameObject.SetActive(true);
			if (animator != null)
			{
				animator.Play("Show");
			}
			if (!Settings.IsHideDarkBack())
			{
				if (Settings.IsVignetteBack())
				{
					GUIVignette.Show();
				}
				if (Settings.IsTransparentBack())
				{
					WindowBackground.ShowTransparent(this);
				}
				else if (!Settings.IsVignetteBack())
				{
					WindowBackground.Show(true, this);
				}
			}
			if (Settings.IsHideMainUI())
			{
				UIEventManager.SetUIHidden(true, this);
			}
			AddOpened();
			OnOpen();
			CallOpened();
			return true;
		}

		private void GUIManager_OnAnyOpen(WindowBase obj)
		{
			if (obj != this && (obj.Settings & WindowSettings.Secondary) <= WindowSettings.Normal)
			{
				Close();
				GUIManager.OnWindowOpened -= GUIManager_OnAnyOpen;
			}
		}

		protected void CallShowAnimation()
		{
			if (animator != null)
			{
				animator.Play("Show");
			}
		}

		public virtual bool Open(EntityBase _entity)
		{
			return Open();
		}

		protected virtual bool TryOpen()
		{
			return true;
		}

		public virtual void OnOpen()
		{
		}

		public static T Open<T>() where T : WindowBase
		{
			T window = GUIManager.Instance.GetWindow<T>();
			window.Open();
			return window;
		}

		public static T Open<T>(EntityBase _entity) where T : WindowBase
		{
			T window = GUIManager.Instance.GetWindow<T>();
			window.Open(_entity);
			return window;
		}

		[Obsolete("Use OnOpen instead")]
		public virtual void OnShow()
		{
		}

		[Obsolete("Use OnClose instead")]
		public virtual void OnHide()
		{
		}
	}
}

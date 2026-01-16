using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;
using UnityEngine;

public abstract class TutorialPrefabJobAction : TutorialPrefab, ISerializationCallbackReceiver
{
	protected static TypeSerialized[] WindowsUsed = new TypeSerialized[1] { typeof(UIFeedBase) };

	public ItemData Item;

	[Tooltip("Когда требуется нажать на объект.")]
	public StringLocale TextTap;

	[Tooltip("Когда требуется выполнить действие (сбор, покупка и т.д.)")]
	public StringLocale TextAction;

	[Tooltip("Когда игрок сделал что-то не то (не засадил все грядки, не поставил производство и т.д.)")]
	public StringLocale TextFail;

	[HideInInspector]
	public GameObject SpeakerObject;

	[Header("Misc")]
	public bool UnblockOpenPart;

	[SerializeField]
	[HideInInspector]
	private bool OneIsEnough = true;

	[Tooltip("Со скольки сущностями необходимо взаимодействовать игроку")]
	public int RequiredActions = -1;

	public bool DoNotCloseWindow;

	private List<ComponentJobQueueData> jobs;

	private TutorialStage waitStage;

	private TutorialStage failStage;

	private TutorialStage repeatStageLater;

	private List<EntityBase> inTargets;

	private bool isEpicFail;

	private int requiredTargetCount;

	public static event Action<string> TutorialJobActionFail;

	public static event Action<string, int> TutorialJobActionSuccess;

	private bool IsRightTargeted(WindowBase _wnd)
	{
		ITargetedWindow targetedWindow = _wnd as ITargetedWindow;
		if (targetedWindow == null || targetedWindow.GetTargets().Contains(Owner.Targets))
		{
			return true;
		}
		return false;
	}

	protected virtual bool CheckFailed()
	{
		for (int num = WindowsUsed.Length - 1; num >= 0; num--)
		{
			List<WindowBase> windows = GUIManager.Instance.GetWindows(WindowsUsed[num]);
			foreach (WindowBase item in windows)
			{
				if (!item.IsOpened || !IsRightTargeted(item))
				{
					continue;
				}
				return false;
			}
		}
		return true;
	}

	protected abstract bool CheckComplete(ComponentJobQueueData _job);

	protected abstract void Subscribe(Action _callThis);

	protected abstract void Unsubscribe();

	protected sealed override void OnBegin()
	{
		inTargets = new List<EntityBase>(Owner.Targets);
		FilterTargets();
		requiredTargetCount = ((RequiredActions > 0) ? Mathf.Max(0, Owner.Targets.Count - RequiredActions) : 0);
		if (Owner.Targets.Count <= requiredTargetCount)
		{
			Complete();
			return;
		}
		Subscribe(CheckConditionsNR);
		AddStage<TutorialActionExecute>().Action = delegate
		{
			if (!CheckFailed())
			{
				StateChange(repeatStageLater);
			}
		};
		if (UnblockOpenPart)
		{
			AddStage<TutorialActionExecute>().Action = delegate
			{
				GameCamera.Allow(this, GameCamera.Restrictions.Everything);
			};
		}
		AddDialog(TextTap, !UnblockOpenPart, UITutorialInterface.TutorialPosition.Top, UnblockOpenPart, SpeakerObject);
		AddStage<TutorialActionCameraZoom>().Zoom = GameCamera.ZoomLevel.Close;
		AddStage<TutorialActionExecute>().Action = FollowAll;
		ShowTapArrow();
		TutorialStage repeatStage = LastStage();
		AddPause();
		if (UnblockOpenPart)
		{
			AddStage<TutorialActionExecute>().Action = delegate
			{
				GameCamera.Disallow(this);
			};
		}
		AddDialog(TextAction, true, UITutorialInterface.TutorialPosition.TopRight, false, SpeakerObject);
		repeatStageLater = LastStage();
		AddStage<TutorialActionSelectReceipe>().Data = Item;
		AddStage<TutorialActionArrow>().ArrowMode = TutorialActionArrow.Mode.UI2Entity;
		waitStage = AddStage<TutorialActionPause>();
		AddStage<TutorialActionPause>();
		TutorialActionClearTarget tutorialActionClearTarget = AddStage<TutorialActionClearTarget>();
		tutorialActionClearTarget.ClearUIs = true;
		tutorialActionClearTarget.ClearEntities = true;
		failStage = tutorialActionClearTarget;
		AddStage<TutorialActionArrow>().ArrowMode = TutorialActionArrow.Mode.Hide;
		if (!DoNotCloseWindow)
		{
			AddStage<TutorialActionExecute>().Action = delegate
			{
				List<WindowBase> opened = GUIElement<WindowBase>.Opened;
				int num = WindowsUsed.Length - 1;
				while (num >= 0 && opened.Count != 0)
				{
					Type type = WindowsUsed[num];
					for (int num2 = opened.Count - 1; num2 >= 0; num2--)
					{
						if (type.IsInstanceOfType(opened[num2]) && IsRightTargeted(opened[num2]))
						{
							opened[num2].Close();
						}
					}
					num--;
				}
			};
			StringLocale textFail = TextFail;
			bool hideNextButton = true;
			UITutorialInterface.TutorialPosition position = UITutorialInterface.TutorialPosition.Top;
			GameObject speakerObject = SpeakerObject;
			AddDialog(textFail, hideNextButton, position, false, speakerObject);
		}
		else
		{
			AddDialog(TextFail, true, UITutorialInterface.TutorialPosition.Top, true, SpeakerObject);
		}
		AddStage<TutorialActionExecute>().Action = delegate
		{
			FilterTargets();
			FollowAll();
			StateChange((!isEpicFail) ? repeatStageLater : repeatStage);
		};
		GameCamera.Allow(waitStage, GameCamera.Restrictions.None, inTargets);
		GUIElement<WindowBase>.OnOpened += CheckWindow;
		GUIElement<WindowBase>.OnClosed += CheckWindow;
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Combine(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(OnReciepeDragEnd));
	}

	protected virtual void ShowTapArrow()
	{
		AddStage<TutorialActionArrow>().Set(TutorialActionArrow.Mode.FirstEntity, Vector2.up);
	}

	private void FollowAll()
	{
		List<Transform> list = new List<Transform>(GameCamera.CurrentZoomTargets.Count + 1);
		list.AddRange(GameCamera.CurrentZoomTargets);
		if (Owner.Targets.Count > 0)
		{
			list.Add(Owner.Targets[0].ViewObjectTransform);
		}
		if (list.Count > 0)
		{
			GameCamera.instance.Follow(list);
		}
	}

	private void CheckWindow(WindowBase _windowBase)
	{
		if (WindowsUsed.Contains((TypeSerialized t) => t.Type.IsInstanceOfType(_windowBase)) && IsRightTargeted(_windowBase) && !CheckWindow())
		{
			StateChange(CheckFailed() ? failStage : repeatStageLater);
		}
	}

	private void OnReciepeDragEnd(int _receipeId, bool _isCanceled)
	{
		this.CallTimeout(delegate
		{
			CheckWindow();
		});
	}

	private bool CheckWindow()
	{
		if (currentStage != waitStage || base.IsComplete)
		{
			return false;
		}
		if (!CheckConditions())
		{
			Fail(!CheckFailed());
		}
		return true;
	}

	private void Fail(bool _isEpic)
	{
		FilterTargets();
		if (Owner.Targets.Count <= requiredTargetCount)
		{
			TutorialPrefabJobAction.TutorialJobActionSuccess.Execute(base.instanceName, Owner.Targets.Count);
			Complete();
			return;
		}
		isEpicFail = _isEpic || CheckFailed();
		TutorialPrefabJobAction.TutorialJobActionFail.Execute(base.instanceName);
		if (_isEpic)
		{
			GUIManager.Instance.CloseAllWindows();
		}
		StateChange(failStage);
	}

	protected sealed override void OnEnd()
	{
		UIEventManager.onReciepeDragEnd = (UIEventManager.ReciepeDragEndAct)Delegate.Remove(UIEventManager.onReciepeDragEnd, new UIEventManager.ReciepeDragEndAct(OnReciepeDragEnd));
		GUIElement<WindowBase>.OnOpened -= CheckWindow;
		GUIElement<WindowBase>.OnClosed -= CheckWindow;
		GameCamera.Disallow(this);
		if (waitStage != null)
		{
			GameCamera.Disallow(waitStage);
		}
		UITutorialInterface.Hide(true);
		FloatingGUI.Hide(base.Root);
		RestoreTargets();
		inTargets = null;
		Unsubscribe();
		jobs = null;
		if (!DoNotCloseWindow)
		{
			GUIManager.Instance.CloseAllWindows();
		}
	}

	private void FilterTargets()
	{
		jobs = new List<ComponentJobQueueData>(inTargets.Count);
		Owner.Targets.Clear();
		Owner.Targets.AddRange(inTargets);
		for (int num = inTargets.Count - 1; num >= 0; num--)
		{
			ComponentJobQueueData data = inTargets[num].GetData<ComponentJobQueueData>();
			if (data == null || CheckComplete(data))
			{
				Owner.Targets.RemoveAt(num);
			}
			else
			{
				jobs.Add(data);
			}
		}
	}

	private void RestoreTargets()
	{
		Owner.Targets.Clear();
		Owner.Targets.AddRange(inTargets);
	}

	private void CheckConditionsNR()
	{
		CheckConditions();
	}

	private bool CheckConditions()
	{
		bool flag = false;
		for (int num = jobs.Count - 1; num >= 0; num--)
		{
			if (!CheckComplete(jobs[num]))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			if (!DoNotCloseWindow)
			{
				GUIManager.Instance.CloseAllWindows();
			}
			Complete();
		}
		return !flag;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		if (OneIsEnough)
		{
			RequiredActions = 1;
			OneIsEnough = false;
		}
	}
}

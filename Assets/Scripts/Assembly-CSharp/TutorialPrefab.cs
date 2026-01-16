using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialPrefab : TutorialBranch<TutorialStage>
{
	protected enum StateRes
	{
		Continue = 0,
		Repeat = 1,
		Stop = 2
	}

	public new const string Name = "Branch/Linear";

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private new Action<ITutorialStageController> m_OnStartEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private new Action<ITutorialStageController> m_OnStopEvent;

	private bool paused;

	private List<TutorialStage> sourceStages;

	protected string instanceName
	{
		get
		{
			QuestActions questActions = base.Root as QuestActions;
			if (questActions != null)
			{
				return questActions.OwnerQuest.id + "_" + ((!(questActions.Orders != null)) ? (-1) : questActions.Orders.Acts.IndexOf(questActions)).ToString() + "_" + Autoname();
			}
			TutorialBase tutorialBase = base.Root as TutorialBase;
			if (tutorialBase != null)
			{
				return tutorialBase.name.Substring(0, 4) + "_" + Autoname();
			}
			return base.name;
		}
	}

	public override event Action<ITutorialStageController> OnStartEvent
	{
		add
		{
			Action<ITutorialStageController> action = m_OnStartEvent;
			Action<ITutorialStageController> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref m_OnStartEvent, (Action<ITutorialStageController>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<ITutorialStageController> action = m_OnStartEvent;
			Action<ITutorialStageController> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref m_OnStartEvent, (Action<ITutorialStageController>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public override event Action<ITutorialStageController> OnStopEvent
	{
		add
		{
			Action<ITutorialStageController> action = m_OnStopEvent;
			Action<ITutorialStageController> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref m_OnStopEvent, (Action<ITutorialStageController>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<ITutorialStageController> action = m_OnStopEvent;
			Action<ITutorialStageController> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref m_OnStopEvent, (Action<ITutorialStageController>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	protected TutorialAction AddDialog(StringLocale _string, bool _hideNextButton, UITutorialInterface.TutorialPosition _position = UITutorialInterface.TutorialPosition.TopLeft, bool _doNotWait = false, GameObject _speaker = null)
	{
		if (!_string.IsAssigned())
		{
			TutorialStageDialogClose tutorialStageDialogClose = AddStage<TutorialStageDialogClose>();
			tutorialStageDialogClose.Weak = true;
			return tutorialStageDialogClose;
		}
		TutorialStageDialog tutorialStageDialog = AddStage<TutorialStageDialog>();
		tutorialStageDialog.SpeakerObject = _speaker;
		tutorialStageDialog.Text = _string;
		tutorialStageDialog.HideNextButton = _hideNextButton;
		tutorialStageDialog.Position = _position;
		tutorialStageDialog.DoNotWait = _doNotWait;
		return tutorialStageDialog;
	}

	protected void AddPause()
	{
		AddStage<TutorialActionPause>();
	}

	public override int GetCost()
	{
		if (base.IsPlaying)
		{
			return (sourceStages == null || sourceStages.Count <= 0) ? 2 : base.GetCost();
		}
		return (Stages.Count <= 0) ? 2 : base.GetCost();
	}

	protected sealed override void Begin()
	{
		sourceStages = new List<TutorialStage>(Stages);
		OnStartEvent.Execute(this);
		OnBegin();
		if (Stages.Count == 0 && ContinueOnEmpty())
		{
			TryContinue();
			return;
		}
		paused = false;
		stageIndex = 0;
		if (currentStage != null)
		{
			currentStage.StageBegin();
		}
	}

	protected virtual bool ContinueOnEmpty()
	{
		return true;
	}

	protected sealed override void End()
	{
		if (currentStage != null)
		{
			currentStage.StageEnd();
		}
		GameCamera.Disallow(this);
		GameCamera.Unblock(this);
		OnEnd();
		OnStopEvent.Execute(this);
		currentStage = null;
		if (sourceStages == null)
		{
			return;
		}
		for (int num = Stages.Count - 1; num >= 0; num--)
		{
			if (!sourceStages.Contains(Stages[num]))
			{
				Stages[num].Destroy();
			}
		}
		Stages.Clear();
		Stages.AddRange(sourceStages);
		sourceStages = null;
	}

	protected virtual void OnBegin()
	{
	}

	protected virtual void OnEnd()
	{
	}

	protected virtual StateRes OnStageChangedLast()
	{
		return StateRes.Continue;
	}

	protected virtual void OnStageChanged(TutorialStage _completeStage)
	{
	}

	public override void StateChange(TutorialStage _newStage)
	{
		if (currentStage != null)
		{
			currentStage.StageEnd();
			OnStageChanged(currentStage);
		}
		currentStage = _newStage;
		for (int i = stageIndex + 1; i < Stages.Count; i++)
		{
			Stages[i].ResetComplete();
		}
		if (currentStage != null)
		{
			currentStage.StageBegin();
			return;
		}
		currentStage = null;
		Complete();
	}

	public override void TryContinue()
	{
		if (!paused)
		{
			if (!object.ReferenceEquals(currentStage, null))
			{
				currentStage.StageEnd();
				OnStageChanged(currentStage);
				stageIndex++;
			}
			if (stageIndex == Stages.Count)
			{
				while (true)
				{
					switch (OnStageChangedLast())
					{
					case StateRes.Repeat:
						continue;
					case StateRes.Stop:
						paused = true;
						return;
					}
					break;
				}
			}
		}
		paused = false;
		if (stageIndex >= 0 && stageIndex < Stages.Count)
		{
			currentStage = Stages[stageIndex];
			if (currentStage.IsComplete)
			{
				stageIndex++;
				TryContinue();
			}
			else
			{
				currentStage.StageBegin();
			}
		}
		else
		{
			currentStage = null;
			Complete();
		}
	}
}

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Foranj.SDK.Tutorial;
using UnityEngine;

public sealed class TutorialParallel : TutorialBranch<TutorialPrefab>
{
	public new const string Name = "Branch/Parallel";

	[Tooltip("Если истина, то достаточно завершения одной из веток для перехода к следующему этапу")]
	public bool AnyIsFine;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private new Action<ITutorialStageController> m_OnStartEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private new Action<ITutorialStageController> m_OnStopEvent;

	public override TutorialStage currentStage
	{
		get
		{
			return null;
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

	protected override void Begin()
	{
		OnStartEvent.Execute(this);
		if (Stages.Count == 0)
		{
			Complete();
			return;
		}
		foreach (TutorialPrefab stage in Stages)
		{
			stage.StageBegin();
			if (base.IsComplete)
			{
				break;
			}
		}
	}

	protected override void End()
	{
		GameCamera.Disallow(this);
		GameCamera.Unblock(this);
		foreach (TutorialPrefab stage in Stages)
		{
			if (!stage.IsComplete)
			{
				stage.StageEnd();
			}
		}
		OnStopEvent.Execute(this);
	}

	public override void StateChange(TutorialStage _stage)
	{
	}

	public override void TryContinue()
	{
		if (!AnyIsFine)
		{
			foreach (TutorialPrefab stage in Stages)
			{
				if (!stage.IsComplete)
				{
					return;
				}
			}
			Complete();
			return;
		}
		foreach (TutorialPrefab stage2 in Stages)
		{
			if (stage2.IsComplete)
			{
				Complete();
				break;
			}
		}
	}
}

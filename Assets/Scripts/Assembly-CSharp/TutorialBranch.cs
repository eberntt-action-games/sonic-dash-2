using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public abstract class TutorialBranch<T> : TutorialAction, ITutorialStageController where T : TutorialStage
{
	[HideInInspector]
	public List<T> Stages = new List<T>();

	protected int stageIndex;

	[SerializeField]
	[HideInInspector]
	[Tooltip("Если истина - компонент использует собственный список целей вместо списка целей родителя")]
	private bool privateTargetStorage;

	[NonSerialized]
	public List<EntityBase> targets;

	[NonSerialized]
	public List<GameObject> uiTargets;

	public virtual TutorialStage currentStage
	{
		get
		{
			return (stageIndex < 0 || stageIndex >= Stages.Count) ? ((T)null) : Stages[stageIndex];
		}
		protected set
		{
			stageIndex = Stages.IndexOf(value as T);
		}
	}

	public bool IsWeak
	{
		get
		{
			return Owner.IsWeak;
		}
		set
		{
			Owner.IsWeak = value;
		}
	}

	public List<EntityBase> Targets
	{
		get
		{
			return targets ?? Owner.Targets;
		}
	}

	public List<GameObject> UITargets
	{
		get
		{
			return uiTargets ?? Owner.UITargets;
		}
	}

	public List<Func<bool>> Conditions
	{
		get
		{
			return Owner.Conditions;
		}
	}

	public abstract event Action<ITutorialStageController> OnStartEvent;

	public abstract event Action<ITutorialStageController> OnStopEvent;

	public override int GetCost()
	{
		int num = 0;
		foreach (T stage in Stages)
		{
			T current = stage;
			if (current != null)
			{
				num += current.GetCost();
			}
		}
		return num;
	}

	public virtual TutorialStage AddStage(Type _type, int _position = -1)
	{
		TutorialStage tutorialStage = (TutorialStage)base.gameObject.AddComponent(_type);
		tutorialStage.hideFlags = HideFlags.HideInInspector;
		tutorialStage.Owner = this;
		if (_position < 0)
		{
			Stages.Add(tutorialStage as T);
		}
		else
		{
			Stages.Insert(_position, tutorialStage as T);
		}
		return tutorialStage;
	}

	public TP AddStage<TP>(int _position = -1) where TP : TutorialStage
	{
		return (TP)AddStage(typeof(TP), _position);
	}

	protected TutorialStage LastStage()
	{
		if (Stages.Count == 0)
		{
			return null;
		}
		return Stages[Stages.Count - 1];
	}

	public void RemoveStage(TutorialStage _stage)
	{
		if (Stages.Remove(_stage as T))
		{
			_stage.Destroy();
		}
	}

	public void RemoveStage(int _position)
	{
		RemoveStage(Stages[_position]);
	}

	public void UpdateFromObjects()
	{
	}

	public abstract void StateChange(TutorialStage _stage);

	public abstract void TryContinue();

	public override void ResetComplete()
	{
		base.ResetComplete();
		foreach (T stage in Stages)
		{
			T current = stage;
			current.ResetComplete();
		}
	}

	public Transform GetNode()
	{
		return View.Transform;
	}

	protected virtual void OnEnable()
	{
		RefreshLinks();
		if (privateTargetStorage)
		{
			targets = new List<EntityBase>();
			uiTargets = new List<GameObject>();
		}
	}

	public void RefreshLinks()
	{
		for (int num = Stages.Count - 1; num >= 0; num--)
		{
			T val = Stages[num];
			if (val == null)
			{
				Stages.RemoveAt(num);
				Debug.LogWarning("Empty link at pos " + num + " for " + this);
			}
			else
			{
				val.Owner = this;
				ITutorialStageController tutorialStageController = val as ITutorialStageController;
				if (tutorialStageController != null)
				{
					tutorialStageController.RefreshLinks();
				}
			}
		}
	}

	public List<ITutorialStage> GetStages()
	{
		List<ITutorialStage> list = new List<ITutorialStage>(Stages.Count);
		foreach (T stage in Stages)
		{
			list.Add(stage);
		}
		return list;
	}
}

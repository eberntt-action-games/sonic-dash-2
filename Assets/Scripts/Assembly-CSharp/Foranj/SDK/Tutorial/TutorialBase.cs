using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using JetBrains.Annotations;
using UnityEngine;

namespace Foranj.SDK.Tutorial
{
	[Serializable]
	[ExecuteInEditMode]
	public class TutorialBase : MonoBehaviour, ITutorialStageController
	{
		public static readonly List<TutorialBase> Active = new List<TutorialBase>(5);

		protected bool isWeak;

		public List<TutorialStage> Stages = new List<TutorialStage>();

		protected int stageIndex = -1;

		private List<Func<bool>> conditions;

		protected readonly List<EntityBase> targets = new List<EntityBase>();

		protected readonly List<GameObject> uiTargets = new List<GameObject>();

		private bool isPlaying;

		public virtual bool IsWeak
		{
			get
			{
				return isWeak;
			}
			set
			{
				isWeak = value;
			}
		}

		[CanBeNull]
		public TutorialStage Stage
		{
			get
			{
				return (stageIndex < 0 || stageIndex >= Stages.Count) ? null : Stages[stageIndex];
			}
			private set
			{
				stageIndex = ((!(value != null)) ? (-1) : Stages.IndexOf(value));
			}
		}

		public ITutorialStageController Root
		{
			get
			{
				return this;
			}
		}

		public List<EntityBase> Targets
		{
			get
			{
				return targets;
			}
		}

		public List<GameObject> UITargets
		{
			get
			{
				return uiTargets;
			}
		}

		public TutorialStage currentStage
		{
			get
			{
				return Stage;
			}
		}

		public List<Func<bool>> Conditions
		{
			get
			{
				return conditions ?? (conditions = new List<Func<bool>>());
			}
		}

		public static event Action<TutorialBase> OnGlobalStartEvent;

		public static event Action<TutorialBase> OnGlobalStopEvent;

		public static event Action<TutorialBase, int> OnGlobalContinueEvent;

		public static event Action<TutorialBase, TutorialStage> OnGlobalStageBegin;

		public static event Action<TutorialBase, TutorialStage> OnGlobalStageEnd;

		public event Action<ITutorialStageController> OnStartEvent;

		public event Action<ITutorialStageController> OnStopEvent;

		public TutorialBase()
		{
			OnStartEvent += delegate
			{
				Active.Add(this);
				TutorialBase.OnGlobalStartEvent.Execute(this);
			};
			OnStopEvent += delegate
			{
				Active.Remove(this);
				TutorialBase.OnGlobalStopEvent.Execute(this);
			};
		}

		public virtual bool IsPlaying()
		{
			return isPlaying;
		}

		protected virtual void OnBegin()
		{
			if (this.OnStartEvent != null)
			{
				this.OnStartEvent(this);
			}
		}

		public void Begin()
		{
			if (Stages.Count == 0 || IsPlaying())
			{
				this.OnStopEvent.Execute(this);
				return;
			}
			isWeak = false;
			isPlaying = true;
			Targets.Clear();
			OnBegin();
			stageIndex = 0;
			if (Stage != null)
			{
				TutorialBase.OnGlobalStageBegin.Execute(this, Stage);
				Stage.StageBegin();
			}
			else
			{
				Stop();
			}
		}

		protected virtual void OnStop()
		{
			if (this.OnStopEvent != null)
			{
				this.OnStopEvent(this);
			}
		}

		public void Stop()
		{
			if (IsPlaying())
			{
				FloatingGUI.SetActive();
				if (Stage != null)
				{
					TutorialBase.OnGlobalStageEnd.Execute(this, Stage);
					Stage.StageEnd();
				}
				Stage = null;
				IsWeak = false;
				isPlaying = false;
				FloatingGUI.Hide(this);
				OnStop();
				GameCamera.Unblock(this);
				GameCamera.Disallow(this);
			}
		}

		public void Break()
		{
			if (IsPlaying())
			{
				IsWeak = true;
				FloatingGUI.SetActive();
				if (Stage != null)
				{
					TutorialBase.OnGlobalStageEnd.Execute(this, Stage);
					Stage.StageEnd();
				}
				Stage = null;
				IsWeak = false;
				isPlaying = false;
				FloatingGUI.Hide(this);
				GameCamera.Unblock(this);
				GameCamera.Disallow(this);
			}
		}

		public void Destroy()
		{
			this.OnStopEvent = null;
			Stop();
			UnityEngine.Object.Destroy(base.gameObject);
		}

		public void StateChange(TutorialStage _newStage)
		{
			if (Stage != null)
			{
				TutorialBase.OnGlobalStageEnd.Execute(this, Stage);
				Stage.StageEnd();
			}
			Stage = _newStage;
			for (int num = Stages.Count - 1; num >= 0; num--)
			{
				Stages[num].ResetComplete();
			}
			if (Stage != null)
			{
				Stage.StageBegin();
			}
			else
			{
				Stop();
			}
		}

		public void TryContinue()
		{
			if (!(Stage == null) && Stage.IsComplete)
			{
				TutorialBase.OnGlobalStageEnd.Execute(this, Stage);
				Stage.StageEnd();
				stageIndex++;
				TutorialBase.OnGlobalContinueEvent.Execute(this, stageIndex);
				if (Stage != null)
				{
					Stage.StageBegin();
				}
				else
				{
					Stop();
				}
			}
		}

		protected virtual void OnEnable()
		{
			RefreshLinks();
		}

		public List<ITutorialStage> GetStages()
		{
			List<ITutorialStage> list = new List<ITutorialStage>(Stages.Count);
			foreach (TutorialStage stage in Stages)
			{
				list.Add(stage);
			}
			return list;
		}

		public void RefreshLinks()
		{
			for (int num = Stages.Count - 1; num >= 0; num--)
			{
				TutorialStage tutorialStage = Stages[num];
				if (tutorialStage == null)
				{
					Stages.RemoveAt(num);
				}
				else
				{
					tutorialStage.Owner = this;
					ITutorialStageController tutorialStageController = tutorialStage as ITutorialStageController;
					if (tutorialStageController != null)
					{
						tutorialStageController.RefreshLinks();
					}
				}
			}
		}

		public Transform GetNode()
		{
			return base.transform;
		}

		public int GetCost()
		{
			int num = 0;
			foreach (TutorialStage stage in Stages)
			{
				num += stage.GetCost();
			}
			return num;
		}
	}
}

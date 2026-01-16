using System;
using System.Collections;
using UnityEngine;

namespace Foranj.SDK.Tutorial
{
	public abstract class TutorialStage : MonoBehaviour, ITutorialStage
	{
		[NonSerialized]
		public ITutorialStageController Owner;

		[NonSerialized]
		public TutorialStageView View;

		public const string Name = "";

		public const string Description = "";

		[HideInInspector]
		public string customName;

		public ITutorialStageController Root
		{
			get
			{
				return (Owner == null) ? null : Owner.Root;
			}
		}

		public bool IsComplete { get; protected set; }

		public bool IsPlaying { get; protected set; }

		public new string name
		{
			get
			{
				if (!string.IsNullOrEmpty(customName))
				{
					return customName;
				}
				return Autoname();
			}
			set
			{
				customName = value;
			}
		}

		public static event Action<TutorialStage> OnStageBegin;

		public abstract int GetCost();

		public virtual void ResetComplete()
		{
			IsComplete = false;
		}

		protected void Complete()
		{
			if (IsComplete)
			{
				return;
			}
			IsComplete = true;
			if (Owner == null)
			{
				Debug.LogError("Owner is not assigned: " + name);
				ITutorialStageController[] components = GetComponents<ITutorialStageController>();
				ITutorialStageController[] array = components;
				foreach (ITutorialStageController tutorialStageController in array)
				{
					if (tutorialStageController.GetStages().Contains(this))
					{
						Owner = tutorialStageController;
						break;
					}
				}
				if (Owner == null)
				{
					Debug.LogError("Owner not found in components!");
					return;
				}
			}
			if (Owner.currentStage == this || Owner.currentStage == null)
			{
				Owner.TryContinue();
			}
		}

		protected void CompleteDelayed(float _time = 0f)
		{
			if (!IsComplete && Player.Current.isActiveAndEnabled)
			{
				Player.Current.StartCoroutine(completeDelayed(_time));
			}
		}

		private IEnumerator completeDelayed(float _time = 0f)
		{
			IsComplete = true;
			yield return (!(_time >= 0f)) ? null : new WaitForSeconds(_time);
			Owner.TryContinue();
		}

		protected void EnableUpdate()
		{
			Tutorials.OnUpdate += StageUpdate;
		}

		public void StageBegin()
		{
			IsPlaying = true;
			IsComplete = false;
			TutorialStage.OnStageBegin.Execute(this);
			Begin();
		}

		public void StageEnd()
		{
			IsPlaying = false;
			IsComplete = true;
			Tutorials.OnUpdate -= StageUpdate;
			End();
		}

		protected virtual void Reset()
		{
			base.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
		}

		protected virtual void Begin()
		{
		}

		protected virtual void StageUpdate()
		{
		}

		protected virtual void End()
		{
		}

		public void Destroy()
		{
			UnityEngine.Object.DestroyImmediate(this, true);
		}

		protected virtual string Autoname()
		{
			string staticFieldValue = GetType().GetStaticFieldValue<string>("Name");
			string[] array = staticFieldValue.Split('/');
			return array[array.Length - 1];
		}
	}
}

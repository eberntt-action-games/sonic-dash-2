using System;
using Foranj.SDK.Entities;
using UnityEngine;

public class TutorialPrefabSpeedup : TutorialPrefab
{
	private enum StageType
	{
		Select = 0,
		DoSpeedup = 1,
		OpenUp = 2
	}

	public new const string Name = "Entities/SpeedUp";

	public StringLocale TextNoJobs;

	public StringLocale TextTap;

	public StringLocale TextSpeedup;

	[Header("Misc")]
	public bool UnblockOpenPart;

	public bool OpenTents = true;

	public bool InstantComplete;

	public bool FreeSpeedup;

	[HideInInspector]
	public GameObject SpeakerObject;

	private StageType stage;

	private ComponentJobQueueData job;

	protected override void OnBegin()
	{
		job = null;
		for (int num = Owner.Targets.Count - 1; num >= 0; num--)
		{
			job = Owner.Targets[num].GetData<ComponentJobQueueData>();
			if (job != null && job.GotJob())
			{
				break;
			}
		}
		if (job == null)
		{
			Debug.LogError("No targets or targets does not have Job component");
			Complete();
			return;
		}
		if (FreeSpeedup)
		{
			GamePricing.TimePriceCalculate += TimePriceCalculate;
		}
		if (!UISpeedUpButton.GotTarget(job))
		{
			stage = ((!job.GotJob()) ? StageType.OpenUp : StageType.Select);
		}
		else
		{
			stage = StageType.DoSpeedup;
		}
		job.OnProduceFinish += OnFinish;
		if (job.Entity is EntityBuilder)
		{
			job.Entity.OnThisEntityDestroy += OnComplete;
		}
		UISpeedUpButton.OnShow = delegate
		{
			if (UISpeedUpButton.GotTarget(job))
			{
				stage = StageType.DoSpeedup;
				UpdateStage();
			}
		};
		UISpeedUpButton.OnHide = delegate
		{
			stage = ((!job.GotJob()) ? StageType.OpenUp : StageType.Select);
			UpdateStage();
		};
		AddPause();
		UpdateStage();
		if (InstantComplete)
		{
			job.DoCurrentJob();
		}
	}

	private void TimePriceCalculate(ref int _price)
	{
		_price = 0;
	}

	private void UpdateStage()
	{
		if (base.IsComplete)
		{
			return;
		}
		if (job == null)
		{
			Complete();
			return;
		}
		BubbleDialog.Hide(base.Root);
		UITutorialInterface.Hide(true);
		switch (stage)
		{
		case StageType.Select:
			if (UnblockOpenPart)
			{
				GameCamera.Allow(this, GameCamera.Restrictions.Everything);
			}
			else
			{
				GameCamera.Allow(this, GameCamera.Restrictions.None, new EntityBase[1] { job.Entity });
			}
			FloatingGUI.ArrowShow(base.Root, job.Entity.ViewObjectTransform, Vector3.up);
			if (TextTap.IsAssigned())
			{
				EntityBase target2 = BubbleDialog.GetTarget(Owner.Targets.First(), SpeakerObject);
				if (target2 != null)
				{
					BubbleDialog.Show(target2, base.Root, TextTap, false, false, null);
				}
				else
				{
					string text = TextTap;
					Action onNext = null;
					GameObject speakerObject = SpeakerObject;
					UITutorialInterface.Show(text, onNext, UITutorialInterface.TutorialPosition.TopLeft, false, speakerObject);
				}
			}
			GameCamera.instance.Show(job.Entity.ViewObjectWorldPosition);
			GameCamera.instance.Zoom(GameCamera.ZoomLevel.Normal);
			break;
		case StageType.DoSpeedup:
			base.UITargets.Clear();
			base.UITargets.Add(UISpeedUpButton.Current.gameObject);
			GameCamera.Allow(this, GameCamera.Restrictions.None, null, base.UITargets);
			FloatingGUI.ArrowShow(base.Root, UISpeedUpButton.Current.transform, Vector3.up);
			if (TextSpeedup.IsAssigned())
			{
				string text = TextSpeedup;
				Action onNext = null;
				UITutorialInterface.TutorialPosition position = UITutorialInterface.TutorialPosition.TopRight;
				UnityEngine.Object mob = (UnityEngine.Object)(((object)BubbleDialog.GetTarget(Owner.Targets.First(), SpeakerObject)) ?? ((object)SpeakerObject));
				UITutorialInterface.Show(text, onNext, position, false, mob);
			}
			break;
		case StageType.OpenUp:
			GameCamera.Allow(this, GameCamera.Restrictions.None, new EntityBase[1] { job.Entity });
			if (job.Entity is EntityBuilder && OpenTents)
			{
				if (TextNoJobs.IsAssigned())
				{
					EntityBase target = BubbleDialog.GetTarget(Owner.Targets.First(), SpeakerObject);
					if (target != null)
					{
						BubbleDialog.Show(target, base.Root, TextTap, false, false, null);
					}
					else
					{
						string text = TextNoJobs;
						Action onNext = null;
						GameObject speakerObject = SpeakerObject;
						UITutorialInterface.Show(text, onNext, UITutorialInterface.TutorialPosition.TopLeft, false, speakerObject);
					}
				}
				FloatingGUI.ArrowShow(base.Root, job.Entity.ViewObjectTransform, Vector3.up);
				GameCamera.instance.Show(job.Entity.ViewObjectWorldPosition);
				GameCamera.instance.Zoom(GameCamera.ZoomLevel.Normal);
			}
			else
			{
				Complete();
			}
			break;
		}
	}

	protected override void OnEnd()
	{
		GamePricing.TimePriceCalculate -= TimePriceCalculate;
		UITutorialInterface.Hide(true);
		BubbleDialog.Hide(base.Root);
		UISpeedUpButton.OnShow = null;
		UISpeedUpButton.OnHide = null;
		FloatingGUI.Hide(base.Root);
		if (job != null)
		{
			job.OnProduceFinish -= OnFinish;
			job.Entity.OnThisEntityDestroy -= OnComplete;
		}
		GameCamera.Disallow(this);
	}

	private void OnFinish(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		stage = StageType.OpenUp;
		UpdateStage();
	}

	private void OnComplete(bool _b)
	{
		if (!_b)
		{
			Complete();
		}
	}
}

using System;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using UnityEngine;

namespace Foranj.SDK.Tutorial
{
	[Serializable]
	public class TutorialStageDialog : TutorialAction
	{
		public new const string Name = "Windows/Dialog";

		public new const string Description = "Отображает диалоговое окно.";

		public StringLocale Text = new StringLocale(string.Empty);

		[Tooltip("Если задано, то кнопка Продолжить будет скрыта, туториал сразу перейдет к следующему шагу, и окно останется открытым")]
		public bool HideNextButton;

		[Tooltip("Позиция окна диалога на экране")]
		public UITutorialInterface.TutorialPosition Position = UITutorialInterface.TutorialPosition.OverHead;

		[Tooltip("Не ждать пока пользователь нажмёт на кнопку - сразу переходить к следующему этапу. Кнопка остается только чтобы закрыть окно.")]
		public bool DoNotWait;

		[Tooltip("Закрывает окно на клик в любое место, а не только кнопку далее")]
		public bool CloseOnAnyClick;

		[HideInInspector]
		public GameObject SpeakerObject;

		protected override string Autoname()
		{
			return (!Text.IsAssigned()) ? base.Autoname() : ("Dialog: " + Text.Tag);
		}

		public override int GetCost()
		{
			return (!HideNextButton && !DoNotWait) ? 1 : 0;
		}

		protected override void Begin()
		{
			EntityBase target = BubbleDialog.GetTarget(Owner.Targets.First(), SpeakerObject);
			UITutorialInterface.TutorialPosition tutorialPosition = Position;
			if (tutorialPosition == UITutorialInterface.TutorialPosition.OverHead)
			{
				UITutorialInterface.Hide(true);
				if (!GUIManager.Instance.AnyWindowsOpened(true, true))
				{
					if (target != null)
					{
						BubbleDialog bubbleDialog = BubbleDialog.Show(target, base.Root, Text, CloseOnAnyClick, !HideNextButton, (!DoNotWait) ? new Action(OnNext) : null);
						GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[1] { bubbleDialog.gameObject });
						if (DoNotWait || HideNextButton)
						{
							Complete();
						}
					}
					else
					{
						Complete();
					}
					return;
				}
				tutorialPosition = UITutorialInterface.TutorialPosition.TopLeft;
			}
			BubbleDialog.Hide(base.Root);
			if (!HideNextButton)
			{
				UITutorialInterface.Show(Text, (!DoNotWait) ? new Action(OnNext) : null, tutorialPosition, DoNotWait, (UnityEngine.Object)(((object)target) ?? ((object)SpeakerObject)), CloseOnAnyClick);
				if (DoNotWait)
				{
					Complete();
					return;
				}
				GUIManager.Instance.GetWindow<UITutorialInterface>().OnThisClosed += OnNext;
				GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[1] { UITutorialInterface.NextButton.gameObject });
			}
			else
			{
				UITutorialInterface.Show(Text, null, tutorialPosition, false, (UnityEngine.Object)(((object)target) ?? ((object)SpeakerObject)));
				Complete();
			}
		}

		private void OnNext()
		{
			Complete();
		}

		protected override void End()
		{
			GameCamera.Disallow(this);
			GUIManager.Instance.GetWindow<UITutorialInterface>().OnThisClosed -= OnNext;
		}
	}
}

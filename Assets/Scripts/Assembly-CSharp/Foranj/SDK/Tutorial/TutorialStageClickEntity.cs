using System.Collections.Generic;
using Foranj.SDK.Entities;
using UnityEngine;

namespace Foranj.SDK.Tutorial
{
	public class TutorialStageClickEntity : TutorialCondition
	{
		[Tooltip("Если установить галочку, то нажатие будет срабатывать при любом клике. Если оставить false, то только при клике, который открывает интерфейс.")]
		public bool HighPriority;

		private List<ComponentMapObjectData> SubscribedTo;

		public new const string Name = "Conditions/OnEntityClick";

		public new const string Description = "Ждёт нажатия на любую из целей.";

		protected override void Begin()
		{
			if (Owner.Targets.Count == 0)
			{
				Complete();
				return;
			}
			SubscribedTo = new List<ComponentMapObjectData>();
			GameCamera.Allow(this, GameCamera.Restrictions.None, Owner.Targets);
			foreach (EntityBase target in Owner.Targets)
			{
				ComponentMapObjectData data = target.GetData<ComponentMapObjectData>();
				if (data != null)
				{
					SubscribedTo.Add(data);
					if (HighPriority)
					{
						data.OnSelectFirst += OnFirstSelect;
					}
					else
					{
						data.OnSelectSecond += OnSelect;
					}
				}
			}
		}

		protected override void End()
		{
			GameCamera.Disallow(this);
			if (SubscribedTo != null)
			{
				foreach (ComponentMapObjectData item in SubscribedTo)
				{
					if (HighPriority)
					{
						item.OnSelectFirst -= OnFirstSelect;
					}
					else
					{
						item.OnSelectSecond -= OnSelect;
					}
				}
			}
			SubscribedTo = null;
		}

		private bool OnFirstSelect(bool _b)
		{
			Complete();
			return _b;
		}

		private void OnSelect(bool _b)
		{
			Complete();
		}
	}
}

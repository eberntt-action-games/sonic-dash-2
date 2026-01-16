using System;
using UnityEngine;

namespace Foranj.SDK.Tutorial
{
	[Serializable]
	[ExecuteInEditMode]
	public sealed class Tutorial : TutorialBase
	{
		private enum AutoStartType
		{
			None = 0,
			EveryTime = 1,
			Once = 2
		}

		public string SavegameKey = string.Empty;

		[SerializeField]
		[Tooltip("Если true, то будет автоматически запущен при загрузке профиля игрока.")]
		private AutoStartType AutoStart;

		public override bool IsWeak
		{
			set
			{
				if (isWeak != value && Tutorials.IsPlaying(this))
				{
					if (value)
					{
						Tutorials.PlayeCountSet(this, Tutorials.PlayCount(this) - 1);
					}
					else
					{
						Tutorials.PlayeCountSet(this, Tutorials.PlayCount(this) + 1);
					}
				}
				base.IsWeak = value;
			}
		}

		public override bool IsPlaying()
		{
			return base.IsPlaying() || Tutorials.IsPlaying(this);
		}

		protected override void OnBegin()
		{
			Tutorials.Begin(this);
		}

		protected override void OnStop()
		{
			Tutorials.Stop(this);
		}

		protected override void OnEnable()
		{
			Player.OnAfterLoaded += OnLoad;
			base.OnEnable();
		}

		private void OnDisable()
		{
			Player.OnAfterLoaded -= OnLoad;
		}

		public void TryBegin()
		{
			if (!IsPlaying())
			{
				OnLoad(Player.Current, false);
			}
		}

		private void OnLoad(Player _player, bool _isFirstLoad)
		{
			if (_player.IsCurrent() && (AutoStart == AutoStartType.EveryTime || (AutoStart == AutoStartType.Once && Tutorials.PlayCount(this) == 0)))
			{
				Begin();
			}
		}
	}
}

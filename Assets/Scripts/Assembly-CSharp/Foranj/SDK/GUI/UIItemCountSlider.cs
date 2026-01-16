using System;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

namespace Foranj.SDK.GUI
{
	public class UIItemCountSlider : UIValueSlider
	{
		[SerializeField]
		private Text levelText;

		[SerializeField]
		private Text maxText;

		private int overval = -1;

		private int level;

		public override int Value
		{
			get
			{
				return cCount;
			}
			set
			{
				overval = Player.Current.Items.Experience.Count;
				if (overval <= cCount && overval <= maxValue)
				{
					if (cCount >= maxValue)
					{
						Overval();
					}
					else if (level != Player.Current.level)
					{
						newval = maxValue;
					}
				}
				else if (overval > maxValue)
				{
					Overval();
				}
				else
				{
					newval = overval;
				}
				base.Value = newval;
			}
		}

		public static event Action<Item> OnAnimationEnd;

		private void Overval()
		{
			maxValue = PlayerExperience.maxExp;
			if (maxValue < 0)
			{
				maxValue = Player.Current.Items.Experience.Count;
			}
			else
			{
				cCount = 0;
			}
			newval = overval;
			if (level != Player.Current.level)
			{
				level = Player.Current.level;
				levelText.text = level.ToString();
				SetWithoutAnimation(newval, maxValue);
				if (PlayerExperience.LevelUpEvent != null)
				{
					PlayerExperience.LevelUpEvent();
				}
			}
			if (level >= PlayerExperience.instance.levels.Length)
			{
				maxText.gameObject.SetActive(true);
				countText.gameObject.SetActive(false);
			}
			GetComponent<ResourceIndicator>().FinalPulseAnimation(1f);
		}

		public void Init()
		{
			newval = Player.Current.Items.Experience.Count;
			int num = ((PlayerExperience.maxExp <= 0) ? (maxValue = Player.Current.Items.Experience.Count) : PlayerExperience.maxExp);
			level = Player.Current.level;
			levelText.text = level.ToString();
			SetWithoutAnimation(newval, num);
		}

		protected override void AnimationFinish()
		{
			if (level != Player.Current.level)
			{
				cCount = maxValue;
				Value = overval;
			}
			UIItemCountSlider.OnAnimationEnd.Execute(Player.Current.Items.Experience);
			base.AnimationFinish();
		}
	}
}

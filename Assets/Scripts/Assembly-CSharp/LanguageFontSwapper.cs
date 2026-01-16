using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class LanguageFontSwapper : LanguageReciever
{
	[Serializable]
	private class OrignalState
	{
		public Text Target;

		public Font Font;

		public int size;

		public OrignalState(Text _target)
		{
			Target = _target;
			if (_target != null)
			{
				Font = _target.font;
				size = _target.fontSize;
			}
		}

		public void DoRevert()
		{
			if (!(Target == null))
			{
				Target.font = Font;
				Target.fontSize = size;
			}
		}
	}

	[SerializeField]
	private Text[] possibleTargets = new Text[0];

	private bool isSwapped;

	[SerializeField]
	[HideInInspector]
	private OrignalState[] RevertInfo;

	private void Awake()
	{
		if (RevertInfo != null)
		{
			for (int num = RevertInfo.Length - 1; num >= 0; num--)
			{
				RevertInfo[num].DoRevert();
			}
			RevertInfo = null;
		}
		isSwapped = false;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ChangedLanguage(Language.CurrentLanguage);
	}

	public override void ChangedLanguage(LanguageCode _code)
	{
		if (isSwapped && RevertInfo != null)
		{
			for (int num = RevertInfo.Length - 1; num >= 0; num--)
			{
				if (RevertInfo[num] != null)
				{
					RevertInfo[num].DoRevert();
				}
			}
		}
		isSwapped = false;
		LanguageFontSwapperSettings.SwapInfo info = LanguageFontSwapperSettings.GetInfo(_code);
		if (info == null)
		{
			return;
		}
		isSwapped = true;
		if (RevertInfo == null || RevertInfo.Length < possibleTargets.Length)
		{
			RevertInfo = new OrignalState[possibleTargets.Length];
			for (int num2 = possibleTargets.Length - 1; num2 >= 0; num2--)
			{
				RevertInfo[num2] = new OrignalState(possibleTargets[num2]);
			}
		}
		for (int num3 = possibleTargets.Length - 1; num3 >= 0; num3--)
		{
			Text text = possibleTargets[num3];
			if (!(text == null))
			{
				for (int num4 = info.Swaps.Length - 1; num4 >= 0; num4--)
				{
					LanguageFontSwapperSettings.SwapTarget swapTarget = info.Swaps[num4];
					if (swapTarget.Source == text.font)
					{
						text.font = swapTarget.Target;
						if (swapTarget.fontResize > 0f)
						{
							text.fontSize = (int)(swapTarget.fontResize * (float)text.fontSize);
						}
						break;
					}
				}
			}
		}
	}
}

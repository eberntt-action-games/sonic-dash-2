using System;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIDialogProgressbar : UIDialogPart
{
	public UIValueSlider Slider;

	[Header("Timer Parts")]
	public Button SpeedUpButton;

	public Text SpeedUpPrice;

	private UIDialog.TimerProgressbar currentTimer;

	public override void Init(UIDialog _owmer, UIDialog.Data _data, ref Action _onClosed)
	{
		UIDialog.Progressbar progressbar = (UIDialog.Progressbar)_data;
		Clocks.OnTick -= ClockTicked;
		currentTimer = progressbar as UIDialog.TimerProgressbar;
		if (SpeedUpButton != null)
		{
			SpeedUpButton.onClick.RemoveAllListeners();
			SpeedUpButton.gameObject.SetActive(false);
		}
		Slider.SetWithoutAnimation(progressbar.Current, progressbar.Max);
		if (currentTimer == null)
		{
			return;
		}
		Slider.Tag = currentTimer.TimeTag;
		Clocks.OnTick += ClockTicked;
		if (SpeedUpButton != null)
		{
			SpeedUpButton.gameObject.SetActive(currentTimer.OnSpeedup != null);
			SpeedUpButton.onClick.AddListener(delegate
			{
				currentTimer.OnSpeedup();
				_owmer.Close();
			});
		}
		ClockTicked();
	}

	public override void OnDisable()
	{
		base.OnDisable();
		Clocks.OnTick -= ClockTicked;
	}

	private void ClockTicked()
	{
		if (currentTimer == null)
		{
			Clocks.OnTick -= ClockTicked;
			return;
		}
		int num = Math.Max(0, (int)(currentTimer.TargetTime - Clocks.time));
		Slider.Value = num;
		if (SpeedUpButton != null && SpeedUpButton.gameObject.activeSelf)
		{
			SpeedUpPrice.text = GamePricing.SpeedUpPrice(num).ToString();
		}
		if (Clocks.time >= currentTimer.TargetTime)
		{
			Action onTimerReached = currentTimer.OnTimerReached;
			currentTimer = null;
			Clocks.OnTick -= ClockTicked;
			onTimerReached.Execute();
		}
	}
}

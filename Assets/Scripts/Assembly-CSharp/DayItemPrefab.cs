using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class DayItemPrefab : ItemPrefab
{
	[SerializeField]
	private Image currentDayImage;

	[SerializeField]
	private SpriteToggle bg;

	[SerializeField]
	private Text dayText;

	[SerializeField]
	private GameObject activePanel;

	public void Init(Item bonus, int day, int currentDay, bool enabledBg = false)
	{
		countText.text = bonus.Count.ToString();
		dayText.text = string.Format(Language.Get("daily_day"), day + 1);
		if (currentDayImage != null)
		{
			currentDayImage.enabled = day == currentDay;
		}
		if (bg != null)
		{
			if (enabledBg)
			{
				bg.enabled = day > currentDay;
			}
			else
			{
				bg.Active = day <= currentDay;
			}
		}
	}
}

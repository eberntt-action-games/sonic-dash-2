using UnityEngine;

public class UIOrderTaskItem : ClickableItemPrefab
{
	[SerializeField]
	private TweenScale checkMarkScaleTweener;

	private new void Awake()
	{
		checkMarkScaleTweener.duration = 0.4f;
		checkMarkScaleTweener.method = UITweener.Method.Linear;
	}

	public void Set(int index, int id, int availableAmount, int requiredAmount, Sprite icon)
	{
		bool flag = availableAmount >= requiredAmount;
		myId = id;
		image.sprite = icon;
		countText.text = string.Format("{1}/{0}", requiredAmount, availableAmount);
		countText.color = ((!flag) ? GUIItem.BadColor : GUIItem.GoodColor);
		checkMarkScaleTweener.gameObject.SetActive(flag);
		if (flag)
		{
			checkMarkScaleTweener.delay = 0.15f + (float)index * 0.1f;
			checkMarkScaleTweener.ResetToBeginning();
			checkMarkScaleTweener.PlayForward();
		}
		showHint = true;
	}
}

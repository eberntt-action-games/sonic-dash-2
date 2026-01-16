using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIOrderItem : GUIItem, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private GameObject activeFold;

	[SerializeField]
	private GameObject inactiveFold;

	[SerializeField]
	private GameObject checkMark;

	[SerializeField]
	private GUIList rewardList;

	[SerializeField]
	private Animation anim;

	public void Set(QuestInfo quest, string title = "")
	{
		bool flag = quest != null && quest.time <= 0;
		activeFold.SetActive(flag);
		inactiveFold.SetActive(!flag);
		if (!flag)
		{
			return;
		}
		checkMark.SetActive(quest.ready);
		rewardList.Clear();
		int num = 0;
		foreach (QuestReward reward in quest.rewards)
		{
			if ((int)reward.visibility < 2)
			{
				ItemPrefab itemPrefab = (ItemPrefab)rewardList.getElement(num++);
				itemPrefab.Init(reward.itemID, reward.itemCount.ToString());
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		UIOrdersInterface.Instance.SelectOrder(index);
	}

	public void SetAnimation(bool active)
	{
		anim.Play((!active) ? "OrderNormal" : "OrderActive");
	}
}

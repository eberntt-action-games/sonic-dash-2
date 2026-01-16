using System;
using Foranj.SDK.Entities;
using Foranj.SDK.Quests;
using UnityEngine;

namespace Foranj.SDK
{
	public static class CustomerBubbleCreator
	{
		[RuntimeInitializeOnLoadMethod]
		private static void Init()
		{
			EntityNPC.OnQuestRemind += ShowBubble;
			EntityNPC.OnGlobalSold += OnSell;
			EntityNPC.OnGlobalRejected += HideBubble;
			EntityCutsceneMermaid.OnQuestRemind = (Action<EntityCutsceneMermaid, QuestInfo>)Delegate.Combine(EntityCutsceneMermaid.OnQuestRemind, new Action<EntityCutsceneMermaid, QuestInfo>(ShowBubble));
		}

		private static void HideBubble(EntityNPC _entityCitizen, QuestInfo _questInfo)
		{
			Bubbles.HideAll(_entityCitizen.BubbleNode);
		}

		private static void OnSell(EntityBase _customer, QuestInfo _questInfo)
		{
			BubbleGroup bubbleGroup = Bubbles.ShowCustom(_customer.BubbleNode, Bubbles.BSmile());
			Bubbles.Hide(bubbleGroup, 3f);
		}

		private static void ShowBubble(EntityNPC _customer, QuestInfo _quest, bool hide)
		{
			if (_customer.IsWaitingForQuest && (bool)_customer.BubbleNode && _customer.Player.IsCurrent())
			{
				BubbleGroup bubbleGroup = MakeBubble(_quest, _customer.BubbleNode, string.Empty);
				if (!(bubbleGroup == null) && hide)
				{
					Bubbles.Hide(bubbleGroup, 2f);
				}
			}
		}

		private static void ShowBubble(EntityCutsceneMermaid mermaid, QuestInfo _quest)
		{
			if ((bool)mermaid.BubbleNode && mermaid.Player.IsCurrent())
			{
				BubbleGroup bubbleGroup = MakeBubble(_quest, mermaid.BubbleNode, string.Empty);
				if (!(bubbleGroup == null))
				{
					Bubbles.Hide(bubbleGroup, 2f);
				}
			}
		}

		private static BubbleGroup MakeBubble(QuestInfo _info, Transform _bubbleNode, string _name = "")
		{
			if (_info == null || _info.tasks.Count == 0 || _bubbleNode == null)
			{
				return null;
			}
			ItemData itemData = ItemDatabase.instance[_info.tasks.First().itemID];
			IconBubble iconBubble = Bubbles.BIcon(itemData.icon);
			return Bubbles.ShowCustom(_bubbleNode, _name, iconBubble);
		}
	}
}

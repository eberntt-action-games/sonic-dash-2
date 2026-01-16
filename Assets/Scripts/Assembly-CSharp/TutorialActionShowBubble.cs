using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionShowBubble : TutorialAction
{
	public new const string Name = "Visual/Bubble";

	[Tooltip("Если не проставлена - иконки появяться над всеми указанными целями")]
	public bool FirstTargetOnly = true;

	[Tooltip("Время жизни пузырька")]
	public float Time = 5f;

	[Tooltip("Иконка для показа стандартного иконного пузырька")]
	public Sprite Icon;

	[Header("Нестандартный пузырек. Icon игнорируются когда он указан")]
	public Bubble CustomBubble;

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			if (!(target == null) && !(target.ViewObject == null))
			{
				ApplyBubble(target.ViewObjectTransform);
				if (FirstTargetOnly)
				{
					Complete();
					return;
				}
			}
		}
		foreach (GameObject uITarget in Owner.UITargets)
		{
			ApplyBubble(uITarget.transform);
			if (FirstTargetOnly)
			{
				Complete();
				return;
			}
		}
		Complete();
	}

	private void ApplyBubble(Transform target)
	{
		if (CustomBubble == null)
		{
			Bubbles.ShowIcon(Bubbles.GetBubbleNode(target), Icon, Time);
			return;
		}
		BubbleGroup bubbleGroup = Bubbles.ShowCustom(Bubbles.GetBubbleNode(target), Bubbles.BPrefab(CustomBubble.gameObject));
		Object.Destroy(bubbleGroup.gameObject, Time);
	}
}

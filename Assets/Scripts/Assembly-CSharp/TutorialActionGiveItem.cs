using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionGiveItem : TutorialAction
{
	public new const string Name = "Player/Items";

	[Tooltip("Если истина - предметы добавятся игроку. Ложь - отнимутся")]
	public bool AddMode = true;

	[Tooltip("Предметы. Игнорируются любые ограничения или нехватка")]
	public Item[] Items = new Item[1];

	public DisplayType Display;

	protected override void Begin()
	{
		GameObject gameObject = null;
		foreach (EntityBase target in Owner.Targets)
		{
			if (target != null && target.ViewObject != null)
			{
				gameObject = target.ViewGameObject;
				break;
			}
		}
		if (gameObject == null)
		{
			foreach (GameObject uITarget in Owner.UITargets)
			{
				if (uITarget != null)
				{
					gameObject = uITarget;
					break;
				}
			}
		}
		if (AddMode)
		{
			Player.Current.Items.AddItems(Items, gameObject, StatisticTag.TUTORIAL, ProcessMethod.NoCheck, Display);
		}
		else
		{
			Item[] array = new Item[Items.Length];
			for (int num = array.Length - 1; num >= 0; num--)
			{
				array[num] = new Item(Items[num].id, Mathf.Min(Items[num].Count, Player.Current.Items.ItemCount(Items[num].id)));
			}
			Player.Current.Items.RemoveItems(array, gameObject, StatisticTag.TUTORIAL);
		}
		Complete();
	}
}

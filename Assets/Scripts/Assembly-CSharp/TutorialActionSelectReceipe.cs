using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionSelectReceipe : TutorialAction
{
	public new const string Name = "Targets/UISelectReceipe";

	public new const string Description = "Указывает рецепт интерфейса в качетсве цели. Окно производства уже должно быть открыто на этот момент";

	public ItemData Data;

	protected override void Begin()
	{
		Owner.UITargets.Clear();
		GameObject itemObject = UIFeedBase.GetItemObject(Data);
		if (itemObject == null)
		{
			Debug.LogWarning(string.Concat("No recepie for item ", Data, " found! Abort!"));
		}
		else
		{
			Owner.UITargets.Add(itemObject);
		}
		GameCamera.UpdateRestrictions();
		Complete();
	}
}

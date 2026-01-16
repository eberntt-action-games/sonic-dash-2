using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionOpenShop : TutorialAction
{
	public enum Type
	{
		Normal = 0,
		Entity = 1,
		Category = 2
	}

	public new const string Name = "Windows/OpenShop";

	[SerializeField]
	private Type targetType;

	[SerializeField]
	private int targetIndex;

	protected override void Begin()
	{
		switch (targetType)
		{
		case Type.Normal:
			ShopWindow.Show();
			break;
		case Type.Category:
			ShopWindow.Show((EntityCategory)targetIndex);
			break;
		case Type.Entity:
			ShopWindow.Show(EntityDatabase.instance[targetIndex]);
			break;
		}
		Complete();
	}
}

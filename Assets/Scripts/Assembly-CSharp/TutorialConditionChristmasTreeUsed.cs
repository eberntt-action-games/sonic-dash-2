using Foranj.SDK;
using Foranj.SDK.Tutorial;

public class TutorialConditionChristmasTreeUsed : TutorialCondition
{
	public new const string Name = "NY/ChristmasTreeUseDecor";

	private EntityChristmasTree tree;

	protected override void Begin()
	{
		tree = Player.Current.Entities.GetEntity<EntityChristmasTree>();
		tree.OnDecorationUsed += OnDecorUsed;
	}

	protected override void End()
	{
		if (tree != null)
		{
			tree.OnDecorationUsed -= OnDecorUsed;
		}
	}

	private void OnDecorUsed(ItemCraftData _itemCraftData)
	{
		Complete();
	}
}

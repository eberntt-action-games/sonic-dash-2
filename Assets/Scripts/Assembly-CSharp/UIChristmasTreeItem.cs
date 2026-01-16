using Foranj.SDK.GUI;

public class UIChristmasTreeItem : ReceipeItem
{
	protected override void ShowHint()
	{
		if (showHint)
		{
			GUIManager.Instance.GetWindow<UIReceipeHint>().Init(receipeCraftData.Item.id, receipeCraftData.Item.name.CapitalLocalize(), (receipeCraftData.Item.name + "_info").CapitalLocalize(), -1, receipeCraftData.Components, true);
		}
	}
}

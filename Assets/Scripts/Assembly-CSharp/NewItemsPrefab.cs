public class NewItemsPrefab : ClickableItemPrefab
{
	public void InitItem(int id)
	{
		image.enabled = true;
		countText.gameObject.SetActive(false);
		image.sprite = ItemDatabase.instance[id].icon;
		myId = id;
		isItem = true;
		showHint = true;
	}

	public void InitEntity(int id)
	{
		image.enabled = true;
		countText.gameObject.SetActive(false);
		image.sprite = EntityDatabase.instance[id].icon;
		myId = id;
		isItem = false;
		showHint = true;
	}

	public void Init(int id, int count)
	{
		image.enabled = true;
		image.sprite = EntityDatabase.instance[id].icon;
		countText.gameObject.SetActive(true);
		countText.text = "+" + count;
		myId = id;
		isItem = false;
		showHint = true;
	}
}

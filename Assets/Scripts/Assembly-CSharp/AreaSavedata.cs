using Foranj.SDK;

public class AreaSavedata : PlayerStored
{
	public new const string NameShort = "zn";

	public new const string NameFull = "Zones";

	private JsonObject currentData;

	private void Awake()
	{
		Player.OnAfterLoaded += ApplyAreas;
	}

	private void OnDestroy()
	{
		Player.OnAfterLoaded -= ApplyAreas;
	}

	public override void Deserialize(JsonObject _data)
	{
		if (Player.Active.IsCurrent())
		{
			currentData = _data;
		}
		foreach (Area area in AreaManager.instance.Areas)
		{
			area.BeforeDeserialize();
		}
		JsonArray jsonArray = _data.Get<JsonArray>("o");
		if (jsonArray != null)
		{
			for (int num = jsonArray.Count - 1; num >= 0; num--)
			{
				Area.Deserialize(jsonArray[num]);
			}
		}
		AreaManager.instance.Apply();
	}

	public override JsonObject Serialize()
	{
		JsonArray jsonArray = new JsonArray();
		JsonObject jsonObject;
		foreach (Area area in AreaManager.instance.Areas)
		{
			jsonObject = area.Serialize();
			if (jsonObject != null)
			{
				jsonArray.Add(jsonObject);
			}
		}
		if (jsonArray.Count == 0)
		{
			return null;
		}
		jsonObject = new JsonObject();
		jsonObject["o"] = jsonArray;
		if (Player.Active.IsCurrent())
		{
			currentData = jsonObject;
		}
		return jsonObject;
	}

	public override void OnActivated()
	{
		Deserialize(currentData);
	}

	private void ApplyAreas(Player player, bool isFirstLoad)
	{
		if (player == Player)
		{
			AreaManager.instance.Apply();
		}
	}
}
